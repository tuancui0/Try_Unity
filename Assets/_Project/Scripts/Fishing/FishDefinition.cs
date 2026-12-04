using DreamIsland.Inventory;
using DreamIsland.Weather;
using UnityEngine;

namespace DreamIsland.Fishing
{
    [CreateAssetMenu(menuName = "DreamIsland/Fishing/Fish")]
    public class FishDefinition : ScriptableObject
    {
        public string fishId;
        public string displayName;
        public Sprite icon;
        public ItemDefinition resultItem;

        public FishHabitat habitat;
        public FishRarity rarity;

        [Tooltip("In-game hours, 0-24, inclusive-exclusive. Leave as 0,24 for 'any time'.")]
        public float availableFromHour;
        public float availableToHour = 24f;

        [Tooltip("Optional: leave empty to allow any weather.")]
        public WeatherPreset preferredWeather;

        [Range(0f, 1f)] public float catchDifficulty = 0.3f;
        public int foodValue = 10;

        [TextArea] public string journalDescription;
    }
}
