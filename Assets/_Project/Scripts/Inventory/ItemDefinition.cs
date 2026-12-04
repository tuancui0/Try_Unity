using DreamIsland.Core;
using UnityEngine;

namespace DreamIsland.Inventory
{
    [CreateAssetMenu(menuName = "DreamIsland/Items/Item")]
    public class ItemDefinition : ScriptableObject
    {
        public string itemId;
        public string displayName;
        public Sprite icon;
        public ItemCategory category;
        public int maxStack = 99;
        public bool isStackable = true;
    }
}
