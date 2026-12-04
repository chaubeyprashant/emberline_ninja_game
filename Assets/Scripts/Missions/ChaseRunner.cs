using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Missions
{
    /// <summary>
    /// A target that actually runs. It follows an authored road at a little
    /// under Renzo's running speed with its AI held, and turns to fight only
    /// when he is on top of it. If it is still free when the stage clock ends,
    /// the stage fails as any chase does.
    /// </summary>
    public class ChaseRunner : MonoBehaviour
    {
        private const float Speed = 5f, Caught = 2.4f;
        private Vector3[] _path;
        private int _next;
        private EnemyBrain _brain;
        private CharacterRig _rig;

        public bool Running => enabled && _brain != null && _brain.Scripted;

        public static void Attach(Vector3[] path)
        {
            foreach (var e in EnemyBrain.Active)
            {
                if (e == null || e.Dead) continue;
                if (!e.TryGetComponent(out ChaseRunner r)) r = e.gameObject.AddComponent<ChaseRunner>();
                r.Begin(e, path);
                return;
            }
        }

        private void Begin(EnemyBrain brain, Vector3[] path)
        {
            _brain = brain;
            _rig = GetComponentInChildren<CharacterRig>();
            _path = path;
            _next = 1;
            transform.position = Ground.Snap(path[0]);
            _brain.Scripted = true;
            enabled = true;
        }

        private void Update()
        {
            if (_brain == null || GameManager.CinematicActive) return;
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var gap = motor.transform.position - transform.position;
            gap.y = 0f;
            if (_brain.Dead || gap.magnitude < Caught)
            {
                Release();
                return;
            }
            var to = _next < _path.Length ? _path[_next] - transform.position : Vector3.zero;
            to.y = 0f;
            if (_next < _path.Length && to.magnitude < 0.6f) _next++;
            var moving = _next < _path.Length && to.sqrMagnitude > 0.01f;
            if (moving)
            {
                transform.position = Ground.Snap(transform.position + to.normalized * (Speed * Time.deltaTime));
                transform.rotation = Quaternion.LookRotation(to.normalized);
            }
            if (_rig != null) _rig.move01 = moving ? 0.75f : 0f;
        }

        private void Release()
        {
            if (_brain != null && !_brain.Dead) { _brain.Scripted = false; _brain.Alert(); }
            enabled = false;
        }

        private void OnDisable() { if (_brain != null) _brain.Scripted = false; }
    }
}
