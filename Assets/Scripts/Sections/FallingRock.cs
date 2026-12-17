using Emberline.Core;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>
    /// A rock that drops on a timer. Every cycle starts with a warning glow on
    /// the ground where it will land, and the rock only falls after a full
    /// second and a half: there is always time to read it and move.
    /// </summary>
    public class FallingRock : MonoBehaviour
    {
        public Transform rock, marker;
        public float period = 4.8f, warn = 1.5f, dropHeight = 10f, radius = 1.3f, damage = 18f, phase;
        public float groundY;

        private bool _hit;
        private const float G = 22f;

        private void Update()
        {
            var t = (Time.time + phase) % period;
            var fallTime = Mathf.Sqrt(2f * dropHeight / G);
            if (t < warn)
            {
                if (_hit) Hazard.Warned(warn);
                _hit = false;
                rock.gameObject.SetActive(false);
                marker.gameObject.SetActive(true);
                var k = t / warn;
                marker.localScale = Vector3.one * Mathf.Lerp(0.5f, 1f, k) * radius * 2f;
                return;
            }
            var f = t - warn;
            if (f < fallTime)
            {
                marker.gameObject.SetActive(true);
                rock.gameObject.SetActive(true);
                var y = groundY + dropHeight - 0.5f * G * f * f;
                rock.position = new Vector3(transform.position.x, y, transform.position.z);
                return;
            }
            // Landed: one burst, then gone until the next cycle.
            marker.gameObject.SetActive(false);
            if (rock.gameObject.activeSelf) rock.gameObject.SetActive(false);
            if (_hit || f > fallTime + 0.25f) return;
            _hit = true;
            UI.FxPools.Puff(new Vector3(transform.position.x, groundY, transform.position.z), new Color(0.45f, 0.4f, 0.35f), 12);
            Hazard.StrikeFoes(transform.position.x, groundY, radius, 22f);
            var motor = SceneRefs.Motor;
            if (motor == null) return;
            var d = Vector2.Distance(new Vector2(motor.transform.position.x, motor.transform.position.z),
                new Vector2(transform.position.x, transform.position.z));
            if (d > radius || Mathf.Abs(motor.transform.position.y - groundY) > 1.6f) return;
            Hazard.Strike(damage, transform.position);
        }
    }
}
