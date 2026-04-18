using UnityEngine;
using TMPro;
using Define.Player;

namespace Define.UI
{
    /// <summary>
    /// PlayerInteraction'dan alinan IInteractable prompt'unu ekranin ortasina yazar.
    /// IInteractable yoksa metin kapali.
    /// </summary>
    public class InteractPromptUI : MonoBehaviour
    {
        [SerializeField] private TMP_Text promptText;
        [SerializeField] private PlayerInteraction playerInteraction;

        void Start()
        {
            if (playerInteraction == null) playerInteraction = FindFirstObjectByType<PlayerInteraction>();
            if (playerInteraction != null)
            {
                playerInteraction.OnInteractableInView += HandleInView;
                playerInteraction.OnNoInteractable += HandleNoInteractable;
            }
            HandleNoInteractable();
        }

        void OnDestroy()
        {
            if (playerInteraction != null)
            {
                playerInteraction.OnInteractableInView -= HandleInView;
                playerInteraction.OnNoInteractable -= HandleNoInteractable;
            }
        }

        private void HandleInView(IInteractable target, string prompt)
        {
            if (promptText == null) return;
            promptText.text = prompt;
            promptText.gameObject.SetActive(true);
        }

        private void HandleNoInteractable()
        {
            if (promptText == null) return;
            promptText.gameObject.SetActive(false);
        }
    }
}
