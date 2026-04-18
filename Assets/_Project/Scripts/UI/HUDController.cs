using System.Collections;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Define.Core;
using Define.Player;
using Define.Mining;
using Define.Core.Data;

namespace Define.UI
{
    /// <summary>
    /// Ana HUD: enerji, para, saat, gun, alet, derinlik, pickup notification.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Stats")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private Slider energyBar;
        [SerializeField] private TMP_Text energyText;
        [SerializeField] private TMP_Text hungerText;
        [SerializeField] private TMP_Text thirstText;

        [Header("Money / Time")]
        [SerializeField] private TMP_Text moneyText;
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text dayText;

        [Header("Dig")]
        [SerializeField] private TMP_Text toolText;
        [SerializeField] private TMP_Text depthText;
        [SerializeField] private TMP_Text pickupNotificationText;
        [SerializeField] private TMP_Text tiredText;

        [Header("Refs")]
        [SerializeField] private ToolManager toolManager;
        [SerializeField] private DigSiteController digSite;

        private Coroutine pickupCoroutine;
        private Coroutine tiredCoroutine;

        void Start()
        {
            if (playerStats == null) playerStats = FindAnyObjectByType<PlayerStats>();
            if (toolManager == null) toolManager = FindAnyObjectByType<ToolManager>();
            if (digSite == null) digSite = FindAnyObjectByType<DigSiteController>();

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

            if (toolManager != null)
            {
                toolManager.OnToolChanged += HandleToolChanged;
                toolManager.OnTooTired += HandleTooTired;
                HandleToolChanged(toolManager.CurrentTool);
            }

            if (digSite != null)
            {
                digSite.OnDepthChanged += HandleDepthChanged;
                digSite.OnLootCollected += HandleLootCollected;
                digSite.OnDepthTierReached += HandleDepthTierReached;
                HandleDepthChanged(digSite.DepthMeters);
            }

            if (pickupNotificationText != null) pickupNotificationText.gameObject.SetActive(false);
            if (tiredText != null) tiredText.gameObject.SetActive(false);
        }

        void OnDestroy()
        {
            if (playerStats != null) playerStats.OnStatsChanged -= HandleStatsChanged;
            if (GameManager.Instance != null) GameManager.Instance.OnMoneyChanged -= HandleMoneyChanged;
            if (toolManager != null)
            {
                toolManager.OnToolChanged -= HandleToolChanged;
                toolManager.OnTooTired -= HandleTooTired;
            }
            if (digSite != null)
            {
                digSite.OnDepthChanged -= HandleDepthChanged;
                digSite.OnLootCollected -= HandleLootCollected;
                digSite.OnDepthTierReached -= HandleDepthTierReached;
            }
        }

        void Update()
        {
            if (TimeSystem.Instance != null)
            {
                if (clockText != null) clockText.text = TimeSystem.Instance.FormatClock();
                if (dayText != null) dayText.text = $"Gun {TimeSystem.Instance.CurrentDay}";
            }
        }

        void HandleStatsChanged(float energy, float hunger, float thirst)
        {
            if (energyBar != null) energyBar.value = energy / 100f;
            if (energyText != null) energyText.text = $"Enerji: {Mathf.RoundToInt(energy)}";
            if (hungerText != null) hungerText.text = $"Aclik: {Mathf.RoundToInt(hunger)}";
            if (thirstText != null) thirstText.text = $"Susuzluk: {Mathf.RoundToInt(thirst)}";
        }

        void HandleMoneyChanged(int money)
        {
            if (moneyText != null) moneyText.text = $"{money:N0} TL";
        }

        void HandleToolChanged(DigTool tool)
        {
            if (toolText == null || tool == null) return;
            toolText.text = $"Alet: {tool.DisplayName}";
        }

        void HandleDepthChanged(int depthMeters)
        {
            if (depthText == null) return;
            depthText.text = $"Derinlik: {depthMeters}m";
        }

        void HandleDepthTierReached(int tier)
        {
            ShowPickupNotification($"Derinlik Tier {tier} acildi", new Color(1f, 0.85f, 0.3f));
        }

        void HandleLootCollected(ArtifactData art, float cleanMul)
        {
            if (art == null) return;
            string msg = cleanMul > 1f ? $"+ {art.displayName} (temiz)" : $"+ {art.displayName}";
            Color c = LootSpawner.RarityColor(art.rarity);
            ShowPickupNotification(msg, c);
        }

        void HandleTooTired()
        {
            if (tiredCoroutine != null) StopCoroutine(tiredCoroutine);
            tiredCoroutine = StartCoroutine(ShowTiredCoroutine());
        }

        IEnumerator ShowTiredCoroutine()
        {
            if (tiredText == null) yield break;
            tiredText.gameObject.SetActive(true);
            tiredText.text = "Yorgun";
            yield return new WaitForSeconds(0.8f);
            tiredText.gameObject.SetActive(false);
        }

        void ShowPickupNotification(string text, Color color)
        {
            if (pickupNotificationText == null) return;
            if (pickupCoroutine != null) StopCoroutine(pickupCoroutine);
            pickupCoroutine = StartCoroutine(PickupNotificationCoroutine(text, color));
        }

        IEnumerator PickupNotificationCoroutine(string text, Color color)
        {
            pickupNotificationText.gameObject.SetActive(true);
            pickupNotificationText.text = text;
            Color c = color; c.a = 1f;
            pickupNotificationText.color = c;
            float t = 0f;
            const float visibleDur = 0.6f;
            const float fadeDur = 0.6f;
            yield return new WaitForSeconds(visibleDur);
            while (t < fadeDur)
            {
                t += Time.deltaTime;
                c.a = 1f - (t / fadeDur);
                pickupNotificationText.color = c;
                yield return null;
            }
            pickupNotificationText.gameObject.SetActive(false);
        }
    }
}
