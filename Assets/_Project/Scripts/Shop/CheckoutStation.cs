using UnityEngine;
using Define.Player;

namespace Define.Shop
{
    /// <summary>
    /// Kasa. Musteri kuyrugu oluturur, siradaki musteri urununu banda koyar.
    /// Oyuncu (veya Cashier personeli) her urunu Space tusuyla/E ile "gecirir".
    /// Prototype: musteri geldiginde sadece Debug.Log, satis ShopManager uzerinden.
    /// Tam implementasyon ayri task.
    /// </summary>
    public class CheckoutStation : MonoBehaviour, IInteractable
    {
        [SerializeField] private string stationName = "Kasa";
        [SerializeField] private bool hasCustomerWaiting = false;

        public string GetInteractPrompt()
        {
            if (!hasCustomerWaiting) return $"[E] {stationName}";
            return $"[E] Musteriyi isle";
        }

        public void Interact(GameObject interactor)
        {
            if (!hasCustomerWaiting)
            {
                Debug.Log($"[{stationName}] Kuyrukta musteri yok.");
                return;
            }
            // TODO: siradaki musteriden cart alip tek tek gecirme
            Debug.Log($"[{stationName}] Musteri islendi (stub).");
            hasCustomerWaiting = false;
        }

        /// <summary>CustomerAI tarafindan cagrilir — kuyruga giris.</summary>
        public void EnqueueCustomer()
        {
            hasCustomerWaiting = true;
        }
    }
}
