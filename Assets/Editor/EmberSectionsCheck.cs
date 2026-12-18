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

        /// <summary>No section has this number; 100 is story mission 87.</summary>
        private const int ModesId = 900;
        [MenuItem("Emberline/Check Mode Switching")] public static void RunModes() => Begin(ModesId, EmberSections.SideAshes);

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
        [MenuItem("Emberline/Check Story Mission 71")] public static void RunStory71() => Begin(86, EmberSections.SideMountainRoad);
        [MenuItem("Emberline/Check Story Mission 72")] public static void RunStory72() => Begin(87, EmberSections.SideFrozenCamp);
        [MenuItem("Emberline/Check Story Mission 74")] public static void RunStory74() => Begin(88, EmberSections.SideOuterWall);
        [MenuItem("Emberline/Check Story Mission 76")] public static void RunStory76() => Begin(89, EmberSections.SidePrisonTower);
        [MenuItem("Emberline/Check Story Mission 77")] public static void RunStory77() => Begin(90, EmberSections.SideEmptyCell);
        [MenuItem("Emberline/Check Story Mission 78")] public static void RunStory78() => Begin(91, EmberSections.SideIronGuard);
        [MenuItem("Emberline/Check Story Mission 79")] public static void RunStory79() => Begin(92, EmberSections.SideInnerGate);
        [MenuItem("Emberline/Check Story Mission 80")] public static void RunStory80() => Begin(93, EmberSections.SideWarlordsHall);
        [MenuItem("Emberline/Check Story Mission 81")] public static void RunStory81() => Begin(94, EmberSections.SideYouCame);
        [MenuItem("Emberline/Check Story Mission 82")] public static void RunStory82() => Begin(95, EmberSections.SideLongNight);
        [MenuItem("Emberline/Check Story Mission 83")] public static void RunStory83() => Begin(96, EmberSections.SideAikoEscape);
        [MenuItem("Emberline/Check Story Mission 84")] public static void RunStory84() => Begin(97, EmberSections.SideTheBetrayal);
        [MenuItem("Emberline/Check Story Mission 85")] public static void RunStory85() => Begin(98, EmberSections.SideSealsDoor);
        [MenuItem("Emberline/Check Story Mission 86")] public static void RunStory86() => Begin(99, EmberSections.SideFathersFinalMessage);
        [MenuItem("Emberline/Check Story Mission 87")] public static void RunStory87() => Begin(100, EmberSections.SideMeaningOfTheSeal);
        [MenuItem("Emberline/Check Story Mission 88")] public static void RunStory88() => Begin(101, EmberSections.SideKagehirasTruth);
        [MenuItem("Emberline/Check Story Mission 89")] public static void RunStory89() => Begin(102, EmberSections.SideFinalMarch);
        [MenuItem("Emberline/Check Story Mission 90")] public static void RunStory90() => Begin(103, EmberSections.SideDoorOpens);
        [MenuItem("Emberline/Check Story Mission 91")] public static void RunStory91() => Begin(104, EmberSections.SideBurningFortress);
        [MenuItem("Emberline/Check Story Mission 92")] public static void RunStory92() => Begin(105, EmberSections.SideLastArmy);
        [MenuItem("Emberline/Check Story Mission 93")] public static void RunStory93() => Begin(106, EmberSections.SideSummitRoad);
        [MenuItem("Emberline/Check Story Mission 94")] public static void RunStory94() => Begin(107, EmberSections.SideFinalGuard);
        [MenuItem("Emberline/Check Story Mission 95")] public static void RunStory95() => Begin(108, EmberSections.SideSerpentsShadow);
        [MenuItem("Emberline/Check Story Mission 96")] public static void RunStory96() => Begin(109, EmberSections.SideNoWayBack);
        [MenuItem("Emberline/Check Story Mission 97")] public static void RunStory97() => Begin(110, EmberSections.SideFatherAndSon);
        [MenuItem("Emberline/Check Story Mission 98")] public static void RunStory98() => Begin(111, EmberSections.SideBlackSeal);
        [MenuItem("Emberline/Check Story Mission 99")] public static void RunStory99() => Begin(112, EmberSections.SideKagachiEnd);
        [MenuItem("Emberline/Check Story Mission 100")] public static void RunStory100() => Begin(113, EmberSections.SideEmberlineDawn);
        [MenuItem("Emberline/Check Boss Warlord")] public static void RunBossWarlord() => Begin(115, EmberSections.SideProving);
        [MenuItem("Emberline/Check Combat Trial")] public static void RunTrial() => Begin(116, EmberSections.SideTrial);
        [MenuItem("Emberline/Check Squads")] public static void RunSquads() => Begin(121, EmberSections.SideSquads);
        [MenuItem("Emberline/Check Hazards")] public static void RunHazards() => Begin(119, EmberSections.SideHazards);
        [MenuItem("Emberline/Check Marks")] public static void RunMarks() => Begin(118, EmberSections.SideProving);
        [MenuItem("Emberline/Check Duels")] public static void RunDuels() => Begin(117, EmberSections.SideProving);
        [MenuItem("Emberline/Check Polish")] public static void RunPolish() => Begin(114, EmberSections.SideProving);
        [MenuItem("Emberline/Check Proving Ground")] public static void RunProving() => Begin(78, EmberSections.SideProving);
        [MenuItem("Emberline/Check AI Yard")] public static void RunAiYard() => Begin(79, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Duelist")] public static void RunBossDuelist() => Begin(80, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Giant")] public static void RunBossGiant() => Begin(81, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Shadow")] public static void RunBossShadow() => Begin(82, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Archer")] public static void RunBossArcher() => Begin(83, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Hunter")] public static void RunBossHunter() => Begin(84, EmberSections.SideProving);
        [MenuItem("Emberline/Check Boss Shield")] public static void RunBossShield() => Begin(85, EmberSections.SideProving);

        private static int MissionOf(int section)
        {
            for (var level = 1; level <= 100; level++) if (SectionDefs.ForStory(level) == section) return level;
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
                if (id == ModesId)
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
                        if (id >= 9 && MissionOf(id) > 0)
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
                else if (id == 79) yield return AiYard();
                else if (id >= 80 && id <= 85) yield return BossYard((BossPattern.Style)(id - 79));
                else if (id == 115) yield return BossYard(BossPattern.Style.Warlord);
                else if (id == 114) yield return Polish();
                else if (id == 117) yield return Duels();
                else if (id == 118) yield return Marks();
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
                for (var n = 41; lastBefore3D == 0 && n <= 100; n++) if (SectionDefs.ForStory(n) == 0) lastBefore3D = n;

                yield return Mode("side mission", g => g.LaunchSection(9), LaunchMode.Section, true);
                yield return Mode("3D duel after side", g => g.LaunchDuel(0), LaunchMode.Duel, false);
                yield return Mode("side mission after duel", g => g.LaunchSection(10), LaunchMode.Section, true);
                // Every story mission may be a side level by now; then there is no 3D one to switch to.
                if (lastBefore3D > 0) PlayerPrefs.SetInt("story_unlocked", lastBefore3D);
                if (lastBefore3D > 0) yield return Mode("3D story mission after side", g => g.LaunchStory(lastBefore3D - 1), LaunchMode.Story, false);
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

            // ----------------------------------------------------------- AI yard

            /// <summary>
            /// Each enemy role on its own in the flat yard at the end of the proving
            /// level, then a mixed group: does each one fight like what it is?
            /// </summary>
            private IEnumerator AiYard()
            {
                var rail = SideScroll.Rail;
                if (!ToYard()) yield break;
                EmberInput.Scripted = new Vector2(0.05f, 0f);
                for (var i = 0; i < 10; i++) yield return null;
                EmberInput.Scripted = Vector2.zero;
                var p0 = _motor.transform.position;
                AiTelemetry.Reset();

                EnemyBrain Spawn(EnemyKind k, string def, float dx, bool unaware = false) =>
                    SectionRuntime.Spawn(k, def, new Vector3(p0.x + dx, p0.y + 0.05f, 0f), unaware, !unaware, rail, p0.x - 3f, p0.x + 60f);
                float Dist(EnemyBrain e) => e == null ? 0f : Mathf.Abs(e.transform.position.x - _motor.transform.position.x);

                // 1. Archer: keeps its distance and shoots.
                var archer = Spawn(EnemyKind.Ranged, "", 5f);
                var shots = AiTelemetry.RangedShots;
                var far = 0f; var n = 0;
                for (var t = 0f; t < 9f; t += Time.deltaTime) { if (t > 3f) { far += Dist(archer); n++; } yield return null; }
                Expect(far / Mathf.Max(1, n) >= 4.5f, $"archer holds its distance (avg {far / Mathf.Max(1, n):0.0} m)");
                Expect(AiTelemetry.RangedShots > shots, $"archer fires ({AiTelemetry.RangedShots - shots} shots)");
                yield return Clear();

                // 2. Duelist (samurai): steps in and out instead of standing or rushing.
                var duelist = Spawn(EnemyKind.Samurai, "", 4f);
                var ds = new System.Collections.Generic.List<float>();
                for (var t = 0f; t < 8f; t += Time.deltaTime) { if (t > 1.5f) ds.Add(Dist(duelist)); yield return null; }
                var (mean, sd, close) = Spread(ds, 1.4f);
                Expect(sd >= 0.25f && close <= 0.6f, $"duelist works its spacing (avg {mean:0.0} m, spread {sd:0.00}, {close:P0} glued)");
                yield return Clear();

                // 3. Assassin: dodges and repositions under attack.
                var assassin = Spawn(EnemyKind.Assassin, "", 4f);
                var dodges = AiTelemetry.Dodges;
                ds.Clear();
                var last = 0f;
                for (var t = 0f; t < 9f; t += Time.deltaTime)
                {
                    var d = Dist(assassin);
                    ds.Add(d);
                    if (d < 2.4f && Time.time - last > 0.35f) { EmberInput.PressStrike(); last = Time.time; }
                    yield return null;
                }
                (mean, sd, close) = Spread(ds, 1.2f);
                Expect(sd >= 0.4f, $"assassin repositions (avg {mean:0.0} m, spread {sd:0.00}, dodges {AiTelemetry.Dodges - dodges})");
                yield return Clear();

                // 4. Shield bearer: the front turns light hits; behind or a heavy gets through.
                var shield = Spawn(EnemyKind.PikeGuard, "shieldbearer", 2.2f);
                for (var t = 0f; t < 0.8f; t += Time.deltaTime) yield return null;
                var blocks = EnemyBrain.ShieldBlocks;
                for (var i = 0; i < 3 && shield != null && !shield.Dead; i++)
                {
                    var hp = shield.Hp;
                    shield.TakeHit(6f, shield.transform.position + shield.transform.forward * 1.5f);
                    Expect(shield.GuardBroken || Mathf.Approximately(shield.Hp, hp), $"front hit {i + 1} is turned by the shield");
                    yield return null;
                }
                Expect(EnemyBrain.ShieldBlocks - blocks >= 1, $"shield blocks counted ({EnemyBrain.ShieldBlocks - blocks})");
                if (shield != null && !shield.Dead)
                {
                    var hp = shield.Hp;
                    shield.TakeHit(10f, shield.transform.position - shield.transform.forward * 1.5f);
                    Expect(shield.Hp < hp, "a hit from behind gets through");
                    hp = shield.Hp;
                    shield.TakeHit(10f, shield.transform.position + shield.transform.forward * 1.5f, crush: true);
                    Expect(shield.Hp < hp, "a heavy from the front gets through");
                }
                yield return Clear();

                // 5. Heavy: slow wind-up, hard hit; compare with a raider.
                var heavy = Spawn(EnemyKind.RaiderAxe, "", 6f);
                var raider = Spawn(EnemyKind.Bandit, "", 9f);
                if (heavy != null && raider != null)
                {
                    Debug.Log($"[SECTIONS] info heavy windup={heavy.windupTime:0.00}s dmg={heavy.damage:0} hp={heavy.maxHp:0} | raider windup={raider.windupTime:0.00}s dmg={raider.damage:0} hp={raider.maxHp:0}");
                    Expect(heavy.windupTime > raider.windupTime && heavy.damage > raider.damage, "the heavy winds up longer and hits harder");
                }
                yield return Clear();

                // 6. Alert relay: a patrol that sees Renzo wakes the sleepers near it.
                var guard = Spawn(EnemyKind.Bandit, "", 14f, unaware: true);
                if (guard != null) SectionPatrol.Attach(guard, rail, 2f, sight: 6f);
                var sleepA = Spawn(EnemyKind.Bandit, "", 19f, unaware: true);
                var sleepB = Spawn(EnemyKind.Assassin, "", 22f, unaware: true);
                var relays = SectionPatrol.Relays;
                var patrol = guard != null ? guard.GetComponent<SectionPatrol>() : null;
                var seenAt = -1f;
                for (var t = 0f; t < 12f && patrol != null; t += Time.deltaTime)
                {
                    EmberInput.Scripted = new Vector2(0.45f, 0f);
                    if (!patrol.Walking) { seenAt = Dist(guard); break; }
                    yield return null;
                }
                EmberInput.Scripted = Vector2.zero;
                for (var t = 0f; t < 0.5f; t += Time.deltaTime) yield return null;
                Expect(seenAt > 0f && seenAt <= 6.6f, $"the patrol notices Renzo inside its 6 m sight ({seenAt:0.0} m)");
                Expect(sleepA != null && !sleepA.Unaware && sleepB != null && !sleepB.Unaware,
                    $"its shout wakes the guards near it ({SectionPatrol.Relays - relays} relayed)");
                yield return Clear();

                // 7. A mixed group: roles, not a queue; archer stays back; frame time.
                AiTelemetry.Reset();
                Spawn(EnemyKind.Bandit, "", 6f); Spawn(EnemyKind.Bandit, "", 7f); Spawn(EnemyKind.Bandit, "", 8f);
                Spawn(EnemyKind.PikeGuard, "shieldbearer", 5f); Spawn(EnemyKind.PikeGuard, "", 9f);
                var bow = Spawn(EnemyKind.Ranged, "", 12f);
                var frames = 0; var worst = 0f; var total = 0f; far = 0f; n = 0;
                for (var t = 0f; t < 10f; t += Time.deltaTime)
                {
                    frames++; total += Time.unscaledDeltaTime; worst = Mathf.Max(worst, Time.unscaledDeltaTime);
                    if (t > 3f && bow != null && !bow.Dead) { far += Dist(bow); n++; }
                    yield return null;
                }
                Expect(AiTelemetry.MaxSimultaneousAttackers <= 3, $"at most 3 swing at once in a group of 6 ({AiTelemetry.MaxSimultaneousAttackers})");
                Expect(n == 0 || far / n >= 4f, $"the group's archer stays behind the line (avg {far / Mathf.Max(1, n):0.0} m)");
                Debug.Log($"[SECTIONS] info group of 6: frame avg {total / Mathf.Max(1, frames) * 1000f:0.0} ms, worst {worst * 1000f:0} ms (editor, not device)");
                yield return Clear();
            }

            private class Duel { public float secs, hurt; public bool won; }

            /// <summary>One enemy, one way of playing: mash the strike button, or answer the marks.</summary>
            private IEnumerator OneDuel(EnemyKind kind, string def, bool skill, bool reads, Vector3 p0, Duel r)
            {
                var rail = SideScroll.Rail;
                SkillCombat.On = skill;
                SectionRuntime.Place(p0);
                EmberInput.SetBlockHeld(false);
                EmberInput.Scripted = Vector2.zero;
                var hp = _gm.PlayerHealth;
                hp.SetMax(100000f);
                SectionRuntime.StoryIndex = 30;
                var foe = SectionRuntime.Spawn(kind, def, p0 + new Vector3(9f, 0.05f, 0f), false, true, rail, p0.x - 4f, p0.x + 16f);
                SectionRuntime.StoryIndex = -1;
                // He sees him and turns before it starts: no free hits in the back.
                for (var t = 0f; t < 1f; t += Time.deltaTime) yield return null;
                var start = Time.time; var last = 0f; var act = 0f; var blockOff = 0f; var answered = false;
                while (!foe.Dead && Time.time - start < 45f)
                {
                    var p = _motor.transform.position;
                    var dx = foe.transform.position.x - p.x;
                    var dir = Mathf.Sign(dx);
                    var facing = Vector3.Dot(_motor.transform.forward, Vector3.right * dir) > 0.3f;
                    var input = Mathf.Abs(dx) > 1.8f || !facing ? dir : 0f;
                    var close = facing && Mathf.Abs(dx) <= 2.4f;
                    if (blockOff > 0f && Time.time > blockOff) { EmberInput.SetBlockHeld(false); blockOff = 0f; }
                    if (!reads)
                    {
                        if (close && Time.time - last > 0.25f) { EmberInput.PressStrike(); last = Time.time; }
                    }
                    else
                    {
                        var left = foe.WindupRemaining;
                        var rushing = left <= 0f && foe.InWindupOrDash;
                        if (rushing && Mathf.Abs(dx) < 3f && Time.time - act > 0.5f) { act = Time.time; EmberInput.SetBlockHeld(true); blockOff = Time.time + 0.2f; }
                        if (left <= 0f) answered = false;
                        if (rushing) { EmberInput.Scripted = Vector2.zero; yield return null; continue; }
                        if (left > 0f)
                        {
                            input = facing ? 0f : dir * 0.3f;
                            if (!answered && left < 0.12f && !(foe.History.LastId is "dash" or "charge" or "dash_strike"))
                            {
                                answered = true; act = Time.time;
                                if (foe.RedTell) EmberInput.PressFlicker();
                                else { EmberInput.SetBlockHeld(true); blockOff = Time.time + 0.16f; }
                            }
                        }
                        else if (close && Time.time - act > 0.12f
                                 && Time.time - last > (foe.OpenToPunish || _motor.GetComponent<Player.CombatController>().CounterActive ? 0.25f : 1.1f))
                        { EmberInput.PressStrike(); last = Time.time; }
                    }
                    EmberInput.Scripted = new Vector2(input, 0f);
                    yield return null;
                }
                EmberInput.SetBlockHeld(false);
                EmberInput.Scripted = Vector2.zero;
                r.won = foe.Dead; r.secs = Time.time - start; r.hurt = 100000f - hp.Hp;
                if (!foe.Dead) foe.TakeHit(99999f, foe.transform.position + Vector3.up, true);
                for (var t = 0f; t < 1.2f; t += Time.deltaTime) yield return null;
            }

            /// <summary>Pictures of the three marks: white growing, red growing, and the flash.</summary>
            private IEnumerator Marks()
            {
                if (!ToYard()) yield break;
                EmberInput.Scripted = new Vector2(0.05f, 0f);
                for (var i = 0; i < 10; i++) yield return null;
                EmberInput.Scripted = Vector2.zero;
                var p0 = _motor.transform.position + Vector3.right * 6f;
                SectionRuntime.Place(p0);
                SkillCombat.On = true;
                _gm.PlayerHealth.SetMax(100000f);
                SectionRuntime.Spawn(EnemyKind.Samurai, "", p0 + new Vector3(5f, 0.05f, 0f), false, true, SideScroll.Rail, p0.x - 4f, p0.x + 16f);
                SectionRuntime.Spawn(EnemyKind.RaiderAxe, "", p0 + new Vector3(8f, 0.05f, 0f), false, true, SideScroll.Rail, p0.x - 4f, p0.x + 16f);
                bool white = false, red = false, flash = false;
                for (var t = 0f; t < 60f && !(white && red && flash); t += Time.deltaTime)
                {
                    yield return null;
                    foreach (var e in EnemyBrain.Active)
                    {
                        var left = e.WindupRemaining;
                        if (left <= 0f) continue;
                        if (!flash && !e.RedTell && left < 0.1f) { flash = true; Shot("mark_flash"); }
                        else if (!red && e.RedTell && left > 0.2f && left < 0.4f) { red = true; Shot("mark_red"); }
                        else if (!white && !e.RedTell && left > 0.2f && left < 0.3f) { white = true; Shot("mark_white"); }
                    }
                }
                SkillCombat.On = false;
                Expect(white && red && flash, $"all three marks are shown (white {white}, red {red}, flash {flash})");
            }

            /// <summary>Old rules against new, mashing against reading, three fights each.</summary>
            private IEnumerator Duels()
            {
                if (!ToYard()) yield break;
                EmberInput.Scripted = new Vector2(0.05f, 0f);
                for (var i = 0; i < 10; i++) yield return null;
                var p0 = _motor.transform.position + Vector3.right * 6f;
                var kinds = new[] { EnemyKind.Bandit, EnemyKind.PikeGuard, EnemyKind.RaiderAxe, EnemyKind.Assassin, EnemyKind.Samurai };
                var sum = new Duel[3]; for (var i = 0; i < 3; i++) sum[i] = new Duel { won = true };
                SkillCombat.ResetCounters();
                foreach (var k in kinds)
                {
                    var line = "";
                    for (var mode = 0; mode < 3; mode++)
                    {
                        float hurt = 0f, secs = 0f; var wins = 0;
                        for (var n = 0; n < 3; n++)
                        {
                            var r = new Duel();
                            yield return OneDuel(k, "", mode > 0, mode == 2, p0, r);
                            hurt += r.hurt / 3f; secs += r.secs / 3f; if (r.won) wins++;
                        }
                        sum[mode].hurt += hurt; sum[mode].secs += secs;
                        line += $" | {(mode == 0 ? "old mash" : mode == 1 ? "new mash" : "new skill")}: hurt {hurt:0} in {secs:0.0}s ({wins}/3)";
                    }
                    Debug.Log($"[SECTIONS] info duel {k}{line}");
                }
                SkillCombat.On = false;
                Debug.Log($"[SECTIONS] info duel counters strings={SkillCombat.Strings} beats={SkillCombat.Beats} armoured={SkillCombat.Armoured} reversals={SkillCombat.Reversals} parries={SkillCombat.PerfectBlocks} blocks={SkillCombat.Blocks} perfectDodges={SkillCombat.PerfectDodges} plainDodges={SkillCombat.PlainDodges} caughtOut={SkillCombat.CounterHits}");
                Expect(sum[1].hurt > sum[0].hurt * 1.5f, $"mashing costs more than it did ({sum[0].hurt:0} then {sum[1].hurt:0})");
                Expect(sum[2].hurt < sum[1].hurt * 0.4f, $"reading the marks is the safe way to fight ({sum[2].hurt:0} against {sum[1].hurt:0} for mashing)");
                Expect(SkillCombat.Strings >= 5 && SkillCombat.Beats >= 8, $"enemies attack in strings ({SkillCombat.Strings}, {SkillCombat.Beats} follow-ups)");
                Expect(SkillCombat.PerfectBlocks >= 5 && SkillCombat.PerfectDodges >= 1, $"blocking and dodging on the flash is perfect ({SkillCombat.PerfectBlocks} parries, {SkillCombat.PerfectDodges} dodges)");
                Expect(SkillCombat.MinTell >= 0.3f, $"every blow is announced ({SkillCombat.MinTell:0.00} s at the shortest)");
            }

            /// <summary>Phase 5 systems: stuck hints, progress kept over a retry, the difficulty slope.</summary>
            private IEnumerator Polish()
            {
                EmberInput.Scripted = Vector2.zero;
                Breakable barricade = null, cage = null;
                foreach (var b in Breakable.Active)
                {
                    if (b.kind == Breakable.Kind.Barricade && barricade == null) barricade = b;
                    if (b.kind == Breakable.Kind.Cage) cage = b;
                }
                Expect(barricade != null && cage != null, "the test level has a barricade and a cage");
                if (barricade == null || cage == null) yield break;
                SectionRuntime.Place(barricade.transform.position + new Vector3(-3f, 0.3f, 0f));
                for (var t = 0f; t < 25f && SectionHints.Shown == 0; t += Time.deltaTime) yield return null;
                Expect(SectionHints.Last.Contains("BARRICADE"), $"standing still at a barricade gets its hint ({SectionHints.Last})");

                SectionRuntime.SetCheckpoint(new Vector3(100f, 1f, 0f));
                SectionRuntime.SetCheckpoint(new Vector3(50f, 1f, 0f));
                Expect(SectionRuntime.Checkpoint.Value.x > 99f, "an old checkpoint does not undo a later one");

                cage.Hit(999f, cage.transform.position + Vector3.left);
                var held = SectionRuntime.Pieces;
                SectionRuntime.Begin(_gm, SectionRuntime.Current);   // what a retry runs
                Expect(held == 1 && SectionRuntime.Pieces == 1, $"a freed prisoner stays freed after a retry ({held} then {SectionRuntime.Pieces})");
                Expect(SectionRuntime.RetryLine().Contains("CHECKPOINT") && SectionRuntime.Advice().Length > 10, "the defeat screen says where he rises and what to try");
                SectionRuntime.Launch(114);
                SectionRuntime.Begin(_gm, SectionRuntime.Current);
                Expect(SectionRuntime.Checkpoint == null, "a new launch starts clean");

                var hp = new float[3]; var dmg = new float[3];
                for (var i = 0; i < 3; i++)
                {
                    SectionRuntime.StoryIndex = new[] { 0, 49, 99 }[i];
                    var e = SectionRuntime.Spawn(EnemyKind.Samurai, "", _motor.transform.position + new Vector3(8f + i * 2f, 0.2f, 0f), true, false, SideScroll.Rail, 0f, 999f);
                    yield return null; yield return null; yield return null;
                    hp[i] = e.maxHp; dmg[i] = e.damage;
                }
                SectionRuntime.StoryIndex = -1;
                Expect(hp[0] < hp[1] && hp[1] < hp[2] && dmg[0] < dmg[1] && dmg[1] < dmg[2],
                    $"the same samurai gets steadily harder: health {hp[0]:0}/{hp[1]:0}/{hp[2]:0}, damage {dmg[0]:0}/{dmg[1]:0}/{dmg[2]:0} at missions 1/50/100");
            }

            /// <summary>Stands Renzo at the start of the 70 m flat run just before the proving level's final 20 m.</summary>
            private bool ToYard()
            {
                var rail = SideScroll.Rail;
                var yardX = rail != null ? rail.Length - 86f : 0f;
                var found = Physics.Raycast(new Vector3(yardX, 30f, 0f), Vector3.down, out var ground, 60f,
                    Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
                Expect(rail != null && found, "the AI yard exists");
                if (found) SectionRuntime.Place(ground.point + Vector3.up * 0.2f);
                return found;
            }

            /// <summary>
            /// One boss style alone in the yard, against a bot that answers the tells the
            /// way a player should: jump slams and charges, dodge draws and bashes, take
            /// cover from volleys, and otherwise fight (preferring the openings).
            /// </summary>
            private IEnumerator BossYard(BossPattern.Style style)
            {
                if (!ToYard()) yield break;
                var rail = SideScroll.Rail;
                // Six metres in, so nothing is knocked off the yard's near edge.
                SectionRuntime.Place(_motor.transform.position + Vector3.right * 6f);
                EmberInput.Scripted = new Vector2(0.05f, 0f);
                for (var i = 0; i < 10; i++) yield return null;
                var p0 = _motor.transform.position;
                var (kind, def) = style switch
                {
                    BossPattern.Style.Duelist => (EnemyKind.Samurai, "finalcommander"),
                    BossPattern.Style.Warlord => (EnemyKind.Kagachi, ""),
                    BossPattern.Style.Giant => (EnemyKind.RaiderAxe, "executioner"),
                    BossPattern.Style.Shadow => (EnemyKind.Shade, "paleshade"),
                    BossPattern.Style.ArcherCommander => (EnemyKind.EliteWarrior, "elite"),
                    BossPattern.Style.Hunter => (EnemyKind.EliteWarrior, "drownedguardian"),
                    _ => (EnemyKind.EliteWarrior, "elite"),
                };
                float a = p0.x - 4f, b = p0.x + 18f;   // the flat stretch; the yard steps up beyond it
                var boss = SectionRuntime.Spawn(kind, def, new Vector3(p0.x + 9f, p0.y + 0.05f, 0f), false, true, rail, a, b);
                Expect(boss != null, $"{style} boss spawns");
                if (boss == null) yield break;
                BossPattern.ResetCounters();
                var pat = BossPattern.Attach(boss, style, a, b);
                CombatLog.Verbose = true;
                var hp0 = _gm.PlayerHealth.Hp;
                var start = Time.time;
                float lastStrike = 0f, lastJump = 0f, lastDodge = 0f;
                while (!boss.Dead && Time.time - start < 150f)
                {
                    var p = _motor.transform.position;
                    var input = 0f;
                    var th = pat.Threat;
                    var dt = pat.ThreatAt - Time.time;
                    if (th == BossPattern.Answer.Jump && dt < 0.2f && _motor.Grounded && Time.time - lastJump > 0.45f)
                    { EmberInput.PressJump(); lastJump = Time.time; }
                    else if (th == BossPattern.Answer.Dodge && dt < 0.15f && dt > -0.2f && Time.time - lastDodge > 0.6f)
                    { EmberInput.PressFlicker(); lastDodge = Time.time; }
                    if (th == BossPattern.Answer.Cover && pat.Cover.Count > 0)
                    {
                        var best = pat.Cover[0];
                        foreach (var c in pat.Cover) if (Mathf.Abs((c.x + c.y) * 0.5f - p.x) < Mathf.Abs((best.x + best.y) * 0.5f - p.x)) best = c;
                        var mid = (best.x + best.y) * 0.5f;
                        input = Mathf.Abs(mid - p.x) > 0.3f ? Mathf.Sign(mid - p.x) : 0f;
                    }
                    else if (th == BossPattern.Answer.None || th == BossPattern.Answer.Strike)
                    {
                        EnemyBrain target = null; var td = 99f;
                        foreach (var e in EnemyBrain.Active)
                        {
                            if (e == null || e.Dead || !e.isActiveAndEnabled) continue;
                            var d = Mathf.Abs(e.transform.position.x - p.x);
                            if (d < td) { td = d; target = e; }
                        }
                        if (target != null)
                        {
                            var dir = Mathf.Sign(target.transform.position.x - p.x);
                            // Turn to him first: a swing at the air behind is no swing.
                            var facing = Vector3.Dot(_motor.transform.forward, Vector3.right * dir) > 0.3f;
                            input = td > 1.8f || !facing ? dir : dir * 0.2f;
                            if (facing && td <= 2.3f && Time.time - lastStrike > (pat.IsOpen ? 0.45f : 0.9f)) { EmberInput.PressStrike(); lastStrike = Time.time; }
                        }
                    }
                    EmberInput.Scripted = new Vector2(input, 0f);
                    yield return null;
                }
                EmberInput.Scripted = Vector2.zero;
                CombatLog.Verbose = false;
                var secs = Time.time - start;
                Expect(boss.Dead, $"{style}: beaten in {secs:0} s");
                Expect(BossPattern.PhaseChanges >= 2, $"{style}: goes through all three phases ({BossPattern.PhaseChanges + 1})");
                Expect(BossPattern.Moves >= 3, $"{style}: uses its own moves ({BossPattern.Moves})");
                Expect(BossPattern.MinLead >= 0.5f, $"{style}: every tell gives at least 0.5 s ({BossPattern.MinLead:0.00} s)");
                Expect(BossPattern.Opens >= 2, $"{style}: opens up to be punished ({BossPattern.Opens})");
                Expect(BossPattern.Avoided >= 1, $"{style}: answering the tell avoids the move ({BossPattern.Avoided} avoided, {BossPattern.Hits} landed)");
                if (style == BossPattern.Style.Shadow) Expect(BossPattern.Decoys >= 2, $"shadow: decoys appear ({BossPattern.Decoys})");
                Debug.Log($"[SECTIONS] info {style} boss died at x={boss.transform.position.x - p0.x:0.0} y={boss.transform.position.y - p0.y:0.0} (arena {a - p0.x:0}..{b - p0.x:0})");
                Debug.Log($"[SECTIONS] info {style} boss hp={boss.maxHp:0} time={secs:0}s moves={BossPattern.Moves} landed={BossPattern.Hits} avoided={BossPattern.Avoided} damage taken={hp0 - _gm.PlayerHealth.Hp:0}");
                for (var t = 0f; t < 1.5f; t += Time.unscaledDeltaTime) yield return null;
            }

            private static (float mean, float sd, float close) Spread(System.Collections.Generic.List<float> d, float glued)
            {
                if (d.Count == 0) return (0f, 0f, 1f);
                float sum = 0f, sq = 0f; var near = 0;
                foreach (var v in d) { sum += v; if (v < glued) near++; }
                var mean = sum / d.Count;
                foreach (var v in d) sq += (v - mean) * (v - mean);
                return (mean, Mathf.Sqrt(sq / d.Count), near / (float)d.Count);
            }

            private static IEnumerator Clear()
            {
                foreach (var e in new System.Collections.Generic.List<EnemyBrain>(EnemyBrain.Active))
                    if (e != null && !e.Dead) e.TakeHit(99999f, e.transform.position + Vector3.up, true, 1f);
                for (var t = 0f; t < 1.5f; t += Time.deltaTime) yield return null;
            }

            private readonly System.Collections.Generic.Dictionary<EnemyBrain, float> _seenX = new();
            private float _ran, _wrong;

            /// <summary>Measured from outside: a body going one way while its legs run the other.</summary>
            private void Moonwalk()
            {
                foreach (var e in EnemyBrain.Active)
                {
                    if (e == null || e.Dead) continue;
                    var x = e.transform.position.x;
                    if (_seenX.TryGetValue(e, out var was) && Time.deltaTime > 0f)
                    {
                        var v = (x - was) / Time.deltaTime;
                        var rig = e.GetComponentInChildren<CharacterRig>();
                        if (rig != null && !rig.InOneShot && rig.move01 > 0.3f && Mathf.Abs(v) > 0.8f && Mathf.Abs(v) < 8f && !e.InWindupOrDash && !e.Staggered && !e.Scripted)
                        {
                            _ran += Time.deltaTime;
                            if (v * e.transform.forward.x * rig.gait < -0.1f) _wrong += Time.deltaTime;
                        }
                    }
                    _seenX[e] = x;
                }
            }

            private static int SumCaught() { var n = 0; foreach (var c in FindObjectsByType<Pursuer>(FindObjectsInactive.Include, FindObjectsSortMode.None)) n += c.Caught; return n; }

            private static Transform Seal(Vector3 p)
            {
                foreach (var s in FindObjectsByType<SealStones>(FindObjectsSortMode.None))
                    if (!s.Solved && Mathf.Abs(s.transform.position.x - p.x) < 9f && Mathf.Abs(s.transform.position.y - p.y) < 1.5f) return s.Next;
                return null;
            }

            private Breakable _missed;

            /// <summary>A fight carried him past a cage he needs: go back to its near side.</summary>
            private bool PassedPiece(Vector3 p)
            {
                if (_missed == null)
                    foreach (var b in Breakable.Active)
                    {
                        if (b == null || b.Done || !b.piece || b.seal != null) continue;
                        var d = b.transform.position - p;
                        if (d.x < -0.3f && d.x > -14f && Mathf.Abs(d.y) < 1.5f) { _missed = b; break; }
                    }
                if (_missed != null && (_missed.Done || _missed.transform.position.x - p.x > 1f)) _missed = null;
                return _missed != null;
            }

            private static bool BreakableAhead(Vector3 p)
            {
                foreach (var b in Breakable.Active)
                {
                    if (b == null || b.Done || b.seal != null) continue;
                    var d = b.transform.position - p;
                    if (d.x > -0.3f && d.x < 1.9f && Mathf.Abs(d.y) < 1.5f) return true;
                }
                return false;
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
                foreach (var l in FindObjectsByType<RollingLog>(FindObjectsSortMode.None))
                    if (l.RollingX is { } lx && lx > p.x - 0.2f && lx < p.x + 2f && _motor.Grounded && Time.time - _lastJump > 0.5f)
                    { EmberInput.PressJump(); _lastJump = Time.time; }
                foreach (var v in FindObjectsByType<FireVent>(FindObjectsSortMode.None))
                {
                    if (v.off <= 0f) continue;   // a bed of fire is crossed on the stones, not waited out
                    // Wait at a vent until a burst has just ended, then cross.
                    var vx = v.transform.position.x;
                    if (p.x > vx - 3.5f && p.x < vx - 1f && Mathf.Repeat(Time.time + v.phase, v.on + v.off) > 0.9f) input = 0f;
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
                    if (!onIt && !_motor.Grounded && p.x > mp.a.x - 3f && Mathf.Abs(p.x - px) < 3f && p.x < mp.b.x + 1.5f)
                        return p.x > px + 0.4f ? -0.5f : p.x < px - 0.4f ? 1f : 0f;   // in the air over it: come down on it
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
                    Moonwalk();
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
                    else if (!Done && Seal(p) is { } stone)
                    {
                        // The bot has watched the flames: go to the next stone, face it, strike once.
                        var sx = stone.position.x - p.x;
                        var faces = Vector3.Dot(_motor.Facing, Vector3.right * Mathf.Sign(sx)) > 0.3f;
                        input = Mathf.Abs(sx) > 1.2f ? Mathf.Sign(sx) : faces ? 0f : Mathf.Sign(sx) * 0.3f;
                        if (Mathf.Abs(sx) <= 1.4f && faces && Time.time - lastStrike > 0.6f) { EmberInput.PressStrike(); lastStrike = Time.time; lastProgress = Time.realtimeSinceStartup; }
                    }
                    else if (!Done && PassedPiece(p)) input = -1f;
                    else if (!Done && BreakableAhead(p))
                    {
                        // A door, lever, cage, crate or cracked wall in the way: strike it, as a player would.
                        input = Vector3.Dot(_motor.Facing, Vector3.right) > 0.3f ? 0f : 0.3f;
                        if (Time.time - lastStrike > 0.32f) { EmberInput.PressStrike(); lastStrike = Time.time; }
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
                        foreach (var b in Breakable.Active)
                            if (b != null && !b.Done) Debug.Log($"[SECTIONS] info still whole: {b.kind} at {b.transform.position:0.0}");
                        foreach (var e in EnemyBrain.Active)
                            if (e != null && !e.Dead) Debug.Log($"[SECTIONS] info still alive: {e.name} at {e.transform.position:0.0}");
                        Debug.Log($"[SECTIONS] stuck at x={p.x:0.0} y={p.y:0.0} foe={(target != null ? target.name + " " + target.transform.position.ToString("0.0") : "none")} respawns={SectionRuntime.Respawns}");
                        Shot($"level{id}_stuck");
                        break;
                    }
                    yield return null;
                }
                Debug.Log($"[SECTIONS] info enemies ran {_ran:0.0}s, against their own legs {_wrong:0.0}s");
                Expect(_wrong <= Mathf.Max(0.6f, _ran * 0.12f), $"enemies do not run backwards ({_wrong:0.0} of {_ran:0.0} s)");
                EmberInput.Scripted = null;
                var camEnd = SceneRefs.Rig.transform.position.x;
                if (SectionRuntime.ShowResults) { yield return new WaitForSecondsRealtime(0.5f); Shot($"level{id}_complete"); }
                Expect(SectionRuntime.ShowResults, $"completes with the ending and results (best x={best:0} of {rail.Length:0}, {Time.realtimeSinceStartup - start:0}s)");
                Expect(rail.Length > 190f && camEnd - camStart > 150f, $"one continuous level, camera followed {camEnd - camStart:0} m");
                Expect(SectionRuntime.Encounters >= (id == 34 || id == 67 || id == 113 ? 0 : id == 59 || id == 112 || id == 104 ? 1 : id == 56 ? 2 : id == 63 ? 2 : 3), $"{SectionRuntime.Encounters} separate encounters along the route");
                Expect(airs >= 6, $"left the ground {airs} times (jumps, drops, climbs)");
                Expect(maxZ < 0.6f, $"stayed on the gameplay plane (drift {maxZ:0.00} m)");
                if (id >= 9 && MissionOf(id) > 0)
                {
                    var mission = MissionOf(id);
                    Expect(Session.StoryUnlocked == Mathf.Min(mission + 1, Session.Story.Length) && Session.Stars(mission) > 0,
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
                if (id == 16 || id == 25 || id == 30 || id == 32 || id == 40 || id == 49 || id == 50 || id == 58 || id == 62) Expect(SectionRuntime.PiecesNeeded >= 2 && SectionRuntime.Pieces == SectionRuntime.PiecesNeeded, $"every key piece found ({SectionRuntime.Pieces}/{SectionRuntime.PiecesNeeded})");
                // A fight with its own boss style must really be fought that way: a level built before
                // the style was given to it would otherwise still "complete".
                if (id is 36 or 37 or 39 or 41 or 42 or 73 or 88 or 91 or 92 or 97 or 105 or 107 or 112 or 77)
                    Expect(BossPattern.Moves >= 3, $"the boss fights in his own style ({BossPattern.Moves} moves, {BossPattern.PhaseChanges + 1} phases)");
                if (SectionHints.Shown > 0) Debug.Log($"[SECTIONS] info hints={SectionHints.Shown} last={SectionHints.Last}");
                if (id == 56) Expect(SealStones.SolvedCount == 2, $"both seals solved ({SealStones.SolvedCount}, {SealStones.Mistakes} mistakes)");
                if (id == 62) Expect(Deadline.Saved == 3, $"every burning pen reached in time ({Deadline.Saved}, {Deadline.Missed} too late)");
                if (id == 77) Expect(SectionTrigger.Yields == 2, $"Kurogane breaks off twice before the last exchange ({SectionTrigger.Yields})");
                if (id == 104) Debug.Log($"[SECTIONS] info caught by the fire {SumCaught()} times");
                if (id == 121)
                {
                    Debug.Log($"[SECTIONS] info tactics flanks={SideTactics.Flanks} slips={SideTactics.Slips} orders={SideTactics.Orders} broken={SideTactics.OrdersBroken} vanishes={SideTactics.Vanishes} knives={SideTactics.Knives} came down={SideTactics.Descents} shield blocks={EnemyBrain.ShieldBlocks} arrows returned={Projectile.Returned} caught out={SkillCombat.CounterHits}");
                    Expect(SideTactics.Flanks + SideTactics.Slips >= 2, "assassins slip blows and cross to his back");
                    Expect(SideTactics.Orders + SideTactics.OrdersBroken >= 1, "the commander gives orders");
                    Expect(SideTactics.Vanishes >= 1, "the elite ninja vanishes");
                    Expect(EnemyBrain.ShieldBlocks >= 1, "the shield turns frontal blows");
                }
                if (id == 119)
                {
                    Expect(Hazard.MinWarn >= Hazard.LeastWarning, $"every hazard warns first ({Hazard.MinWarn:0.00} s at the shortest)");
                    Expect(Hazard.Ambushes >= 1, $"ambushes spring ({Hazard.Ambushes})");
                    Expect(SectionRuntime.SecretRooms == 1 && Breakable.Broken >= 1, $"walls break ({Breakable.Broken})");
                    Debug.Log($"[SECTIONS] info hazards hit Renzo {Hazard.Hits} times, enemies {Hazard.FoeHits} times");
                }
                if (id == 78)
                {
                    Expect(Breakable.Broken >= 7, $"the doors, walls, tower, cage and crates break ({Breakable.Broken} broken)");
                    Expect(Breakable.Levers == 1, "the lever lifts the gate");
                    Expect(Breakable.TowersDown == 1, "the tower comes down");
                    Expect(Breakable.Freed == 1, "the prisoner is freed");
                    Expect(Breakable.Secrets == 1, "the hidden room is found");
                    Expect(Breakable.Blasts >= 1, $"powder barrels explode ({Breakable.Blasts}, enemies caught {Breakable.BlastHits})");
                    Expect(SectionRuntime.PiecesNeeded == 3 && SectionRuntime.Pieces == 3, $"cage and supply crates count ({SectionRuntime.Pieces}/{SectionRuntime.PiecesNeeded})");
                    Debug.Log($"[SECTIONS] info vent burns={FireVent.Burns} blast hits={Breakable.BlastHits}");
                    // 2.5D prototype: four scenery bands, none of them in the way.
                    var bands = Object.FindObjectsByType<DepthLayer>(FindObjectsSortMode.None);
                    var props = 0; var solid = 0; var casters = 0; var near = 0;
                    foreach (var b in bands)
                    {
                        props += b.transform.childCount;
                        foreach (var c in b.GetComponentsInChildren<Collider>(true)) if (c.enabled) solid++;
                        foreach (var r in b.GetComponentsInChildren<Renderer>(true))
                        {
                            if (r.shadowCastingMode != UnityEngine.Rendering.ShadowCastingMode.Off) casters++;
                            var z = r.bounds.center.z;
                            if (b.band != DepthLayer.Band.Foreground && z < 3.5f && z > -3f) near++;
                        }
                    }
                    Expect(bands.Length == 4, $"the level has four scenery bands ({bands.Length})");
                    Expect(solid == 0, $"no scenery collides ({solid} colliders on)");
                    Expect(casters == 0, $"scenery casts no shadows ({casters})");
                    Expect(near == 0, $"no background piece sits on the gameplay plane ({near})");
                    Expect(DepthLayer.Hides >= 1, $"tall foreground pieces step aside for Renzo ({DepthLayer.Hides})");
                    Debug.Log($"[SECTIONS] info 2.5D props={props} bands={bands.Length}");
                }
                if (id == 40 || id == 46)
                    Debug.Log($"[SECTIONS] info broken={Breakable.Broken} towers={Breakable.TowersDown} freed={Breakable.Freed} blasts={Breakable.Blasts}/{Breakable.BlastHits}");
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
