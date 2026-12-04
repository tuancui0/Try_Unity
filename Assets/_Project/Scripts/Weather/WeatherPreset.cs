using DreamIsland.Environment;
using UnityEngine;

namespace DreamIsland.Weather
{
    [CreateAssetMenu(menuName = "DreamIsland/Weather/Weather Preset")]
    public class WeatherPreset : ScriptableObject
    {
        public string weatherId;
        public string displayName;

        [Tooltip("Sky mood this weather nudges toward, e.g. Rain dims toward an overcast look.")]
        public SkyPreset skyPresetReference;

        public bool overrideFog;
        public Color fogColorOverride = Color.gray;

        [Range(0f, 1f)] public float windStrength;
        [Range(0f, 1f)] public float rainIntensity;

        public AudioClip ambientAudio;
        public float transitionDuration = 3f;
    }
}
