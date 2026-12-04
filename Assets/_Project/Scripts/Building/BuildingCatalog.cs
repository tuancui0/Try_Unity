using System.Collections.Generic;
using UnityEngine;

namespace DreamIsland.Building
{
    [CreateAssetMenu(menuName = "DreamIsland/Building/Catalog")]
    public class BuildingCatalog : ScriptableObject
    {
        public List<BuildableDefinition> buildables;

        public BuildableDefinition FindByPrefabId(string prefabId)
        {
            foreach (BuildableDefinition def in buildables)
            {
                if (def != null && def.prefabId == prefabId)
                {
                    return def;
                }
            }

            return null;
        }
    }
}
