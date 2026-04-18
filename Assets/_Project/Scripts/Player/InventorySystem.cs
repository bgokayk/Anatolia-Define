using System;
using System.Collections.Generic;
using UnityEngine;
using Define.Core;
using Define.Core.Data;

namespace Define.Player
{
    /// <summary>
    /// Oyuncunun envanteri. MAX_INVENTORY_SLOTS ile sinirli. Dictionary of ItemData -> count.
    /// Tek bir kaynaga baglanmak icin simple singleton.
    /// </summary>
    public class InventorySystem : MonoBehaviour
    {
        public static InventorySystem Instance { get; private set; }

        [SerializeField] private int maxSlots = GameConstants.MAX_INVENTORY_SLOTS;

        private readonly Dictionary<ItemData, int> items = new Dictionary<ItemData, int>();

        public event Action OnInventoryChanged;

        public int MaxSlots => maxSlots;
        public int UsedSlots => items.Count;
        public bool IsFull => items.Count >= maxSlots;
        public IReadOnlyDictionary<ItemData, int> Items => items;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>Envanterde verilen item'den en az 'amount' kadar var mi?</summary>
        public bool HasItem(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return false;
            return items.TryGetValue(item, out int current) && current >= amount;
        }

        /// <summary>Ekleme basarili mi? Stack sinirlarini ve slot kapasitesini kontrol eder.</summary>
        public bool AddItem(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return false;

            if (items.TryGetValue(item, out int current))
            {
                if (item.isStackable && current + amount <= item.maxStack)
                {
                    items[item] = current + amount;
                    OnInventoryChanged?.Invoke();
                    return true;
                }
                // Stack dolu veya stackable degil — ekstra slot gerekir
                if (!item.isStackable || IsFull) return false;
                items[item] = current + amount;
                OnInventoryChanged?.Invoke();
                return true;
            }
            else
            {
                if (IsFull) return false;
                items[item] = amount;
                OnInventoryChanged?.Invoke();
                return true;
            }
        }

        public bool RemoveItem(ItemData item, int amount = 1)
        {
            if (item == null || amount <= 0) return false;
            if (!items.TryGetValue(item, out int current) || current < amount) return false;

            int newCount = current - amount;
            if (newCount <= 0) items.Remove(item);
            else items[item] = newCount;
            OnInventoryChanged?.Invoke();
            return true;
        }

        public int GetCount(ItemData item)
        {
            if (item == null) return 0;
            return items.TryGetValue(item, out int current) ? current : 0;
        }

        public void Clear()
        {
            items.Clear();
            OnInventoryChanged?.Invoke();
        }
    }
}
