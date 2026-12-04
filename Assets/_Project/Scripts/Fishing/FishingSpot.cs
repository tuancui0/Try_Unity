using System.Collections.Generic;
using DreamIsland.Interaction;
using UnityEngine;

namespace DreamIsland.Fishing
{
    public class FishingSpot : MonoBehaviour, IInteractable
    {
        [SerializeField] private List<FishDefinition> fishPool;
        [SerializeField] private FishingService fishingService;

        public string GetInteractionPrompt() => "Fish here";

        public bool CanInteract(GameObject interactor)
        {
            return fishingService != null && fishingService.State == FishingState.Idle;
        }

        public void Interact(GameObject interactor)
        {
            if (CanInteract(interactor))
            {
                fishingService.BeginFishing(fishPool);
            }
        }
    }
}
