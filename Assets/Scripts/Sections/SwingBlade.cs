using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A pendulum blade. It swings in the plane of the rail on a fixed period,
    /// so it can be read and timed: it is dangerous only through the middle of
    /// the swing, where it is fast, and nearly harmless at the ends, where it
    /// stops. Attach to the swinging arm; the arm hangs below its own origin.
    /// </summary>
    public class SwingBlade : MonoBehaviour
    {
        public float period = 3.4f, amplitude = 58f, phase, length = 3.4f, damage = 14f, thickness = 0.55f;

        private float _hitCooldown;

        private void Update()
        {
            var w = Mathf.PI * 2f / period;
            var t = Time.time * w + phase;
            transform.localRotation = Quaternion.Euler(0f, 0f, amplitude * Mathf.Sin(t));

            _hitCooldown -= Time.deltaTime;
            if (_hitCooldown > 0f) return;
            // Angular speed as a fraction of its best: only the fast middle hurts.
            if (Mathf.Abs(Mathf.Cos(t)) < 0.7f) return;
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var body = motor.transform.position + Vector3.up * 0.9f;
            var a = transform.position;
            var b = a - transform.up * length;
            if (DistanceToSegment(body, a, b) > thickness + 0.35f) return;
            var hp = motor.GetComponent<Health>();
            if (hp == null || hp.Dead) return;
            hp.Damage(damage * SectionRuntime.TrapScale, a);
            hp.InvulnerableTimer = 1f;
            _hitCooldown = 1f;
        }

        private static float DistanceToSegment(Vector3 p, Vector3 a, Vector3 b)
        {
            var ab = b - a;
            var k = Mathf.Clamp01(Vector3.Dot(p - a, ab) / Mathf.Max(1e-4f, ab.sqrMagnitude));
            return Vector3.Distance(p, a + ab * k);
        }
    }
}
