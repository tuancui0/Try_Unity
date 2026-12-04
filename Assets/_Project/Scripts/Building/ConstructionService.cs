using System.Collections.Generic;
using DreamIsland.Crafting;
using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>
    /// Confirms a validated placement: checks and consumes resources, instantiates
    /// the real prefab, and registers it so BuildingSaveService can persist it.
    /// Ghost preview, cursor following and rotation input are Milestone 2/6 concerns
    /// (they need the Input System package) and are NOT implemented here yet.
    /// </summary>
    public class ConstructionService : MonoBehaviour
    {
        [SerializeField] private InventoryService inventoryService;

        private readonly List<PlacedObject> placedObjects = new List<PlacedObject>();

        public IReadOnlyList<PlacedObject> PlacedObjects => placedObjects;

        public bool CanAfford(BuildableDefinition definition)
        {
            if (definition == null || inventoryService == null)
            {
                return false;
            }

            foreach (Ingredient cost in definition.cost)
            {
                if (cost.item == null || !inventoryService.HasItem(cost.item.itemId, cost.quantity))
                {
                    return false;
                }
            }

            return true;
        }

        public PlacedObject TryConstruct(BuildableDefinition definition, Vector3 position, Quaternion rotation)
        {
            if (!CanAfford(definition))
            {
                return null;
            }

            foreach (Ingredient cost in definition.cost)
            {
                inventoryService.TryRemoveItem(cost.item.itemId, cost.quantity);
            }

            GameObject instance = Instantiate(definition.placedPrefab, position, rotation);
            PlacedObject placed = instance.GetComponent<PlacedObject>();
            if (placed == null)
            {
                placed = instance.AddComponent<PlacedObject>();
            }

            placed.Initialize(definition.prefabId);
            placedObjects.Add(placed);
            return placed;
        }

        /// <summary>Used by BuildingSaveService when restoring previously placed objects.</summary>
        public void RegisterExisting(PlacedObject placed)
        {
            if (placed != null && !placedObjects.Contains(placed))
            {
                placedObjects.Add(placed);
            }
        }

        public void Remove(PlacedObject placed, BuildableDefinition definition)
        {
            if (placed == null)
            {
                return;
            }

            if (definition != null && inventoryService != null)
            {
                foreach (Ingredient cost in definition.cost)
                {
                    int refund = Mathf.FloorToInt(cost.quantity * definition.refundFraction);
                    if (refund > 0)
                    {
                        inventoryService.TryAddItem(cost.item.itemId, refund, out _);
                    }
                }
            }

            placedObjects.Remove(placed);
            Destroy(placed.gameObject);
        }
    }
}
