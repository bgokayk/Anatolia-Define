using System;
using System.Collections.Generic;
using UnityEngine;
using Define.Core;
using Define.Core.Data;

namespace Define.Shop
{
    /// <summary>
    /// Dukkanin merkezi kontrol noktasi. Ruhsat alinmis urunler, stok, gelir kayitlari.
    /// Singleton. Checkout, ShelfSlot, CustomerAI buna baglanir.
    /// </summary>
    public class ShopManager : MonoBehaviour
    {
        public static ShopManager Instance { get; private set; }

        [Header("Licensed Products")]
        [SerializeField] private List<ProductData> licensedProducts = new List<ProductData>();

        [Header("Stock")]
        [SerializeField] private Dictionary<ProductData, int> stock = new Dictionary<ProductData, int>();

        public event Action<ProductData, int> OnStockChanged;
        public event Action<ProductData, int> OnSale; // (product, amountEarned)

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public bool IsLicensed(ProductData product) => licensedProducts.Contains(product);

        public void BuyLicense(ProductData product)
        {
            if (product == null || IsLicensed(product)) return;
            if (GameManager.Instance == null || GameManager.Instance.CurrentMoney < product.licenseCost) return;
            GameManager.Instance.AddMoney(-product.licenseCost);
            licensedProducts.Add(product);
        }

        public bool AddStock(ProductData product, int amount)
        {
            if (product == null || amount <= 0) return false;
            if (!IsLicensed(product)) return false;
            stock.TryGetValue(product, out int current);
            stock[product] = current + amount;
            OnStockChanged?.Invoke(product, stock[product]);
            return true;
        }

        public bool SellOne(ProductData product)
        {
            if (product == null) return false;
            if (!stock.TryGetValue(product, out int current) || current <= 0) return false;
            stock[product] = current - 1;
            int earned = product.sellPrice;
            GameManager.Instance?.AddMoney(earned);
            OnStockChanged?.Invoke(product, stock[product]);
            OnSale?.Invoke(product, earned);
            EventBus.Publish("ProductSold", product);
            return true;
        }

        public int GetStock(ProductData product)
        {
            return stock.TryGetValue(product, out int c) ? c : 0;
        }
    }
}
