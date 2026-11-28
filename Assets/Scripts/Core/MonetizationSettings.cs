using System;
using UnityEngine;

namespace Emberline.Core
{
    public enum AdPlacement
    {
        Revive, DoubleVictory, DoubleMarch, DailyBonus, TreasureChest, FreeCoins,
        ForgeSupplies, MissionTransition, MenuBanner
    }

    public enum AdFormat { Rewarded, Interstitial, Banner }

    /// <summary>
    /// Every ad placement in one asset: Assets/Resources/MonetizationSettings.
    /// Unit IDs here are the production ones; the editor and development builds
    /// always use Google's test units instead. A release build with an empty ID
    /// simply does not offer that placement.
    /// </summary>
    public class MonetizationSettings : ScriptableObject
    {
        /// <summary>The rewarded unit that shipped before placements were split.</summary>
        private const string ExistingRewardedUnit = "ca-app-pub-2773109772362951/8814201034";
        private const string TestPublisher = "ca-app-pub-3940256099942544/";

        [Serializable]
        public class Placement
        {
            public bool enabled = true;
            public string androidUnitId = "";
            public string iosUnitId = "";
            [Tooltip("Seconds between uses. 0 = none.")] public int cooldownSeconds;
            [Tooltip("Uses per calendar day. 0 = unlimited.")] public int dailyCap;
            [Tooltip("Ryo paid by wallet and forge offers.")] public int ryoMin;
            public int ryoMax;
        }

        [Header("Rewarded")]
        public Placement revive = new() { androidUnitId = ExistingRewardedUnit };
        public Placement doubleVictory = new() { androidUnitId = ExistingRewardedUnit };
        public Placement doubleMarch = new() { androidUnitId = ExistingRewardedUnit };
        public Placement dailyBonus = new() { dailyCap = 1, ryoMin = 100, ryoMax = 100 };
        public Placement treasureChest = new() { cooldownSeconds = 4 * 3600, dailyCap = 2, ryoMin = 60, ryoMax = 120 };
        public Placement freeCoins = new() { cooldownSeconds = 30 * 60, dailyCap = 4, ryoMin = 40, ryoMax = 40 };
        public Placement forgeSupplies = new() { cooldownSeconds = 3600, dailyCap = 2, ryoMin = 80, ryoMax = 80 };

        [Header("Interstitial: cooldown counts from any full-screen ad")]
        public Placement missionTransition = new() { cooldownSeconds = 60, dailyCap = 20 };
        [Min(1)] public int missionsPerInterstitial = 1;
        [Min(1)] public int interstitialsPerSession = 10;
        [Tooltip("Story victories before this mission number never show one.")]
        [Min(1)] public int firstStoryMissionWithAd = 1;

        [Header("Revives per fight (each one is a rewarded ad)")]
        [Min(0)] public int revivesPerFight = 4;

        [Header("Banner (main menu only)")]
        public Placement menuBanner = new();

        public static MonetizationSettings Load()
        {
            var asset = Resources.Load<MonetizationSettings>("MonetizationSettings");
            return asset != null ? asset : CreateInstance<MonetizationSettings>();
        }

        public Placement Get(AdPlacement p) => p switch
        {
            AdPlacement.Revive => revive,
            AdPlacement.DoubleVictory => doubleVictory,
            AdPlacement.DoubleMarch => doubleMarch,
            AdPlacement.DailyBonus => dailyBonus,
            AdPlacement.TreasureChest => treasureChest,
            AdPlacement.FreeCoins => freeCoins,
            AdPlacement.ForgeSupplies => forgeSupplies,
            AdPlacement.MissionTransition => missionTransition,
            _ => menuBanner,
        };

        public static AdFormat Format(AdPlacement p) => p switch
        {
            AdPlacement.MissionTransition => AdFormat.Interstitial,
            AdPlacement.MenuBanner => AdFormat.Banner,
            _ => AdFormat.Rewarded,
        };

        /// <summary>Google's published demo units; they never earn and are safe to tap.</summary>
        public static string TestUnit(AdFormat format, bool ios) => TestPublisher + format switch
        {
            AdFormat.Interstitial => ios ? "4411468910" : "1033173712",
            AdFormat.Banner => ios ? "2934735716" : "6300978111",
            _ => ios ? "1712485313" : "5224354917",
        };

        /// <summary>The unit to request, or "" when this build must not request one.</summary>
        public string UnitId(AdPlacement p, bool testBuild, bool ios)
        {
            if (testBuild) return TestUnit(Format(p), ios);
            var c = Get(p);
            var id = (ios ? c.iosUnitId : c.androidUnitId)?.Trim();
            return string.IsNullOrEmpty(id) || id.StartsWith(TestPublisher) ? "" : id;
        }
    }
}
