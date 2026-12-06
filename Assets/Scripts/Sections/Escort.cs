using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// Someone walking out behind Renzo over one stretch of road. He is slower,
    /// stays back from a fight, and the bar at the far end lifts only when he
    /// reaches it.
    /// </summary>
    public class Escort : MonoBehaviour
    {
        public float from, to, speed = 4.2f;
        public string who = "TOKU";
        public GameObject door;
        private Transform _figure;
        private CharacterRig _rig;
        private float _x, _y, _nag;

        private void Update()
        {
            var motor = SceneRefs.Motor;
            if (motor == null || GameManager.CinematicActive || SectionRuntime.ShowResults) return;
            var px = motor.transform.position.x;
            if (_figure == null)
            {
                if (px < from) return;
                var prefab = Resources.Load<GameObject>("Prefabs/Cast/" + who);
                if (prefab == null) { if (door != null) door.SetActive(false); enabled = false; return; }
                _figure = Instantiate(prefab, transform).transform;
                foreach (var c in _figure.GetComponentsInChildren<Collider>()) c.enabled = false;
                var member = _figure.GetComponentInChildren<Story.CastMember>();
                if (member != null) Destroy(member);
                _rig = _figure.GetComponentInChildren<CharacterRig>();
                _x = from - 4f;
                SectionRuntime.Say($"{who} IS BEHIND YOU — CLEAR THE WAY");
            }

            var goal = Mathf.Min(to - 7f, px - 2.5f);
            // He will not walk into a fight.
            foreach (var e in Enemies.EnemyBrain.Active)
                if (e != null && !e.Dead && Mathf.Abs(e.transform.position.x - _x) < 6f
                    && Mathf.Abs(e.transform.position.y - _y) < 1.6f) { goal = _x; break; }
            var next = goal > _x ? Mathf.MoveTowards(_x, goal, speed * Time.deltaTime) : _x;
            if (_rig != null) _rig.move01 = next > _x + 0.001f ? 0.85f : 0f;
            _x = next;
            if (Physics.Raycast(new Vector3(_x, 14f, 0f), Vector3.down, out var h, 30f,
                    Player.TraversalProbe.Mask, QueryTriggerInteraction.Ignore) && h.point.y > -2f)
                _y = Mathf.MoveTowards(_y, h.point.y, 9f * Time.deltaTime);
            _figure.SetPositionAndRotation(new Vector3(_x, _y, 0.9f), Quaternion.Euler(0f, 90f, 0f));

            if (door == null || !door.activeSelf) return;
            if (_x > to - 9f) { door.SetActive(false); SectionRuntime.Say($"{who} IS THROUGH"); }
            else if (px > to - 9f && Time.time > _nag) { _nag = Time.time + 4f; SectionRuntime.Say($"WAIT FOR {who}"); }
        }
    }
}
