using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A ledge that can be walked under and jumped up through: it is solid only
    /// while Renzo's feet are at or above its top.
    /// </summary>
    public class OneWayPlatform : MonoBehaviour
    {
        public Collider solid;
        public float top;

        private void FixedUpdate() => Apply();
        private void Update() => Apply();

        private void Apply()
        {
            var motor = Core.SceneRefs.Motor;
            if (motor == null || solid == null) return;
            var on = motor.transform.position.y >= top - 0.2f;
            if (solid.enabled != on) solid.enabled = on;
        }
    }
}
