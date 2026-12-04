using DreamIsland.Inventory;
using UnityEngine;

namespace DreamIsland.Crafting
{
    /// <summary>
    /// Validates and executes crafting transactions. Must not depend on Crafting UI
    /// (GDD 6.5, rule 4). The transaction is atomic: every ingredient is checked
    /// before anything is consumed, so a failed craft never partially eats materials.
    /// </summary>
    public class CraftingService : MonoBehaviour
    {
        [SerializeField] private InventoryService inventoryService;

        public bool CanCraft(CraftingRecipe recipe)
        {
            if (recipe == null || inventoryService == null)
            {
                return false;
            }

            foreach (Ingredient ingredient in recipe.ingredients)
            {
                if (ingredient.item == null || !inventoryService.HasItem(ingredient.item.itemId, ingredient.quantity))
                {
                    return false;
                }
            }

            return true;
        }

        public bool TryCraft(CraftingRecipe recipe)
        {
            if (!CanCraft(recipe))
            {
                return false;
            }

            foreach (Ingredient ingredient in recipe.ingredients)
            {
                inventoryService.TryRemoveItem(ingredient.item.itemId, ingredient.quantity);
            }

            inventoryService.TryAddItem(recipe.resultItem.itemId, recipe.resultQuantity, out _);
            return true;
        }
    }
}
