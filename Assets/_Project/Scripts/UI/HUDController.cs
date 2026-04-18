using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Define.Core;
using Define.Player;

namespace Define.UI
{
    /// <summary>
    /// Ana HUD: enerji cubugu, para gostergesi, saat, etkilesim prompt.
    /// Envanter bar'i InventoryUI tarafinden yonetilir, bu ondan sorumlu degil.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private Slider energyBar;
        [SerializeField] private TMP_Text energyText;
        [SerializeField] private TMP_Text hungerText;
        [SerializeField] private TMP_Text thirstText;
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text dayText;

        void Start()
        {
            if (playerStats == null) playerStats = FindFirstObjectByType<PlayerStats>();

            if (playerStats != null)
            {
                playerStats.OnStatsChanged += HandleStatsChanged;
                HandleStatsChanged(playerStats.Energy, playerStats.Hunger, playerStats.Thirst);
            }

            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnMoneyChanged += HandleMoneyChanged;
                HandleMoneyChanged(GameManager.Instance.CurrentMoney);
            }
        }

        void OnDestroy()
        {
            if (playerStats != null) playerStats.OnStatsChanged -= HandleStatsChanged;
            if (GameManager.Instance != null) GameManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
        }

        void Update()
        {
            if (TimeSystem.Instance != null)
            {
                if (clockText != null) clockText.text = TimeSystem.Instance.FormatClock();
                if (dayText != null) dayText.text = $"Gün {TimeSystem.Instance.CurrentDay}";
            }
        }

        private void HandleStatsChanged(float energy, float hunger, float thirst)
        {
            if (energyBar != null) energyBar.value = energy / 100f;
            if (energyText != null) energyText.text = $"Enerji: {Mathf.RoundToInt(energy)}";
            if (hungerText != null) hungerText.text = $"Açlık: {Mathf.RoundToInt(hunger)}";
            if (thirstText != null) thirstText.text = $"Susuzluk: {Mathf.RoundToInt(thirst)}";
        }

        private void HandleMoneyChanged(int money)
        {
            if (moneyText != null) moneyText.text = $"₺ {money:N0}";
        }
    }
}
