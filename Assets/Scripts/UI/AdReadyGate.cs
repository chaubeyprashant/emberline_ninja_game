using Emberline.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Emberline.UI
{
    /// <summary>
    /// Greys out an "(AD)" button while its offer cannot be taken (no ad loaded,
    /// cooling down or used up), so the player never taps an offer that answers
    /// "not ready". Polls on unscaled time: the defeat card stops the clock.
    /// </summary>
    [RequireComponent(typeof(Button))]
    public class AdReadyGate : MonoBehaviour
    {
        private Button _button;
        private CanvasGroup _group;
        private float _poll;
        private AdPlacement _placement;

        public static void Attach(Button button, AdPlacement placement)
        {
            var gate = button.gameObject.AddComponent<AdReadyGate>();
            gate._placement = placement;
            gate.Refresh();
        }

        private void Awake()
        {
            _button = GetComponent<Button>();
            // TryGetComponent: "??" does not see Unity's missing-component null.
            if (!TryGetComponent(out _group)) _group = gameObject.AddComponent<CanvasGroup>();
        }

        private void Update()
        {
            if ((_poll -= Time.unscaledDeltaTime) > 0f) return;
            _poll = 0.5f;
            Refresh();
        }

        private void Refresh()
        {
            if (_button == null) return;   // edit-mode snapshots never run Awake
            var ready = MonetizationManager.Instance.IsReady(_placement);
            _button.interactable = ready;
            _group.alpha = ready ? 1f : 0.4f;
        }
    }
}
