using System;
using UnityEngine;

namespace DreamIsland.Survival
{
    /// <summary>
    /// Scene-bound owner of the player's SurvivalStats. Advances decay from elapsed
    /// game time (wired to GameTimeManager once it exists) rather than real time,
    /// and raises events so UI/other systems never need to poll.
    /// </summary>
    public class SurvivalManager : MonoBehaviour
    {
        [SerializeField] private SurvivalStats stats = new SurvivalStats();

        public event Action<SurvivalStats> StatsChanged;

        public SurvivalStats Stats => stats;

        public void AdvanceGameMinutes(float gameMinutesElapsed)
        {
            stats.Tick(gameMinutesElapsed);
            StatsChanged?.Invoke(stats);
        }

        public void RestoreHealth(float amount) => ApplyAndNotify(ref stats.health, amount);
        public void RestoreEnergy(float amount) => ApplyAndNotify(ref stats.energy, amount);
        public void RestoreHunger(float amount) => ApplyAndNotify(ref stats.hunger, amount);
        public void RestoreThirst(float amount) => ApplyAndNotify(ref stats.thirst, amount);

        private void ApplyAndNotify(ref float value, float amount)
        {
            stats.Restore(ref value, amount);
            StatsChanged?.Invoke(stats);
        }
    }
}
