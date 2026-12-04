using DreamIsland.Core;
using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Interaction
{
    /// <summary>
    /// Static definition for a category of resource node (e.g. "oak tree", "granite rock").
    /// Shared across every placed instance of that node type; per-instance state
    /// (depleted, respawn timer) lives on ResourceNode, never here.
    /// </summary>
    [CreateAssetMenu(menuName = "DreamIsland/Resources/Resource Node")]
    public class ResourceNodeDefinition : ScriptableObject
    {
        public string resourceId;
        public ItemDefinition grantedItem;
        public int yieldMin = 1;
        public int yieldMax = 1;
        public float respawnGameMinutes = 60f;
        public bool requiresTool;
        public ItemCategory requiredToolCategory;
    }
}
