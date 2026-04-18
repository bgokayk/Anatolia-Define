using UnityEngine;
using Define.Core.Data;
using Define.Player;

namespace Define.Shop
{
    /// <summary>
    /// Dukkan rafinda tek bir urunun yerlestirildigi slot.
    /// Oyuncu (veya Stocker personeli) ShopManager stogundan urun koyar.
    /// Turistler buradan alir — slotStock azalir, ShopManager.SellOne cagrilir.
    /// </summary>
    public class ShelfSlot : MonoBehaviour, IInteractable
    {
        [SerializeField] private ProductData assignedProduct;
        [SerializeField] private int slotCapacity = 8;
        [SerializeField] private int currentStock = 0;

        public ProductData AssignedProduct => assignedProduct;
        public int CurrentStock => currentStock;
        public bool IsEmpty => currentStock == 0;
        public bool IsFull => currentStock >= slotCapacity;

        public void SetProduct(ProductData product)
        {
            assignedProduct = product;
            currentStock = 0;
        }

        /// <summary>Slota urun ekler (depodan). Capacity asilmaz.</summary>
        public int Restock(int amount)
        {
            if (assignedProduct == null || amount <= 0) return 0;
            int canTake = Mathf.Min(amount, slotCapacity - currentStock);
            currentStock += canTake;
            return canTake;
        }

        /// <summary>Musteri aldi (veya personel aldi, satis yapildi).</summary>
        public bool TakeOne()
        {
            if (currentStock <= 0) return false;
            currentStock--;
            return true;
        }

        public string GetInteractPrompt()
        {
            if (assignedProduct == null) return "[E] Urun ata";
            return $"[E] {assignedProduct.displayName} ({currentStock}/{slotCapacity})";
        }

        public void Interact(GameObject interactor)
        {
            // Oyuncu slotu tiklarsa: ShopManager'dan urun transferi (prototype)
            var shop = ShopManager.Instance;
            if (shop == null || assignedProduct == null) return;
            int available = shop.GetStock(assignedProduct);
            if (available <= 0) return;
            int restocked = Restock(1);
            if (restocked > 0)
            {
                // Shop stock'undan dus (sagli yol: AddStock negatif ile, ya da ayri method)
                shop.AddStock(assignedProduct, -restocked);
            }
        }
    }
}
