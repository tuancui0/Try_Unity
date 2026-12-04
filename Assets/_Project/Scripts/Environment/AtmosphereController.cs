using System;
using System.Collections.Generic;
using DreamIsland.Weather;
using UnityEngine;

namespace DreamIsland.Environment
{
    /// <summary>
    /// The single place that resolves time + weather into the final visual atmosphere
    /// (GDD 6.5, rule 5 and 5.3). Nothing else should write to the directional light,
    /// RenderSettings fog/ambient, or the skybox material.
    /// </summary>
    public class AtmosphereController : MonoBehaviour
    {
        [Serializable]
        private class PhaseSkyMapping
        {
            public TimePhase phase;
            public SkyPreset preset;
        }

        [SerializeField] private GameTimeManager timeManager;
        [SerializeField] private WeatherManager weatherManager;
        [SerializeField] private Light sunLight;
        [SerializeField] private SkyboxExtendedAdapter skyboxAdapter;
        [SerializeField] private List<PhaseSkyMapping> phasePresets;

        private void OnEnable()
        {
            if (timeManager != null)
            {
                timeManager.PhaseChanged += OnPhaseChanged;
            }

            if (weatherManager != null)
            {
                weatherManager.WeatherChanged += OnWeatherChanged;
            }
        }

        private void OnDisable()
        {
            if (timeManager != null)
            {
                timeManager.PhaseChanged -= OnPhaseChanged;
            }

            if (weatherManager != null)
            {
                weatherManager.WeatherChanged -= OnWeatherChanged;
            }
        }

        private void Start()
        {
            ResolveAtmosphere();
        }

        private void OnPhaseChanged(TimePhase previous, TimePhase next) => ResolveAtmosphere();
        private void OnWeatherChanged(WeatherPreset previous, WeatherPreset next) => ResolveAtmosphere();

        /// <summary>
        /// Applies the current phase's SkyPreset to light/fog/ambient, with the
        /// current weather allowed to override fog. Runs only on phase/weather
        /// change events, never per-frame, per the GDD 5.5 performance note.
        /// </summary>
        private void ResolveAtmosphere()
        {
            if (timeManager == null)
            {
                return;
            }

            SkyPreset preset = GetPresetForPhase(timeManager.CurrentPhase);
            if (preset == null)
            {
                return;
            }

            if (sunLight != null)
            {
                sunLight.color = preset.lightColor;
                sunLight.intensity = preset.lightIntensity;
                sunLight.transform.rotation = Quaternion.Euler(preset.lightRotationEuler);
            }

            WeatherPreset weather = weatherManager != null ? weatherManager.CurrentWeather : null;
            RenderSettings.fogColor = weather != null && weather.overrideFog ? weather.fogColorOverride : preset.fogColor;
            RenderSettings.fogDensity = preset.fogDensity;
            RenderSettings.ambientLight = preset.ambientColor;

            skyboxAdapter?.ApplyPreset(preset);
        }

        private SkyPreset GetPresetForPhase(TimePhase phase)
        {
            foreach (PhaseSkyMapping mapping in phasePresets)
            {
                if (mapping.phase == phase)
                {
                    return mapping.preset;
                }
            }

            return null;
        }
    }
}
