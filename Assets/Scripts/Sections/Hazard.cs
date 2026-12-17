using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// What every hazard shares. Each one warns before it hurts, can be answered by moving or
    /// jumping, and does not care whose side you are on: an enemy lured under it is hit too.
    /// </summary>
    public static class Hazard
    {
        /// <summary>No hazard may give less notice than this.</summary>
        public const float LeastWarning = 0.8f;

        // ---- for the checks
        public static int Hits, FoeHits, Ambushes;
        public static float MinWarn = 99f;
        public static void ResetCounters() { Hits = FoeHits = Ambushes = 0; MinWarn = 99f; }

        public static void Warned(float seconds) => MinWarn = Mathf.Min(MinWarn, seconds);

        /// <summary>Hurts Renzo, with a moment of grace so one mistake is one hit.</summary>
        public static bool Strike(float damage, Vector3 from)
        {
            var motor = SceneRefs.Motor;
            if (motor == null || motor.Invulnerable) return false;
            var hp = motor.GetComponent<Health>();
            if (hp == null || hp.Dead || hp.InvulnerableTimer > 0f) return false;
            hp.Damage(damage * SectionRuntime.TrapScale, from);
            hp.InvulnerableTimer = 1f;
            Hits++;
            return true;
        }

        /// <summary>Hurts every enemy within reach of a spot on the road. Bosses shrug it off.</summary>
        public static void StrikeFoes(float x, float y, float reach, float damage)
        {
            for (var i = EnemyBrain.Active.Count - 1; i >= 0; i--)
            {
                var e = EnemyBrain.Active[i];
                if (e == null || e.Dead || e.IsBossTarget) continue;
                var p = e.transform.position;
                if (Mathf.Abs(p.x - x) > reach || Mathf.Abs(p.y - y) > 1.8f) continue;
                e.TakeHit(damage, new Vector3(x, p.y, p.z), true);
                FoeHits++;
            }
        }
    }
}
