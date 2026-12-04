using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A platform that shuttles between two points and carries Renzo with it.
    /// A character controller does not inherit what it stands on, so the
    /// platform moves him by the same step when he is on top. It eases at both
    /// ends and waits there, which is when a jump on or off is fair.
    /// </summary>
    public class MovingPlatform : MonoBehaviour
    {
        public Vector3 a, b;
        public float travelSeconds = 3.2f, waitSeconds = 1.4f, phase;
        public Collider top;

        private Vector3 _last;

        private void Start() { transform.position = a; _last = a; }

        private void Update()
        {
            var cycle = travelSeconds * 2f + waitSeconds * 2f;
            var t = (Time.time + phase) % cycle;
            float k;
            if (t < waitSeconds) k = 0f;
            else if (t < waitSeconds + travelSeconds) k = Mathf.SmoothStep(0f, 1f, (t - waitSeconds) / travelSeconds);
            else if (t < waitSeconds * 2f + travelSeconds) k = 1f;
            else k = 1f - Mathf.SmoothStep(0f, 1f, (t - waitSeconds * 2f - travelSeconds) / travelSeconds);
            var next = Vector3.Lerp(a, b, k);
            var step = next - _last;
            var motor = SceneRefs.Motor;
            if (motor != null && motor.Grounded && top != null && Carries(motor.transform.position))
            {
                var cc = motor.GetComponent<CharacterController>();
                if (cc != null && cc.enabled) cc.Move(step);
            }
            transform.position = next;
            _last = next;
        }

        private bool Carries(Vector3 p)
        {
            var bd = top.bounds;
            return p.x > bd.min.x && p.x < bd.max.x && Mathf.Abs(p.z - bd.center.z) < bd.extents.z + 0.5f
                   && p.y > bd.max.y - 0.3f && p.y < bd.max.y + 0.7f;
        }
    }
}
