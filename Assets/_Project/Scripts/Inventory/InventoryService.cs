using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamIsland.Inventory
{
    /// <summary>
    /// Scene-bound owner of the player's InventoryData. Resolves ItemDefinition
    /// lookups (max stack) and emits InventoryChanged after any successful mutation.
    /// Must not depend on Inventory UI (UI reads from this, not the other way around).
    /// </summary>
    public class InventoryService : MonoBehaviour
    {
        [SerializeField] private int capacity = 24;
        [SerializeField] private List<ItemDefinition> itemCatalog;

        private InventoryData data;
        private Dictionary<string, ItemDefinition> catalogById;

        public event Action InventoryChanged;

        public InventoryData Data => data;

        private void Awake()
        {
            data = new InventoryData(capacity);
            catalogById = new Dictionary<string, ItemDefinition>();
            foreach (ItemDefinition item in itemCatalog)
            {
                if (item != null && !string.IsNullOrEmpty(item.itemId))
                {
                    catalogById[item.itemId] = item;
                }
            }
        }

        public bool TryAddItem(string itemId, int quantity, out int leftover)
        {
            leftover = quantity;

            if (!catalogById.TryGetValue(itemId, out ItemDefinition definition))
            {
                Debug.LogWarning($"InventoryService: unknown item id '{itemId}'.");
                return false;
            }

            leftover = data.AddItem(itemId, quantity, definition.maxStack);
            if (leftover < quantity)
            {
                InventoryChanged?.Invoke();
            }

            return leftover == 0;
        }

        public bool TryRemoveItem(string itemId, int quantity)
        {
            bool removed = data.RemoveItem(itemId, quantity);
            if (removed)
            {
                InventoryChanged?.Invoke();
            }

            return removed;
        }

        public bool HasItem(string itemId, int quantity) => data.HasItem(itemId, quantity);

        public void MoveItem(int fromIndex, int toIndex)
        {
            if (data.MoveItem(fromIndex, toIndex))
            {
                InventoryChanged?.Invoke();
            }
        }

        public void SplitStack(int index, int amount)
        {
            if (data.SplitStack(index, amount))
            {
                InventoryChanged?.Invoke();
            }
        }

        public void SortInventory()
        {
            data.SortInventory();
            InventoryChanged?.Invoke();
        }
    }
}
