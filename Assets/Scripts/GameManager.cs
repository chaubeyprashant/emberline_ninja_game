using UnityEngine;
using UnityEngine.SceneManagement;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.Missions;
using Emberline.UI;

namespace Emberline
{
    /// <summary>
    /// v2 flow: MAIN MENU → Story levels (named, authored, starred, unlocking) /
    /// Duels (named 1v1 opponents) / Endless Trial. Scenes are theme shells;
    /// Session decides what spawns. Fields are public for the batch bootstrap.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public MissionDef mission;               // legacy, unused in v2
        public GameObject[] enemyPrefabs;        // indexed by (int)EnemyKind
        // Named foes are stat copies of a base kind, so they used to inherit its
        // body — two pairs of duel opponents were identical. These parallel
        // arrays give a named foe its own prefab; anything absent still falls
        // back to the kind's body.
        public string[] namedVisualIds = System.Array.Empty<string>();
        public GameObject[] namedVisualPrefabs = System.Array.Empty<GameObject>();
        public Vector2 arenaHalfExtents = new(13f, 8f);
        public string otherSceneName = "";       // legacy
        public string otherMissionLabel = "";    // legacy
        public bool isMarshScene;

        public enum Phase { Menu, Intro, Playing, Won, Lost }

        public Phase State { get; private set; } = Phase.Menu;
        public LaunchMode ModeNow => Session.Mode;
        public LevelDef CurrentLevel { get; private set; }
        public DuelDef CurrentDuel { get; private set; }

        public int WaveIndex { get; private set; } = -1;
        public float MissionTime { get; private set; }
        public float DamageTaken { get; private set; }
        public int GatesCrackedTotal { get; private set; }
        public string Banner { get; private set; } = "";
        public float BannerTimer { get; private set; }
        public int StarsEarned { get; private set; }
        public int ShardsEarned { get; private set; }
        public int RevivesUsed { get; private set; }
        public bool CanRevive => State == Phase.Lost
                                 && RevivesUsed < Core.MonetizationManager.Instance.Settings.revivesPerFight;

        /// <summary>The name of the revive on offer: second wind, third wind, ...</summary>
        public string NextWind => RevivesUsed switch
        {
            0 => "SECOND WIND", 1 => "THIRD WIND", 2 => "FOURTH WIND", 3 => "FIFTH WIND",
            _ => $"WIND {RevivesUsed + 2}",
        };

        /// <summary>Enemies killed this mission. Reset when a mission configures.</summary>
        public int Kills { get; private set; }

        /// <summary>Shards banked from optional objectives, for the results screen.</summary>
        public int BonusShardsEarned => _director?.BonusShards ?? 0;

        /// <summary>Optional stages in the plan and how many were completed.</summary>
        public (int done, int total) OptionalObjectives
        {
            get
            {
                if (CurrentPlan == null) return (0, 0);
                var total = 0;
                foreach (var st in CurrentPlan.stages) if (st.optional) total++;
                // The mission-wide condition counts as an optional objective too:
                // it is the only one most missions have now.
                if (CurrentPlan.challenge != Missions.MissionChallenge.None) total++;
                return (_director?.OptionalDone ?? 0, total);
            }
        }
        /// <summary>Live text for the mission's optional condition, or empty.</summary>
        public string ChallengeLine => _director?.Challenge?.Line ?? "";

        /// <summary>False once the optional condition has been lost for good.</summary>
        public bool ChallengeIntact => _director?.Challenge?.Intact ?? false;

        public int DailyShards { get; private set; }

        /// <summary>Shards paid by the weekly challenge on this result, or 0.</summary>
        public int WeeklyShards { get; private set; }
        public string FeatsLine { get; private set; } = "";
        public bool NewRecord { get; private set; }
        public int BestWave => PlayerPrefs.GetInt("best_wave", 0);
        public int BestNorth => PlayerPrefs.GetInt("best_north", 0);
        public int WaveCount => _waves?.Length ?? 0;

        /// <summary>Meters marched up the Road North (Endless mode).</summary>
        public int DistanceNorth => _road != null && _playerT != null
            ? Mathf.Max(0, Mathf.RoundToInt(_playerT.position.z - _road.StartZ)) : 0;

        /// <summary>True while a boss intro (or future cutscene) freezes gameplay.</summary>
        public static bool CinematicActive { get; private set; }

        public void SetCinematic(bool on) => CinematicActive = on;

        private EnemyKind[][] _waves;
        private float _interWave = 1.2f;
        private bool _waveActive;
        private bool _endless;
        private bool _bossIntroShown;
        private RoadNorth _road;
        private Endless.EndlessDirector _run;
        private SenGates _gates;
        private Health _playerHealth;
        private Player.CombatController _combat;
        private CameraRig _rig;
        private Transform _playerT;
        private CharacterRig _playerRig;

        private bool HoldMode => ModeNow == LaunchMode.Story && CurrentLevel != null
                                 && CurrentLevel.holdSeconds > 0f;

        /// <summary>Mission rule in play; Clear for everything that isn't a story level.</summary>
        public MissionObjective MissionKind => ModeNow == LaunchMode.Story && CurrentLevel != null
            ? CurrentLevel.objective : MissionObjective.Clear;

        private bool StealthMode => MissionKind == MissionObjective.Stealth;
        private bool EscortMode => MissionKind == MissionObjective.Escort;

        /// <summary>True once a stealth level's alarm has gone off. Costs rank.</summary>
        public bool AlarmRaised { get; private set; }

        /// <summary>Highest detection across unaware enemies, 0..1. Drives the HUD meter.</summary>
        public float Detection01
        {
            get
            {
                if (!StealthMode || AlarmRaised) return 0f;
                var worst = 0f;
                foreach (var e in EnemyBrain.Active)
                    if (e != null && !e.Dead && e.Unaware && e.Detection > worst) worst = e.Detection;
                return worst;
            }
        }

        /// <summary>Active multi-stage mission plan, when one is running.</summary>
        public Missions.MissionPlan CurrentPlan { get; private set; }

        private Missions.MissionDirector _director;

        /// <summary>Stage progress "2/4" while a staged mission runs, else empty.</summary>
        public string StageProgress =>
            _director != null && _director.Plan != null && !_director.Complete
                ? $"{Mathf.Clamp(_director.StageIndex + 1, 1, _director.Plan.stages.Length)}"
                  + $"/{_director.Plan.stages.Length}"
                : "";

        /// <summary>Road North band modifier ("THE MIST THICKENS"), or empty.</summary>
        /// <summary>Current road band label, or empty. Now the boss modifier.</summary>
        public string MarchModifier => _run != null ? _run.BossModifier : "";


        public string Objective
        {
            get
            {
                if (State != Phase.Playing) return "";
                if (Session.Mode == LaunchMode.Section) return Sections.SectionRuntime.Objective;
                if (Session.Mode == LaunchMode.Explore)
                {
                    if (_playerT == null) return "";
                    var next = WorldLandmarks.NearestUndiscovered(_playerT.position);
                    return next == null ? "THE VALLEY IS YOURS"
                        : $"SOMEWHERE UNSEEN — {WorldLandmarks.Bearing(_playerT.position, next.centre)}";
                }
                // A staged mission owns its own objective text, beat by beat.
                if (_director != null && !_director.Complete) return _director.Objective;
                if (HoldMode)
                    return $"HOLD THE ROAD — {Mathf.CeilToInt(Mathf.Max(0, CurrentLevel.holdSeconds - MissionTime))}s";
                if (_endless)
                    return _run != null
                        ? _run.Objective
                        : _waveActive && AliveEnemies > 0
                            ? $"CUT THROUGH — {AliveEnemies} BAR THE ROAD"
                            : "MARCH NORTH";
                if (EscortMode)
                {
                    var npc = Missions.EscortNpc.Active;
                    if (npc == null) return "";
                    return npc.UnderThreat
                        ? "THEY'RE ON THE BEARER — CLEAR THE ROAD"
                        : $"WALK THE FLAME HOME — {Mathf.RoundToInt(npc.Progress01 * 100f)}%";
                }
                if (StealthMode)
                    return AlarmRaised
                        ? $"ALARM RAISED — CUT THEM DOWN — {AliveEnemies} LEFT"
                        : $"UNSEEN — {AliveEnemies} STILL BREATHING";
                if (MissionKind == MissionObjective.Chase)
                    return $"RUN THEM DOWN — {AliveEnemies} LEFT";
                var alive = AliveEnemies;
                if (_waveActive && alive > 0)
                    return ModeNow == LaunchMode.Duel && CurrentDuel != null
                        ? $"DEFEAT {CurrentDuel.name}"
                        : $"DEFEAT ALL ENEMIES — {alive} LEFT";
                return "NEXT WAVE INCOMING…";
            }
        }

        public EnemyBrain DuelOpponent
        {
            get
            {
                foreach (var e in EnemyBrain.Active)
                    if (e != null && !e.Dead && !e.isClone) return e;
                return null;
            }
        }

        private static int AliveEnemies
        {
            get
            {
                var n = 0;
                foreach (var e in EnemyBrain.Active)
                    if (e != null && !e.Dead) n++;
                return n;
            }
        }

        private void Awake()
        {
            SkillCombat.On = false;   // the section that wants it turns it on
            // The frame cap is no longer a constant. PerfGovernor picks it from
            // context (only live gameplay earns the full rate) and from the
            // device's own thermal status. Pinning 60 here meant a full 3D arena
            // was redrawn sixty times a second behind every menu and pause screen.
            QualitySettings.vSyncCount = 0;
            // Development builds: errors stay in logcat; Unity's on-screen console
            // grew over half the menu.
            Debug.developerConsoleEnabled = false;
            // A button destroyed by the last scene never sent PointerUp: clear
            // every held edge so crouch or guard cannot arrive latched.
            EmberInput.ResetHeld();
            PerfGovernor.Ensure(gameObject);
            {
                // Identity log for device diagnosis: the bodies actually present at scene start.
                var all = Object.FindObjectsByType<Emberline.Core.VisualRoot>(FindObjectsSortMode.None);
                Debug.Log($"[Cast] scene={UnityEngine.SceneManagement.SceneManager.GetActiveScene().name} " +
                          $"visualRoots={all.Length} all=[{string.Join(",", System.Array.ConvertAll(all, v => v.modelId))}]");
            }
            QualitySettings.shadowDistance = 28f;
            // Statics survive scene loads but the objects they point at do not, so
            // every cross-scene cache is reset here, once, before anything spawns.
            CinematicActive = false;
            EnemySpeedMul = 1f;
            Time.timeScale = 1f;   // a dip interrupted by a scene load would persist
            Player.CombatController.TimeFrozen = false;
            EnemyPool.Clear();
            Player.Kunai.ResetPool();
            Player.SmokeBomb.ResetPool();
            EnemyBomb.ResetPool(); // added with the Bomber, missed by the Phase 7 sweep
            Enemies.NoiseSystem.Clear();
            Enemies.BodyWatch.Clear();
            Enemies.Visibility.ClearLights();
            Core.MissionBounds.Reset();
        }

        private void Start()
        {
            Sfx3D.Init(gameObject);
            _combat = FindFirstObjectByType<Player.CombatController>();
            _rig = FindFirstObjectByType<CameraRig>();
            if (_combat != null)
            {
                _playerT = _combat.transform;
                _gates = _combat.GetComponent<SenGates>();
                _playerHealth = _combat.GetComponent<Health>();

                if (_gates != null) _gates.OnGateCracked += _ =>
                {
                    GatesCrackedTotal++;
                    _rig?.Shake(9f, 0.35f);
                };
                _playerRig = _combat.GetComponent<CharacterRig>();
                _playerHealth.OnHurt += (amount, from) =>
                {
                    if (_endless) Endless.RunStats.BreakCombo();
                    DamageTaken += amount;
                    _combat.OnPlayerHit();
                    _playerRig?.Flash();
                    _playerRig?.PlayOneShot(RigPose.Hurt, 0.25f);
                    if (_playerHealth.Hp < _playerHealth.MaxHp * 0.3f)
                        _playerRig?.SetMood(RigMood.Enraged);
                    Sfx3D.Hurt();
                    Haptics.Buzz();
                    _rig?.Shake(5f, 0.2f);
                    FloatingText.Spawn(_playerT.position + Vector3.up * 2.3f,
                        Mathf.RoundToInt(amount).ToString(), new Color(1f, 0.32f, 0.25f), 1.15f);
                };
                _playerHealth.OnDeath += () =>
                {
                    _playerRig?.PlayOneShot(RigPose.Dead, 0.7f);
                    Sfx3D.PlayerDeath();
                    OnPlayerDeath();
                };
            }

            // The environment theme owns the ambience bed (AtmosphereSpawner);
            // this is only the pre-theme fallback so boot is never silent.
            Sfx3D.PlayAmbience(isMarshScene ? "marsh_ambience" : null);
            Sfx3D.SetMusicState(Sfx3D.MusicState.Exploration, 0.1f);
            FxPools.Prewarm(); // pay the pool cost behind the menu, not mid-fight
            ConfigureFromSession();
        }

        // ------------------------------------------------------ configuration

        private void ConfigureFromSession()
        {
            Kills = 0;
            RevivesUsed = 0;
            _victoryDoubled = false;
            EnemyBrain.ResetAiTelemetry();
            // The side view is a static: a 3D fight must not inherit it from the level before.
            if (Session.Mode != LaunchMode.Section) Sections.SideScroll.Reset();
            switch (Session.Mode)
            {
                case LaunchMode.Story:
                {
                    var level = Session.Story[Mathf.Clamp(Session.LevelIndex, 0, Session.Story.Length - 1)];
                    // The first-launch opening and any other route that sets the mode
                    // itself must not drop a rebuilt mission back into the old valley.
                    var sideId = Pilot ? 0 : Sections.SectionDefs.ForStory(level.id);
                    if (sideId != 0) { LaunchSection(sideId, Session.LevelIndex); return; }
                    if (level.marsh != isMarshScene) { LoadThemeScene(level.marsh); return; }
                    CurrentLevel = level;
                    _waves = level.waves;
                    _playerHealth?.SetMax(110f * Difficulty.Now.PlayerHp);
                    // Per-level atmosphere.
                    if (level.id == 3) UI.LevelFx.EnableRain();
                    if (level.id == 5) UI.LevelFx.SpawnFootprints();
                    // A staged plan spawns its own bearer when the escort beat
                    // starts; spawning here would have him walking through the
                    // briefing and arriving before he is asked for.
                    if (level.objective == MissionObjective.Escort
                        && Resources.Load<Missions.MissionPlan>($"Missions/{level.planAsset}") == null)
                        SpawnEscort(level);
                    // Staged plan, if this level has one authored. The plan drives
                    // objectives and pacing; waves remain the fallback.
                    CurrentPlan = Resources.Load<Missions.MissionPlan>(
                        $"Missions/{(Pilot ? Session.PlanOverride : level.planAsset)}");
                    State = Phase.Intro;
                    break;
                }
                case LaunchMode.Duel:
                {
                    var duel = Session.Duels[Mathf.Clamp(Session.DuelIndex, 0, Session.Duels.Length - 1)];
                    if (duel.marsh != isMarshScene) { LoadThemeScene(duel.marsh); return; }
                    CurrentDuel = duel;
                    _waves = new[] { new[] { duel.kind } };
                    // The chosen handicap only touches the duel's own terms.
                    _playerHealth?.SetMax(110f * Session.CurrentDuelModifier.playerHpMul
                        * Difficulty.Now.PlayerHp);
                    ApplyDuelArena(duel);
                    State = Phase.Intro;
                    break;
                }
                case LaunchMode.Explore:
                {
                    // The open world. No plan, no waves, no arena: the region's
                    // edge is the boundary, the clock runs, and the weather turns.
                    if (isMarshScene) { LoadThemeScene(false); return; }
                    CurrentPlan = null;
                    _waves = System.Array.Empty<EnemyKind[]>();
                    MissionBounds.Reset();
                    MissionBounds.Unbounded = true;
                    Visibility.ResetConditions();
                    _playerHealth?.SetMax(110f * Difficulty.Now.PlayerHp);
                    if (TimeOfDay.Instance != null) TimeOfDay.Instance.Running = true;
                    if (WeatherSystem.Instance != null) WeatherSystem.Instance.Running = true;
                    WorldState.Load();
                    if (WorldState.TryGetPosition(out var at) && _playerT != null)
                    {
                        var cc = _playerT.GetComponent<CharacterController>();
                        if (cc != null) cc.enabled = false;
                        _playerT.position = Ground.Snap(at) + Vector3.up * 0.3f;
                        if (cc != null) cc.enabled = true;
                        SceneRefs.Rig?.SnapBehindTarget();
                    }
                    WorldLandmarks.Discovered.Add("yorune");
                    WorldLandmarks.OnDiscovered -= OnLandmarkFound;
                    WorldLandmarks.OnDiscovered += OnLandmarkFound;
                    State = Phase.Playing;
                    Announce("THE VALLEY IS OPEN");
                    break;
                }
                case LaunchMode.Section:
                {
                    // A prototype section: its own scene, its own director, and nothing
                    // written to the story save.
                    var section = Sections.SectionDefs.Get(Session.SectionId);
                    if (section.scene != SceneManager.GetActiveScene().name)
                    {
                        SceneManager.LoadScene(section.scene);
                        return;
                    }
                    CurrentPlan = null;
                    _waves = System.Array.Empty<EnemyKind[]>();
                    _playerHealth?.SetMax(110f * Difficulty.Now.PlayerHp);
                    Visibility.ResetConditions();
                    State = Phase.Playing;
                    Sections.SectionRuntime.Begin(this, section);
                    // A story mission opens on its briefing, as it always has.
                    var story = Sections.SectionRuntime.StoryIndex;
                    if (story >= 0)
                    {
                        CurrentLevel = Session.Story[story];
                        State = Phase.Intro;
                    }
                    Announce(section.title);
                    break;
                }
                case LaunchMode.Endless:
                {
                    if (isMarshScene) { LoadThemeScene(false); return; }
                    _endless = true;
                    _waves = new EnemyKind[0][];
                    _playerHealth?.SetMax(140f * Difficulty.Now.PlayerHp);
                    // The Road North: open the arena and start streaming corridor.
                    if (_playerT != null)
                    {
                        _road = RoadNorth.Begin(_playerT);
                    }
                    _run = new Endless.EndlessDirector(this);
                    State = Phase.Intro;
                    break;
                }
                default:
                    State = Phase.Menu;
                    break;
            }
        }

        private static void LoadThemeScene(bool marsh) =>
            SceneManager.LoadScene(marsh ? "Marsh" : "Rooftop");

        /// <summary>
        /// Give a duel its own place: the opponent's lighting theme and weather
        /// over the shared arena, so Goro's gate, the Shade's fog, Jin's rain and
        /// the serpent's temple each read as somewhere, not the same grey box.
        /// </summary>
        private void ApplyDuelArena(DuelDef duel)
        {
            if (duel == null) return;
            var theme = EnvThemes.Get(duel.theme);
            if (duel.fog) { theme.fogDensity = Mathf.Max(theme.fogDensity, 0.06f); theme.weather = Weather.Mist; }
            if (duel.rain) LevelFx.EnableRain();
            Atmosphere.Apply(theme, SceneRefs.Cam != null ? SceneRefs.Cam.transform : transform);
            RenderSettings.ambientSkyColor = theme.ambientSky;
            RenderSettings.ambientEquatorColor = theme.ambientEquator;
            RenderSettings.ambientGroundColor = theme.ambientGround;
            var scale = duel.night ? 0.5f : 1f;
            foreach (var l in FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional)
                {
                    l.color = theme.keyLight;
                    l.intensity = theme.keyIntensity * scale;
                }
            if (duel.fog) Enemies.Visibility.AmbientScale = 0.75f;
        }

        /// <summary>Escort levels: the bearer walks the long axis of the arena.</summary>
        private void SpawnEscort(LevelDef level)
        {
            var half = Core.MissionBounds.LegacyHalfExtents;
            var start = new Vector3(-half.x + 1.5f, 0f, -half.y + 2f);
            var goal = new Vector3(half.x - 1.5f, 0f, half.y - 2f);
            Missions.EscortNpc.Spawn(start, goal, level.escortSeconds, 130f);
        }

        /// <summary>
        /// A stealth enemy finished its detection meter: everyone wakes up and the
        /// mission converts to a straight fight. Losing surprise costs rank rather
        /// than ending the run — a failed sneak should still be playable.
        /// </summary>
        public void RaiseAlarm(EnemyBrain spotter)
        {
            if (AlarmRaised) return;
            AlarmRaised = true;
            Announce("ALARM — THEY'VE SEEN YOU");
            Sfx3D.BossRoar();
            _rig?.Shake(6f, 0.3f);
            foreach (var e in EnemyBrain.Active)
                if (e != null && !e.Dead) e.Alert();
            if (spotter != null)
                FloatingText.Spawn(spotter.transform.position + Vector3.up * 2.6f, "SPOTTED",
                    new Color(1f, 0.32f, 0.25f), 1.15f);
        }

        // -------------------------------------------------------- hud actions

        private static bool Pilot => !string.IsNullOrEmpty(Session.PlanOverride);

        /// <summary>The rebuilt first mission (test builds), played beside the saved campaign.</summary>
        public void LaunchPilot(string plan = "P01_Ashes", int planId = 901, int levelIndex = 0)
        {
            Sfx3D.Ui();
            Missions.Checkpoints.Clear(planId);
            Session.Mode = LaunchMode.Story;
            Session.LevelIndex = levelIndex;
            Session.PlanOverride = plan;
            LoadThemeScene(false);
        }

        public void LaunchStory(int index)
        {
            // Missions rebuilt as side-scrolling levels play as levels.
            var side = Sections.SectionDefs.ForStory(Session.Story[index].id);
            if (side != 0) { LaunchSection(side, index); return; }
            Sfx3D.Ui();
            Session.PlanOverride = null;
            Session.Mode = LaunchMode.Story;
            Session.LevelIndex = index;
            LoadThemeScene(Session.Story[index].marsh);
        }

        public void LaunchDuel(int index)
        {
            Sfx3D.Ui();
            Session.Mode = LaunchMode.Duel;
            Session.DuelIndex = index;
            LoadThemeScene(Session.Duels[index].marsh);
        }

        public void LaunchEndless()
        {
            Sfx3D.Ui();
            Session.Mode = LaunchMode.Endless;
            LoadThemeScene(false);
        }

        public void LaunchSection(int id, int storyIndex = -1)
        {
            Sfx3D.Ui();
            Time.timeScale = 1f;
            Session.Mode = LaunchMode.Section;
            Session.PlanOverride = null;
            if (storyIndex >= 0) Session.LevelIndex = storyIndex;
            Sections.SectionRuntime.Launch(id, storyIndex);
            SceneManager.LoadScene(Sections.SectionDefs.Get(id).scene);
        }

        public void LaunchExplore()
        {
            Sfx3D.Ui();
            Session.Mode = LaunchMode.Explore;
            LoadThemeScene(false);
        }

        private void OnLandmarkFound(Landmark l)
        {
            Announce($"DISCOVERED — {l.name}");
            if (_playerT != null)
                FloatingText.Spawn(_playerT.position + Vector3.up * 2.6f, l.name, new Color(1f, 0.78f, 0.45f), 1.4f);
            Sfx3D.Confirm();
            WorldState.Save(_playerT != null ? _playerT.position : Vector3.zero);
        }

        private float _worldSaveT;

        /// <summary>Explore's per-frame loop: discovery, and a save every minute.</summary>
        private void ExploreUpdate()
        {
            if (_playerT == null) return;
            WorldLandmarks.Poll(_playerT.position);
            if ((_worldSaveT -= Time.deltaTime) <= 0f)
            {
                _worldSaveT = 60f;
                WorldState.Save(_playerT.position);
            }
        }

        public void OpenMenu()
        {
            Sfx3D.Ui();
            if (Session.Mode == LaunchMode.Explore && _playerT != null) WorldState.Save(_playerT.position);
            WorldLandmarks.OnDiscovered -= OnLandmarkFound;
            Session.Mode = LaunchMode.None;
            Session.PlanOverride = null;
            Time.timeScale = 1f;
            LoadThemeScene(false);
        }

        public void Retry()
        {
            Sfx3D.Ui();
            Time.timeScale = 1f;
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }

        public void NextStoryLevel()
        {
            if (Pilot) { OpenMenu(); return; }
            var next = Session.LevelIndex + 1;
            if (next < Session.Story.Length) LaunchStory(next);
            else OpenMenu();
        }

        public void NextDuel()
        {
            // The next opponent the story has introduced, in story order.
            var order = Session.DuelsInStoryOrder;
            var at = System.Array.IndexOf(order, CurrentDuel);
            for (var i = at + 1; i < order.Length; i++)
            {
                if (!Session.IsDuelUnlocked(order[i])) continue;
                LaunchDuel(System.Array.IndexOf(Session.Duels, order[i]));
                return;
            }
            OpenMenu();
        }

        public void BeginMission()
        {
            if (State != Phase.Intro) return;
            State = Phase.Playing;
            if (CurrentPlan != null)
                _director = Missions.MissionDirector.Begin(CurrentPlan, this);
            _interWave = 0.9f;
            Sfx3D.Ui();
        }

        // -------------------------------------------------------------- flow

        /// <summary>
        /// Music follows the fight, not the level: exploration until something is
        /// awake and near, combat while it is, boss whenever one is on the field.
        /// Re-evaluated a few times a second — a per-frame scan of the roster is
        /// pointless for a state that changes every thirty seconds.
        /// </summary>
        private void UpdateMusicState()
        {
            if ((_musicPoll -= Time.deltaTime) > 0f) return;
            _musicPoll = 0.3f;
            var boss = false;
            var engaged = false;
            var here = _combat != null ? _combat.transform.position : Vector3.zero;
            for (var i = 0; i < EnemyBrain.Active.Count; i++)
            {
                var e = EnemyBrain.Active[i];
                if (e == null || e.Dead) continue;
                if (e.IsBossTarget) { boss = true; break; }
                if (!e.Unaware && Vector3.Distance(e.transform.position, here) < 22f)
                    engaged = true;
            }
            Sfx3D.SetMusicState(boss ? Sfx3D.MusicState.Boss
                : engaged ? Sfx3D.MusicState.Combat
                : Sfx3D.MusicState.Exploration);
        }

        private float _musicPoll;

        private void Update()
        {
            if (State != Phase.Playing || CinematicActive) return;
            MissionTime += Time.deltaTime;
            UpdateMusicState();
            if (BannerTimer > 0) BannerTimer -= Time.deltaTime;

            if (_endless)
            {
                MarchUpdate();
                return;
            }
            if (Session.Mode == LaunchMode.Explore)
            {
                ExploreUpdate();
                return;
            }
            // A section is run by its own director, not by waves.
            if (Session.Mode == LaunchMode.Section) return;

            // A staged mission resolves on its own terms; the wave loop below is
            // only for levels without a plan.
            if (_director != null)
            {
                if (_director.Complete) { Win(); return; }
                if (_director.Failed) { OnPlayerDeath(); return; }
                return;
            }

            if (HoldMode && MissionTime >= CurrentLevel.holdSeconds)
            {
                Win();
                return;
            }

            if (EscortMode)
            {
                var npc = Missions.EscortNpc.Active;
                if (npc != null)
                {
                    if (npc.Health.Dead)
                    {
                        npc.Extinguish();
                        Announce("THE FLAME IS OUT");
                        OnPlayerDeath(); // same failure path: the run is over
                        return;
                    }
                    if (npc.Progress01 >= 1f)
                    {
                        Win();
                        return;
                    }
                }
            }

            if (_waveActive && AliveEnemies == 0)
            {
                _waveActive = false;
                // Escort and Hold run until their own condition resolves, so their
                // waves keep coming instead of ending the mission when the last
                // authored one is cleared.
                if (!_endless && !HoldMode && !EscortMode && WaveIndex + 1 >= _waves.Length)
                {
                    Win();
                    return;
                }
                _interWave = EscortMode ? 3f : 2f;
                _gates?.MendGate();
                if (SkillTree.Has("gate_mend")) _gates?.MendGate();
                if (_playerHealth != null && _playerT != null && ModeNow != LaunchMode.Duel)
                {
                    // Small top-up, not a reset: attrition across a mission should
                    // actually accumulate.
                    _playerHealth.Heal(Difficulty.ScaleHeal(15f));
                    FloatingText.Spawn(_playerT.position + Vector3.up * 2.3f, "+15",
                        new Color(0.5f, 0.9f, 0.55f), 1.1f);
                }
                Announce(EscortMode ? "THE ROAD IS CLEAR — KEEP MOVING"
                    : "WAVE CLEARED — GATES MENDING");
            }

            if (!_waveActive && (_interWave -= Time.deltaTime) <= 0)
                SpawnWave();
        }

        /// <summary>The body for this spawn: the named foe's own if it has one, else the kind's.</summary>
        public GameObject PrefabFor(EnemyKind kind, string defId)
        {
            if (!string.IsNullOrEmpty(defId) && namedVisualIds != null)
                for (var i = 0; i < namedVisualIds.Length; i++)
                    if (namedVisualIds[i] == defId && i < namedVisualPrefabs.Length
                        && namedVisualPrefabs[i] != null)
                        return namedVisualPrefabs[i];
            return (int)kind < enemyPrefabs.Length ? enemyPrefabs[(int)kind] : null;
        }


        /// <summary>
        /// A place an enemy can actually stand: on the ring, out of any registered
        /// cover, and on the ground.
        ///
        /// <para>
        /// The ring alone is not enough now that the arena is a real place. A raw
        /// perimeter point can land inside a house, and an enemy standing in a
        /// building is one the player has to walk through a wall to reach.
        /// ArenaMarkers already knows where the solid things are, so the point is
        /// pushed out of them before it is used.
        /// </para>
        /// </summary>
        private static Vector3 SpawnPoint(float inset) =>
            Core.Ground.Snap(ArenaMarkers.Resolve(
                Core.MissionBounds.RandomPerimeterPoint(inset), 1.2f));

        private void SpawnWave()
        {
            WaveIndex++;
            _waveActive = true;
            // Open-ended objectives cycle the authored waves; fixed ones walk them
            // once and stop on the last.
            var kinds = HoldMode || EscortMode ? _waves[WaveIndex % _waves.Length]
                : _waves[Mathf.Min(WaveIndex, _waves.Length - 1)];

            Announce(ModeNow switch
            {
                LaunchMode.Duel => CurrentDuel != null ? $"{CurrentDuel.name} — {CurrentDuel.title}" : "DUEL",
                _ => WaveCount > 0 ? $"WAVE {WaveIndex + 1} / {WaveCount}" : $"WAVE {WaveIndex + 1}",
            });

            foreach (var kind in kinds)
            {
                var prefab = PrefabFor(kind, ModeNow == LaunchMode.Duel && CurrentDuel != null
                    ? CurrentDuel.defId : null);
                if (prefab == null) continue;
                Vector3 p;
                if (ModeNow == LaunchMode.Duel)
                {
                    p = Core.Ground.Snap(new Vector3(0, 0, 5f)); // duelists enter face to face
                }
                else if (kind == EnemyKind.Shade)
                {
                    // Shades materialize out of the reeds when the arena has them.
                    var edge = SpawnPoint(0.5f);
                    p = ArenaMarkers.RandomShadeSpawn(edge);
                }
                else
                {
                    p = SpawnPoint(0.5f);
                }
                var enemy = EnemyPool.Spawn(prefab, p, Quaternion.identity);
                if (ModeNow == LaunchMode.Duel && CurrentDuel != null && !string.IsNullOrEmpty(CurrentDuel.defId))
                {
                    var namedDef = EnemyDefs.Find(CurrentDuel.defId);
                    var namedBrain = enemy != null ? enemy.GetComponent<EnemyBrain>() : null;
                    if (namedDef != null && namedBrain != null) namedBrain.SetDef(namedDef);
                }
                var brain = enemy.GetComponent<EnemyBrain>();
                if (brain != null)
                {
                    // Duels are full-strength showdowns: mook kinds get a boss-grade
                    // HP floor so "one life each" doesn't end in three seconds.
                    if (ModeNow == LaunchMode.Duel && CurrentDuel != null)
                    {
                        // The opponent's own HP and posture — a duel is not "a
                        // mook with a floor" any more. Posture is the meter the
                        // fight is won on, so it is large and it regenerates:
                        // pressure has to be sustained, not chipped in three hits.
                        brain.maxHp = CurrentDuel.hp > 0f ? CurrentDuel.hp : Mathf.Max(brain.maxHp, 190f);
                        brain.damage = Mathf.Max(brain.damage, 12f);
                        brain.BossDuel = true;
                        if (CurrentDuel.posture > 0f) brain.PostureOverride = CurrentDuel.posture;
                        if (CurrentDuel.postureRegen > 0f) brain.PostureRegenOverride = CurrentDuel.postureRegen;
                        if (CurrentDuel.dmgResist > 0f) brain.DuelResist = CurrentDuel.dmgResist;
                        var mod = Session.CurrentDuelModifier;
                        brain.maxHp *= mod.bossHpMul;
                        brain.speed *= mod.bossSpeedMul;
                    }
                    // New Game+: the marsh remembers — everything hits harder.
                    if (Session.NewGamePlus && ModeNow != LaunchMode.Endless)
                    {
                        brain.maxHp *= 1.5f;
                        brain.damage *= 1.35f;
                    }
                    Difficulty.ApplyTo(brain); // outermost multiplier, after mode scaling
                    brain.SyncHpToMax();
                    // Stealth: they haven't noticed you yet — until the alarm.
                    if (StealthMode && !AlarmRaised) brain.SetUnaware(true);
                }
            }

            _playerRig?.SetMood(_playerHealth != null && _playerHealth.Hp < _playerHealth.MaxHp * 0.3f
                ? RigMood.Enraged : RigMood.Focused);
            TryBossIntro(kinds);
        }

        /// <summary>First boss appearance in a mission gets the cinematic card.</summary>
        private void TryBossIntro(EnemyKind[] kinds)
        {
            if (_bossIntroShown) return;
            string name = null, title = null, taunt = null;
            EnemyKind bossKind = default;
            if (ModeNow == LaunchMode.Duel && CurrentDuel != null)
            {
                (name, title, taunt, bossKind) = (CurrentDuel.name, CurrentDuel.title, CurrentDuel.taunt, CurrentDuel.kind);
            }
            else
            {
                foreach (var k in kinds)
                    if (k is EnemyKind.Chief or EnemyKind.Kagachi or EnemyKind.Jin)
                    {
                        var card = Session.BossCard(k);
                        (name, title, taunt, bossKind) = (card.name, card.title, card.taunt, k);
                        break;
                    }
            }
            if (name == null) return;

            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e.isClone || e.kind != bossKind) continue;
                _bossIntroShown = true;
                e.transform.LookAt(_playerT != null
                    ? new Vector3(_playerT.position.x, 0, _playerT.position.z)
                    : Vector3.zero);
                UI.BossIntroDirector.Play(this, _rig, e.transform,
                    e.GetComponent<CharacterRig>(), name, title, taunt, e.weapon);
                return;
            }
        }

        private readonly System.Collections.Generic.HashSet<string> _namedIntrosShown = new();

        /// <summary>Intro card for a named foe. Once per name per mission.</summary>
        private void TryNamedIntro(string name, string title, string taunt)
        {
            if (string.IsNullOrEmpty(name) || !_namedIntrosShown.Add(name)) return;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e.isClone || e.def == null || e.def.displayName != name) continue;
                e.transform.LookAt(_playerT != null
                    ? new Vector3(_playerT.position.x, 0, _playerT.position.z)
                    : Vector3.zero);
                UI.BossIntroDirector.Play(this, _rig, e.transform,
                    e.GetComponent<CharacterRig>(), name, title, taunt, e.weapon);
                return;
            }
        }

        /// <summary>Enemy speed multiplier (rises with distance marched). Reset per scene.</summary>
        public static float EnemySpeedMul { get; private set; } = 1f;

        // -------------------------------------------------- the Road North

        /// <summary>
        /// Endless flow. The run director decides what happens on the road; this
        /// only pumps it. The old distance-scaled pack loop it replaced lived
        /// here — see docs/CHANGELOG.md 1.2.0.
        /// </summary>
        private void MarchUpdate() => _run?.Tick(Time.deltaTime);

        private void Win()
        {
            State = Phase.Won;
            _playerRig?.SetMood(RigMood.Calm);
            Sfx3D.Win();
            var r = MissionResult();
            if (ModeNow == LaunchMode.Story && CurrentLevel != null && !Pilot)
            {
                StarsEarned = r.rank is "S" or "A" ? 3 : r.rank == "B" ? 2 : 1;
                Session.SaveStars(CurrentLevel.id, StarsEarned);
                Session.StoryUnlocked = CurrentLevel.id + 1;
                ShardsEarned = 1 + (r.rank == "S" ? 2 : r.rank == "A" ? 1 : 0);
                // The campaign ends at a hundred. Everything that outlives it —
                // New Game+, the duel roster, the Infinite March — opens here.
                if (CurrentLevel.id == Campaign.Campaign.Count && !Session.NewGamePlus)
                {
                    Session.NewGamePlus = true;
                    Announce("NEW GAME+ · DUELS · INFINITE MARCH — UNLOCKED");
                }
            }
            else if (ModeNow == LaunchMode.Duel && CurrentDuel != null)
            {
                ShardsEarned = (Session.DuelWon(CurrentDuel.id) ? 1 : 3)
                               + Session.CurrentDuelModifier.bonusShards;
                Session.SaveDuelWin(CurrentDuel.id);
            }
            // Optional objectives banked by the director pay on top.
            if (_director != null) ShardsEarned += _director.BonusShards;
            if (!Pilot) SkillTree.Shards += ShardsEarned;
            else ShardsEarned = 0;
            ScoreMission(won: true);
            Core.MonetizationManager.Instance.OnMissionComplete();   // interstitial pacing
        }

        /// <summary>
        /// One snapshot of how the mission went, handed to both the daily and the
        /// feats — they ask the same questions, so they read the same answers.
        /// </summary>
        private Feats.MissionSummary BuildSummary(bool won)
        {
            var postsIntact = 0;
            foreach (var post in LanternPost.Active)
                if (post != null && !post.Broken) postsIntact++;
            var npc = Missions.EscortNpc.Active;
            var motor = _combat != null ? _combat.GetComponent<Player.PlayerLocomotion>() : null;
            return new Feats.MissionSummary
            {
                mode = ModeNow,
                won = won,
                levelId = CurrentLevel?.id ?? 0,
                damageTaken = DamageTaken,
                maxCombo = _combat != null ? _combat.MaxCombo : 0,
                waveReached = WaveIndex + 1,
                postsIntact = postsIntact,
                timeSeconds = MissionTime,
                alarmRaised = AlarmRaised,
                escortHealth01 = npc != null && npc.Health != null
                    ? npc.Health.Hp / npc.Health.MaxHp : 1f,
                deflects = _combat != null ? _combat.Deflects : 0,
                wallRuns = motor != null ? motor.WallRuns : 0,
            };
        }

        private void ScoreMission(bool won)
        {
            var summary = BuildSummary(won);
            DailyShards = DailyChallenge.Evaluate(summary);
            WeeklyShards = DailyChallenge.EvaluateWeekly(summary);
            var earned = Feats.Evaluate(summary);
            FeatsLine = earned.Count == 0 ? ""
                : "FEAT — " + string.Join("  ·  ", earned.ConvertAll(f => f.title));
        }

        private void OnPlayerDeath()
        {
            if (State is Phase.Won or Phase.Lost) return;
            State = Phase.Lost;
            Sfx3D.Lose();
            NewRecord = false;
            if (_endless)
            {
                if (WaveIndex + 1 > BestWave)
                    PlayerPrefs.SetInt("best_wave", WaveIndex + 1);
                if (DistanceNorth > BestNorth)
                {
                    PlayerPrefs.SetInt("best_north", DistanceNorth);
                    NewRecord = true;
                }
                PlayerPrefs.Save();
                // Commit the run once, here: the record book and the results card
                // both read from RunStats afterwards.
                Endless.RunStats.Commit();
                Endless.RunHazard.ClearAll();
            }
            ScoreMission(won: false);
            // The result card sits on top of the arena. Without this the enemies
            // keep swinging behind it.
            Player.CombatController.TimeFrozen = true;
            Time.timeScale = 0f;
        }

        public void RevivePlayer(float hpFraction = 0.5f)
        {
            if (!CanRevive) return;
            var wind = NextWind;
            RevivesUsed++;
            Player.CombatController.TimeFrozen = false;
            Time.timeScale = 1f;
            State = Phase.Playing;

            if (_playerHealth != null)
            {
                _playerHealth.Heal(_playerHealth.MaxHp * hpFraction);
                _playerHealth.InvulnerableTimer = 2.5f;
            }

            // Dying played RigPose.Dead, which latches the rig: every later
            // PlayOneShot returns early, so Renzo got back up in the game's eyes
            // but stayed lying on the ground. ResetVisuals clears the latch and
            // hands the rig back to locomotion before the get-up below.
            _playerRig?.ResetVisuals();
            _playerRig?.Flash();
            _playerRig?.SetMood(RigMood.Calm);
            _playerRig?.PlayOneShot(RigPose.Idle, 0.5f);

            // Give breathing room: nudge nearby enemies backward slightly
            if (_playerT != null)
            {
                var here = _playerT.position;
                FloatingText.Spawn(here + Vector3.up * 2.3f, wind + "!", new Color(1f, 0.84f, 0.2f), 1.6f);
                for (var i = 0; i < EnemyBrain.Active.Count; i++)
                {
                    var e = EnemyBrain.Active[i];
                    if (e != null && !e.Dead && Vector3.Distance(e.transform.position, here) < 6f)
                    {
                        var dir = (e.transform.position - here).normalized;
                        if (dir == Vector3.zero) dir = Vector3.forward;
                        e.transform.position += dir * 2.5f;
                    }
                }
            }

            Sfx3D.Surge();
            Announce(wind + " — RISE!");
            UpdateMusicState();
        }

        private bool _victoryDoubled;
        public bool CanDoubleVictory => State == Phase.Won && !_victoryDoubled && ShardsEarned > 0;

        public void DoubleVictoryRewards()
        {
            if (!CanDoubleVictory) return;
            _victoryDoubled = true;
            SkillTree.Shards += ShardsEarned;
            FloatingText.Spawn(_playerT != null ? _playerT.position : Vector3.zero,
                $"+{ShardsEarned} SHARDS DOUBLED!", new Color(1f, 0.84f, 0.2f), 1.6f);
            Wallet.Earn(150);
            Sfx3D.Surge();
            Announce($"REWARDS DOUBLED! +{ShardsEarned} SHARDS · +150 RYO");
        }

        public void Announce(string text)
        {
            Banner = text;
            BannerTimer = 2.2f;
        }

        /// <summary>
        /// Spawn a single enemy at an arena edge. Public so the MissionDirector can
        /// populate a stage without owning spawn logic itself.
        /// </summary>
        public void SpawnOne(EnemyKind kind, bool unaware) => SpawnOne(kind, unaware, null);

        /// <summary>
        /// Spawn a single enemy near a world point (kept inside the arena and out
        /// of solid things), or at an arena edge when no point is given.
        /// </summary>
        public void SpawnOne(EnemyKind kind, bool unaware, Vector3? near)
        {
            var prefab = enemyPrefabs != null && (int)kind < enemyPrefabs.Length
                ? enemyPrefabs[(int)kind] : null;
            if (prefab == null) return;

            var p = near.HasValue
                ? Core.Ground.Snap(ArenaMarkers.Resolve(Core.MissionBounds.ClampEnemy(near.Value), 1.2f))
                : SpawnPoint(0.5f);
            var go = EnemyPool.Spawn(prefab, p, Quaternion.Euler(0, 180f, 0));
            var brain = go != null ? go.GetComponent<EnemyBrain>() : null;
            if (brain == null) return;
            Difficulty.ApplyTo(brain);
            brain.SyncHpToMax();
            if (unaware) brain.SetUnaware(true);
        }

        /// <summary>
        /// Spawn a named foe: a def by id on the body of the given kind. Returns
        /// the brain so a stage can watch it (Endure, BossPhase) or withdraw it.
        /// </summary>
        public EnemyBrain SpawnNamed(EnemyKind kind, string defId, bool unaware = false)
        {
            var prefab = enemyPrefabs != null ? PrefabFor(kind, defId) : null;
            if (prefab == null) return null;
            var p = SpawnPoint(1f);
            var go = EnemyPool.Spawn(prefab, p, Quaternion.Euler(0, 180f, 0));
            var brain = go != null ? go.GetComponent<EnemyBrain>() : null;
            if (brain == null) return null;
            var def = EnemyDefs.Find(defId);
            if (def != null) brain.SetDef(def);
            Difficulty.ApplyTo(brain);
            brain.SyncHpToMax();
            if (unaware) brain.SetUnaware(true);
            if (def != null && !string.IsNullOrEmpty(def.bossTitle))
                TryNamedIntro(def.displayName, def.bossTitle, def.bossTaunt);
            return brain;
        }

        // ---- surface the director needs. Endless owns *what* happens; the
        // GameManager still owns the road, the spawner and the player refs.

        /// <summary>Player transform, or null before the scene is wired.</summary>
        public Transform PlayerT => _playerT;

        /// <summary>The streaming corridor, or null outside endless mode.</summary>
        public RoadNorth Road => _road;

        public Health PlayerHealth => _playerHealth;

        /// <summary>Endless run director, or null outside endless mode.</summary>
        public Endless.EndlessDirector Run => _run;

        public static void SetEnemySpeedMul(float value) => EnemySpeedMul = value;

        public void ShowBossIntro(EnemyKind[] kinds) => TryBossIntro(kinds);

        /// <summary>
        /// Spawn one run enemy at a world point with the run's stat scaling.
        /// Returns the brain so the caller can decorate it (boss modifiers).
        /// </summary>
        public EnemyBrain SpawnRunEnemy(EnemyKind kind, Vector3 at, float hpMul, float dmgMul)
        {
            var prefab = enemyPrefabs != null && (int)kind < enemyPrefabs.Length
                ? enemyPrefabs[(int)kind] : null;
            if (prefab == null) return null;
            var go = EnemyPool.Spawn(prefab, at, Quaternion.Euler(0, 180f, 0));
            var brain = go != null ? go.GetComponent<EnemyBrain>() : null;
            if (brain == null) return null;
            brain.maxHp *= hpMul;
            brain.damage *= dmgMul;
            Difficulty.ApplyTo(brain);
            brain.SyncHpToMax();
            return brain;
        }

        public void OnEnemyKilled(bool boss)
        {
            Kills++;
            if (_endless) Endless.RunStats.OnKill();
            if (boss) _rig?.Shake(8f, 0.4f);
            // The kill that empties a wave gets a beat of slow motion. Checked here
            // rather than at the wave-clear tick so it lands on the killing blow.
            if (State == Phase.Playing && _waveActive && AliveEnemies == 0)
            {
                _combat?.PlaySlowMo(boss ? 0.5f : 0.32f);
                _rig?.Shake(boss ? 10f : 5f, 0.35f);
            }
        }

        public void OnPerfectDodge()
        {
            Sfx3D.Ui();
            _combat?.OnPerfectDodge();
            if (SkillTree.Has("dodge_heal")) _playerHealth?.Heal(Difficulty.ScaleHeal(5f));
            if (_playerT != null)
                FloatingText.Spawn(_playerT.position + Vector3.up * 2.5f, "PERFECT",
                    new Color(0.75f, 0.9f, 1f), 0.9f);
        }

        public (string rank, int score) MissionResult()
        {
            var score = 1000f;
            score -= DamageTaken * 5f;
            score -= Mathf.Max(0, MissionTime - 130f) * 3f;
            score += (_combat != null ? _combat.MaxCombo : 0) * 12f;
            score += Mathf.Max(0, 4 - GatesCrackedTotal) * 45f;
            // Stealth: staying unseen is the whole point, so it's worth a rank.
            if (StealthMode) score += AlarmRaised ? -180f : 200f;
            // Escort: how much of the bearer's health you kept.
            if (EscortMode && Missions.EscortNpc.Active != null)
            {
                var npc = Missions.EscortNpc.Active;
                score += (npc.Health.Hp / npc.Health.MaxHp) * 180f - 90f;
            }
            var s = Mathf.RoundToInt(score);
            var rank = s >= 1220 ? "S" : s >= 1080 ? "A" : s >= 920 ? "B" : s >= 760 ? "C" : "D";
            return (rank, s);
        }
    }
}
