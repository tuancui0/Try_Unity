using System;
using DreamIsland.Inventory;

namespace DreamIsland.Crafting
{
    [Serializable]
    public struct Ingredient
    {
        public ItemDefinition item;
        public int quantity;
    }
}
