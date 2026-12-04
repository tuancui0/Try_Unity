using System.Collections.Generic;
using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Crafting
{
    [CreateAssetMenu(menuName = "DreamIsland/Crafting/Recipe")]
    public class CraftingRecipe : ScriptableObject
    {
        public string recipeId;
        public ItemDefinition resultItem;
        public int resultQuantity = 1;
        public List<Ingredient> ingredients;
        public string requiredStation;
        public float craftDuration;
    }
}
