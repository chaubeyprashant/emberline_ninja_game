using System;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// What an enemy stands on in a section. Enemies are transform-driven with
    /// no collider against the ground, so they ask <see cref="Core.Ground"/> for
    /// the floor under them; here that answer is the list of spans the scene
    /// builder laid out along the rail, taking the highest one the enemy could
    /// step onto. That is what lets an archer stand on a roof above the path.
    /// Past the end of every span there is only the pit.
    /// </summary>
    public class SectionFloor : MonoBehaviour
    {
        [Serializable]
        public struct Span { public float s0, s1, y0, y1; }

        public SectionRail rail;
        public Span[] spans = Array.Empty<Span>();
        public float pitY = -14f;
        public float stepUp = 1.25f;

        private Func<Vector3, float> _provider;

        private void OnEnable()
        {
            _provider = Height;
            Core.Ground.Provider = _provider;
        }

        private void OnDisable()
        {
            if (Core.Ground.Provider == _provider) Core.Ground.Provider = null;
        }

        /// <summary>Floor height under p; p.y above a million means "the highest floor here".</summary>
        public float Height(Vector3 p)
        {
            if (rail == null) return pitY;
            var s = rail.Project(p);
            var best = pitY;
            for (var i = 0; i < spans.Length; i++)
            {
                var sp = spans[i];
                if (s < sp.s0 || s > sp.s1) continue;
                var y = Mathf.Lerp(sp.y0, sp.y1, sp.s1 - sp.s0 < 1e-4f ? 0f : (s - sp.s0) / (sp.s1 - sp.s0));
                if (y <= p.y + stepUp && y > best) best = y;
            }
            return best;
        }
    }
}
