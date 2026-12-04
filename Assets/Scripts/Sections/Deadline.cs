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
            if (x > to) { _done = true; SectionRuntime.Say("IN TIME"); return; }
            if (_t == 0f) SectionRuntime.Say("HE WALKS THE LINE — HURRY");
            _t += Time.deltaTime;
            var call = (int)(_t / seconds * 3f);
            if (call > _call && call < 3)
            {
                _call = call;
                SectionRuntime.Say(call == 1 ? "HE IS HALFWAY DOWN THE LINE" : "ONE LEFT BETWEEN HIM AND THEM");
            }
            if (_t < seconds) return;
            Missed++;
            _t = 0f; _call = 0;
            SectionRuntime.Say("TOO SLOW");
            SectionRuntime.Respawn(12f);
        }
    }
}
