using UnityEngine;

namespace DreamIsland.Core
{
    /// <summary>
    /// Entry point for the Bootstrap scene. Ensures core singletons exist,
    /// then hands control to GameStateManager. Must not contain gameplay rules.
    /// </summary>
    public class GameBootstrap : MonoBehaviour
    {
        [SerializeField] private GameStateManager gameStateManagerPrefab;

        private void Awake()
        {
            if (GameStateManager.Instance == null)
            {
                if (gameStateManagerPrefab != null)
                {
                    Instantiate(gameStateManagerPrefab);
                }
                else
                {
                    new GameObject(nameof(GameStateManager)).AddComponent<GameStateManager>();
                }
            }

            DontDestroyOnLoad(GameStateManager.Instance.gameObject);
        }

        private void Start()
        {
            GameStateManager.Instance.SetState(GameState.MainMenu);
        }
    }
}
