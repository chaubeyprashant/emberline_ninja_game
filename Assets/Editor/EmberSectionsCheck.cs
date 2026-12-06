using System.Collections;
using Emberline.Core;
using Emberline.Enemies;
using Emberline.Sections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Emberline.EditorTools
{
    /// <summary>
    /// Plays each prototype section with a bot, in play mode, through the real
    /// menu launch (<c>GameManager.LaunchSection</c>), and checks what a player
    /// would meet: the course can be finished, hazards and encounters fire,
    /// enemies stand where they were put, gates close and open, the boss card
    /// plays, the second phase and the finale happen. Exits 0 on pass.
    /// The player is given a very large health pool: this proves the course and
    /// the logic work, not that they are balanced.
    /// </summary>
    public static class EmberSectionsCheck
    {
        private const string Armed = "emberline.sectionscheck.armed";
        private static int _failed;

        [MenuItem("Emberline/Check Level A")] public static void RunLevelA() => Begin(6, EmberSections.SideForest);
        [MenuItem("Emberline/Check Level B")] public static void RunLevelB() => Begin(7, EmberSections.SideFortress);
        [MenuItem("Emberline/Check Level C")] public static void RunLevelC() => Begin(8, EmberSections.SideMountain);

        [MenuItem("Emberline/Check Story Mission 1")] public static void RunStory1() => Begin(9, EmberSections.SideAshes);

        [MenuItem("Emberline/Check Story Mission 2")] public static void RunStory2() => Begin(10, EmberSections.SideRedThread);

        [MenuItem("Emberline/Check Story Mission 3")] public static void RunStory3() => Begin(11, EmberSections.SideLanterns);

        [MenuItem("Emberline/Check Story Mission 5")] public static void RunStory5() => Begin(12, EmberSections.SideToll);

        [MenuItem("Emberline/Check Story Mission 6")] public static void RunStory6() => Begin(13, EmberSections.SideKawai);

        [MenuItem("Emberline/Check Story Mission 7")] public static void RunStory7() => Begin(14, EmberSections.SideBroken);
        [MenuItem("Emberline/Check Story Mission 8")] public static void RunStory8() => Begin(15, EmberSections.SideMark);
        [MenuItem("Emberline/Check Story Mission 9")] public static void RunStory9() => Begin(16, EmberSections.SideRed);
        [MenuItem("Emberline/Check Story Mission 10")] public static void RunStory10() => Begin(17, EmberSections.SideSerpent);

        [MenuItem("Emberline/Check Story Mission 11")] public static void RunStory11() => Begin(18, EmberSections.SideSupply);
        [MenuItem("Emberline/Check Story Mission 12")] public static void RunStory12() => Begin(19, EmberSections.SideCargo);
        [MenuItem("Emberline/Check Story Mission 13")] public static void RunStory13() => Begin(20, EmberSections.SideAshfall);
        [MenuItem("Emberline/Check Story Mission 14")] public static void RunStory14() => Begin(21, EmberSections.SideSurvivor);
        [MenuItem("Emberline/Check Story Mission 15")] public static void RunStory15() => Begin(22, EmberSections.SideHidden);

        [MenuItem("Emberline/Check Story Mission 16")] public static void RunStory16() => Begin(23, EmberSections.SideWatchfire);
        [MenuItem("Emberline/Check Story Mission 17")] public static void RunStory17() => Begin(24, EmberSections.SideMessenger);
        [MenuItem("Emberline/Check Story Mission 18")] public static void RunStory18() => Begin(25, EmberSections.SideLetter);
        [MenuItem("Emberline/Check Story Mission 19")] public static void RunStory19() => Begin(26, EmberSections.SideDaughter);
        [MenuItem("Emberline/Check Story Mission 20")] public static void RunStory20() => Begin(27, EmberSections.SideLantern2);

        [MenuItem("Emberline/Check Story Mission 21")] public static void RunStory21() => Begin(28, EmberSections.SideHunter);
        [MenuItem("Emberline/Check Story Mission 22")] public static void RunStory22() => Begin(29, EmberSections.SideFootprints);
        [MenuItem("Emberline/Check Story Mission 23")] public static void RunStory23() => Begin(30, EmberSections.SideSnow);
        [MenuItem("Emberline/Check Story Mission 24")] public static void RunStory24() => Begin(31, EmberSections.SideBlades);
        [MenuItem("Emberline/Check Story Mission 25")] public static void RunStory25() => Begin(32, EmberSections.SideCamp);

        [MenuItem("Emberline/Check Story Mission 26")] public static void RunStory26() => Begin(33, EmberSections.SideBlind);
        [MenuItem("Emberline/Check Story Mission 27")] public static void RunStory27() => Begin(34, EmberSections.SideThread);
        [MenuItem("Emberline/Check Story Mission 28")] public static void RunStory28() => Begin(35, EmberSections.SideDecoy);
        [MenuItem("Emberline/Check Story Mission 29")] public static void RunStory29() => Begin(36, EmberSections.SideTrap);
        [MenuItem("Emberline/Check Story Mission 30")] public static void RunStory30() => Begin(37, EmberSections.SideShade);

        [MenuItem("Emberline/Check Story Mission 31")] public static void RunStory31() => Begin(38, EmberSections.SideFortressRoad);
        [MenuItem("Emberline/Check Story Mission 32")] public static void RunStory32() => Begin(39, EmberSections.SideWagons);
        [MenuItem("Emberline/Check Story Mission 33")] public static void RunStory33() => Begin(40, EmberSections.SideChains);
        [MenuItem("Emberline/Check Story Mission 34")] public static void RunStory34() => Begin(41, EmberSections.SideExecution);
        [MenuItem("Emberline/Check Story Mission 35")] public static void RunStory35() => Begin(42, EmberSections.SideArmy);

        [MenuItem("Emberline/Check Story Mission 36")] public static void RunStory36() => Begin(43, EmberSections.SideBlacksmith);
        [MenuItem("Emberline/Check Story Mission 37")] public static void RunStory37() => Begin(44, EmberSections.SideSiege);
        [MenuItem("Emberline/Check Story Mission 38")] public static void RunStory38() => Begin(45, EmberSections.SideGoroHunt);
        [MenuItem("Emberline/Check Story Mission 39")] public static void RunStory39() => Begin(46, EmberSections.SideGate);
        [MenuItem("Emberline/Check Story Mission 40")] public static void RunStory40() => Begin(47, EmberSections.SideGoroEnd);

        [MenuItem("Emberline/Check Mode Switching")] public static void RunModes() => Begin(100, EmberSections.SideAshes);

        [MenuItem("Emberline/Check Story Mission 41")] public static void RunStory41() => Begin(48, EmberSections.SideDrowned);
        [MenuItem("Emberline/Check Story Mission 42")] public static void RunStory42() => Begin(49, EmberSections.SideVoices);
        [MenuItem("Emberline/Check Story Mission 43")] public static void RunStory43() => Begin(50, EmberSections.SideSunken);
        [MenuItem("Emberline/Check Story Mission 44")] public static void RunStory44() => Begin(51, EmberSections.SideHunters);
        [MenuItem("Emberline/Check Story Mission 45")] public static void RunStory45() => Begin(52, EmberSections.SidePatrol);
        [MenuItem("Emberline/Check Story Mission 46")] public static void RunStory46() => Begin(53, EmberSections.SideReeds);
        [MenuItem("Emberline/Check Story Mission 47")] public static void RunStory47() => Begin(54, EmberSections.SideGuide);
        [MenuItem("Emberline/Check Story Mission 48")] public static void RunStory48() => Begin(55, EmberSections.SideRuin);
        [MenuItem("Emberline/Check Story Mission 49")] public static void RunStory49() => Begin(56, EmberSections.SideChamber);
        [MenuItem("Emberline/Check Story Mission 50")] public static void RunStory50() => Begin(57, EmberSections.SideKey);
        [MenuItem("Emberline/Check Story Mission 51")] public static void RunStory51() => Begin(58, EmberSections.SideJournal);
        [MenuItem("Emberline/Check Story Mission 52")] public static void RunStory52() => Begin(59, EmberSections.SideLastNight);
        [MenuItem("Emberline/Check Story Mission 53")] public static void RunStory53() => Begin(60, EmberSections.SideBurning);
        [MenuItem("Emberline/Check Story Mission 54")] public static void RunStory54() => Begin(61, EmberSections.SideSword);
        [MenuItem("Emberline/Check Story Mission 55")] public static void RunStory55() => Begin(62, EmberSections.SideMother);
        [MenuItem("Emberline/Check Story Mission 56")] public static void RunStory56() => Begin(63, EmberSections.SideAiko);
        [MenuItem("Emberline/Check Story Mission 57")] public static void RunStory57() => Begin(64, EmberSections.SidePrisonWing);
        [MenuItem("Emberline/Check Story Mission 58")] public static void RunStory58() => Begin(65, EmberSections.SideSecondKey);
        [MenuItem("Emberline/Check Story Mission 59")] public static void RunStory59() => Begin(66, EmberSections.SideGuardian);
        [MenuItem("Emberline/Check Story Mission 60")] public static void RunStory60() => Begin(67, EmberSections.SideTruth);
        [MenuItem("Emberline/Check Story Mission 61")] public static void RunStory61() => Begin(68, EmberSections.SideBlade);
        [MenuItem("Emberline/Check Story Mission 62")] public static void RunStory62() => Begin(69, EmberSections.SidePursuit);
        [MenuItem("Emberline/Check Story Mission 63")] public static void RunStory63() => Begin(70, EmberSections.SideNoHonor);
        [MenuItem("Emberline/Check Story Mission 64")] public static void RunStory64() => Begin(71, EmberSections.SideFallen);
        [MenuItem("Emberline/Check Story Mission 65")] public static void RunStory65() => Begin(72, EmberSections.SideMen);
        [MenuItem("Emberline/Check Story Mission 66")] public static void RunStory66() => Begin(73, EmberSections.SideDuelist);
        [MenuItem("Emberline/Check Story Mission 67")] public static void RunStory67() => Begin(74, EmberSections.SideMask);
        [MenuItem("Emberline/Check Story Mission 68")] public static void RunStory68() => Begin(75, EmberSections.SideConfession);
        [MenuItem("Emberline/Check Story Mission 69")] public static void RunStory69() => Begin(76, EmberSections.SideWarning);
        [MenuItem("Emberline/Check Story Mission 70")] public static void RunStory70() => Begin(77, EmberSections.SideKurogane);

        private static int MissionOf(int section)
        {
            for (var level = 1; level <= 70; level++) if (SectionDefs.ForStory(level) == section) return level;
            return 0;
        }

        private static void Begin(int id, string scene)
        {
            _failed = 0;
            EditorSceneManager.OpenScene(scene);
            SessionState.SetInt(Armed, id);
            EditorApplication.EnterPlaymode();
        }

        private static void Expect(bool ok, string what)
        {
            if (!ok) _failed++;
            Debug.Log($"[SECTIONS] {(ok ? "ok  " : "FAIL")} {what}");
        }

        [InitializeOnLoadMethod]
        private static void AfterReload()
        {
            if (SessionState.GetInt(Armed, 0) == 0) return;
            EditorApplication.playModeStateChanged += s =>
            {
                if (s == PlayModeStateChange.EnteredPlayMode) Attach();
            };
            if (EditorApplication.isPlaying) Attach();
        }

        private static bool _attached;

        private static void Attach()
        {
            if (_attached) return;
            _attached = true;
            AudioListener.volume = 0f;
            AudioListener.pause = true;
            new GameObject("SectionsCheck").AddComponent<Driver>();
        }

        private static void Finish(int code, string why)
        {
            SessionState.EraseInt(Armed);
            Debug.Log($"[SECTIONS] {(code == 0 ? "PASS" : "FAIL")} — {why}");
            if (Application.isBatchMode) EditorApplication.Exit(code);
            else if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        }

        private class Driver : MonoBehaviour
        {
            private GameManager _gm;
            private Player.PlayerLocomotion _motor;
            private float _lastJump;
            private int _savedUnlocked, _savedStars, _savedBonus, _savedSets, _savedShards;

            private IEnumerator Start()
            {
                DontDestroyOnLoad(gameObject);
                _savedUnlocked = PlayerPrefs.GetInt("story_unlocked", 1);
                _savedStars = PlayerPrefs.GetInt("story_stars_" + Mathf.Max(1, MissionOf(SessionState.GetInt(Armed, 1))), 0);
                _savedBonus = PlayerPrefs.GetInt("side_bonus_" + MissionOf(SessionState.GetInt(Armed, 1)), 0);
                _savedSets = PlayerPrefs.GetInt("side_keepsake_sets", 0);
                _savedShards = SkillTree.Shards;
                // A broken step must fail at once, not sit until the process is killed.
                Application.logMessageReceived += (msg, stack, type) =>
                {
                    if (type == LogType.Exception && stack.Contains("Emberline.")
                        && (stack.Contains("Sections") || msg.Contains("NullReference")))
                        Finish(3, "exception: " + msg);
                };
                var id = SessionState.GetInt(Armed, 1);
                if (id == 100)
                {
                    yield return Modes();
                    Finish(_failed == 0 ? 0 : 1, _failed == 0 ? "all checks passed" : $"{_failed} failed");
                    yield break;
                }
                if (id == 5)
                {
                    yield return Mission2();
                    Finish(_failed == 0 ? 0 : 1, _failed == 0 ? "all checks passed" : $"{_failed} failed");
                    yield break;
                }

                // Through the real door: the menu's launch call.
                var wait = Time.realtimeSinceStartup + 60f;
                var launched = false;
                while (Time.realtimeSinceStartup < wait)
                {
                    _gm = SceneRefs.Game;
                    if (_gm != null && _gm.State == GameManager.Phase.Menu && !launched
                        && Story.IntroVideo.Active == null)
                    {
                        launched = true;
                        if (id >= 9)
                        {
                            // Through the story's own door, on a clean record that is put back after.
                            PlayerPrefs.SetInt("story_unlocked", MissionOf(id));
                            _gm.LaunchStory(MissionOf(id) - 1);
                        }
                        else _gm.LaunchSection(id);
                    }
                    if (launched && _gm != null && Session.Mode == LaunchMode.Section && _gm.State == GameManager.Phase.Intro)
                    {
                        Debug.Log("[SECTIONS] info briefing shown");
                        _gm.BeginMission();
                    }
                    if (launched && _gm != null && Session.Mode == LaunchMode.Section
                        && _gm.State == GameManager.Phase.Playing && SceneRefs.Motor != null
                        && _gm.PlayerHealth != null) break;
                    yield return null;
                }
                _gm = SceneRefs.Game;
                _motor = SceneRefs.Motor;
                if (_gm == null || _motor == null || _gm.State != GameManager.Phase.Playing)
                {
                    Finish(2, "section never started");
                    yield break;
                }
                _gm.PlayerHealth.SetMax(5000f);
                // Let every Start run and the first camera frames pass.
                for (var i = 0; i < 5; i++) yield return null;

                if (id == 1) yield return Forest();
                else if (id == 2) yield return Ruins();
                else if (id == 4) yield return Pilot();
                else if (id >= 6) yield return LongLevel(id);
                else yield return Boss();
                Finish(_failed == 0 ? 0 : 1, _failed == 0 ? "all checks passed" : $"{_failed} failed");
            }

            // ------------------------------------------------------ mode switching

            private IEnumerator Modes()
            {
                var wait = Time.realtimeSinceStartup + 60f;
                while (Time.realtimeSinceStartup < wait && (SceneRefs.Game == null
                       || SceneRefs.Game.State != GameManager.Phase.Menu || Story.IntroVideo.Active != null)) yield return null;
                var unlocked = PlayerPrefs.GetInt("story_unlocked", 1);
                var lastBefore3D = 0;
                for (var n = 41; lastBefore3D == 0; n++) if (SectionDefs.ForStory(n) == 0) lastBefore3D = n;

                yield return Mode("side mission", g => g.LaunchSection(9), LaunchMode.Section, true);
                yield return Mode("3D duel after side", g => g.LaunchDuel(0), LaunchMode.Duel, false);
                yield return Mode("side mission after duel", g => g.LaunchSection(10), LaunchMode.Section, true);
                PlayerPrefs.SetInt("story_unlocked", lastBefore3D);
                yield return Mode("3D story mission after side", g => g.LaunchStory(lastBefore3D - 1), LaunchMode.Story, false);
                PlayerPrefs.SetInt("story_unlocked", unlocked);
                PlayerPrefs.Save();

                var first = Emberline.Campaign.Campaign.Missions[0];
                first.mode = Campaign.GameplayMode.Battle3D;
                var forced = SectionDefs.ForStory(first.id);
                first.mode = Campaign.GameplayMode.Auto;
                Expect(forced == 0 && SectionDefs.ForStory(first.id) != 0, "a mission set to Battle3D leaves the side level alone");
                Expect(PlayerPrefs.GetInt("story_unlocked", 1) == unlocked, "story progress intact");
            }

            private IEnumerator Mode(string name, System.Action<GameManager> launch, LaunchMode mode, bool side)
            {
                EmberInput.Scripted = null;
                Time.timeScale = 1f;
                var old = SceneRefs.Game;
                launch(old);
                var until = Time.realtimeSinceStartup + 60f;
                while (Time.realtimeSinceStartup < until)
                {
                    var g = SceneRefs.Game;
                    if (g != null && g != old && Session.Mode == mode)
                    {
                        if (g.State == GameManager.Phase.Intro) g.BeginMission();
                        if (g.State == GameManager.Phase.Playing && SceneRefs.Motor != null) break;
                    }
                    yield return null;
                }
                // The editor has no signed-in player, which would hold the HUD on the
                // login screen: mark it passed, locally, rather than make an account.
                var auth = Core.AuthManager.Instance;   // creates itself when asked for
                foreach (var flag in new[] { "IsInitialised", "IsAuthenticated" })
                    typeof(Core.AuthManager).GetProperty(flag).SetValue(auth, true);
                // Let openings, boss cards and the camera blend finish.
                yield return new WaitForSecondsRealtime(1f);
                until = Time.realtimeSinceStartup + 40f;
                while (GameManager.CinematicActive && Time.realtimeSinceStartup < until) yield return null;
                yield return new WaitForSecondsRealtime(4f);
                _gm = SceneRefs.Game; _motor = SceneRefs.Motor;
                if (_gm == null || _motor == null || _gm.State != GameManager.Phase.Playing)
                {
                    Expect(false, $"{name}: reaches play ({_gm?.State})");
                    yield break;
                }
                Expect(SideScroll.Mapping == side, $"{name}: side mapping {SideScroll.Mapping}");
                Expect((GameObject.Find("Hold_left") != null) == side, $"{name}: arrow buttons {(side ? "shown" : "absent")}");
                if (!side)
                {
                    var stick = GameObject.Find("StickBase");
                    Expect(stick != null && stick.activeInHierarchy, $"{name}: joystick present");
                    Expect(FindObjectsByType<SideScrollCamera>(FindObjectsSortMode.None).Length == 0, $"{name}: no side camera");
                    Expect(!Core.MissionBounds.Unbounded || mode == LaunchMode.Story, $"{name}: arena bounds restored");
                }
                var players = FindObjectsByType<Player.PlayerLocomotion>(FindObjectsSortMode.None).Length;
                var cameras = 0;
                foreach (var cam in Camera.allCameras) if (cam.CompareTag("MainCamera")) cameras++;
                var managers = FindObjectsByType<GameManager>(FindObjectsSortMode.None).Length;
                Expect(players == 1 && cameras == 1 && managers == 1, $"{name}: one player, camera and manager ({players}/{cameras}/{managers})");
                var from = _motor.transform.position;
                EmberInput.Scripted = side ? new Vector2(1f, 0f) : new Vector2(0f, -1f);
                yield return new WaitForSecondsRealtime(1.5f);
                EmberInput.Scripted = null;
                var moved = _motor.transform.position - from;
                Expect(new Vector2(moved.x, moved.z).magnitude > 0.8f && (!side || Mathf.Abs(moved.z) < 0.3f),
                    $"{name}: moves ({moved.x:0.0}, {moved.z:0.0})");
            }

            // --------------------------------------------------------- bot parts

            private bool Done => SectionRuntime.Objective == "SECTION COMPLETE";

            private bool GroundAhead(Vector3 p, float dx)
            {
                var o = p + new Vector3(dx, 0.6f, 0f);
                return Physics.Raycast(o, Vector3.down, 2.4f, Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
            }

            private bool WallAhead(Vector3 p, float dir = 1f)
            {
                var o = p + Vector3.up * 0.5f;
                return Physics.Raycast(o, Vector3.right * dir, 0.9f, Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
            }

            /// <summary>Run along +X, jumping gaps and walls, waiting out hazards and the shuttle.</summary>
            private float RunInput(Vector3 p)
            {
                var input = 1f;
                foreach (var b in FindObjectsByType<SwingBlade>(FindObjectsSortMode.None))
                {
                    var bx = b.transform.position.x;
                    if (p.x > bx - 8f && p.x < bx - 3.3f
                        && Mathf.Abs(Mathf.Cos(Time.time * Mathf.PI * 2f / b.period + b.phase)) >= 0.7f) input = 0f;
                }
                foreach (var r in FindObjectsByType<FallingRock>(FindObjectsSortMode.None))
                {
                    var rx = r.transform.position.x;
                    if (p.x > rx - 7f && p.x < rx - 3.4f)
                    {
                        var t = (Time.time + r.phase) % r.period;
                        var fall = Mathf.Sqrt(2f * r.dropHeight / 22f);
                        if (t > r.warn - 1f && t < r.warn + fall + 0.3f) input = 0f;
                    }
                }
                // The lift he is at or coming up to; a level may have more than one.
                MovingPlatform mp = null;
                foreach (var m in FindObjectsByType<MovingPlatform>(FindObjectsSortMode.None))
                    if (p.x > m.a.x - 9f && p.x < m.b.x + 3f) mp = m;
                if (mp != null && p.x > mp.a.x - 9f && p.x < mp.b.x + 3f)
                {
                    var px = mp.transform.position.x;
                    var onIt = Mathf.Abs(p.x - px) < 2.3f && Mathf.Abs(p.y - (mp.transform.position.y + 0.3f)) < 0.5f;
                    if (onIt) input = Mathf.Abs(px - mp.b.x) < 0.25f ? 1f : 0f;
                    else if (p.x < mp.a.x - 3f && Mathf.Abs(px - mp.a.x) > 0.25f) input = 0f;
                    else if (p.x < mp.a.x - 3f) input = 1f;
                }
                if (input > 0f && _motor.Grounded && Time.time - _lastJump > 0.6f
                    && (!GroundAhead(p, 0.8f) || WallAhead(p)))
                {
                    EmberInput.PressJump();
                    _lastJump = Time.time;
                }
                return input;
            }

            // ------------------------------------------------------- long levels

            private static void Shot(string name)
            {
                var cam = SceneRefs.Rig.GetComponent<Camera>();
                var was = cam.enabled; var target = cam.targetTexture;
                var rt = new RenderTexture(1200, 540, 24);
                cam.targetTexture = rt;
                cam.Render();
                RenderTexture.active = rt;
                var tex = new Texture2D(1200, 540, TextureFormat.RGB24, false);
                tex.ReadPixels(new Rect(0, 0, 1200, 540), 0, 0);
                System.IO.Directory.CreateDirectory("Logs");
                System.IO.File.WriteAllBytes($"Logs/{name}.png", tex.EncodeToPNG());
                RenderTexture.active = null;
                cam.targetTexture = target; cam.enabled = was;
                Destroy(rt); Destroy(tex);
            }

            private IEnumerator LongLevel(int id)
            {
                var rail = FindFirstObjectByType<SectionRail>();
                var unlocked = Session.StoryUnlocked;
                yield return new WaitForSecondsRealtime(0.5f);
                var camStart = SceneRefs.Rig.transform.position.x;
                var start = Time.realtimeSinceStartup;
                var lastProgress = start;
                var lastStrike = 0f; var lastFoeHp = 0f; var best = 0f; var jumps = 0f; var nextShot = 20f;
                var falls = 0; var last = Vector3.zero; var wasAir = false; var airs = 0; var met = 0f; var maxZ = 0f;
                while (!SectionRuntime.ShowResults && Time.realtimeSinceStartup - start < 440f)
                {
                    var p = _motor.transform.position;
                    _gm.PlayerHealth.InvulnerableTimer = 0f;
                    if (_gm.PlayerHealth.Hp < 2000f) _gm.PlayerHealth.Heal(3000f);
                    EnemyBrain target = null; var td = 9f; var foeHp = 0f;
                    foreach (var e in EnemyBrain.Active)
                    {
                        if (e == null || e.Dead) continue;
                        foeHp += e.Hp;
                        var dx = e.transform.position.x - p.x;
                        if (Mathf.Abs(e.transform.position.y - p.y) < 1.6f && Mathf.Abs(dx) < td) { td = Mathf.Abs(dx); target = e; }
                    }
                    float input;
                    if (target != null && !Done)
                    {
                        var dir = Mathf.Sign(target.transform.position.x - p.x);
                        input = td > 1.9f ? dir : dir * 0.25f;
                        if (td <= 2.2f && Time.time - lastStrike > 0.32f) { EmberInput.PressStrike(); lastStrike = Time.time; }
                        if (_motor.Grounded && Time.time - _lastJump > 0.8f && WallAhead(p, dir)) { EmberInput.PressJump(); _lastJump = Time.time; }
                    }
                    else input = Done ? 0f : RunInput(p);
                    EmberInput.Scripted = new Vector2(input, 0f);
                    if (!_motor.Grounded && !wasAir) airs++;
                    wasAir = !_motor.Grounded;
                    if (SectionRuntime.Respawns > falls)
                    {
                        falls = SectionRuntime.Respawns;
                        var lift = FindFirstObjectByType<MovingPlatform>();
                        Debug.Log($"[SECTIONS] info fell from {last.x:0.0},{last.y:0.0} lift={(lift != null ? lift.transform.position.x.ToString("0.0") + " run " + lift.a.x.ToString("0.0") + "-" + lift.b.x.ToString("0.0") : "none")}");
                    }
                    if (p.y > -1f) last = p;
                    maxZ = Mathf.Max(maxZ, Mathf.Abs(p.z));
                    if (p.x > nextShot) { Shot($"level{id}_{nextShot:000}"); nextShot += 45f; }
                    if (p.x > best + 0.5f || foeHp < lastFoeHp - 0.5f) { best = Mathf.Max(best, p.x); lastProgress = Time.realtimeSinceStartup; }
                    lastFoeHp = foeHp;
                    if (!Done && Time.realtimeSinceStartup - lastProgress > 40f)
                    {
                        Debug.Log($"[SECTIONS] stuck at x={p.x:0.0} y={p.y:0.0} foe={(target != null ? target.name + " " + target.transform.position.ToString("0.0") : "none")} respawns={SectionRuntime.Respawns}");
                        Shot($"level{id}_stuck");
                        break;
                    }
                    yield return null;
                }
                EmberInput.Scripted = null;
                var camEnd = SceneRefs.Rig.transform.position.x;
                if (SectionRuntime.ShowResults) { yield return new WaitForSecondsRealtime(0.5f); Shot($"level{id}_complete"); }
                Expect(SectionRuntime.ShowResults, $"completes with the ending and results (best x={best:0} of {rail.Length:0}, {Time.realtimeSinceStartup - start:0}s)");
                Expect(rail.Length > 190f && camEnd - camStart > 150f, $"one continuous level, camera followed {camEnd - camStart:0} m");
                Expect(SectionRuntime.Encounters >= (id == 34 || id == 67 ? 0 : id == 59 ? 1 : id == 63 ? 2 : 3), $"{SectionRuntime.Encounters} separate encounters along the route");
                Expect(airs >= 6, $"left the ground {airs} times (jumps, drops, climbs)");
                Expect(maxZ < 0.6f, $"stayed on the gameplay plane (drift {maxZ:0.00} m)");
                if (id >= 9)
                {
                    var mission = MissionOf(id);
                    Expect(Session.StoryUnlocked == mission + 1 && Session.Stars(mission) > 0,
                        $"winning mission {mission} unlocks the next and saves stars ({Session.StoryUnlocked}, {Session.Stars(mission)})");
                    PlayerPrefs.SetInt("story_unlocked", _savedUnlocked);
                    PlayerPrefs.SetInt("story_stars_" + mission, _savedStars);
                    PlayerPrefs.SetInt("side_bonus_" + mission, _savedBonus);
                    PlayerPrefs.SetInt("side_keepsake_sets", _savedSets);
                    SkillTree.Shards = _savedShards;
                    PlayerPrefs.Save();
                }
                else Expect(Session.StoryUnlocked == unlocked, "story progress untouched");
                Debug.Log($"[SECTIONS] info difficulty={Difficulty.Name} damage taken={_gm.DamageTaken:0} = {_gm.DamageTaken / (110f * Difficulty.Now.PlayerHp):0.0} health bars, {Time.realtimeSinceStartup - start:0}s");
                Debug.Log($"[SECTIONS] info respawns={SectionRuntime.Respawns} kills={_gm.Kills} keepsakes={SectionRuntime.Collected}/{SectionRuntime.Collectibles}");
                Debug.Log($"[SECTIONS] info scenes={SectionDirector.StagedScenes} patrols={SectionRuntime.Patrols} report={SectionRuntime.Report.Replace('\n', '|')}");
                if (id == 24) Debug.Log($"[SECTIONS] info runner escapes={Runner.Escapes}");
                if (id == 39 || id == 41 || id == 48 || id == 50) Debug.Log($"[SECTIONS] info wagon escapes={Runner.Escapes} deadlines missed={Deadline.Missed}");
                if (id == 25 || id == 32 || id == 49 || id == 50 || id == 58 || id == 62) Expect(SectionRuntime.PiecesNeeded >= 2 && SectionRuntime.Pieces == SectionRuntime.PiecesNeeded, $"every key piece found ({SectionRuntime.Pieces}/{SectionRuntime.PiecesNeeded})");
                if (id == 12)
                {
                    Expect(SectionDirector.StagedScenes >= 2, $"the opening and the boss's end play as staged scenes ({SectionDirector.StagedScenes})");
                    Expect(SectionRuntime.Patrols >= 2 && SectionRuntime.Collectibles == 2, "patrols to slip past and a hidden second keepsake");
                }
            }

            // ------------------------------------------------------------- pilot

            private IEnumerator Pilot()
            {
                var unlocked = Session.StoryUnlocked;
                var start = Time.realtimeSinceStartup;
                while (!Done && Time.realtimeSinceStartup - start < 120f)
                {
                    EmberInput.Scripted = new Vector2(RunInput(_motor.transform.position), 0f);
                    yield return null;
                }
                EmberInput.Scripted = null;
                Expect(Done, $"the rooftop arrival can be finished ({Time.realtimeSinceStartup - start:0}s, respawns {SectionRuntime.Respawns})");

                for (var until = Time.realtimeSinceStartup + 40f; Time.realtimeSinceStartup < until;)
                {
                    _gm = SceneRefs.Game;
                    if (Session.Mode == LaunchMode.Story && _gm != null && _gm.State == GameManager.Phase.Intro) break;
                    yield return null;
                }
                Expect(_gm != null && _gm.State == GameManager.Phase.Intro && _gm.CurrentPlan != null
                       && _gm.CurrentPlan.id == 901, "it leads into the pilot mission");
                if (_gm == null || _gm.CurrentPlan == null) yield break;
                yield return PlayMission(unlocked, 10);
            }

            private IEnumerator Mission2()
            {
                var unlocked = Session.StoryUnlocked;
                var asked = false;
                for (var until = Time.realtimeSinceStartup + 60f; Time.realtimeSinceStartup < until;)
                {
                    _gm = SceneRefs.Game;
                    if (_gm != null && _gm.State == GameManager.Phase.Menu && !asked && Story.IntroVideo.Active == null)
                    {
                        asked = true;
                        _gm.LaunchPilot("P02_Lanterns", 902, 2);
                    }
                    if (asked && _gm != null && _gm.State == GameManager.Phase.Intro) break;
                    yield return null;
                }
                Expect(_gm != null && _gm.CurrentPlan != null && _gm.CurrentPlan.id == 902, "new mission 2 opens");
                if (_gm == null || _gm.CurrentPlan == null) yield break;
                yield return PlayMission(unlocked, 18);
            }

            private IEnumerator PlayMission(int unlocked, int stages)
            {
                _gm.BeginMission();

                var seen = new System.Collections.Generic.HashSet<int>();
                var runnerMoved = 0f;
                var radius = 0f;
                var start = Time.realtimeSinceStartup;
                while (Time.realtimeSinceStartup - start < 480f && _gm.State == GameManager.Phase.Playing)
                {
                    _motor = SceneRefs.Motor;
                    if (_gm.PlayerHealth.MaxHp < 4000f) _gm.PlayerHealth.SetMax(5000f);
                    var dir = Missions.MissionDirector.Active;
                    if (dir == null || GameManager.CinematicActive || dir.Complete) { yield return null; continue; }
                    seen.Add(dir.StageIndex);
                    radius = Mathf.Max(radius, MissionBounds.RadiusX);
                    var goal = dir.Plan.stages[dir.StageIndex].goal;

                    var runner = FindFirstObjectByType<Missions.ChaseRunner>();
                    if (runner != null && runner.Running)
                    {
                        var from = runner.transform.position;
                        yield return new WaitForSecondsRealtime(3f);
                        runnerMoved = Vector3.Distance(from, runner.transform.position);
                        SectionRuntime.Place(runner.transform.position + Vector3.right * 1.2f + Vector3.up * 0.2f);
                        yield return new WaitForSecondsRealtime(0.5f);
                        continue;
                    }
                    Missions.StoryProp prop = null;
                    foreach (var sp in FindObjectsByType<Missions.StoryProp>(FindObjectsSortMode.None))
                        if (!sp.Taken) { prop = sp; break; }
                    if (prop != null)
                        SectionRuntime.Place(Ground.Snap(prop.transform.position) + Vector3.up * 0.2f);
                    else if (goal == Missions.StageGoal.Escape && dir.ObjectivePoint.HasValue)
                        SectionRuntime.Place(Ground.Snap(dir.ObjectivePoint.Value) + Vector3.up * 0.2f);
                    else if (goal != Missions.StageGoal.Endure)
                        foreach (var e in EnemyBrain.Active.ToArray())
                            if (e != null && !e.Dead)
                            {
                                var hit = goal == Missions.StageGoal.BossPhase ? e.maxHp * 0.12f : 9999f;
                                e.TakeHit(hit, e.transform.position + Vector3.back, goal != Missions.StageGoal.BossPhase, 1f);
                                break;
                            }
                    yield return new WaitForSecondsRealtime(0.8f);
                }
                var last = Missions.MissionDirector.Active;
                Expect(_gm.State == GameManager.Phase.Won,
                    $"the mission can be won (state {_gm.State}, stage {(last != null ? last.StageIndex : -1)}, seen {seen.Count} of {stages})");
                Expect(radius >= 79f, $"the play area is open ({radius:0} m radius)");
                Expect(runnerMoved > 6f, $"the watcher really runs ({runnerMoved:0.0} m in 3 s)");
                Expect(Session.StoryUnlocked == unlocked, "story progress is untouched");
            }

            // ------------------------------------------------------------ forest

            private IEnumerator Forest()
            {
                var rail = FindFirstObjectByType<SectionRail>();
                Expect(rail != null && SideScroll.Rail == rail && SideScroll.Mapping, "starts in side-scroll on its rail");
                yield return new WaitForSecondsRealtime(0.5f);
                var look = SceneRefs.Rig.transform.forward;
                Expect(Mathf.Abs(look.z) > 0.9f, $"camera looks across the rail (forward={look})");

                var start = Time.realtimeSinceStartup;
                var lastProgress = Time.realtimeSinceStartup;
                var best = 0f;
                var maxZ = 0f;
                var checkpoints = 0;
                while (!Done && Time.realtimeSinceStartup - start < 240f)
                {
                    var p = _motor.transform.position;
                    _gm.PlayerHealth.InvulnerableTimer = 0f;
                    EmberInput.Scripted = new Vector2(RunInput(p), 0f);
                    maxZ = Mathf.Max(maxZ, Mathf.Abs(p.z));
                    if (p.x > best + 0.5f) { best = p.x; lastProgress = Time.realtimeSinceStartup; }
                    if (Time.realtimeSinceStartup - lastProgress > 20f)
                    {
                        Debug.Log($"[SECTIONS] stuck at x={p.x:0.0} y={p.y:0.0} respawns={SectionRuntime.Respawns}");
                        break;
                    }
                    yield return null;
                }
                EmberInput.Scripted = null;
                Expect(Done, $"reaches the end of the trail (best x={best:0.0}, {Time.realtimeSinceStartup - start:0}s)");
                Expect(maxZ < 0.5f, $"held to the rail (max lateral drift {maxZ:0.00} m)");
                Expect(SectionRuntime.Respawns <= 3, $"falls and hazards sent Renzo back {SectionRuntime.Respawns} time(s)");
                Expect(SectionRuntime.Checkpoint.HasValue && SectionRuntime.Checkpoint.Value.x > 100f,
                    $"checkpoints advanced (last x={SectionRuntime.Checkpoint?.x:0})");
                _ = checkpoints;
            }

            // ------------------------------------------------------------- ruins

            private IEnumerator Ruins()
            {
                var rail = FindFirstObjectByType<SectionRail>();
                Expect(rail != null && SideScroll.Mapping, "starts in side-scroll");
                var start = Time.realtimeSinceStartup;
                var lastProgress = start;
                var best = 0f;
                var sawPass = false; var archerYOk = true; var duelGatesClosed = false; var duelGatesOpened = false;
                var maxLive = 0;
                var lastStrike = 0f;
                var offFloor = new System.Collections.Generic.Dictionary<EnemyBrain, float>();
                var lastFoeHp = 0f;
                while (!Done && Time.realtimeSinceStartup - start < 420f)
                {
                    var p = _motor.transform.position;
                    _gm.PlayerHealth.InvulnerableTimer = 0f;

                    // Nearest enemy on Renzo's level, within reach of the bot's attention.
                    EnemyBrain target = null; var td = 9f; var live = 0;
                    foreach (var e in EnemyBrain.Active)
                    {
                        if (e == null || e.Dead) continue;
                        live++;
                        var dx = e.transform.position.x - p.x;
                        if (Mathf.Abs(e.transform.position.y - p.y) < 1.6f && Mathf.Abs(dx) < td)
                        { td = Mathf.Abs(dx); target = e; }
                        // Anything standing high must be standing on its platform.
                        // Judged over a second, so a juggled body in mid-air is not a fault.
                        var wrong = e.transform.position.y < -1f
                                    || e.transform.position.y > 2.5f && e.transform.position.y < 3.2f;
                        offFloor.TryGetValue(e, out var since);
                        if (!wrong) offFloor[e] = 0f;
                        else if (since == 0f) offFloor[e] = Time.time;
                        else if (Time.time - since > 1f && archerYOk)
                        {
                            archerYOk = false;
                            Debug.Log($"[SECTIONS] off the floor: {e.name} at {e.transform.position:0.0}");
                        }
                    }
                    maxLive = Mathf.Max(maxLive, live);
                    if (live > 0 && p.x > 24f) sawPass = true;

                    float input;
                    if (target != null)
                    {
                        var dir = Mathf.Sign(target.transform.position.x - p.x);
                        if (td > 1.9f) input = dir;
                        else
                        {
                            input = dir * 0.25f;
                            if (Time.time - lastStrike > 0.32f) { EmberInput.PressStrike(); lastStrike = Time.time; }
                        }
                    }
                    else input = RunInput(p);
                    // A crate between Renzo and his man: hop it.
                    if (target != null && _motor.Grounded && Time.time - _lastJump > 0.8f
                        && WallAhead(p, Mathf.Sign(input)))
                    {
                        EmberInput.PressJump();
                        _lastJump = Time.time;
                    }
                    EmberInput.Scripted = new Vector2(input, 0f);

                    var gates = GameObject.Find("DuelGates");
                    if (gates == null)
                    {
                        // Inactive objects are not found by name: look through the root.
                        foreach (var t in FindFirstObjectByType<SectionDirector>().GetComponentsInChildren<Transform>(true))
                            if (t.name == "DuelGates") { gates = t.gameObject; break; }
                    }
                    if (gates != null)
                    {
                        if (gates.activeSelf) duelGatesClosed = true;
                        else if (duelGatesClosed) duelGatesOpened = true;
                    }

                    if (p.x > best + 0.5f) { best = p.x; lastProgress = Time.realtimeSinceStartup; }
                    // A fight counts as progress only while it is being won.
                    var foeHp = 0f;
                    foreach (var e in EnemyBrain.Active) if (e != null && !e.Dead) foeHp += e.Hp;
                    if (foeHp < lastFoeHp - 0.5f) lastProgress = Time.realtimeSinceStartup;
                    lastFoeHp = foeHp;
                    if (Time.realtimeSinceStartup - lastProgress > 45f)
                    {
                        Debug.Log($"[SECTIONS] stuck at x={p.x:0.0} y={p.y:0.0} live={live} respawns={SectionRuntime.Respawns} " +
                                  $"target={(target != null ? target.name + "@" + target.transform.position.ToString("0.0") : "none")}");
                        break;
                    }
                    yield return null;
                }
                EmberInput.Scripted = null;
                Expect(Done, $"reaches the end of the ruins (best x={best:0.0}, {Time.realtimeSinceStartup - start:0}s)");
                Expect(sawPass, "the guarded pass spawns its defenders");
                Expect(maxLive >= 3, $"encounters put several enemies on the field ({maxLive} at once)");
                Expect(archerYOk, "enemies stand on their platforms (none sank or hovered)");
                Expect(duelGatesClosed && duelGatesOpened, "the duel closes its gates and opens them when it is won");
            }

            // -------------------------------------------------------------- boss

            private IEnumerator Boss()
            {
                var dir = FindFirstObjectByType<BossRoadDirector>();
                Expect(dir != null, "the road director is running in the valley");
                Expect(!SideScroll.Mapping, "exploration is third person");

                var camp = new Vector3(ZoneTerrain.CampCentre.x, 0f, ZoneTerrain.CampCentre.z);
                var from = _motor.transform.position;
                var d0 = Vector2.Distance(new Vector2(from.x, from.z), new Vector2(camp.x, camp.z));

                // Walk toward the camp (camera-relative stick, like a thumb).
                for (var until = Time.realtimeSinceStartup + 6f; Time.realtimeSinceStartup < until;)
                {
                    _gm.PlayerHealth.InvulnerableTimer = 0f;
                    EmberInput.Scripted = StickToward(camp);
                    yield return null;
                }
                var p1 = _motor.transform.position;
                var d1 = Vector2.Distance(new Vector2(p1.x, p1.z), new Vector2(camp.x, camp.z));
                Expect(d1 < d0 - 8f, $"Renzo walks the road toward the camp ({d0:0} m -> {d1:0} m)");

                // Skip the rest of the walk and arrive at the camp.
                // Arrive on the road outside the camp gate, as a player would.
                var gateDir = new Vector3(Mathf.Sin(311f * Mathf.Deg2Rad), 0f, Mathf.Cos(311f * Mathf.Deg2Rad));
                SectionRuntime.Place(Ground.Snap(camp + gateDir * 27f) + Vector3.up * 0.2f);
                var bend = camp + gateDir * 18.5f;
                var atBend = false;
                var sawCinematic = false;
                EnemyBrain boss = null;
                for (var until = Time.realtimeSinceStartup + 25f; Time.realtimeSinceStartup < until;)
                {
                    _gm.PlayerHealth.InvulnerableTimer = 0f;
                    var at = _motor.transform.position;
                    if (Vector2.Distance(new Vector2(at.x, at.z), new Vector2(bend.x, bend.z)) < 1.2f) atBend = true;
                    EmberInput.Scripted = StickToward(atBend ? camp : bend);
                    if (GameManager.CinematicActive) sawCinematic = true;
                    foreach (var e in EnemyBrain.Active)
                        if (e != null && !e.Dead && e.maxHp > 200f) boss = e;
                    if (boss != null && sawCinematic && !GameManager.CinematicActive) break;
                    yield return null;
                }
                EmberInput.Scripted = null;
                var here = _motor.transform.position;
                foreach (var c in Physics.OverlapSphere(here + (camp - new Vector3(here.x, 0f, here.z)).normalized * 0.8f + Vector3.up * 1f, 0.8f))
                    if (!c.transform.IsChildOf(_motor.transform))
                        Debug.Log($"[SECTIONS] blocker {c.transform.root.name}/{c.transform.parent?.name}/{c.name} {c.GetType().Name} at {c.bounds.center:0.0} size {c.bounds.size:0.0}");
                Debug.Log($"[SECTIONS] state {_gm.State} cine={GameManager.CinematicActive} bend={atBend}");
                Debug.Log($"[SECTIONS] arrived at {_motor.transform.position:0.0}, " +
                          $"{Vector2.Distance(new Vector2(_motor.transform.position.x, _motor.transform.position.z), new Vector2(camp.x, camp.z)):0.0} m from the camp centre");
                Expect(boss != null, "the Convoy Captain appears at the camp");
                Expect(sawCinematic, "the boss introduction card plays");
                Expect(!MissionBounds.Unbounded && MissionBounds.RadiusX < 20f,
                    $"the fight is held to the plateau (radius {MissionBounds.RadiusX:0.0})");
                if (boss == null) yield break;

                yield return new WaitForSecondsRealtime(1f);
                var dmgBefore = boss.damage;
                // He guards and resists, so keep cutting until he is below half.
                for (var i = 0; i < 40 && !boss.Dead && boss.Hp > boss.maxHp * 0.45f; i++)
                {
                    var got = boss.TakeHit(boss.maxHp * 0.12f, boss.transform.position + Vector3.back, false, 0f);
                    if (i < 3) Debug.Log($"[SECTIONS] hit dealt {got:0.0}, hp {boss.Hp:0}/{boss.maxHp:0}");
                    yield return new WaitForSecondsRealtime(0.25f);
                }
                Debug.Log($"[SECTIONS] boss hp {boss.Hp:0}/{boss.maxHp:0} dead={boss.Dead}");
                yield return new WaitForSecondsRealtime(1.2f);
                Expect(boss.damage > dmgBefore * 1.2f, $"second phase: he hits harder ({dmgBefore:0.0} -> {boss.damage:0.0})");

                var slow = false;
                boss.TakeHit(boss.maxHp * 5f, boss.transform.position + Vector3.back, true, 1f);
                for (var until = Time.realtimeSinceStartup + 3f; Time.realtimeSinceStartup < until;)
                {
                    if (Time.timeScale < 0.9f) slow = true;
                    yield return null;
                }
                Expect(boss.Dead, "the captain can be defeated");
                Expect(slow, "the defeat is slowed and framed");
                Expect(SectionRuntime.Objective == "THE ROAD IS OPEN", "the road opens");
                yield return new WaitForSecondsRealtime(4f);
                Expect(Session.Mode == LaunchMode.None, "the section ends back at the menu");
            }

            private Vector2 StickToward(Vector3 target)
            {
                var p = _motor.transform.position;
                var want = new Vector3(target.x - p.x, 0f, target.z - p.z).normalized;
                // Exactly the transform the motor maps the stick through.
                var cam = (Transform)typeof(Player.PlayerLocomotion).GetField("_cam",
                    System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance).GetValue(_motor);
                if (cam == null) return new Vector2(want.x, want.z);
                var fwd = Vector3.ProjectOnPlane(cam.forward, Vector3.up).normalized;
                var right = Vector3.ProjectOnPlane(cam.right, Vector3.up).normalized;
                return new Vector2(Vector3.Dot(want, right), Vector3.Dot(want, fwd));
            }
        }
    }
}
