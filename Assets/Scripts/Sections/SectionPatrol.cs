using Emberline.Core;
using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A guard walking his stretch. His combat AI waits while he walks. He sees
    /// ahead of him (half as far if Renzo is crouched), hears anything right
    /// behind him, and of course notices being cut; then he wakes the guards
    /// near him and the ordinary AI takes over.
    /// </summary>
    public class SectionPatrol : MonoBehaviour
    {
        private const float Speed = 1.6f, Sight = 8f, CrouchSight = 3.5f, Hearing = 1.6f;
        private SectionRail _rail;
        private EnemyBrain _brain;
        private CharacterRig _rig;
        private float _a, _b, _dir = 1f, _hp;

        public bool Walking => enabled && _brain != null && _brain.Scripted;

        public static void Attach(EnemyBrain brain, SectionRail rail, float range)
        {
            if (!brain.TryGetComponent(out SectionPatrol p)) p = brain.gameObject.AddComponent<SectionPatrol>();
            var s = rail.Project(brain.transform.position);
            p._rail = rail; p._brain = brain; p._a = s - range; p._b = s + range; p._dir = -1f;
            p._rig = brain.GetComponentInChildren<CharacterRig>();
            p._hp = brain.Hp;
            brain.SetUnaware(true);
            brain.Scripted = true;
            p.enabled = true;
        }

        private void Update()
        {
            if (_brain == null || _brain.Dead) { enabled = false; return; }
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var s = _rail.Project(transform.position);
            var tan = _rail.Tangent(transform.position);
            if (s > _b) _dir = -1f; else if (s < _a) _dir = 1f;
            var next = transform.position + tan * (_dir * Speed * Time.deltaTime);
            next.y = Ground.HeightAt(transform.position);
            transform.position = next;
            transform.rotation = Quaternion.LookRotation(tan * _dir);
            if (_rig != null) _rig.move01 = 0.4f;

            var dx = _rail.Project(motor.transform.position) - s;
            var level = Mathf.Abs(motor.transform.position.y - transform.position.y) < 2f;
            var sight = motor.Crouched ? CrouchSight : Sight;
            if (_brain.Hp < _hp - 0.1f || level && (dx * _dir > 0f && Mathf.Abs(dx) < sight
                                                    || Mathf.Abs(dx) < Hearing && !motor.Crouched))
                Wake(true);
        }

        public void Wake(bool spread)
        {
            if (!Walking) return;
            enabled = false;
            _brain.Scripted = false;
            _brain.SetUnaware(false);
            _brain.Alert();
            if (!spread) return;
            SectionRuntime.Say("SPOTTED");
            foreach (var other in FindObjectsByType<SectionPatrol>(FindObjectsSortMode.None))
                if (other != this && Vector3.Distance(other.transform.position, transform.position) < 12f) other.Wake(false);
        }

        private void OnDisable() { if (_brain != null) _brain.Scripted = false; }
    }
}
