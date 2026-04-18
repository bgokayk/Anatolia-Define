using System.Collections.Generic;
using UnityEngine;
using Define.Core.Data;
using Define.Player;

namespace Define.Crafting
{
    /// <summary>
    /// Karavan icindeki calisma masasi. IInteractable — E ile acilir.
    /// Tarif listesi verilir, oyuncu envanter + gerekli itemler varsa uretim yapar.
    /// Su an placeholder: Interact log yazar, tarif sayisini gosterir.
    /// UI entegrasyonu ayri task.
    /// </summary>
    public class CraftingStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private List<RecipeData> availableRecipes = new List<RecipeData>();
        [SerializeField] private string stationName = "Calisma Masasi";

        public IReadOnlyList<RecipeData> Recipes => availableRecipes;

        public string GetInteractPrompt()
        {
            return $"[E] {stationName} ({availableRecipes.Count} tarif)";
        }

        public void Interact(GameObject interactor)
        {
            Debug.Log($"[CraftingStation] {stationName} acildi. Tarif sayisi: {availableRecipes.Count}");
            // TODO: UI acilsin, tarif secimi / uretim baslat
            foreach (var r in availableRecipes)
            {
                if (r == null) continue;
                Debug.Log($"  - {(r.output != null ? r.output.displayName : "?")} ({r.craftTime}s, {r.energyCost} energy)");
            }
        }

        /// <summary>Belirli bir tarifi tetikleme (UI tarafindan cagrilir). Su an stub.</summary>
        public bool TryCraft(RecipeData recipe, InventorySystem inv, PlayerStats stats)
        {
            if (recipe == null || inv == null) return false;
            // Girdileri kontrol et
            foreach (var req in recipe.inputs)
            {
                if (req.item == null) continue;
                if (!inv.HasItem(req.item, req.amount)) return false;
            }
            // Girdileri tuket
            foreach (var req in recipe.inputs)
            {
                if (req.item == null) continue;
                inv.RemoveItem(req.item, req.amount);
            }
            // Enerji azalt
            if (stats != null) stats.DrainEnergy(recipe.energyCost);
            // Ciktiyi ver
            if (recipe.output != null)
                inv.AddItem(recipe.output, recipe.outputAmount);
            return true;
        }
    }
}
