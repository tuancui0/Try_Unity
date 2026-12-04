using System;
using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>Attached to every instantiated buildable so SaveManager has a stable id to persist against.</summary>
    public class PlacedObject : MonoBehaviour
    {
        [SerializeField] private string placedObjectId;
        [SerializeField] private string prefabId;

        public string PlacedObjectId => placedObjectId;
        public string PrefabId => prefabId;

        public void Initialize(string newPrefabId, string existingId = null)
        {
            prefabId = newPrefabId;
            placedObjectId = string.IsNullOrEmpty(existingId) ? Guid.NewGuid().ToString() : existingId;
        }
    }
}
