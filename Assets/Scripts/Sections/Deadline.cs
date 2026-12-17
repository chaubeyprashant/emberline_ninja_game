using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A clock the player cannot see over one stretch of road: the calls tell him
    /// it is running. Too slow and he goes back to the checkpoint to try again.
    /// </summary>
    public class Deadline : MonoBehaviour
    {
        public float from, to, seconds = 20f;
        public string startText = "HE WALKS THE LINE — HURRY", midText = "HE IS HALFWAY DOWN THE LINE",
            lastText = "ONE LEFT BETWEEN HIM AND THEM", lateText = "TOO SLOW";
        /// <summary>Water that climbs from its resting height as the clock runs.</summary>
        public Transform water;
        public float rise = 3.4f;
        private float _rest;
        [Tooltip("Someone to reach: the clock stops when this is broken open, not at the far end.")]
        public Breakable save;
        /// <summary>Fire that climbs as the time goes.</summary>
        public Transform fire;
        public static int Saved;
        private float _t;
        private int _call;
        private bool _done;

        public static int Missed;

        private void Update()
        {
            var motor = SceneRefs.Motor;
            if (_done || motor == null || GameManager.CinematicActive || SectionRuntime.ShowResults) return;
            var x = motor.transform.position.x;
            if (x < from) return;
            if (fire != null) fire.localScale = new Vector3(1f, Mathf.Lerp(0.25f, 1.5f, _t / seconds), 1f);
            if (save != null && save.Done)
            {
                _done = true; Saved++;
                if (fire != null) fire.gameObject.SetActive(false);
                return;
            }
            if (save == null && x > to) { _done = true; SectionRuntime.Say("IN TIME"); return; }
            if (_t == 0f)
            {
                SectionRuntime.Say(startText);
                if (water != null && _rest == 0f) _rest = water.position.y;
            }
            _t += Time.deltaTime;
            var call = (int)(_t / seconds * 3f);
            if (call > _call && call < 3)
            {
                _call = call;
                SectionRuntime.Say(call == 1 ? midText : lastText);
            }
            if (water != null) water.position = new Vector3(water.position.x, _rest + rise * Mathf.Clamp01(_t / seconds), water.position.z);
            if (_t < seconds) return;
            Missed++;
            _t = 0f; _call = 0;
            SectionRuntime.Say(lateText);
            SectionRuntime.Respawn(12f);
        }
    }
}
