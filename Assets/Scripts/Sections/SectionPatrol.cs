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
        [Tooltip("Walking speed, how far he sees ahead (and crouched), how close he hears, and how far his shout carries.")]
        public float speed = 1.6f, sight = 8f, crouchSight = 3.5f, hearing = 1.6f, alertRadius = 12f;
        /// <summary>Guards woken by another guard's shout (for the AI checks).</summary>
        public static int Relays;
        private SectionRail _rail;
        private EnemyBrain _brain;
        private CharacterRig _rig;
        private float _a, _b, _dir = 1f, _hp;

        public bool Walking => enabled && _brain != null && _brain.Scripted;

        public static void Attach(EnemyBrain brain, SectionRail rail, float range, float sight = 0f)
        {
            if (!brain.TryGetComponent(out SectionPatrol p)) p = brain.gameObject.AddComponent<SectionPatrol>();
            if (sight > 0f) { p.sight = sight; p.crouchSight = sight * 0.45f; }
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
            var next = transform.position + tan * (_dir * speed * Time.deltaTime);
            next.y = Ground.HeightAt(transform.position);
            transform.position = next;
            transform.rotation = Quaternion.LookRotation(tan * _dir);
            if (_rig != null) _rig.move01 = 0.4f;

            var dx = _rail.Project(motor.transform.position) - s;
            var level = Mathf.Abs(motor.transform.position.y - transform.position.y) < 2f;
            var see = motor.Crouched ? crouchSight : sight;
            if (_brain.Hp < _hp - 0.1f || level && (dx * _dir > 0f && Mathf.Abs(dx) < see
                                                    || Mathf.Abs(dx) < hearing && !motor.Crouched))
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
            Sfx3D.EnemyVoice(transform.position + Vector3.up * 1.4f, Sfx3D.Voice.Alert);
            foreach (var other in FindObjectsByType<SectionPatrol>(FindObjectsSortMode.None))
                if (other != this && other.Walking && Vector3.Distance(other.transform.position, transform.position) < alertRadius)
                {
                    other.Wake(false);
                    Relays++;
                    UI.FloatingText.Spawn(other.transform.position + Vector3.up * 2.3f, "!", new Color(1f, 0.55f, 0.3f), 1.2f);
                }
            // Sleepers and stationary watchers hear the shout too.
            foreach (var e in EnemyBrain.Active)
                if (e != null && e != _brain && !e.Dead && e.Unaware && !e.Scripted
                    && Vector3.Distance(e.transform.position, transform.position) < alertRadius)
                {
                    e.Alert();
                    Relays++;
                    UI.FloatingText.Spawn(e.transform.position + Vector3.up * 2.3f, "!", new Color(1f, 0.55f, 0.3f), 1.2f);
                }
        }

        private void OnDisable() { if (_brain != null) _brain.Scripted = false; }
    }
}
