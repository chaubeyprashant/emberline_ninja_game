using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A walkway that gives way. Stepping on it starts a shake and a warm
    /// colour; a second later it drops away, and a few seconds after that it
    /// is back. The next ledge is always inside a normal jump, so the only way
    /// to lose is to stand still.
    /// </summary>
    public class CollapsePlatform : MonoBehaviour
    {
        public float delay = 1.0f, respawn = 5f;
        public Renderer[] renderers;
        public Collider solid;
        [Tooltip("The next span of the same bridge: it starts to go this long after this one.")]
        public CollapsePlatform next;
        public float lag = 0.5f;
        private bool _passed;

        /// <summary>The span before it has gone: this one follows.</summary>
        public void Begin() { if (_state == State.Idle) { _state = State.Shaking; _t = 0f; _passed = false; Hazard.Warned(delay); Sfx3D.Creak(transform.position, 0.7f); } }

        private enum State { Idle, Shaking, Falling, Gone }
        private State _state;
        private float _t;
        private Vector3 _home;
        private float _vy;
        private MaterialPropertyBlock _mpb;

        private void Awake() { _home = transform.position; _mpb = new MaterialPropertyBlock(); }

        private void Update()
        {
            switch (_state)
            {
                case State.Idle:
                {
                    var motor = SceneRefs.Motor;
                    if (motor != null && motor.Grounded && OnTop(motor.transform.position))
                    {
                        Begin();
                    }
                    break;
                }
                case State.Shaking:
                {
                    _t += Time.deltaTime;
                    if (!_passed && next != null && _t >= lag) { _passed = true; next.Begin(); }
                    transform.position = _home + new Vector3(Mathf.Sin(_t * 70f), 0f, 0f) * 0.04f
                                         + Vector3.down * (Mathf.Sin(_t * 55f) * 0.02f);
                    Tint(Color.Lerp(Color.white, new Color(1f, 0.55f, 0.3f), _t / delay));
                    if (_t >= delay) { _state = State.Falling; _vy = 0f; _t = 0f; }
                    break;
                }
                case State.Falling:
                {
                    _t += Time.deltaTime;
                    _vy += 22f * Time.deltaTime;
                    transform.position += Vector3.down * (_vy * Time.deltaTime);
                    if (solid != null && _t > 0.15f) solid.enabled = false;
                    if (_t > 1.6f) { SetVisible(false); _state = State.Gone; _t = 0f; }
                    break;
                }
                case State.Gone:
                {
                    _t += Time.deltaTime;
                    if (_t >= respawn) Restore();
                    break;
                }
            }
        }

        private bool OnTop(Vector3 p)
        {
            if (solid == null) return false;
            var b = solid.bounds;
            return p.x > b.min.x - 0.1f && p.x < b.max.x + 0.1f
                   && Mathf.Abs(p.z - b.center.z) < b.extents.z + 0.6f
                   && p.y > b.max.y - 0.35f && p.y < b.max.y + 0.6f;
        }

        private void Restore()
        {
            transform.position = _home;
            if (solid != null) solid.enabled = true;
            SetVisible(true);
            Tint(Color.white);
            _state = State.Idle;
        }

        private void SetVisible(bool on) { foreach (var r in renderers) if (r != null) r.enabled = on; }

        private void Tint(Color c)
        {
            foreach (var r in renderers)
            {
                if (r == null) continue;
                r.GetPropertyBlock(_mpb);
                _mpb.SetColor("_Color", c);
                r.SetPropertyBlock(_mpb);
            }
        }
    }
}
