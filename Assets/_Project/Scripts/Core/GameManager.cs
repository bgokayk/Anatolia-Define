using System;
using UnityEngine;

namespace Define.Core
{
    /// <summary>
    /// Oyunun merkezi singleton'i. Tek sahneye baglanir, scene gecislerinde kalir.
    /// Para, global durum ve diger alt sistemlere erisim noktasi.
    /// </summary>
    public class GameManager : MonoBehaviour
    {
        public static GameManager Instance { get; private set; }

        [SerializeField] private int currentMoney = 0;
        /// <summary>Para degistiginde yayilir (yeni miktar).</summary>
        public event Action<int> OnMoneyChanged;

        public int CurrentMoney => currentMoney;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        /// <summary>Positif veya negatif miktar eklenebilir; negatif eklemede bakiye 0'in altina dusmez.</summary>
        public void AddMoney(int amount)
        {
            int newAmount = currentMoney + amount;
            if (newAmount < 0) newAmount = 0;
            if (newAmount == currentMoney) return;
            currentMoney = newAmount;
            OnMoneyChanged?.Invoke(currentMoney);
        }
    }
}
