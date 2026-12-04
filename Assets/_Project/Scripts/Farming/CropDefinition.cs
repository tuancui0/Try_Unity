using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Farming
{
    [CreateAssetMenu(menuName = "DreamIsland/Farming/Crop")]
    public class CropDefinition : ScriptableObject
    {
        public string cropId;
        public ItemDefinition seedItem;
        public ItemDefinition harvestItem;

        /// <summary>Total game minutes from Seed to Harvestable.</summary>
        public float growthDurationMinutes = 180f;

        public int harvestQuantity = 1;
        public bool requiresDailyWatering = true;
    }
}
