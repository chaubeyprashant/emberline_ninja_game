using UnityEngine;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.UI;
using Emberline.Story;

namespace Emberline.Missions
{
    /// <summary>
    /// Runs a MissionPlan's stages in order. This is the reusable system the
    /// overhaul asked for: every mission type is a sequence of goals the director
    /// already knows how to evaluate, so "Investigation" and "Escape" cost an
    /// asset each rather than another branch in GameManager.
    ///
    /// The director owns stage flow, scripted events, optional objectives and
    /// checkpoints. It does not own combat — enemies, waves and the fight itself
    /// still belong to GameManager and EnemyBrain.
    /// </summary>
    public class MissionDirector : MonoBehaviour
    {
        public static MissionDirector Active { get; private set; }

        public MissionPlan Plan { get; private set; }
        public int StageIndex { get; private set; }
        public bool Complete { get; private set; }
        public bool Failed { get; private set; }

        /// <summary>Shards banked from optional objectives this run.</summary>
        public int BonusShards { get; private set; }

        /// <summary>Optional stages completed this run, for the results screen.</summary>
        public int OptionalDone { get; private set; }

        public MissionStage Stage =>
            Plan != null && StageIndex >= 0 && StageIndex < Plan.stages.Length
                ? Plan.stages[StageIndex] : null;

        /// <summary>Live objective line for the HUD.</summary>
        public string Objective
        {
            get
            {
                var s = Stage;
                if (Complete) return "MISSION COMPLETE";
                if (s == null) return "";
                var text = string.IsNullOrEmpty(s.objective) ? s.goal.ToString().ToUpperInvariant()
                    : s.objective;
                return s.goal switch
                {
                    StageGoal.Survive or StageGoal.Defend or StageGoal.Escape =>
                        $"{text} — {Mathf.CeilToInt(Mathf.Max(0f, _stageT))}s",
                    StageGoal.Investigate => $"{text} — {_progress}/{s.count}",
                    StageGoal.Examine when s.props.Length > 1 =>
                        $"{text} — {_progress}/{s.props.Length}",
                    StageGoal.Eliminate or StageGoal.Assassinate =>
                        $"{text} — {Mathf.Max(0, s.count - _progress)} LEFT",
                    StageGoal.Endure => $"{text} — {Mathf.CeilToInt(Mathf.Max(0f, _stageT))}s",
                    StageGoal.FreePrisoners => $"{text} — {Prisoner.Freed}/{s.count}",
                    StageGoal.BossPhase => _phaseBoss != null && _phaseBoss.maxHp > 0f
                        ? $"{text} — {Mathf.RoundToInt(_phaseBoss.Hp / _phaseBoss.maxHp * 100f)}%"
                        : text,
                    _ => text,
                };
            }
        }

        private float _stageT;
        private int _progress;

        /// <summary>The optional condition riding on this whole mission.</summary>
        public ChallengeTracker Challenge { get; private set; }

        /// <summary>ReachAny: true once the player commits to the second route.</summary>
        private bool _tookRouteB;
        private Vector3 _point, _pointB;
        private Transform _markerB;
        private EnemyBrain _phaseBoss;
        private EnemyBrain _foe;            // the stage's named foe, if any
        private CinematicDirector _beat;
        private bool _beatDone;
        private GameManager _gm;
        private Transform _player;
        private Transform _marker;

        // ---------------------------------------------------------- lifecycle

        public static MissionDirector Begin(MissionPlan plan, GameManager gm)
        {
            var go = new GameObject("MissionDirector");
            var d = go.AddComponent<MissionDirector>();
            d.Plan = plan;
            d._gm = gm;
            d._player = SceneRefs.Motor != null ? SceneRefs.Motor.transform : null;
            Active = d;
            Villager.ResetCount();
            Prisoner.ResetCount();
            Visibility.ResetConditions();
            // Configure mission bounds from the plan's authored radius.
            MissionBounds.Configure(Vector3.zero, plan.missionRadius, plan.missionRadiusZ);
            ApplyPlanConditions(plan);
            d.Challenge = new ChallengeTracker(plan, gm);
            // Burn the village before the dressing goes down, so the mission's own
            // rubble lands on scorched ground rather than beside a standing house.
            if (plan.ruinedVillage) VillageRuin.Apply(plan.id);
            MissionDressing.Build(plan, MissionBounds.LegacyHalfExtents);
            // Resume from the last checkpoint rather than the top of the mission.
            d.StageIndex = Checkpoints.Load(plan.id);
            d.EnterStage();
            return d;
        }

        /// <summary>
        /// The plan's environment flags. Both existed on MissionPlan and neither
        /// was read by anything, so a mission authored as a night mission played
        /// in daylight.
        /// </summary>
        private static void ApplyPlanConditions(MissionPlan plan)
        {
            if (plan == null) return;
            if (plan.rain) LevelFx.EnableRain();
            if (plan.applyTheme)
            {
                // One arena geometry, many places: the theme carries the light,
                // the fog and the weather that make the same deck a mountain
                // pass or a burning village.
                var theme = EnvThemes.Get(plan.theme);
                if (plan.snow) theme.weather = Weather.Snow;
                if (plan.fog) { theme.fogDensity = Mathf.Max(theme.fogDensity, 0.06f); theme.weather = Weather.Mist; }
                Atmosphere.Apply(theme, SceneRefs.Cam != null ? SceneRefs.Cam.transform : null);
                RenderSettings.ambientSkyColor = theme.ambientSky;
                RenderSettings.ambientEquatorColor = theme.ambientEquator;
                RenderSettings.ambientGroundColor = theme.ambientGround;
                foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                    if (l.type == LightType.Directional)
                    {
                        l.color = theme.keyLight;
                        l.intensity = theme.keyIntensity;
                    }
            }
            if (plan.fog) Visibility.AmbientScale *= 0.7f;
            if (!plan.nightOverride) return;

            Visibility.AmbientScale *= 0.6f;
            RenderSettings.ambientSkyColor *= 0.45f;
            RenderSettings.ambientEquatorColor *= 0.45f;
            RenderSettings.ambientGroundColor *= 0.5f;
            foreach (var l in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
                if (l.type == LightType.Directional) l.intensity *= 0.45f;
        }

        private void OnDestroy()
        {
            if (Active == this) Active = null;
            MissionDressing.Clear();
        }

        // ------------------------------------------------------------- stages

        private void EnterStage()
        {
            var s = Stage;
            if (s == null) { Finish(); return; }

            _stageT = s.duration;
            _progress = 0;
            ClearMarker();

            // Authored points are laid out on a plan of the arena, not against
            // its geometry: one that lands inside a chimney is an objective the
            // player can never stand on, and the mission simply stops. Push both
            // points out of anything solid before anyone is asked to walk there.
            _point = Walkable(s.point);
            _pointB = Walkable(s.pointB);

            if (!string.IsNullOrEmpty(s.banner)) _gm?.Announce(s.banner);
            if (s.checkpoint) Checkpoints.Save(Plan.id, StageIndex);

            // Goal-specific setup. Everything here is generic — no mission names.
            switch (s.goal)
            {
                case StageGoal.Reach:
                case StageGoal.Escape:
                case StageGoal.Defend:
                    SpawnMarker(_point, s.goal == StageGoal.Defend
                        ? new Color(1f, 0.62f, 0.35f) : new Color(0.5f, 0.9f, 1f));
                    break;

                case StageGoal.ReachAny:
                    // Both ways in are marked. Whichever you walk to is the one
                    // you took; the other is remembered for later.
                    SpawnMarker(_point, new Color(0.5f, 0.9f, 1f));
                    _markerB = SpawnMarkerObject(_pointB, new Color(0.95f, 0.72f, 0.45f));
                    break;

                case StageGoal.Investigate:
                    SpawnClues(s.count);
                    break;

                case StageGoal.Examine:
                    SpawnStoryProps(s);
                    break;

                case StageGoal.Cinematic:
                {
                    // The mission holds while the beat plays. A missing beat is
                    // not a stuck mission: the director reports it and moves on.
                    _beatDone = false;
                    var beat = string.IsNullOrEmpty(s.beatId) ? null
                        : Resources.Load<Story.StoryBeat>("Story/" + s.beatId);
                    if (beat == null)
                    {
                        Debug.LogWarning($"[Mission] beat '{s.beatId}' missing on stage {StageIndex}");
                        _beatDone = true;
                        break;
                    }
                    CastStandIn.EnsureFor(beat); // adult Aiko, Jin: marked stand-ins
                    var rig = SceneRefs.Cam != null ? SceneRefs.Cam.GetComponent<CameraRig>() : null;
                    _beat = CinematicDirector.Play(beat, _gm, rig, () =>
                    {
                        CastStandIn.ReleaseAll();   // nobody from the scene is left standing in the level
                        _beatDone = true;
                    });
                    break;
                }

                case StageGoal.Endure:
                    _stageT = Mathf.Max(10f, s.duration);
                    break;

                case StageGoal.FreePrisoners:
                    if (Prisoner.Total < s.count) MissionDressing.SpawnPen(MissionBounds.LegacyHalfExtents, s.count - Prisoner.Total);
                    break;

                case StageGoal.Stealth:
                case StageGoal.Listen:
                    foreach (var e in EnemyBrain.Active)
                        if (e != null && !e.Dead) e.SetUnaware(true);
                    break;

                case StageGoal.Escort:
                {
                    // Spawn the bearer here rather than at mission start. He walks
                    // on his own Update, so a bearer created during the briefing
                    // had already finished his journey before the stage that asks
                    // for him ever began.
                    if (EscortNpc.Active != null) break;
                    var half = MissionBounds.LegacyHalfExtents;
                    EscortNpc.Spawn(new Vector3(-half.x + 1.5f, 0f, -half.y + 2f),
                        new Vector3(half.x - 1.5f, 0f, half.y - 2f),
                        Mathf.Max(20f, s.duration > 0f ? s.duration : 62f), 130f);
                    break;
                }
            }

            SpawnStageEnemies(s);
            SpawnStageFoe(s);
            if (s.flee != null && s.flee.Length > 1) ChaseRunner.Attach(s.flee);
            if (!string.IsNullOrEmpty(s.talkBeat)) StartCoroutine(Talk(s.talkBeat));
        }

        private int _talkTicket, _talkTurn;

        /// <summary>Speak a beat's lines over play, one after another; beats queue.</summary>
        private System.Collections.IEnumerator Talk(string beatId)
        {
            var beat = Resources.Load<Story.StoryBeat>("Story/" + beatId);
            if (beat == null) yield break;
            var ticket = _talkTicket++;
            while (_talkTurn != ticket) yield return null;
            yield return Lines(beat);
            _talkTurn++;
        }

        /// <summary>A beat's lines as subtitles over play (missions and sections).</summary>
        public static System.Collections.IEnumerator Lines(Story.StoryBeat beat)
        {
            foreach (var shot in beat.shots)
            {
                if (string.IsNullOrWhiteSpace(shot.line)) continue;
                while (GameManager.CinematicActive) yield return null;
                var seconds = Mathf.Max(2.4f, shot.duration);
                UI.EmberHud.Live?.Subtitle(shot.speaker, shot.line, seconds);
                yield return new WaitForSeconds(seconds);
            }
        }

        private void SpawnStageEnemies(MissionStage s)
        {
            if (_gm == null) return;
            // A split-route stage spawns the guards of the route you actually
            // took, so the fight you get is a consequence of the choice you made.
            var list = s.goal == StageGoal.ReachAny
                ? null
                : _tookRouteB && s.spawnB is { Length: > 0 } ? s.spawnB : s.spawn;
            if (list == null || list.Length == 0) return;
            var unaware = s.goal is StageGoal.Stealth or StageGoal.Listen;
            foreach (var kind in list) _gm.SpawnOne(kind, unaware);
        }

        /// <summary>A stage's named foe, spawned on the first kind in its roster.</summary>
        private void SpawnStageFoe(MissionStage s)
        {
            _foe = null;
            if (_gm == null || string.IsNullOrEmpty(s.foeDef)) return;
            var def = EnemyDefs.Find(s.foeDef);
            var kind = def != null ? def.kind : (s.spawn.Length > 0 ? s.spawn[0] : EnemyKind.Samurai);
            _foe = _gm.SpawnNamed(kind, s.foeDef, s.goal is StageGoal.Stealth);
            if (_foe != null && s.goal == StageGoal.BossPhase) _phaseBoss = _foe;
        }

        private void Update()
        {
            if (Complete || Failed || Plan == null) return;
            if (GameManager.CinematicActive) return;
            var s = Stage;
            if (s == null) { Finish(); return; }

            if (s.duration > 0f) _stageT -= Time.deltaTime;
            Challenge?.Tick(Time.deltaTime);
            RecallStragglers(s);
            if (Evaluate(s)) CompleteStage();
        }

        /// <summary>
        /// One evaluator per goal — the heart of the reusable system. A new goal is
        /// a case here plus a case in EnterStage; a new *mission* is neither.
        /// </summary>
        private bool Evaluate(MissionStage s)
        {
            switch (s.goal)
            {
                case StageGoal.Reach:
                case StageGoal.Escape:
                    if (s.goal == StageGoal.Escape && _stageT <= 0f) { Fail("YOU DID NOT MAKE IT"); return false; }
                    return _player != null && Flat(_player.position, _point) < 2.4f;

                case StageGoal.ReachAny:
                {
                    if (_player == null) return false;
                    if (Flat(_player.position, _point) < 2.4f) { _tookRouteB = false; return true; }
                    if (Flat(_player.position, _pointB) < 2.4f) { _tookRouteB = true; return true; }
                    return false;
                }

                case StageGoal.BossPhase:
                {
                    // The boss does not die here. The mission moves when he is
                    // hurt enough, and whatever the plan does next happens with
                    // him still standing in the middle of it.
                    if (_phaseBoss == null) _phaseBoss = FindBoss();
                    if (_phaseBoss == null || _phaseBoss.Dead) return true;
                    return _phaseBoss.maxHp > 0f
                           && _phaseBoss.Hp <= _phaseBoss.maxHp * s.bossHealthGate;
                }

                case StageGoal.Listen:
                    // Hold still and the marsh gives them away. Clearing what is
                    // circling you is still the actual goal.
                    ListenPulse();
                    return AliveEnemies() == 0;

                case StageGoal.Cinematic:
                    return _beatDone;

                case StageGoal.Endure:
                    // A fight you are not meant to win. Lasting the clock is the
                    // win; killing the foe anyway is allowed and also counts.
                    if (_foe != null && _foe.Dead) return true;
                    return _stageT <= 0f;

                case StageGoal.FreePrisoners:
                    return Prisoner.Freed >= s.count;

                case StageGoal.Survive:
                    return _stageT <= 0f;

                case StageGoal.Defend:
                    // Hold the point: leaving it for too long is on you, but the
                    // fail state is the clock, not a leash.
                    return _stageT <= 0f;

                case StageGoal.Investigate:
                    return _progress >= s.count;

                case StageGoal.Examine:
                    // Every authored discovery, and any beat one of them fired.
                    return _progress >= Mathf.Max(1, s.props.Length) && _beatDone;

                case StageGoal.Stealth:
                    if (_gm != null && _gm.AlarmRaised) { /* not a fail — costs rank */ }
                    return AliveEnemies() == 0;

                case StageGoal.Escort:
                {
                    var npc = EscortNpc.Active;
                    if (npc == null) return false;
                    if (npc.Health.Dead) { Fail("THE FLAME IS OUT"); return false; }
                    return npc.Progress01 >= 1f;
                }

                case StageGoal.Chase:
                    // The runner escapes if it survives the clock.
                    if (_stageT <= 0f) { Fail("THEY GOT AWAY"); return false; }
                    return AliveEnemies() == 0;

                default: // Wave, Eliminate, Assassinate, Duel, BossFight
                    // A wave fought *during* a boss fight resolves when the adds
                    // are down. Counting the boss too would deadlock the mission:
                    // he is deliberately still alive between his phases.
                    return s.goal == StageGoal.BossFight
                        ? AliveEnemies() == 0
                        : AliveExcludingPhaseBoss() == 0;
            }
        }

        private void CompleteStage()
        {
            var s = Stage;
            if (s != null)
            {
                // Checked before the stage's own event fires: a plan that raises
                // the alarm *as* the target dies must not fail the silent kill.
                if (Challenge is { Kind: MissionChallenge.SilentKill }
                    && s.goal is StageGoal.Stealth or StageGoal.Assassinate
                    && _gm != null && _gm.AlarmRaised)
                    Challenge.SilentKillFailed = true;
                if (s.optional)
                {
                    OptionalDone++;
                    BonusShards += s.bonusShards;
                    _gm?.Announce($"OPTIONAL COMPLETE — ◆ +{s.bonusShards}");
                }
                FireEvent(s.onComplete);
                if (s.goal == StageGoal.Endure && _foe != null && !_foe.Dead)
                {
                    _gm?.Announce("HE LETS YOU LIVE");
                    EnemyPool.Release(_foe);
                    _foe = null;
                }
            }
            ClearMarker();
            StageIndex++;
            if (StageIndex >= Plan.stages.Length) { Finish(); return; }
            EnterStage();
        }

        /// <summary>The scripted turn. Generic effects, authored per stage.</summary>
        private void FireEvent(StageEvent e)
        {
            switch (e)
            {
                case StageEvent.AlarmTriggered:
                    _gm?.RaiseAlarm(null);
                    break;
                case StageEvent.Reinforcements:
                    _gm?.Announce("MORE ON THE ROAD");
                    for (var i = 0; i < 3; i++) _gm?.SpawnOne(EnemyKind.Bandit, false);
                    break;
                case StageEvent.BossArrives:
                    _gm?.Announce("SOMETHING HEAVIER IS COMING");
                    break;
                case StageEvent.LightsOut:
                    _gm?.Announce("THE LANTERNS GO OUT");
                    foreach (var post in LanternPost.Active)
                        if (post != null && post.glow != null) post.glow.enabled = false;
                    RenderSettings.fogDensity = 0.05f;
                    break;
                case StageEvent.RainStarts:
                    _gm?.Announce("RAIN");
                    LevelFx.EnableRain();
                    break;
                case StageEvent.WaterRises:
                    _gm?.Announce("THE WATER RISES");
                    ArenaMarkers.RaiseWater(1.8f);
                    break;
                case StageEvent.TargetFlees:
                    _gm?.Announce("THEY RUN");
                    break;
                case StageEvent.FogRolls:
                    _gm?.Announce("THE FOG COMES IN");
                    RenderSettings.fog = true;
                    RenderSettings.fogDensity = Mathf.Max(RenderSettings.fogDensity, 0.075f);
                    Visibility.AmbientScale *= 0.45f;
                    break;
                case StageEvent.Ambush:
                    // Behind you, and already awake. The difference between this
                    // and reinforcements is where they start and what they know.
                    _gm?.Announce("BEHIND YOU");
                    SpawnBehindPlayer(EnemyKind.Assassin);
                    SpawnBehindPlayer(EnemyKind.Bandit);
                    break;
                case StageEvent.RouteWakes:
                    _gm?.Announce("THE OTHER GATE IS AWAKE");
                    _tookRouteB = !_tookRouteB;
                    break;
                case StageEvent.Collapse:
                    _gm?.Announce("IT IS COMING DOWN");
                    RenderSettings.fogDensity = Mathf.Max(RenderSettings.fogDensity, 0.045f);
                    if (SceneRefs.Rig != null) SceneRefs.Rig.Shake(9f, 1.2f);
                    Sfx3D.ImpactAt(_player != null ? _player.position : Vector3.zero, Sfx3D.ImpactKind.Heavy, 1.8f);
                    break;
                case StageEvent.Mutiny:
                    _gm?.Announce("THE GUARDS TURN AWAY");
                    WithdrawAll();
                    break;
                case StageEvent.FoeWithdraws:
                    _gm?.Announce(_foe != null && _foe.def != null ? $"{_foe.def.displayName} WITHDRAWS" : "THEY WITHDRAW");
                    if (_foe != null && !_foe.Dead) EnemyPool.Release(_foe);
                    _foe = null;
                    break;
            }
        }

        private void Finish()
        {
            Complete = true;
            if (Challenge != null && Challenge.Earned())
            {
                BonusShards += Challenge.Reward;
                OptionalDone++;
                _gm?.Announce($"OPTIONAL COMPLETE — ◆ +{Challenge.Reward}");
            }
            Checkpoints.Clear(Plan.id);
        }

        private void Fail(string reason)
        {
            Failed = true;
            _gm?.Announce(reason);
        }

        // ------------------------------------------------------------ helpers

        private static float Flat(Vector3 a, Vector3 b)
        {
            a.y = 0f; b.y = 0f;
            return Vector3.Distance(a, b);
        }

        /// <summary>Living enemies that are not the boss we are phasing.</summary>
        private int AliveExcludingPhaseBoss()
        {
            var n = 0;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead) continue;
                if (_phaseBoss != null && e == _phaseBoss) continue;
                n++;
            }
            return n;
        }

        private static int AliveEnemies()
        {
            var n = 0;
            foreach (var e in EnemyBrain.Active) if (e != null && !e.Dead) n++;
            return n;
        }

        /// <summary>Place one authored discovery per spec, where it was authored.</summary>
        private void SpawnStoryProps(MissionStage s)
        {
            _beatDone = true; // nothing pending until a prop asks for a beat
            if (s.props == null) return;
            _propRoot = new GameObject("StoryProps").transform;
            foreach (var spec in s.props)
            {
                var placed = spec.point;
                var flat = Walkable(placed);
                placed = new Vector3(flat.x, Core.Ground.HeightAt(flat.x, flat.z), flat.z);
                var copy = spec;
                copy.point = placed;
                StoryProp.Build(copy, _propRoot);
            }
            MarkNextProp();
        }

        /// <summary>
        /// Put the objective marker on the next thing still to find. Three props
        /// scattered across a valley with nothing pointing at them is exactly the
        /// vagueness this mission is meant to remove — and the marker moving on
        /// as each is found is what keeps "one clear objective" true when a stage
        /// has more than one.
        /// </summary>
        private void MarkNextProp()
        {
            if (_marker != null) Destroy(_marker.gameObject);
            _marker = null;
            if (_propRoot == null) return;
            for (var i = 0; i < _propRoot.childCount; i++)
            {
                var prop = _propRoot.GetChild(i).GetComponent<StoryProp>();
                if (prop == null || prop.Taken) continue;
                SpawnMarker(prop.transform.position, new Color(0.95f, 0.82f, 0.55f));
                return;
            }
        }

        private Transform _propRoot;

        /// <summary>
        /// A story prop was walked into. It speaks, and it may take the camera —
        /// the stage does not complete until any beat it fired has finished.
        /// </summary>
        public void OnStoryPropFound(StoryPropSpec spec)
        {
            _progress++;
            Sfx3D.Ui();
            MarkNextProp();
            // The signal line runs under the beat rather than inside it: the
            // lanterns are in the world, so the cinematic camera simply finds
            // them lighting instead of cutting to an effect.
            if (spec.lanternLine != null && spec.lanternLine.Length > 0)
                LanternSignal.Play(spec.lanternLine);
            if (spec.figurePath != null && spec.figurePath.Length > 0)
                DistantFigure.Play(spec.figurePath);
            if (!string.IsNullOrEmpty(spec.line))
                UI.EmberHud.Live?.SayLine(spec.speaker, spec.line);
            else if (!string.IsNullOrEmpty(spec.label))
                _gm?.Announce(spec.label);

            if (string.IsNullOrEmpty(spec.beatId)) return;
            var beat = Resources.Load<Story.StoryBeat>("Story/" + spec.beatId);
            if (beat == null)
            {
                Debug.LogWarning($"[Mission] story prop beat '{spec.beatId}' missing");
                return;
            }
            _beatDone = false;
            CastStandIn.EnsureFor(beat);
            var rig = SceneRefs.Cam != null ? SceneRefs.Cam.GetComponent<CameraRig>() : null;
            _beat = CinematicDirector.Play(beat, _gm, rig, () =>
            {
                CastStandIn.ReleaseAll();
                _beatDone = true;
            });
        }

        /// <summary>Called by a clue pickup when the player walks over it.</summary>
        public void OnClueFound()
        {
            _progress++;
            Sfx3D.Ui();
            _gm?.Announce($"CLUE FOUND — {_progress}/{Stage?.count ?? 0}");
        }

        private float _stragglerT;
        private int _stragglerAlive = -1;

        /// <summary>
        /// A fight that has to end cannot be held open by one enemy nobody can
        /// reach. When a clearing stage has been sitting on its last one or two
        /// enemies for a long while with nobody closing the distance, the
        /// stragglers are brought back to walkable ground near the player. It
        /// is not subtle, and it is far better than a mission that cannot end.
        /// </summary>
        private void RecallStragglers(MissionStage s)
        {
            var clearing = s.goal is StageGoal.Wave or StageGoal.Eliminate or StageGoal.Assassinate
                or StageGoal.Duel or StageGoal.BossFight or StageGoal.Stealth or StageGoal.Listen or StageGoal.Chase;
            // A runner is meant to be far away: never fetch him back.
            if (!clearing || _player == null || s.flee is { Length: > 1 }) { _stragglerT = 0f; return; }

            var alive = AliveExcludingPhaseBoss();
            if (alive == 0 || alive > 2) { _stragglerT = 0f; _stragglerAlive = alive; return; }
            if (alive != _stragglerAlive) { _stragglerAlive = alive; _stragglerT = 0f; }

            // Is anyone actually engaging? An enemy inside striking distance is
            // not a straggler, whatever it is doing. One that hangs at seven
            // metres for forty seconds — a kiting bomber with no lane, a shade
            // behind the reeds — is, however close it looks on the map.
            var closing = false;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e == _phaseBoss) continue;
                if (Vector3.Distance(e.transform.position, _player.position) < 5f) closing = true;
            }
            if (closing) { _stragglerT = 0f; return; }

            _stragglerT += Time.deltaTime;
            if (_stragglerT < 40f) return;
            _stragglerT = 0f;

            var flat = new Vector3(_player.position.x, 0f, _player.position.z);
            var n = 0;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead || e == _phaseBoss) continue;
                if (Vector3.Distance(e.transform.position, _player.position) < 5f) continue;
                var angle = (n++ * 137f) * Mathf.Deg2Rad;
                var at = ArenaMarkers.Resolve(flat + new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle)) * 5f, 1.2f);
                at = Walkable(at);
                UI.FxPools.Puff(e.transform.position + Vector3.up, new Color(0.3f, 0.28f, 0.26f, 0.8f), 6);
                e.transform.position = new Vector3(at.x, e.transform.position.y, at.z);
                e.SetUnaware(false);
                UI.FxPools.Puff(at + Vector3.up, new Color(0.3f, 0.28f, 0.26f, 0.8f), 6);
            }
            if (n > 0) _gm?.Announce("THEY COME OUT OF THE REEDS");
        }

        /// <summary>Every living enemy leaves the field. The mutiny, or mercy.</summary>
        private static void WithdrawAll()
        {
            for (var i = EnemyBrain.Active.Count - 1; i >= 0; i--)
            {
                var e = EnemyBrain.Active[i];
                if (e == null || e.Dead) continue;
                UI.FxPools.Puff(e.transform.position + Vector3.up, new Color(0.3f, 0.28f, 0.26f, 0.8f), 8);
                EnemyPool.Release(e);
            }
        }

        private EnemyBrain FindBoss()
        {
            foreach (var e in EnemyBrain.Active)
                if (e != null && !e.Dead && e.IsBossTarget) return e;
            return null;
        }

        private void SpawnBehindPlayer(EnemyKind kind)
        {
            if (_gm == null || _player == null) return;
            // Seven metres back along the facing: out of the frame, one dash away.
            _gm.SpawnOne(kind, false, _player.position - _player.forward * 7f);
        }

        private float _listenT;

        /// <summary>
        /// Standing still in the fog is how you find them. Hold for a beat and
        /// anything close enough to hear is briefly outlined — the mission's whole
        /// identity in one mechanic, and useless the moment you start running.
        /// </summary>
        private void ListenPulse()
        {
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var still = Core.EmberInput.Move.sqrMagnitude < 0.04f;
            if (!still) { _listenT = 0f; return; }
            _listenT += Time.deltaTime;
            if (_listenT < 0.7f) return;
            _listenT = 0f;

            var heard = 0;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead) continue;
                var d = Vector3.Distance(e.transform.position, motor.transform.position);
                if (d > 14f) continue;
                UI.FxPools.Sparks(e.transform.position + Vector3.up * 1.6f,
                    new Color(0.62f, 0.78f, 0.95f), 6);
                heard++;
            }
            if (heard > 0) Sfx3D.Ui();
        }

        /// <summary>
        /// Where the current objective is, or null. The HUD draws an indicator for
        /// it: a glowing ring on the ground is easy to lose behind a treeline, and
        /// "go somewhere" is not a clear objective if the somewhere is off screen.
        /// </summary>
        public Vector3? ObjectivePoint =>
            _marker != null ? _marker.position : (Vector3?)null;

        private void SpawnMarker(Vector3 at, Color tint)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            Destroy(go.GetComponent<Collider>());
            go.name = "ObjectiveMarker";
            go.transform.position = new Vector3(at.x, 0.06f, at.z);
            go.transform.localScale = new Vector3(2.4f, 0.02f, 2.4f);
            var mat = new Material(Shader.Find("Emberline/Glow")) { color = tint };
            var r = go.GetComponent<Renderer>();
            r.material = mat;
            r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            go.AddComponent<ObjectivePulse>();
            _marker = go.transform;
        }

        /// <summary>Same marker, handed back instead of stored. For split routes.</summary>
        private Transform SpawnMarkerObject(Vector3 at, Color tint)
        {
            var keep = _marker;
            SpawnMarker(at, tint);
            var made = _marker;
            _marker = keep;
            return made;
        }

        private void ClearMarker()
        {
            if (_marker != null) Destroy(_marker.gameObject);
            _marker = null;
            if (_markerB != null) Destroy(_markerB.gameObject);
            _markerB = null;
        }

        /// <summary>
        /// Nudge a point out of the arena's obstacles and back inside its bounds,
        /// so nothing the mission asks the player to walk to is inside a wall.
        /// </summary>
        private Vector3 Walkable(Vector3 p)
        {
            p = MissionBounds.Clamp(p);
            // Pull a few metres inside so waypoints don't sit at the edge.
            var nd = MissionBounds.NormalisedDist(p);
            if (nd > 0.85f)
            {
                var toward = MissionBounds.Center - p;
                toward.y = 0f;
                if (toward.sqrMagnitude > 0.001f)
                    p += toward.normalized * 3f;
            }
            return ArenaMarkers.Resolve(new Vector3(p.x, 0f, p.z), 1.3f);
        }

        private void SpawnClues(int count)
        {
            var rx = MissionBounds.RadiusX;
            var rz = MissionBounds.RadiusZ;
            for (var i = 0; i < count; i++)
            {
                // Well inside the area. The old ring reached almost to the edge,
                // where the scenery that fences the marsh in is not registered as
                // an obstacle: a clue out there is behind something no navigation
                // can see and the stage simply cannot be completed. It also reads
                // better — searching the ground you fight on, not the map border.
                var angle = (i + 0.35f) / Mathf.Max(1, count) * Mathf.PI * 2f;
                var pos = new Vector3(
                    Mathf.Cos(angle) * Random.Range(3.5f, Mathf.Min(7.5f, rx * 0.6f)), 0.4f,
                    Mathf.Sin(angle) * Random.Range(2f, Mathf.Min(4.5f, rz * 0.6f)));
                var flat = Walkable(pos);
                pos = new Vector3(flat.x, 0.4f, flat.z);
                var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                Destroy(go.GetComponent<Collider>());
                go.name = "Clue";
                go.transform.position = pos;
                go.transform.localScale = Vector3.one * 0.45f;
                var r = go.GetComponent<Renderer>();
                r.material = new Material(Shader.Find("Emberline/Glow"))
                    { color = new Color(0.7f, 0.9f, 1f, 0.9f) };
                r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                go.AddComponent<Clue>();
            }
        }
    }

    /// <summary>Slow pulse so an objective marker reads at a glance.</summary>
    public class ObjectivePulse : MonoBehaviour
    {
        private void Update()
        {
            var s = 2.4f + 0.25f * Mathf.Sin(Time.time * 2.2f);
            transform.localScale = new Vector3(s, 0.02f, s);
        }
    }

    /// <summary>A findable clue for Investigate stages. Walk over it.</summary>
    public class Clue : MonoBehaviour
    {
        private void Update()
        {
            transform.Rotate(0f, 55f * Time.deltaTime, 0f);
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var d = motor.transform.position - transform.position;
            d.y = 0f;
            if (d.sqrMagnitude > 1.5f * 1.5f) return;
            FxPools.Sparks(transform.position, new Color(0.7f, 0.9f, 1f), 10);
            MissionDirector.Active?.OnClueFound();
            Destroy(gameObject);
        }
    }

    /// <summary>
    /// Stage-level checkpoints in PlayerPrefs. A retry resumes at the last
    /// checkpointed beat instead of the top of a seven-stage mission.
    /// </summary>
    public static class Checkpoints
    {
        private static string Key(int missionId) => $"ckpt_{missionId}";

        public static int Load(int missionId) =>
            Mathf.Max(0, PlayerPrefs.GetInt(Key(missionId), 0));

        public static void Save(int missionId, int stageIndex)
        {
            PlayerPrefs.SetInt(Key(missionId), stageIndex);
            PlayerPrefs.Save();
        }

        public static void Clear(int missionId)
        {
            PlayerPrefs.DeleteKey(Key(missionId));
            PlayerPrefs.Save();
        }

        public static bool Has(int missionId) => PlayerPrefs.HasKey(Key(missionId));
    }
}
