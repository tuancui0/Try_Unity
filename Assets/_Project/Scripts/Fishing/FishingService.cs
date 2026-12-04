using System;
using System.Collections;
using System.Collections.Generic;
using DreamIsland.Inventory;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DreamIsland.Fishing
{
    /// <summary>
    /// Drives the cast → wait → bite → catch/fail loop as a state machine, without
    /// assuming any particular input binding — the component that reads player
    /// input (built once the Input System package is confirmed) just calls
    /// ResolveCatchAttempt() during the Biting window. Kept deliberately gentle
    /// per GDD 2.11: a long bite window, a difficulty that only nudges the odds.
    /// </summary>
    public class FishingService : MonoBehaviour
    {
        [SerializeField] private InventoryService inventoryService;
        [SerializeField] private float minWaitSeconds = 1.5f;
        [SerializeField] private float maxWaitSeconds = 4f;
        [SerializeField] private float biteWindowSeconds = 1.5f;

        public FishingState State { get; private set; } = FishingState.Idle;
        public FishDefinition CurrentFish { get; private set; }

        public event Action<FishDefinition> FishBiting;
        public event Action<FishDefinition, bool> CatchResolved;

        public void BeginFishing(List<FishDefinition> availablePool)
        {
            if (State != FishingState.Idle || availablePool == null || availablePool.Count == 0)
            {
                return;
            }

            CurrentFish = availablePool[Random.Range(0, availablePool.Count)];
            StartCoroutine(FishingSequence());
        }

        public bool ResolveCatchAttempt()
        {
            if (State != FishingState.Biting)
            {
                return false;
            }

            StopAllCoroutines();
            bool success = Random.value >= CurrentFish.catchDifficulty;
            Resolve(success);
            return success;
        }

        private IEnumerator FishingSequence()
        {
            State = FishingState.Casting;
            yield return new WaitForSeconds(0.5f);

            State = FishingState.Waiting;
            yield return new WaitForSeconds(Random.Range(minWaitSeconds, maxWaitSeconds));

            State = FishingState.Biting;
            FishBiting?.Invoke(CurrentFish);
            yield return new WaitForSeconds(biteWindowSeconds);

            // Player did not react in time.
            Resolve(false);
        }

        private void Resolve(bool success)
        {
            State = FishingState.Resolved;

            if (success && inventoryService != null && CurrentFish.resultItem != null)
            {
                inventoryService.TryAddItem(CurrentFish.resultItem.itemId, 1, out _);
            }

            CatchResolved?.Invoke(CurrentFish, success);
            CurrentFish = null;
            State = FishingState.Idle;
        }
    }
}
