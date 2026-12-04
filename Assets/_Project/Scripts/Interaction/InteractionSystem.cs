using System;
using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamIsland.Interaction
{
    /// <summary>
    /// Detects the nearest valid IInteractable in front of the player and invokes
    /// it on the "Interact" action (verified in InputSystem_Actions.inputactions —
    /// bound with a Hold interaction, so WasPerformedThisFrame fires once the hold completes).
    /// </summary>
    [RequireComponent(typeof(PlayerInput))]
    public class InteractionSystem : MonoBehaviour
    {
        [SerializeField] private Transform interactionOrigin;
        [SerializeField] private float interactionRange = 3f;
        [SerializeField] private LayerMask interactableMask = ~0;

        private PlayerInput playerInput;
        private InputAction interactAction;
        private IInteractable currentTarget;

        public event Action<string> PromptChanged;

        private void Awake()
        {
            playerInput = GetComponent<PlayerInput>();
            interactAction = playerInput.actions.FindAction("Interact");

            if (interactionOrigin == null)
            {
                interactionOrigin = transform;
            }
        }

        private void Update()
        {
            UpdateTarget();

            if (currentTarget != null && interactAction != null && interactAction.WasPerformedThisFrame())
            {
                currentTarget.Interact(gameObject);
            }
        }

        private void UpdateTarget()
        {
            IInteractable found = null;

            if (Physics.Raycast(interactionOrigin.position, interactionOrigin.forward, out RaycastHit hit, interactionRange, interactableMask))
            {
                IInteractable candidate = hit.collider.GetComponentInParent<IInteractable>();
                if (candidate != null && candidate.CanInteract(gameObject))
                {
                    found = candidate;
                }
            }

            if (!ReferenceEquals(found, currentTarget))
            {
                currentTarget = found;
                PromptChanged?.Invoke(currentTarget?.GetInteractionPrompt() ?? string.Empty);
            }
        }
    }
}
