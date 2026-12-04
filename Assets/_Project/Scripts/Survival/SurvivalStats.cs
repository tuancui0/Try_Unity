using System;

namespace DreamIsland.Survival
{
    /// <summary>
    /// Plain data + decay logic for the four survival values. No Unity dependency,
    /// so it can be unit-tested and reused independently of the scene-bound manager.
    /// </summary>
    [Serializable]
    public class SurvivalStats
    {
        public const float Min = 0f;
        public const float Max = 100f;

        public float health = Max;
        public float energy = Max;
        public float hunger = Max;
        public float thirst = Max;

        public float healthDecayPerMinute = 0f;
        public float energyDecayPerMinute = 0.5f;
        public float hungerDecayPerMinute = 0.6f;
        public float thirstDecayPerMinute = 0.8f;

        /// <summary>Below this fraction of Max, efficiency drops and a warning should show.</summary>
        public float lowWarningThreshold = 0.2f;

        public void Tick(float gameMinutesElapsed)
        {
            hunger = Clamp(hunger - hungerDecayPerMinute * gameMinutesElapsed);
            thirst = Clamp(thirst - thirstDecayPerMinute * gameMinutesElapsed);
            energy = Clamp(energy - energyDecayPerMinute * gameMinutesElapsed);

            // Health only drains when hunger or thirst has already bottomed out; never a surprise spike.
            if (hunger <= Min || thirst <= Min)
            {
                health = Clamp(health - healthDecayPerMinute * gameMinutesElapsed - 0.1f * gameMinutesElapsed);
            }
        }

        public void Restore(ref float value, float amount)
        {
            value = Clamp(value + amount);
        }

        public bool IsLow(float value) => value <= Max * lowWarningThreshold;

        private static float Clamp(float value)
        {
            if (value < Min) return Min;
            if (value > Max) return Max;
            return value;
        }
    }
}
