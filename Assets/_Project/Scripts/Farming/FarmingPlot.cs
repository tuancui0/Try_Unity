using DreamIsland.Interaction;
using UnityEngine;

namespace DreamIsland.Farming
{
    /// <summary>
    /// A single plantable plot. Growth progress is advanced in game minutes
    /// (via AdvanceGameMinutes, called by GameTimeManager once it exists) so
    /// crops grow at the same rate whether or not the player is nearby.
    /// </summary>
    public class FarmingPlot : MonoBehaviour, IInteractable
    {
        [SerializeField] private string plotId;

        private CropDefinition crop;
        private float growthProgressMinutes;
        private bool isWatered;

        public string PlotId => plotId;
        public bool IsPlanted => crop != null;
        public bool IsWatered => isWatered;
        public float GrowthProgressMinutes => growthProgressMinutes;

        public CropStage Stage
        {
            get
            {
                if (crop == null) return CropStage.Seed;
                float t = growthProgressMinutes / crop.growthDurationMinutes;
                if (t >= 1f) return CropStage.Harvestable;
                if (t >= 0.75f) return CropStage.Mature;
                if (t >= 0.25f) return CropStage.Growing;
                if (t > 0f) return CropStage.Sprout;
                return CropStage.Seed;
            }
        }

        public void Plant(CropDefinition cropDefinition)
        {
            if (IsPlanted)
            {
                return;
            }

            crop = cropDefinition;
            growthProgressMinutes = 0f;
            isWatered = false;
        }

        public void Water()
        {
            isWatered = true;
        }

        /// <summary>Called once per in-game day by GameTimeManager/WeatherManager.</summary>
        public void ResetDailyWater()
        {
            isWatered = false;
        }

        public void AdvanceGameMinutes(float gameMinutesElapsed)
        {
            if (!IsPlanted || Stage == CropStage.Harvestable)
            {
                return;
            }

            if (!crop.requiresDailyWatering || isWatered)
            {
                growthProgressMinutes += gameMinutesElapsed;
            }
        }

        public string GetInteractionPrompt()
        {
            if (!IsPlanted) return "Plant seed";
            if (Stage == CropStage.Harvestable) return $"Harvest {crop.harvestItem.displayName}";
            if (!isWatered) return "Water";
            return string.Empty;
        }

        public bool CanInteract(GameObject interactor)
        {
            return !IsPlanted || Stage == CropStage.Harvestable || !isWatered;
        }

        public void Interact(GameObject interactor)
        {
            if (!IsPlanted)
            {
                return;
            }

            if (Stage == CropStage.Harvestable)
            {
                Harvest(interactor);
            }
            else if (!isWatered)
            {
                Water();
            }
        }

        private void Harvest(GameObject interactor)
        {
            var inventory = interactor.GetComponent<Inventory.InventoryService>();
            inventory?.TryAddItem(crop.harvestItem.itemId, crop.harvestQuantity, out _);

            crop = null;
            growthProgressMinutes = 0f;
            isWatered = false;
        }

        /// <summary>Used by SaveManager to restore state without re-running growth logic.</summary>
        public void ApplySavedState(CropDefinition cropDefinition, float progressMinutes, bool watered)
        {
            crop = cropDefinition;
            growthProgressMinutes = progressMinutes;
            isWatered = watered;
        }
    }
}
