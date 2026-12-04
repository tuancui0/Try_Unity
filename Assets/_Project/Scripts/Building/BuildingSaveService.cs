using System.Collections.Generic;
using DreamIsland.SaveSystem;
using UnityEngine;

namespace DreamIsland.Building
{
    /// <summary>Converts live PlacedObjects to/from the save format. Holds no gameplay rules.</summary>
    public class BuildingSaveService : MonoBehaviour
    {
        [SerializeField] private ConstructionService constructionService;
        [SerializeField] private BuildingCatalog catalog;

        public List<BuildingSaveData> CaptureState()
        {
            var result = new List<BuildingSaveData>();
            foreach (PlacedObject placed in constructionService.PlacedObjects)
            {
                Transform t = placed.transform;
                result.Add(new BuildingSaveData
                {
                    placedObjectId = placed.PlacedObjectId,
                    prefabId = placed.PrefabId,
                    positionX = t.position.x,
                    positionY = t.position.y,
                    positionZ = t.position.z,
                    rotationY = t.eulerAngles.y
                });
            }

            return result;
        }

        public void RestoreState(List<BuildingSaveData> savedObjects)
        {
            foreach (BuildingSaveData data in savedObjects)
            {
                BuildableDefinition definition = catalog.FindByPrefabId(data.prefabId);
                if (definition == null || definition.placedPrefab == null)
                {
                    Debug.LogWarning($"BuildingSaveService: missing buildable for prefabId '{data.prefabId}', skipping.");
                    continue;
                }

                Vector3 position = new Vector3(data.positionX, data.positionY, data.positionZ);
                Quaternion rotation = Quaternion.Euler(0f, data.rotationY, 0f);

                GameObject instance = Instantiate(definition.placedPrefab, position, rotation);
                PlacedObject placed = instance.GetComponent<PlacedObject>();
                if (placed == null)
                {
                    placed = instance.AddComponent<PlacedObject>();
                }

                placed.Initialize(data.prefabId, data.placedObjectId);
                constructionService.RegisterExisting(placed);
            }
        }
    }
}
