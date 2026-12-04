using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Keeps one enemy on the section's rail and within the stretch it was set
    /// to guard, so a perched archer stays on his roof and a guard holds his
    /// passage. An enemy that ends up below the world (knocked into a pit) dies.
    /// </summary>
    public class SectionBound : MonoBehaviour
    {
        public SectionRail rail;
        public float sMin, sMax = 9999f, killY = -8f;
        private EnemyBrain _brain;

        private void Awake() => _brain = GetComponent<EnemyBrain>();

        private void LateUpdate()
        {
            if (rail == null) return;
            var p = transform.position;
            var on = rail.PointAt(Mathf.Clamp(rail.Project(p), sMin, sMax));
            var q = new Vector3(on.x, p.y, on.z);
            if ((q - p).sqrMagnitude > 1e-6f) transform.position = q;
            if (p.y < killY && _brain != null && !_brain.Dead)
                _brain.TakeHit(99999f, p + Vector3.up, false, 1f);
        }
    }
}
