using System;
using DreamIsland.Interaction;
using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>A placeable chest with its own fixed-capacity inventory, separate from the player's.</summary>
    public class StorageChest : MonoBehaviour, IInteractable
    {
        [SerializeField] private int capacity = 16;

        private InventoryData storage;

        public event Action<StorageChest> Opened;

        public InventoryData Storage => storage ??= new InventoryData(capacity);

        public string GetInteractionPrompt() => "Open storage";

        public bool CanInteract(GameObject interactor) => true;

        public void Interact(GameObject interactor)
        {
            // Actual open/close + transfer flow belongs to the Storage UI (Milestone 5/7);
            // this just exposes Storage for that UI to bind to.
            Opened?.Invoke(this);
        }
    }
}
