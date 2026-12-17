using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// One depth band of a 2.5D side level. The side camera stands at z = -cameraDistance
    /// looking down +z; the gameplay plane is z = 0 and its collision is z ±3.
    ///
    ///   Far         z 90..150  mountains and the sky line. No shadows, no colliders.
    ///   Distant     z 45..80   castles, towers, walls seen across the valley. No shadows.
    ///   Mid         z 8..35    buildings and trees behind the path. Receive shadows only.
    ///   Gameplay    z -3..3    platforms and obstacles. Only this band collides.
    ///   Foreground  z -3.2..-7 dressing between camera and path. Never collides; hides
    ///               itself when it would cover Renzo.
    ///
    /// Scenery is placed by the level builder under one root per band; this component
    /// enforces the band's rules when the level loads, so a model brought in later can
    /// never block the player or cost a shadow it should not.
    /// </summary>
    public class DepthLayer : MonoBehaviour
    {
        public enum Band { Far, Distant, Mid, Gameplay, Foreground }

        public Band band;
        /// <summary>Times a foreground piece got out of Renzo's way (for checks).</summary>
        public static int Hides;

        /// <summary>The z range of a band, near edge first.</summary>
        public static Vector2 Range(Band b) => b switch
        {
            Band.Far => new Vector2(90f, 150f),
            Band.Distant => new Vector2(45f, 80f),
            Band.Mid => new Vector2(8f, 35f),
            Band.Gameplay => new Vector2(-3f, 3f),
            _ => new Vector2(-3.2f, -7f),
        };

        private Renderer[] _fade = System.Array.Empty<Renderer>();
        private float[] _fadeX = System.Array.Empty<float>();
        private float[] _fadeHalf = System.Array.Empty<float>();
        private float[] _fadeZ = System.Array.Empty<float>();
        private int _next;

        private void Awake()
        {
            if (band == Band.Gameplay) return;
            // Scenery is to be looked at, never stood on or hit.
            foreach (var c in GetComponentsInChildren<Collider>(true)) c.enabled = false;
            var renderers = GetComponentsInChildren<Renderer>(true);
            foreach (var r in renderers)
            {
                switch (band)
                {
                    case Band.Far:
                    case Band.Distant:
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        r.receiveShadows = false;
                        break;
                    case Band.Mid:
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        break;
                    case Band.Foreground:
                        r.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
                        r.receiveShadows = false;
                        break;
                }
            }
            if (band != Band.Foreground) return;
            // Only tall foreground pieces can hide him; ground clutter never reaches his height.
            var list = new System.Collections.Generic.List<Renderer>();
            foreach (var r in renderers)
                if (r.bounds.max.y - r.bounds.min.y > 1.6f) list.Add(r);
            _fade = list.ToArray();
            _fadeX = new float[_fade.Length];
            _fadeHalf = new float[_fade.Length];
            _fadeZ = new float[_fade.Length];
            for (var i = 0; i < _fade.Length; i++)
            {
                _fadeX[i] = _fade[i].bounds.center.x;
                _fadeHalf[i] = _fade[i].bounds.extents.x + 0.6f;
                _fadeZ[i] = _fade[i].bounds.center.z;
            }
        }

        /// <summary>Hides a tall foreground piece while Renzo or an enemy is behind it, as the camera sees it. A few per frame: it is cheap and never all at once.</summary>
        private void Update()
        {
            if (_fade.Length == 0 || SceneRefs.Motor == null) return;
            var px = SceneRefs.Motor.transform.position.x;
            var eye = SceneRefs.Rig != null ? SceneRefs.Rig.transform.position : new Vector3(px, 0f, -11f);
            var n = Mathf.Min(_fade.Length, 12);
            for (var k = 0; k < n; k++)
            {
                _next = (_next + 1) % _fade.Length;
                var r = _fade[_next];
                if (r == null) continue;
                // A near piece covers more of the path than its own width, and not straight behind it.
                var near = _fadeZ[_next] - eye.z;
                var grow = near > 0.5f ? Mathf.Clamp(-eye.z / near, 1f, 4f) : 4f;
                var at = eye.x + (_fadeX[_next] - eye.x) * grow;
                var half = _fadeHalf[_next] * grow;
                var hide = Mathf.Abs(px - at) < half;
                for (var i = 0; !hide && i < Enemies.EnemyBrain.Active.Count; i++)
                {
                    var e = Enemies.EnemyBrain.Active[i];
                    hide = e != null && !e.Dead && Mathf.Abs(e.transform.position.x - at) < half;
                }
                if (r.enabled == hide) { r.enabled = !hide; if (hide) Hides++; }
            }
        }

        /// <summary>How many renderers are hidden right now (for checks).</summary>
        public int Hidden
        {
            get
            {
                var h = 0;
                foreach (var r in _fade) if (r != null && !r.enabled) h++;
                return h;
            }
        }
    }
}
