using System.Collections.Generic;
using DreamIsland.Crafting;
using UnityEngine;

namespace DreamIsland.Building
{
    [CreateAssetMenu(menuName = "DreamIsland/Building/Buildable")]
    public class BuildableDefinition : ScriptableObject
    {
        public string prefabId;
        public string displayName;
        public BuildingCategory category;

        public GameObject ghostPrefab;
        public GameObject placedPrefab;

        public List<Ingredient> cost;

        public bool useGridSnapping = true;
        public bool surfacePlacementOnly;
        public float maxSlopeDegrees = 25f;

        [Tooltip("Fraction of cost refunded when the player removes this object (0-1).")]
        [Range(0f, 1f)] public float refundFraction = 0.5f;
    }
}
