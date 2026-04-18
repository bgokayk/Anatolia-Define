using UnityEngine;
using UnityEngine.InputSystem;

namespace Define.Player
{
    /// <summary>
    /// Her frame kamera ileri yonde raycast atar (3m). IInteractable objeyi bulursa
    /// kisa bir prompt yayinlar. E tusuna basilinca Interact cagirir.
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Camera playerCamera;

        [Header("Settings")]
        [SerializeField] private float interactRange = 3f;
        [SerializeField] private LayerMask interactableMask = ~0;

        public System.Action<IInteractable, string> OnInteractableInView;
        public System.Action OnNoInteractable;

        private IInteractable currentInteractable;

        void Awake()
        {
            if (playerCamera == null) playerCamera = Camera.main;
        }

        void Update()
        {
            DetectInteractable();
            if (Keyboard.current != null && Keyboard.current.eKey.wasPressedThisFrame)
            {
                currentInteractable?.Interact(gameObject);
            }
        }

        private void DetectInteractable()
        {
            if (playerCamera == null) { currentInteractable = null; OnNoInteractable?.Invoke(); return; }
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));

            if (Physics.Raycast(ray, out RaycastHit hit, interactRange, interactableMask))
            {
                var interactable = hit.collider.GetComponentInParent<IInteractable>();
                if (interactable != null)
                {
                    if (interactable != currentInteractable)
                    {
                        currentInteractable = interactable;
                        OnInteractableInView?.Invoke(interactable, interactable.GetInteractPrompt());
                    }
                    return;
                }
            }

            if (currentInteractable != null)
            {
                currentInteractable = null;
                OnNoInteractable?.Invoke();
            }
        }
    }
}
