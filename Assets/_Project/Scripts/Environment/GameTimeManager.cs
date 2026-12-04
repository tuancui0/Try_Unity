using System;
using UnityEngine;

namespace DreamIsland.Environment
{
    /// <summary>
    /// In-game clock. Advances game time from real time, resolves the current
    /// TimePhase from the table in GDD 5.5, and raises events so other systems
    /// (Atmosphere, Survival, Farming) never need to poll CurrentTimeMinutes every frame.
    /// </summary>
    public class GameTimeManager : MonoBehaviour
    {
        private const float MinutesPerDay = 1440f;

        [SerializeField] private float gameDayLengthRealMinutes = 24f;
        [SerializeField] private float startTimeMinutes = 420f; // 07:00

        private bool isPaused;
        private float timeScale = 1f;

        public float CurrentTimeMinutes { get; private set; }
        public int DayCount { get; private set; } = 1;
        public TimePhase CurrentPhase { get; private set; }

        /// <summary>Fired every tick with the game-minutes elapsed since the last tick.</summary>
        public event Action<float> GameMinutesElapsed;
        public event Action<TimePhase, TimePhase> PhaseChanged;
        public event Action<int> DayChanged;

        private void Awake()
        {
            CurrentTimeMinutes = Mathf.Repeat(startTimeMinutes, MinutesPerDay);
            CurrentPhase = ResolvePhase(CurrentTimeMinutes);
        }

        private void Update()
        {
            if (isPaused || gameDayLengthRealMinutes <= 0f)
            {
                return;
            }

            float minutesPerRealSecond = MinutesPerDay / (gameDayLengthRealMinutes * 60f);
            float deltaMinutes = Time.deltaTime * minutesPerRealSecond * timeScale;
            AdvanceTime(deltaMinutes);
        }

        private void AdvanceTime(float deltaMinutes)
        {
            CurrentTimeMinutes += deltaMinutes;
            if (CurrentTimeMinutes >= MinutesPerDay)
            {
                CurrentTimeMinutes -= MinutesPerDay;
                DayCount++;
                DayChanged?.Invoke(DayCount);
            }

            TimePhase newPhase = ResolvePhase(CurrentTimeMinutes);
            if (newPhase != CurrentPhase)
            {
                TimePhase previous = CurrentPhase;
                CurrentPhase = newPhase;
                PhaseChanged?.Invoke(previous, newPhase);
            }

            GameMinutesElapsed?.Invoke(deltaMinutes);
        }

        private static TimePhase ResolvePhase(float minutes)
        {
            float hours = minutes / 60f;
            if (hours >= 5f && hours < 7f) return TimePhase.Sunrise;
            if (hours >= 7f && hours < 11f) return TimePhase.Morning;
            if (hours >= 11f && hours < 15f) return TimePhase.Noon;
            if (hours >= 15f && hours < 17f) return TimePhase.Afternoon;
            if (hours >= 17f && hours < 19f) return TimePhase.Sunset;
            return TimePhase.Night;
        }

        public void SetPaused(bool paused) => isPaused = paused;
        public void SetTimeScale(float scale) => timeScale = Mathf.Max(0f, scale);

        /// <summary>Used by SaveManager to restore time without replaying a full day.</summary>
        public void ApplySavedTime(float minutes, int day)
        {
            CurrentTimeMinutes = Mathf.Repeat(minutes, MinutesPerDay);
            DayCount = Mathf.Max(1, day);
            CurrentPhase = ResolvePhase(CurrentTimeMinutes);
        }
    }
}
