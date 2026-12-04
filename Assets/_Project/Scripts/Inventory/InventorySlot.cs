using System;

namespace DreamIsland.Inventory
{
    [Serializable]
    public struct InventorySlot
    {
        public string itemId;
        public int quantity;

        public bool IsEmpty => string.IsNullOrEmpty(itemId) || quantity <= 0;

        public static InventorySlot Empty => new InventorySlot { itemId = null, quantity = 0 };
    }
}
