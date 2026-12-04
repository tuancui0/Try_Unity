using UnityEngine;

namespace DreamIsland.Environment
{
    /// <summary>
    /// Static definition for one lighting/sky mood (Sunrise, Noon, Sunset, ...).
    /// The skybox fields map directly onto the verified properties of BOXOPHOBIC's
    /// "Skybox/Cubemap Blend" shader (Assets/BOXOPHOBIC/Skybox Cubemap Extended/Core/Shaders/
    /// Skybox Cubemap Blend.shader): _Tex, _Exposure, _TintColor, _Rotation.
    /// </summary>
    [CreateAssetMenu(menuName = "DreamIsland/Environment/Sky Preset")]
    public class SkyPreset : ScriptableObject
    {
        public string presetId;
        public string displayName;

        [Header("Directional Light")]
        public Color lightColor = Color.white;
        [Range(0f, 8f)] public float lightIntensity = 1f;
        public Vector3 lightRotationEuler;

        [Header("Ambient")]
        public Color ambientColor = Color.gray;

        [Header("Fog")]
        public Color fogColor = Color.gray;
        public float fogDensity = 0.01f;

        [Header("Skybox — maps to Skybox/Cubemap Blend shader properties")]
        public Cubemap cubemap;
        [Range(0f, 8f)] public float exposure = 1f;
        public Color tintColor = new Color(0.5f, 0.5f, 0.5f, 1f);
        [Range(0f, 360f)] public float rotationDegrees;
    }
}
