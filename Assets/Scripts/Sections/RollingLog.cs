using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A log let go down the road, over and over. It rocks on its stop with a puff of dust for a
    /// full second, then rolls at a steady pace: jump it. It knocks down enemies in its way too.
    /// </summary>
    public class RollingLog : MonoBehaviour
    {
        public Transform log;
        [Tooltip("How far it rolls, towards lower x.")]
        public float distance = 18f;
        public float speed = 6.5f, warn = 1.1f, rest = 2.2f, radius = 0.55f, damage = 12f, phase;

        private bool _warned, _struck;
        private float _foeT;

        /// <summary>Where it is now, or null while it waits. The test bot reads this as a player reads the screen.</summary>
        public float? RollingX { get; private set; }

        private void Update()
        {
            var run = distance / speed;
            var t = Mathf.Repeat(Time.time + phase, warn + run + rest);
            var home = transform.position + Vector3.up * radius;
            if (t < warn)
            {
                RollingX = null; _struck = false;
                log.gameObject.SetActive(true);
                log.position = home + Vector3.right * (Mathf.Sin(t * 28f) * 0.07f);
                if (!_warned)
                {
                    _warned = true;
                    Hazard.Warned(warn);
                    if (Near()) { UI.FxPools.Puff(transform.position, new Color(0.45f, 0.38f, 0.3f), 10); Sfx3D.Creak(home, 0.8f); }
                }
                return;
            }
            _warned = false;
            t -= warn;
            if (t >= run) { RollingX = null; log.gameObject.SetActive(false); return; }
            var x = transform.position.x - t * speed;
            RollingX = x;
            log.position = new Vector3(x, home.y, home.z);
            log.rotation = Quaternion.Euler(90f, 0f, 0f) * Quaternion.Euler(0f, t * speed / radius * Mathf.Rad2Deg, 0f);
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var p = motor.transform.position;
            if (!_struck && Mathf.Abs(p.x - x) < radius + 0.25f && p.y < transform.position.y + radius * 1.5f && p.y > transform.position.y - 1f)
                _struck = Hazard.Strike(damage, log.position);
            if (Time.time > _foeT) { _foeT = Time.time + 0.35f; Hazard.StrikeFoes(x, transform.position.y, radius + 0.4f, 14f); }
        }

        private bool Near() => SceneRefs.Motor != null && Mathf.Abs(SceneRefs.Motor.transform.position.x - transform.position.x) < 25f;
    }
}
