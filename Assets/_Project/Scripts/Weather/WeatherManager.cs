using System;
using System.Collections.Generic;
using UnityEngine;

namespace DreamIsland.Weather
{
    /// <summary>
    /// Tracks the current weather state and its effect parameters (wind, rain, audio).
    /// Must NOT write to the skybox material directly (GDD 6.5, rule 5) — it only
    /// publishes WeatherChanged; AtmosphereController resolves the final combined
    /// visual atmosphere using both this and GameTimeManager.
    /// </summary>
    public class WeatherManager : MonoBehaviour
    {
        [SerializeField] private List<WeatherPreset> weatherPresets;
        [SerializeField] private WeatherPreset startingWeather;

        public WeatherPreset CurrentWeather { get; private set; }

        public event Action<WeatherPreset, WeatherPreset> WeatherChanged;

        private void Awake()
        {
            CurrentWeather = startingWeather;
        }

        public void SetWeather(string weatherId)
        {
            WeatherPreset preset = weatherPresets.Find(w => w.weatherId == weatherId);
            if (preset == null || preset == CurrentWeather)
            {
                return;
            }

            WeatherPreset previous = CurrentWeather;
            CurrentWeather = preset;
            WeatherChanged?.Invoke(previous, preset);
        }

        /// <summary>Used by SaveManager to restore weather without playing a transition.</summary>
        public void ApplySavedWeather(string weatherId)
        {
            WeatherPreset preset = weatherPresets.Find(w => w.weatherId == weatherId);
            if (preset != null)
            {
                CurrentWeather = preset;
            }
        }
    }
}
