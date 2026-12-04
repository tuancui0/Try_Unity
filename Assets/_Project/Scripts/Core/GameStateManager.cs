using System;
using UnityEngine;

namespace DreamIsland.Core
{
    /// <summary>
    /// Single authoritative source of the current high-level game state.
    /// Gameplay and UI systems react to <see cref="StateChanged"/> instead of polling.
    /// </summary>
    public class GameStateManager : MonoBehaviour
    {
        public static GameStateManager Instance { get; private set; }

        public GameState CurrentState { get; private set; } = GameState.Loading;

        public event Action<GameState, GameState> StateChanged;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }

            Instance = this;
        }

        public void SetState(GameState newState)
        {
            if (newState == CurrentState)
            {
                return;
            }

            GameState previous = CurrentState;
            CurrentState = newState;
            StateChanged?.Invoke(previous, newState);
        }

        public bool IsPlaying => CurrentState == GameState.Playing;
        public bool IsPaused => CurrentState == GameState.Paused;
    }
}
