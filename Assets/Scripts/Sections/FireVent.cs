using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A vent of fire across the road on a fixed cycle: a short flicker warns,
    /// then it burns whoever stands in it, player or foe. No colliders or
    /// physics: a distance test against the player and the active enemies.
    /// </summary>
    public class FireVent : MonoBehaviour
    {
        public static int Burns;
        public GameObject[] flames;
        public float width = 1.6f, height = 2.2f, on = 1.6f, off = 2.2f, warn = 0.6f, phase, damage = 9f;
        private float _tick;
        private bool _lit;

        private void Update()
        {
            var t = Mathf.Repeat(Time.time + phase, on + off);
            var burning = t >= off;
            var warning = !burning && t >= off - warn;
            var size = burning ? 1f : warning ? 0.25f + Mathf.PingPong(Time.time * 6f, 0.15f) : 0f;
            foreach (var f in flames)
            {
                if (f == null) continue;
                f.SetActive(size > 0f);
                f.transform.localScale = new Vector3(1f, size, 1f);
            }
            if (burning && !_lit) Sfx3D.Whoosh(transform.position + Vector3.up, true);
            _lit = burning;
            if (!burning || Time.time < _tick) return;
            _tick = Time.time + 0.4f;
            var x = transform.position.x; var y = transform.position.y;
            var motor = SceneRefs.Motor;
            if (motor != null && Inside(motor.transform.position, x, y))
            {
                motor.GetComponent<Health>()?.Damage(damage, transform.position);
                Burns++;
            }
            foreach (var e in EnemyBrain.Active)
                if (e != null && !e.Dead && Inside(e.transform.position, x, y))
                    e.TakeHit(damage, transform.position);
        }

        private bool Inside(Vector3 p, float x, float y) => Mathf.Abs(p.x - x) < width * 0.5f && p.y > y - 0.3f && p.y < y + height;
    }
}
