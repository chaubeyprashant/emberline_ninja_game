using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// The side-scroll camera. It does not replace <c>CameraRig</c>: it runs
    /// after it and blends the finished frame toward the side pose by
    /// <see cref="SideScroll.Weight"/>. That is the whole transition. The orbit
    /// rig keeps its own state, so leaving a section eases back to the shoulder
    /// view from where the camera is, and nothing ever snaps.
    ///
    /// <para>
    /// The side pose stands off the rail, looks a little ahead of Renzo, follows
    /// height changes slowly (so a jump does not bob the frame), widens to keep
    /// a nearby fight in shot, and is pulled in front of anything solid.
    /// </para>
    /// </summary>
    [DefaultExecutionOrder(500)]
    public class SideScrollCamera : MonoBehaviour
    {
        private Camera _cam;
        private float _baseFov = 60f, _lead, _y, _wide;
        private Vector3 _tan = Vector3.right;
        private bool _init;
        private float _s;
        private static Vector3 _focus;
        private static float _focusUntil, _focusDistance;
        private float _focusW;

        /// <summary>A story moment: move in on a point for a while.</summary>
        public static void Focus(Vector3 point, float seconds, float distance = 7f)
        {
            _focus = point;
            _focusUntil = Time.unscaledTime + seconds;
            _focusDistance = distance;
        }

        private static readonly RaycastHit[] Hits = new RaycastHit[8];

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam != null) _baseFov = _cam.fieldOfView;
        }

        private void LateUpdate()
        {
            var rail = SideScroll.Rail;
            if (rail == null) { SideScroll.Weight = 0f; return; }
            var motor = Core.SceneRefs.Motor;
            if (motor == null) return;

            var dt = Time.unscaledDeltaTime;
            SideScroll.Weight = Mathf.MoveTowards(SideScroll.Weight, SideScroll.Wanted ? 1f : 0f,
                dt / SideScroll.Seconds);
            // A staged scene owns the camera; the side pose is taken up again after it.
            if (GameManager.CinematicActive)
            {
                _init = false;
                if (_cam != null) _cam.fieldOfView = _baseFov;
                return;
            }
            if (SideScroll.Weight <= 0f)
            {
                if (!SideScroll.Wanted) SideScroll.ClearRail();
                _init = false;
                return;
            }

            var p = motor.transform.position;
            if (!_init)
            {
                _init = true;
                _y = p.y;
                _tan = rail.Tangent(p);
                _lead = 0f;
                _s = rail.Project(p);
            }
            // Dead zone: small steps and attack lunges do not move the frame.
            var at = rail.Project(p);
            if (at - _s > rail.deadZone) _s = at - rail.deadZone;
            else if (_s - at > rail.deadZone) _s = at + rail.deadZone;
            _tan = Vector3.Slerp(_tan, rail.Tangent(p), 1f - Mathf.Exp(-4f * dt));
            var face = Vector3.Dot(motor.transform.forward, _tan) >= 0f ? 1f : -1f;
            _lead = Mathf.Lerp(_lead, face * rail.lead, 1f - Mathf.Exp(-1.6f * dt));
            _y = Mathf.Lerp(_y, p.y, 1f - Mathf.Exp(-(motor.Grounded ? 5f : 1.4f) * dt));

            // Keep a close fight in frame: lean toward it and stand further back.
            var focus = Vector3.zero;
            var sep = 0f;
            var near = float.MaxValue;
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead) continue;
                var d = Vector3.Distance(Flat(e.transform.position), Flat(p));
                if (d < 14f && d < near) { near = d; focus = e.transform.position; sep = d; }
            }
            var lean = near < float.MaxValue ? Vector3.Project(focus - p, _tan) * 0.4f : Vector3.zero;
            _wide = Mathf.Lerp(_wide, Mathf.Clamp(sep * 0.45f, 0f, 5f), 1f - Mathf.Exp(-2f * dt));

            var along = _s + _lead + Vector3.Dot(lean, _tan);
            var len = rail.Length;
            if (len > rail.endMargin * 2f) along = Mathf.Clamp(along, rail.endMargin, len - rail.endMargin);
            var look = rail.PointAt(along) + Vector3.up * (_y + 1.3f);
            var normal = SectionRail.CameraNormal(_tan);
            var dist = rail.cameraDistance + _wide;
            var want = look + normal * dist + Vector3.up * (rail.cameraHeight - 1.3f);
            _focusW = Mathf.MoveTowards(_focusW, Time.unscaledTime < _focusUntil ? 1f : 0f, dt / 0.8f);
            if (_focusW > 0f)
            {
                var k = Mathf.SmoothStep(0f, 1f, _focusW);
                var look2 = _focus + Vector3.up * 1.2f;
                want = Vector3.Lerp(want, look2 + normal * _focusDistance + Vector3.up * 0.4f, k);
                look = Vector3.Lerp(look, look2, k);
            }
            want = PullIn(look, want);

            var e01 = Mathf.SmoothStep(0f, 1f, SideScroll.Weight);
            transform.position = Vector3.Lerp(transform.position, want, e01);
            transform.rotation = Quaternion.Slerp(transform.rotation,
                Quaternion.LookRotation(look - want, Vector3.up), e01);
            if (_cam != null) _cam.fieldOfView = Mathf.Lerp(_baseFov, rail.fov, e01);
        }

        private static Vector3 Flat(Vector3 v) => new(v.x, 0f, v.z);

        /// <summary>Stops the camera ending up inside a wall; characters never count.</summary>
        private static Vector3 PullIn(Vector3 from, Vector3 to)
        {
            var dir = to - from;
            var len = dir.magnitude;
            var n = Physics.SphereCastNonAlloc(from, 0.25f, dir / len, Hits, len,
                Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
            var best = len;
            for (var i = 0; i < n; i++)
            {
                var c = Hits[i].collider;
                if (c.GetComponentInParent<EnemyBrain>() != null
                    || c.GetComponentInParent<Player.PlayerLocomotion>() != null) continue;
                if (Hits[i].distance < best) best = Hits[i].distance;
            }
            return best >= len ? to : from + dir / len * Mathf.Max(3.5f, best - 0.3f);
        }
    }
}
