using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// The line a side-scrolling section is played along: a flat polyline in the
    /// ground plane. Progress is distance along it, Renzo is held to it, and the
    /// camera stands off to one side of it. Straight rails are the norm; a bend
    /// is a corner in the polyline and the camera turns through it smoothly.
    /// </summary>
    public class SectionRail : MonoBehaviour
    {
        public Vector3[] points = { Vector3.zero, new Vector3(10f, 0f, 0f) };

        [Header("Camera")]
        public float cameraDistance = 11f;
        public float cameraHeight = 1.9f;
        [Tooltip("How far ahead of Renzo the frame leans, in metres.")]
        public float lead = 2.6f;
        public float fov = 42f;
        [Tooltip("Renzo may move this far along the rail before the camera follows.")]
        public float deadZone = 1.1f;
        [Tooltip("The camera never frames closer than this to either end of the level.")]
        public float endMargin = 6f;

        /// <summary>Nearest segment to p, measured in the ground plane.</summary>
        private void Nearest(Vector3 p, out Vector3 a, out Vector3 b, out float t, out float before)
        {
            a = points[0]; b = points[points.Length > 1 ? 1 : 0]; t = 0f; before = 0f;
            var best = float.MaxValue;
            var run = 0f;
            for (var i = 0; i < points.Length - 1; i++)
            {
                var sa = Flat(points[i]); var sb = Flat(points[i + 1]);
                var ab = sb - sa;
                var len = ab.magnitude;
                var k = len < 1e-4f ? 0f : Mathf.Clamp01(Vector3.Dot(Flat(p) - sa, ab) / (len * len));
                var d = (sa + ab * k - Flat(p)).sqrMagnitude;
                if (d < best) { best = d; a = sa; b = sb; t = k; before = run; }
                run += len;
            }
        }

        private static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

        public Vector3 Tangent(Vector3 p)
        {
            Nearest(p, out var a, out var b, out _, out _);
            var t = b - a;
            return t.sqrMagnitude < 1e-6f ? Vector3.right : t.normalized;
        }

        /// <summary>Distance along the rail of the point nearest p.</summary>
        public float Project(Vector3 p)
        {
            Nearest(p, out var a, out var b, out var t, out var before);
            return before + (b - a).magnitude * t;
        }

        /// <summary>The rail's point (ground plane) at distance s.</summary>
        public Vector3 PointAt(float s)
        {
            var run = 0f;
            for (var i = 0; i < points.Length - 1; i++)
            {
                var a = Flat(points[i]); var b = Flat(points[i + 1]);
                var len = (b - a).magnitude;
                if (s <= run + len || i == points.Length - 2)
                    return Vector3.Lerp(a, b, len < 1e-4f ? 0f : Mathf.Clamp01((s - run) / len));
                run += len;
            }
            return Flat(points[0]);
        }

        public float Length
        {
            get
            {
                var n = 0f;
                for (var i = 0; i < points.Length - 1; i++) n += (Flat(points[i + 1]) - Flat(points[i])).magnitude;
                return n;
            }
        }

        /// <summary>The flat step that puts p back on the rail; zero when it is on it.</summary>
        public Vector3 Correction(Vector3 p)
        {
            Nearest(p, out var a, out var b, out var t, out _);
            var on = Vector3.Lerp(a, b, t);
            var c = on - Flat(p);
            return c.sqrMagnitude < 1e-6f ? Vector3.zero : c;
        }

        /// <summary>
        /// Direction from the rail to the camera. Chosen so that screen-right is
        /// the direction of progress: pushing the stick right always moves forward.
        /// </summary>
        public static Vector3 CameraNormal(Vector3 tangent) => Vector3.Cross(Vector3.up, tangent).normalized;

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Gizmos.color = Color.cyan;
            for (var i = 0; i < points.Length - 1; i++) Gizmos.DrawLine(points[i], points[i + 1]);
        }
#endif
    }
}
