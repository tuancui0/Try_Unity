using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Interaction
{
    /// <summary>
    /// Placed instance of a resource node. Holds only per-instance state
    /// (depleted flag, respawn countdown) — everything shared lives in the
    /// ResourceNodeDefinition. The instanceId is what SaveManager will persist
    /// depleted state against; it must stay stable across play sessions.
    /// </summary>
    public class ResourceNode : MonoBehaviour, IInteractable
    {
        [SerializeField] private ResourceNodeDefinition definition;
        [SerializeField] private string instanceId;

        private bool isDepleted;
        private float respawnTimer;

        public string InstanceId => instanceId;
        public bool IsDepleted => isDepleted;

        private void Reset()
        {
            if (string.IsNullOrEmpty(instanceId))
            {
                instanceId = System.Guid.NewGuid().ToString();
            }
        }

        private void Update()
        {
            if (!isDepleted)
            {
                return;
            }

            // TEMPORARY: ticks on real time until GameTimeManager exists (Milestone 3),
            // then this must switch to game-time minutes like Farming does.
            respawnTimer -= Time.deltaTime;
            if (respawnTimer <= 0f)
            {
                Respawn();
            }
        }

        public string GetInteractionPrompt()
        {
            return isDepleted || definition == null
                ? string.Empty
                : $"Collect {definition.grantedItem.displayName}";
        }

        public bool CanInteract(GameObject interactor)
        {
            return !isDepleted && definition != null && definition.grantedItem != null;
        }

        public void Interact(GameObject interactor)
        {
            if (!CanInteract(interactor))
            {
                return;
            }

            var inventory = interactor.GetComponent<InventoryService>();
            if (inventory == null)
            {
                return;
            }

            int quantity = Random.Range(definition.yieldMin, definition.yieldMax + 1);
            inventory.TryAddItem(definition.grantedItem.itemId, quantity, out int leftover);

            Deplete();
        }

        private void Deplete()
        {
            isDepleted = true;
            respawnTimer = definition.respawnGameMinutes * 60f;
            // TODO: swap to a depleted visual/animation once art assets exist.
        }

        private void Respawn()
        {
            isDepleted = false;
            respawnTimer = 0f;
        }

        /// <summary>Used by SaveManager to restore state without re-running gameplay logic.</summary>
        public void ApplySavedState(bool depleted, float remainingRespawnSeconds)
        {
            isDepleted = depleted;
            respawnTimer = remainingRespawnSeconds;
        }
    }
}
