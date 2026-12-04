using System.Collections;
using UnityEngine;

namespace DreamIsland.Environment
{
    /// <summary>
    /// The ONLY script allowed to write to the imported BOXOPHOBIC Skybox material
    /// (GDD 6.5, rule 5 — WeatherManager must not touch it directly).
    ///
    /// Property names below were verified against the actual imported shader source
    /// (Assets/BOXOPHOBIC/Skybox Cubemap Extended/Core/Shaders/Skybox Cubemap Blend.shader),
    /// per GDD 5.1/13 — never guessed. The material assigned here must use the
    /// "Skybox/Cubemap Blend" shader, which exposes:
    ///   _Tex, _Tex_Blend (CUBE)   — the two cubemaps to crossfade between
    ///   _CubemapTransition (0-1) — blend factor, 0 = _Tex, 1 = _Tex_Blend
    ///   _Exposure (0-8), _TintColor (Color), _Rotation (0-360)
    /// </summary>
    public class SkyboxExtendedAdapter : MonoBehaviour
    {
        private static readonly int TexId = Shader.PropertyToID("_Tex");
        private static readonly int TexBlendId = Shader.PropertyToID("_Tex_Blend");
        private static readonly int TransitionId = Shader.PropertyToID("_CubemapTransition");
        private static readonly int ExposureId = Shader.PropertyToID("_Exposure");
        private static readonly int TintColorId = Shader.PropertyToID("_TintColor");
        private static readonly int RotationId = Shader.PropertyToID("_Rotation");

        [SerializeField] private Material skyboxExtendedMaterial;
        [SerializeField] private float defaultTransitionSeconds = 3f;

        private SkyPreset currentPreset;
        private Coroutine transitionRoutine;

        public void ApplyPreset(SkyPreset preset)
        {
            ApplyPreset(preset, defaultTransitionSeconds);
        }

        public void ApplyPreset(SkyPreset preset, float transitionSeconds)
        {
            if (skyboxExtendedMaterial == null || preset == null || preset.cubemap == null)
            {
                return;
            }

            if (transitionRoutine != null)
            {
                StopCoroutine(transitionRoutine);
            }

            if (currentPreset == null || transitionSeconds <= 0f)
            {
                // First preset ever, or an instant cut: write directly, no blend.
                skyboxExtendedMaterial.SetTexture(TexId, preset.cubemap);
                skyboxExtendedMaterial.SetFloat(TransitionId, 0f);
                ApplyNonBlendedProperties(preset);
                currentPreset = preset;
                return;
            }

            transitionRoutine = StartCoroutine(CrossfadeTo(preset, transitionSeconds));
        }

        private IEnumerator CrossfadeTo(SkyPreset preset, float transitionSeconds)
        {
            skyboxExtendedMaterial.SetTexture(TexBlendId, preset.cubemap);

            float elapsed = 0f;
            while (elapsed < transitionSeconds)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / transitionSeconds);
                skyboxExtendedMaterial.SetFloat(TransitionId, t);
                LerpNonBlendedProperties(currentPreset, preset, t);
                yield return null;
            }

            // Collapse the blend back into _Tex so the next transition starts clean.
            skyboxExtendedMaterial.SetTexture(TexId, preset.cubemap);
            skyboxExtendedMaterial.SetFloat(TransitionId, 0f);
            ApplyNonBlendedProperties(preset);
            currentPreset = preset;
            transitionRoutine = null;
        }

        private void ApplyNonBlendedProperties(SkyPreset preset)
        {
            skyboxExtendedMaterial.SetFloat(ExposureId, preset.exposure);
            skyboxExtendedMaterial.SetColor(TintColorId, preset.tintColor);
            skyboxExtendedMaterial.SetFloat(RotationId, preset.rotationDegrees);
        }

        private void LerpNonBlendedProperties(SkyPreset from, SkyPreset to, float t)
        {
            float exposure = from != null ? Mathf.Lerp(from.exposure, to.exposure, t) : to.exposure;
            Color tint = from != null ? Color.Lerp(from.tintColor, to.tintColor, t) : to.tintColor;
            float rotation = from != null ? Mathf.Lerp(from.rotationDegrees, to.rotationDegrees, t) : to.rotationDegrees;

            skyboxExtendedMaterial.SetFloat(ExposureId, exposure);
            skyboxExtendedMaterial.SetColor(TintColorId, tint);
            skyboxExtendedMaterial.SetFloat(RotationId, rotation);
        }
    }
}
