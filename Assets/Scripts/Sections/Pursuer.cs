using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// The thing behind you: a front that advances along the rail (a slide of
    /// rock and snow). If it reaches Renzo he goes back to the checkpoint, and
    /// it starts again well behind it, so the escape is always winnable.
    /// </summary>
    public class Pursuer : MonoBehaviour
    {
        public SectionRail rail;
        public float speed = 4.2f, headStart = 16f;
        public string caughtText = "THE SLIDE TAKES YOU";
        public float Position { get; private set; }
        public bool Running { get; private set; }
        public int Caught { get; private set; }
        private float _shake;
        private CharacterRig _rig;

        public void Begin()
        {
            Running = true;
            var motor = SceneRefs.Motor;
            Position = motor != null ? rail.Project(motor.transform.position) - headStart : 0f;
            gameObject.SetActive(true);
            _rig = GetComponentInChildren<CharacterRig>();
            Apply();
        }

        public void End() { Running = false; gameObject.SetActive(false); }

        private void Update()
        {
            if (!Running) return;
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            // Faster on the harder settings, never faster than Renzo runs.
            Position += Mathf.Min(5.6f, speed * Mathf.Lerp(0.8f, 1.25f, Difficulty.Now.EnemyDamage - 0.5f)) * Time.deltaTime;
            if (_rig != null) _rig.move01 = 1f;
            var gap = rail.Project(motor.transform.position) - Position;
            if ((_shake -= Time.deltaTime) <= 0f && gap < 12f)
            {
                SceneRefs.Rig?.Shake(3f, 0.3f);
                _shake = 0.6f;
            }
            if (gap < 1.5f)
            {
                Caught++;
                SectionRuntime.Say(caughtText);
                SectionRuntime.Respawn(15f);
                if (SectionRuntime.Checkpoint.HasValue) Position = rail.Project(SectionRuntime.Checkpoint.Value) - headStart;
            }
            Apply();
        }

        private void Apply()
        {
            var p = rail.PointAt(Mathf.Max(0f, Position));
            var motor = SceneRefs.Motor;
            transform.position = new Vector3(p.x, motor != null ? motor.transform.position.y : 0f, p.z);
        }
    }
}
