using UnityEngine;

namespace Emberline.Enemies
{
    /// <summary>
    /// The skill-based fight: one switch, its few numbers and each enemy's attack strings.
    /// Off, combat is exactly what it was. On, the marks over an enemy's head are a promise:
    /// white can be blocked or dodged, red can only be dodged, and the flash is the moment to act.
    /// </summary>
    public static class SkillCombat
    {
        public static bool On;

        /// <summary>A dodge started this close to the blow is perfect; an earlier one only avoids it.</summary>
        public const float PerfectDodge = 0.2f;
        /// <summary>A block raised this close to the blow is a parry.</summary>
        public const float PerfectBlock = 0.2f;
        /// <summary>The mark flashes this long before the blow: pressing on the flash is perfect.</summary>
        public const float Flash = 0.18f;
        /// <summary>What gets through an ordinary block, and how many of them the guard stands.</summary>
        public const float Chip = 0.2f;
        public const int GuardStands = 4;
        /// <summary>A light hit on an enemy who is on guard glances; on an open one it lands in full.</summary>
        public const float Glance = 0.45f;
        /// <summary>Being caught mid-swing.</summary>
        public const float CounterHit = 1.25f;
        /// <summary>How long a parried enemy, and one who finished his string, stays open.</summary>
        public const float ParryOpen = 1.2f, StringOpen = 1.15f;

        // ---- counters, for the checks
        public static int Strings, Beats, Armoured, Reversals, PerfectDodges, PlainDodges, PerfectBlocks, Blocks, GuardsBroken, CounterHits;
        public static float MinTell = 99f;

        public static void ResetCounters()
        {
            Strings = Beats = Armoured = Reversals = PerfectDodges = PlainDodges = PerfectBlocks = Blocks = GuardsBroken = CounterHits = 0;
            MinTell = 99f;
        }

        /// <summary>No guard stops these.</summary>
        public static bool Red(AttackKind k) =>
            k is AttackKind.GuardBreak or AttackKind.HeavySlam or AttackKind.SpinCleave;

        private static AttackDefinition Beat(AttackKind kind, AttackCategory cat, float windup, float damage, float reach = 2.6f) => new()
        {
            id = "string", kind = kind, category = cat, windupOverride = windup, damageMultiplier = damage,
            maxRange = reach, cooldown = 1.4f, tracking = 1f,
        };

        public static readonly AttackDefinition Lunge = new() { id = "lunge_end", kind = AttackKind.DashStrike };
        private static AttackDefinition Cut(float t = 0.42f) => Beat(AttackKind.Slash, AttackCategory.Quick, t, 0.6f);
        private static AttackDefinition Held() => Beat(AttackKind.Slash, AttackCategory.Delayed, 0.9f, 0.9f);
        private static AttackDefinition Wide() => Beat(AttackKind.Sweep, AttackCategory.Sweep, 0.6f, 0.8f, 2.9f);
        private static AttackDefinition Stab(float t = 0.45f) => Beat(AttackKind.Thrust, AttackCategory.Thrust, t, 0.7f, 4f);
        private static AttackDefinition Kick() => Beat(AttackKind.GuardBreak, AttackCategory.GuardBreak, 0.75f, 0.8f);
        private static AttackDefinition Slam() => Beat(AttackKind.HeavySlam, AttackCategory.Heavy, 0.9f, 0.9f, 3.4f);

        // What follows the opening blow. Each kind has its own habits, few enough to learn.
        private static readonly AttackDefinition[][] Bandit = { new[] { Cut() }, new[] { Held() } };
        private static readonly AttackDefinition[][] Pike = { new[] { Stab() }, new[] { Stab(), Wide() } };
        private static readonly AttackDefinition[][] Axe = { new[] { Slam() }, new[] { Wide(), Slam() } };
        private static readonly AttackDefinition[][] Knife = { new[] { Cut(0.38f), Cut(0.38f) }, new[] { Beat(AttackKind.RetreatSlash, AttackCategory.RetreatAttack, 0.45f, 0.7f) } };
        private static readonly AttackDefinition[][] Blade = { new[] { Cut(), Cut(0.38f) }, new[] { Cut(), Kick() }, new[] { Held() } };
        private static readonly AttackDefinition[][] Elite = { new[] { Cut(), Wide(), Kick() }, new[] { Stab(), Slam() } };

        private static readonly AttackDefinition[][] Heavy = { new[] { Held() }, new[] { Wide(), Slam() }, new[] { Held(), Kick() } };

        private static AttackDefinition[][] Of(EnemyKind k) => k switch
        {
            EnemyKind.Bandit => Bandit,
            EnemyKind.PikeGuard => Pike,
            EnemyKind.RaiderAxe => Axe,
            EnemyKind.Assassin or EnemyKind.RogueNinja => Knife,
            EnemyKind.Samurai => Blade,
            EnemyKind.EliteWarrior => Elite,
            _ => null,
        };

        /// <summary>The rest of the string after an opening blow, or null when he strikes only once.</summary>
        public static AttackDefinition[] Follow(EnemyKind kind, AttackDefinition opener, bool heavy = false)
        {
            var all = heavy ? Heavy : Of(kind);
            if (all == null || opener == null || Red(opener.kind)) return null;
            if (opener.kind is not (AttackKind.DashStrike or AttackKind.Slash or AttackKind.Sweep or AttackKind.Thrust or AttackKind.Flurry)) return null;
            return Random.value < 0.25f ? null : all[Random.Range(0, all.Length)];
        }
    }
}
