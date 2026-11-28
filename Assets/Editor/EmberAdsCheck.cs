using System;
using System.Collections;
using System.Collections.Generic;
using Emberline.Core;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Emberline.EditorTools
{
    /// <summary>
    /// Ad monetisation checks. First the rules (cooldowns, caps, clock changes,
    /// callbacks, pacing, unit IDs), then in play mode the real manager with the
    /// editor's simulated ad: wallet offer, gameplay refusal, revive and the
    /// one-time victory/march doubling. Exits 0 on pass in batch mode. Editor
    /// PlayerPrefs touched by the run are restored.
    /// </summary>
    public static class EmberAdsCheck
    {
        private const string Armed = "emberline.adscheck.armed";
        private static int _failed;

        private class MemoryStore : IAdStore
        {
            private readonly Dictionary<string, long> _values = new();
            public long Get(string key) => _values.TryGetValue(key, out var v) ? v : 0;
            public void Set(string key, long value) => _values[key] = value;
            public void Save() { }
        }

        private static void Expect(bool ok, string what)
        {
            if (!ok) _failed++;
            Debug.Log($"[ADSCHECK] {(ok ? "ok  " : "FAIL")} {what}");
        }

        [MenuItem("Emberline/Check Ads")]
        public static void Run()
        {
            _failed = 0;
            Ledger();
            Sessions();
            Pacing();
            Units();
            if (_failed > 0) { Finish(1, $"{_failed} rule check(s) failed"); return; }
            EditorSceneManager.OpenScene("Assets/Scenes/Rooftop.unity");
            SessionState.SetBool(Armed, true);
            EditorApplication.EnterPlaymode();
        }

        private static void Ledger()
        {
            var now = new DateTime(2026, 6, 10, 12, 0, 0, DateTimeKind.Utc);
            var store = new MemoryStore();
            AdLedger Make() => new(store, () => now, () => now);
            var ledger = Make();

            Expect(ledger.Check("a", 1800, 2).Available, "fresh offer is available");
            ledger.Record("a");
            Expect(ledger.Check("a", 1800, 2).SecondsLeft == 1800, "cooldown starts on claim");
            Expect(Make().Check("a", 1800, 2).SecondsLeft == 1800, "cooldown survives a restart");
            now = now.AddSeconds(1799);
            Expect(!ledger.Check("a", 1800, 2).Available, "still cooling at 1799 s");
            now = now.AddSeconds(1);
            Expect(ledger.Check("a", 1800, 2).Available, "available when cooldown ends");
            ledger.Record("a");
            now = now.AddHours(2);
            Expect(ledger.Check("a", 1800, 2).CapReached, "daily cap holds");
            now = now.AddDays(1);
            Expect(ledger.Check("a", 1800, 2).Available, "cap resets next day");

            ledger.Record("b");
            now = now.AddDays(-1);
            var back = ledger.Check("b", 0, 1);
            Expect(back.CapReached, "clock turned back a day does not refill the cap");
            ledger.Record("c");
            now = now.AddHours(-3);
            Expect(ledger.Check("c", 3600, 0).SecondsLeft == 3600, "small rollback: wait is at most one cooldown");
            now = now.AddDays(30);
            ledger.Record("d");
            now = now.AddDays(-30);
            Expect(ledger.Check("d", 3600, 1).SecondsLeft == 3600, "far-future claim rebases to one cooldown");
            Expect(ledger.Check("d", 3600, 1).CapReached, "rebase keeps the day's count");
            now = now.AddDays(1);
            Expect(ledger.Check("d", 3600, 1).Available, "rebased offer returns next day");
        }

        private static void Sessions()
        {
            var results = new List<bool>();
            AdShowSession Make() => new(results.Add);

            var s = Make(); s.Earn(); s.Earn(); s.Close(); s.Close(); s.Earn(); s.Settle();
            Expect(results.Count == 1 && results[0], "duplicate callbacks grant once");
            results.Clear(); s = Make(); s.Close();
            Expect(results.Count == 0, "close without reward waits for the grace period");
            s.Settle(); s.Earn(); s.Close();
            Expect(results.Count == 1 && !results[0], "closed early pays nothing, even if a reward arrives late");
            results.Clear(); s = Make(); s.Close(); s.Earn();
            Expect(results.Count == 1 && results[0], "reward just after close still pays");
            results.Clear(); s = Make(); s.Opened = true;
            Expect(results.Count == 0, "opening an ad pays nothing");
            results.Clear(); s = Make(); s.Settle();
            Expect(results.Count == 1 && !results[0], "show failure pays nothing");
        }

        private static void Pacing()
        {
            var p = new InterstitialPacer();
            p.MissionCompleted(); p.MissionCompleted();
            Expect(!p.Due(1000, 3, 180, 6), "no interstitial before the third mission");
            p.MissionCompleted();
            Expect(p.Due(1000, 3, 180, 6), "due on the third mission");
            p.FullScreenEnded(900);
            Expect(!p.Due(1000, 3, 180, 6), "not within 180 s of any full-screen ad");
            Expect(p.Due(1080, 3, 180, 6), "due again after 180 s");
            p.Shown();
            Expect(!p.Due(9999, 3, 180, 6), "never two in a row");
            for (var i = 0; i < 3; i++) p.MissionCompleted();
            Expect(!p.Due(9999, 3, 180, 1), "session cap holds");
        }

        private static void Units()
        {
            var s = ScriptableObject.CreateInstance<MonetizationSettings>();
            foreach (AdPlacement p in Enum.GetValues(typeof(AdPlacement)))
            {
                Expect(s.UnitId(p, true, false).StartsWith("ca-app-pub-3940256099942544/"), $"test build uses a test unit: {p}");
                var live = s.UnitId(p, false, false);
                Expect(!live.StartsWith("ca-app-pub-3940256099942544"), $"release never uses a test unit: {p}");
            }
            Expect(s.UnitId(AdPlacement.Revive, false, false) == "ca-app-pub-2773109772362951/8814201034",
                "release revive keeps its shipped unit");
            s.freeCoins.androidUnitId = MonetizationSettings.TestUnit(AdFormat.Rewarded, false);
            Expect(s.UnitId(AdPlacement.FreeCoins, false, false) == "", "a test ID pasted into production is refused");
            var asset = Resources.Load<MonetizationSettings>("MonetizationSettings");
            Expect(asset != null, "settings asset exists in Resources");
        }

        // ------------------------------------------------------------ play mode

        [InitializeOnLoadMethod]
        private static void AfterReload()
        {
            if (!SessionState.GetBool(Armed, false)) return;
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
            new GameObject("AdsCheck").AddComponent<Driver>();
        }

        private static void Finish(int code, string why)
        {
            SessionState.EraseBool(Armed);
            Debug.Log($"[ADSCHECK] {(code == 0 ? "PASS" : "FAIL")} — {why}");
            if (Application.isBatchMode) EditorApplication.Exit(code);
            else if (EditorApplication.isPlaying) EditorApplication.ExitPlaymode();
        }

        private class Driver : MonoBehaviour
        {
            private IEnumerator Start()
            {
                DontDestroyOnLoad(gameObject);
                _failed = 0;
                var ads = MonetizationManager.Instance;
                var ryoBefore = PlayerPrefs.GetInt("ryo", 0);
                var totalBefore = PlayerPrefs.GetInt("ryo_total", 0);
                var shardsBefore = SkillTree.Shards;
                const string daily = "ad_DailyBonus";
                var keys = new[] { daily + "_last", daily + "_day", daily + "_count" };
                var saved = Array.ConvertAll(keys, k => PlayerPrefs.GetString(k, "0"));
                foreach (var k in keys) PlayerPrefs.DeleteKey(k);

                GameManager gm = null;
                var launched = false;
                var menuChecked = false;
                var wait = Time.realtimeSinceStartup + 60f;
                while (Time.realtimeSinceStartup < wait)
                {
                    gm = SceneRefs.Game;
                    if (gm != null && gm.State == GameManager.Phase.Menu && !launched
                        && Story.IntroVideo.Active == null)
                    {
                        if (!menuChecked)
                        {
                            menuChecked = true;
                            var start = Wallet.Ryo;
                            int paid = 0, refused = 0;
                            ads.ShowRyoOffer(AdPlacement.DailyBonus, a => paid += a, () => refused++);
                            ads.ShowRyoOffer(AdPlacement.DailyBonus, a => paid += a, () => refused++);
                            Expect(paid == 100 && refused == 1 && Wallet.Ryo == start + 100,
                                $"daily bonus pays once (paid={paid} refused={refused})");
                        }
                        launched = true;
                        gm.LaunchDuel(0);
                    }
                    if (gm != null && gm.State == GameManager.Phase.Intro) gm.BeginMission();
                    if (gm != null && gm.State == GameManager.Phase.Playing && gm.PlayerHealth != null) break;
                    yield return null;
                }

                if (gm == null || gm.State != GameManager.Phase.Playing) Expect(false, "duel started");
                else
                {
                    bool shown = false, refused = false;
                    ads.ShowRewardedAd(AdPlacement.Revive, () => shown = true, () => refused = true);
                    Expect(refused && !shown, "no ad during gameplay");
                    Expect(!gm.CanDoubleVictory, "no doubling during gameplay");

                    var motor = gm.PlayerT.GetComponent<Player.PlayerLocomotion>();
                    var top = 0f;
                    IEnumerator Run()
                    {
                        top = 0f;
                        for (var until = Time.realtimeSinceStartup + 2f; Time.realtimeSinceStartup < until;)
                        {
                            gm.PlayerHealth.InvulnerableTimer = 1f;   // no hits while measuring
                            EmberInput.Scripted = new Vector2(0f, Mathf.Sin(Time.realtimeSinceStartup * 3f) > 0f ? 1f : -1f);
                            yield return null;
                            top = Mathf.Max(top, motor.PlanarSpeed);
                        }
                        EmberInput.Scripted = null;
                    }
                    // The boss intro starts a moment into the duel: wait for three quiet seconds.
                    for (var quiet = Time.realtimeSinceStartup; Time.realtimeSinceStartup - quiet < 3f;)
                    {
                        gm.PlayerHealth.InvulnerableTimer = 1f;
                        if (GameManager.CinematicActive) quiet = Time.realtimeSinceStartup;
                        yield return null;
                    }
                    yield return Run();
                    var before = top;
                    EmberInput.SetCrouchHeld(true);
                    yield return new WaitForSecondsRealtime(0.6f);
                    Expect(motor.Crouched, "crouch button crouches");
                    EmberInput.SetCrouchHeld(false);
                    yield return new WaitForSecondsRealtime(0.6f);
                    Expect(!motor.Crouched, "releasing crouch stands Renzo up");

                    // Die the way a player does: thumb on the stick, crouch held.
                    // Neither release reaches the game once the HUD is gone.
                    var hud = FindFirstObjectByType<UI.EmberHud>();
                    var finger = typeof(UI.EmberHud).GetField("_stickFinger",
                        System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Instance);

                    for (var death = 1; death <= 5; death++)
                    {
                        finger.SetValue(hud, 1);
                        EmberInput.SetCrouchHeld(true);
                        yield return new WaitForSecondsRealtime(0.4f);
                        var hp = gm.PlayerHealth;
                        hp.InvulnerableTimer = 0f;
                        hp.Damage(hp.MaxHp * 10f, gm.PlayerT.position + Vector3.forward);
                        yield return new WaitForSecondsRealtime(1.2f);
                        Expect(gm.State == GameManager.Phase.Lost, $"death {death} ends the fight");
                        if (death == 5) break;
                        var wind = gm.NextWind;
                        Expect(gm.CanRevive, $"{wind} offered after death {death}");
                        ads.ShowRewardedAd(AdPlacement.Revive, () => gm.RevivePlayer(0.5f));
                        yield return new WaitForSecondsRealtime(1f);
                        Expect(gm.State == GameManager.Phase.Playing && !hp.Dead && Time.timeScale > 0f,
                            $"{wind} resumes the fight (state={gm.State} timeScale={Time.timeScale})");
                        Expect((int)finger.GetValue(hud) < 0, $"stick released after {wind}");
                        Expect(!EmberInput.CrouchHeld, $"crouch released after {wind}");
                        yield return Run();
                        Expect(top > before * 0.9f,
                            $"runs at normal speed after {wind} (before={before:F2} after={top:F2} gait={motor.Gait} crouched={motor.Crouched} busy={motor.Busy})");
                    }
                    Expect(!gm.CanRevive && gm.RevivesUsed == 4, "no revive after the fifth wind");
                }

                Endless.RunStats.Begin();
                Endless.RunStats.EarnRyo(50);
                Endless.RunStats.DoubleSpoils();
                Endless.RunStats.DoubleSpoils();
                Expect(Endless.RunStats.RyoEarned == 100, "march spoils double once");
                int runs = Endless.RunStats.TotalRuns, kills = Endless.RunStats.TotalKills;
                Endless.RunStats.OnKill();
                Endless.RunStats.Commit();
                Endless.RunStats.OnKill();      // after a revive, then dying again
                Endless.RunStats.Commit();
                Expect(Endless.RunStats.TotalRuns == runs + 1 && Endless.RunStats.TotalKills == kills + 2,
                    "a revived run is recorded once");
                PlayerPrefs.SetInt("run_count", runs);
                PlayerPrefs.SetInt("run_total_kills", kills);
                Endless.RunStats.EarnRyo(30);   // earned after a revive
                Expect(Endless.RunStats.RyoToDouble == 30, "only new spoils can be doubled again");

                PlayerPrefs.SetInt("ryo", ryoBefore);
                PlayerPrefs.SetInt("ryo_total", totalBefore);
                SkillTree.Shards = shardsBefore;
                for (var i = 0; i < keys.Length; i++) PlayerPrefs.SetString(keys[i], saved[i]);
                PlayerPrefs.Save();
                Finish(_failed == 0 ? 0 : 1, _failed == 0 ? "all checks passed" : $"{_failed} failed");
            }
        }
    }
}
