using System;

namespace DreamIsland.Inventory
{
    /// <summary>
    /// Plain data + transaction logic for a fixed-capacity inventory. Stores item IDs
    /// and quantities only (never Unity object references) so it is directly saveable
    /// and testable. A higher-level InventoryService resolves ItemDefinition lookups
    /// (max stack size, category) and exposes this to the rest of the game.
    /// </summary>
    [Serializable]
    public class InventoryData
    {
        public int Capacity { get; }
        public InventorySlot[] Slots { get; }

        public InventoryData(int capacity)
        {
            Capacity = capacity;
            Slots = new InventorySlot[capacity];
            for (int i = 0; i < capacity; i++)
            {
                Slots[i] = InventorySlot.Empty;
            }
        }

        /// <returns>Quantity that did not fit (0 if everything was added).</returns>
        public int AddItem(string itemId, int quantity, int maxStack)
        {
            if (string.IsNullOrEmpty(itemId) || quantity <= 0)
            {
                return quantity;
            }

            int remaining = quantity;

            // Fill existing partial stacks first.
            for (int i = 0; i < Capacity && remaining > 0; i++)
            {
                if (Slots[i].itemId == itemId && Slots[i].quantity < maxStack)
                {
                    int space = maxStack - Slots[i].quantity;
                    int toAdd = Math.Min(space, remaining);
                    Slots[i].quantity += toAdd;
                    remaining -= toAdd;
                }
            }

            // Then use empty slots.
            for (int i = 0; i < Capacity && remaining > 0; i++)
            {
                if (Slots[i].IsEmpty)
                {
                    int toAdd = Math.Min(maxStack, remaining);
                    Slots[i] = new InventorySlot { itemId = itemId, quantity = toAdd };
                    remaining -= toAdd;
                }
            }

            return remaining;
        }

        public bool RemoveItem(string itemId, int quantity)
        {
            if (!HasItem(itemId, quantity))
            {
                return false;
            }

            int remaining = quantity;
            for (int i = 0; i < Capacity && remaining > 0; i++)
            {
                if (Slots[i].itemId != itemId)
                {
                    continue;
                }

                int toRemove = Math.Min(Slots[i].quantity, remaining);
                Slots[i].quantity -= toRemove;
                remaining -= toRemove;

                if (Slots[i].quantity <= 0)
                {
                    Slots[i] = InventorySlot.Empty;
                }
            }

            return true;
        }

        public bool HasItem(string itemId, int quantity) => GetItemCount(itemId) >= quantity;

        public int GetItemCount(string itemId)
        {
            int total = 0;
            for (int i = 0; i < Capacity; i++)
            {
                if (Slots[i].itemId == itemId)
                {
                    total += Slots[i].quantity;
                }
            }

            return total;
        }

        public bool MoveItem(int fromIndex, int toIndex)
        {
            if (!IsValidIndex(fromIndex) || !IsValidIndex(toIndex) || fromIndex == toIndex)
            {
                return false;
            }

            (Slots[fromIndex], Slots[toIndex]) = (Slots[toIndex], Slots[fromIndex]);
            return true;
        }

        public bool SplitStack(int index, int amount)
        {
            if (!IsValidIndex(index) || amount <= 0 || amount >= Slots[index].quantity)
            {
                return false;
            }

            int targetIndex = FindEmptySlot();
            if (targetIndex < 0)
            {
                return false;
            }

            string itemId = Slots[index].itemId;
            Slots[index].quantity -= amount;
            Slots[targetIndex] = new InventorySlot { itemId = itemId, quantity = amount };
            return true;
        }

        public void SortInventory()
        {
            Array.Sort(Slots, (a, b) =>
            {
                if (a.IsEmpty && b.IsEmpty) return 0;
                if (a.IsEmpty) return 1;
                if (b.IsEmpty) return -1;
                return string.CompareOrdinal(a.itemId, b.itemId);
            });
        }

        private int FindEmptySlot()
        {
            for (int i = 0; i < Capacity; i++)
            {
                if (Slots[i].IsEmpty)
                {
                    return i;
                }
            }

            return -1;
        }

        private bool IsValidIndex(int index) => index >= 0 && index < Capacity;
    }
}
