using System.Collections.Generic;
using UnityEngine;
using Define.Core.Data;

namespace Define.Shop
{
    /// <summary>
    /// Tek bir rafin yonetimi. Altinda birden fazla ShelfSlot child bulunur.
    /// Start'ta ShopManager.licensedProducts'tan rastgele urun atamaya yarar (prototype).
    /// </summary>
    public class ShelfSystem : MonoBehaviour
    {
        [SerializeField] private List<ShelfSlot> slots = new List<ShelfSlot>();
        [SerializeField] private List<ProductData> initialProducts = new List<ProductData>();
        [SerializeField] private bool autoFillOnStart = true;

        void Start()
        {
            if (slots.Count == 0) slots.AddRange(GetComponentsInChildren<ShelfSlot>(true));
            if (autoFillOnStart) AutoFill();
        }

        public void AutoFill()
        {
            if (initialProducts == null || initialProducts.Count == 0) return;
            foreach (var slot in slots)
            {
                if (slot == null) continue;
                var p = initialProducts[Random.Range(0, initialProducts.Count)];
                slot.SetProduct(p);
                slot.Restock(Random.Range(2, 7));
            }
        }
    }
}
