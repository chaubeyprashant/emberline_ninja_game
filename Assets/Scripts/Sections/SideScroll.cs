using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Which perspective is in play. The rail, the camera blend and the input
    /// mapping all read this one place, so a section can drop in and out of
    /// side-scroll without any of them knowing about the others.
    ///
    /// <para>
    /// Weight runs 0 (third person) to 1 (side-scroll) and is driven by
    /// <see cref="SideScrollCamera"/>. Input flips over at half weight, so the
    /// stick means what the picture shows through the transition and nothing
    /// snaps: position and velocity are never touched.
    /// </para>
    /// </summary>
    public static class SideScroll
    {
        public static SectionRail Rail { get; private set; }
        public static bool Wanted { get; private set; }
        public static float Seconds { get; private set; } = 1.2f;
        public static float Weight;

        /// <summary>Movement follows the rail (and the stick's x axis) from here on.</summary>
        public static bool Mapping => Rail != null && Weight > 0.5f;

        public static void Enter(SectionRail rail, float seconds)
        {
            if (rail == null) return;
            Rail = rail;
            Wanted = true;
            Seconds = Mathf.Max(0.01f, seconds);
            Attach();
        }

        public static void Exit(float seconds)
        {
            Wanted = false;
            Seconds = Mathf.Max(0.01f, seconds);
        }

        public static void Reset()
        {
            Rail = null;
            Wanted = false;
            Weight = 0f;
        }

        internal static void ClearRail() => Rail = null;

        /// <summary>The camera blend and the rail lock live on the objects that need them.</summary>
        private static void Attach()
        {
            // Through the rig, not Camera.main: that is null while a menu has the
            // camera switched off.
            var rig = Core.SceneRefs.Rig;
            if (rig != null && rig.GetComponent<SideScrollCamera>() == null)
                rig.gameObject.AddComponent<SideScrollCamera>();
            var motor = Core.SceneRefs.Motor;
            if (motor != null && motor.GetComponent<SectionRider>() == null)
                motor.gameObject.AddComponent<SectionRider>();
        }
    }
}
