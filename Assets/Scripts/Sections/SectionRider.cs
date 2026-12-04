using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Holds Renzo to the rail while a section is in side-scroll. Input already
    /// maps to the rail's direction; this catches everything else that can push
    /// him sideways (a knockback, a dodge from an angle, the moment of entering)
    /// and eases him back instead of snapping.
    /// </summary>
    public class SectionRider : MonoBehaviour
    {
        private CharacterController _cc;

        private void Awake() => _cc = GetComponent<CharacterController>();

        private void LateUpdate()
        {
            if (!SideScroll.Mapping || _cc == null || !_cc.enabled) return;
            var fix = SideScroll.Rail.Correction(transform.position);
            if (fix.sqrMagnitude < 1e-6f) return;
            _cc.Move(fix * (1f - Mathf.Exp(-9f * Time.deltaTime)));
        }
    }
}
