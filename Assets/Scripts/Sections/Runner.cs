using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A messenger who runs ahead of Renzo over one stretch of road. He cannot be
    /// caught before the end of it, and if he gets too far ahead Renzo goes back
    /// to the checkpoint and the run starts again.
    /// </summary>
    public class Runner : MonoBehaviour
    {
        public float from, to;
        public float speed = 4.8f, lead = 9f, lost = 24f;
        /// <summary>A scene object that flees in place of the messenger (a wagon).</summary>
        public GameObject mount;
        public string startText = "HE IS RUNNING — DO NOT LOSE HIM", awayText = "HE IS GETTING AWAY";
        private Transform _figure;
        private CharacterRig _rig;
        private float _x, _y, _land;
        private bool _done;

        public static int Escapes;

        private void Update()
        {
            var motor = SceneRefs.Motor;
            if (_done || motor == null || GameManager.CinematicActive || SectionRuntime.ShowResults) return;
            var px = motor.transform.position.x;
            if (_figure == null)
            {
                if (px < from - 10f) return;
                if (mount != null) { mount.SetActive(true); _figure = mount.transform; }
                else
                {
                    var prefab = Resources.Load<GameObject>("Prefabs/Cast/RUNNER");
                    if (prefab == null) { _done = true; return; }
                    _figure = Instantiate(prefab, transform).transform;
                }
                foreach (var c in _figure.GetComponentsInChildren<Collider>()) c.enabled = false;
                var member = _figure.GetComponentInChildren<Story.CastMember>();
                if (member != null) Destroy(member);
                _rig = _figure.GetComponentInChildren<CharacterRig>();
                _x = Mathf.Max(from, px + lead);
                SectionRuntime.Say(startText);
            }

            // He holds a lead; he never doubles back.
            _x = Mathf.Min(to, Mathf.Max(_x + speed * Time.deltaTime, px + 4f));
            var hit = Physics.Raycast(new Vector3(_x, 14f, 0f), Vector3.down, out var h, 30f,
                Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore);
            if (hit && h.point.y > -2f) _land = h.point.y;
            // Over a gap: a hop above the last ground, however wide it is.
            _y = Mathf.MoveTowards(_y, hit && h.point.y > -2f ? _land : _land + 0.8f, 9f * Time.deltaTime);
            _figure.SetPositionAndRotation(new Vector3(_x, _y, 0.9f), Quaternion.Euler(0f, 90f, 0f));
            if (_rig != null) _rig.move01 = 1f;

            if (px > to - 6f) { _done = true; _figure.gameObject.SetActive(false); return; }
            if (_x - px > lost)
            {
                Escapes++;
                SectionRuntime.Say(awayText);
                SectionRuntime.Respawn(10f);
                var back = SectionRuntime.Checkpoint.HasValue ? SectionRuntime.Checkpoint.Value.x : px;
                _x = Mathf.Max(from, back + lead);
            }
        }
    }
}
