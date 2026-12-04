using Emberline.Enemies;
using UnityEngine;

namespace Emberline.Sections
{
    /// <summary>The pit under a gap. Renzo goes back to the checkpoint; anything else just dies.</summary>
    [RequireComponent(typeof(BoxCollider))]
    public class KillZone : MonoBehaviour
    {
        private void Reset() => GetComponent<BoxCollider>().isTrigger = true;

        private void OnTriggerEnter(Collider other)
        {
            if (other.GetComponentInParent<Player.PlayerLocomotion>() != null) { SectionRuntime.Respawn(); return; }
            var brain = other.GetComponentInParent<EnemyBrain>();
            if (brain != null && !brain.Dead) brain.TakeHit(99999f, transform.position, false, 1f);
        }
    }
}
