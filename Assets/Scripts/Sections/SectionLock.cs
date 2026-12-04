using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>A barred way that opens once every key piece in the level is held.</summary>
    public class SectionLock : MonoBehaviour
    {
        public GameObject door;
        public string missing = "KEY PIECES", opened = "THE KEY IS WHOLE — THE DOOR OPENS";
        private float _nag;

        private void Update()
        {
            if (door == null || !door.activeSelf) return;
            if (SectionRuntime.Pieces >= SectionRuntime.PiecesNeeded)
            {
                door.SetActive(false);
                SectionRuntime.Say(opened);
                return;
            }
            var motor = SceneRefs.Motor;
            if (motor != null && Time.time > _nag && Mathf.Abs(motor.transform.position.x - transform.position.x) < 4f)
            {
                _nag = Time.time + 4f;
                SectionRuntime.Say($"BARRED — {missing} {SectionRuntime.Pieces} / {SectionRuntime.PiecesNeeded}");
            }
        }
    }
}
