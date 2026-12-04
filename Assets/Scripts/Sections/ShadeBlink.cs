using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A foe that is not wholly there: every few seconds it dissolves and
    /// reforms on Renzo's other side, never mid-attack.
    /// </summary>
    public class ShadeBlink : MonoBehaviour
    {
        public EnemyBrain brain;
        public float every = 6f, sMin, sMax;
        private float _t;

        private void Update()
        {
            var motor = SceneRefs.Motor;
            if (brain == null || brain.Dead || motor == null || GameManager.CinematicActive) return;
            _t += Time.deltaTime;
            // Faster once it is badly hurt.
            if (_t < (brain.Hp < brain.maxHp * 0.4f ? every * 0.65f : every) || brain.InWindupOrDash) return;
            _t = 0f;
            var px = motor.transform.position.x;
            var x = Mathf.Clamp(px + (brain.transform.position.x > px ? -3.2f : 3.2f), sMin, sMax);
            var p = brain.transform.position;
            brain.transform.position = new Vector3(x, p.y, p.z);
            SceneRefs.Rig?.Shake(2f, 0.2f);
        }
    }
}
