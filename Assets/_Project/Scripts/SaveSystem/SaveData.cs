using System;
using System.Collections.Generic;

namespace DreamIsland.SaveSystem
{
    [Serializable]
    public class SaveData
    {
        public int saveVersion = 1;
        public string saveTimestamp;

        public PlayerSaveData playerData = new PlayerSaveData();
        public InventorySaveData inventoryData = new InventorySaveData();
        public SurvivalSaveData survivalData = new SurvivalSaveData();
        public WorldTimeSaveData worldTimeData = new WorldTimeSaveData();
        public WeatherSaveData weatherData = new WeatherSaveData();
        public List<BuildingSaveData> buildingData = new List<BuildingSaveData>();
        public List<FarmingSaveData> farmingData = new List<FarmingSaveData>();
        public ExplorationSaveData explorationData = new ExplorationSaveData();
    }

    [Serializable]
    public class PlayerSaveData
    {
        public float positionX;
        public float positionY;
        public float positionZ;
        public float rotationY;
    }

    [Serializable]
    public class InventorySlotSaveData
    {
        public string itemId;
        public int quantity;
    }

    [Serializable]
    public class InventorySaveData
    {
        public List<InventorySlotSaveData> slots = new List<InventorySlotSaveData>();
    }

    [Serializable]
    public class SurvivalSaveData
    {
        public float health;
        public float energy;
        public float hunger;
        public float thirst;
    }

    [Serializable]
    public class WorldTimeSaveData
    {
        public float currentTimeMinutes;
        public int dayCount;
    }

    [Serializable]
    public class WeatherSaveData
    {
        public string currentWeatherId;
    }

    [Serializable]
    public class BuildingSaveData
    {
        public string placedObjectId;
        public string prefabId;
        public float positionX;
        public float positionY;
        public float positionZ;
        public float rotationY;
        public string customStateJson;
    }

    [Serializable]
    public class FarmingSaveData
    {
        public string plotId;
        public string cropId;
        public float growthProgressMinutes;
        public bool isWatered;
    }

    [Serializable]
    public class ExplorationSaveData
    {
        public List<string> discoveredLocationIds = new List<string>();
    }
}
