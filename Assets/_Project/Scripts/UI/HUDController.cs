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
    /// Ana HUD kontrol. Eventlere subscribe olur ve UI elementlerini gunceller.
    /// Elemanlar HUDBuilder Editor script tarafindan olusturulup baglanir.
    /// </summary>
    public class HUDController : MonoBehaviour
    {
        [Header("Stat Bars (sol alt)")]
        [SerializeField] private StatBarUI energyBar;
        [SerializeField] private StatBarUI hungerBar;
        [SerializeField] private StatBarUI thirstBar;

        [Header("Info Pills (sag ust)")]
        [SerializeField] private TMP_Text clockText;
        [SerializeField] private TMP_Text dayText;
        [SerializeField] private TMP_Text moneyText;

        [Header("Tool + Depth (sol alt ust / sag alt)")]
        [SerializeField] private TMP_Text toolText;
        [SerializeField] private TMP_Text depthText;

        [Header("Prompt + Notification + Crosshair")]
        [SerializeField] private TMP_Text interactPromptText;
        [SerializeField] private TMP_Text tiredText;
        [SerializeField] private RectTransform pickupNotificationContainer;
        [SerializeField] private GameObject pickupNotificationPrefab;
        [SerializeField] private Image crosshairImage;

        [Header("Refs (auto-wire)")]
        [SerializeField] private PlayerStats playerStats;
        [SerializeField] private ToolManager toolManager;
        [SerializeField] private DigSiteController digSite;
        [SerializeField] private PlayerInteraction playerInteraction;

        private Coroutine tiredCoroutine;

        void Start()
        {
            if (playerStats == null) playerStats = FindAnyObjectByType<PlayerStats>();
            if (toolManager == null) toolManager = FindAnyObjectByType<ToolManager>();
            if (digSite == null) digSite = FindAnyObjectByType<DigSiteController>();
            if (playerInteraction == null) playerInteraction = FindAnyObjectByType<PlayerInteraction>();

            SubscribeEvents();
            InitializeBars();
        }

        void OnDestroy()
        {
            UnsubscribeEvents();
        }

        void Update()
        {
            if (TimeSystem.Instance != null)
            {
                if (clockText != null) clockText.text = $"⏱ {TimeSystem.Instance.FormatClock()}";
                if (dayText != null) dayText.text = $"Gün {TimeSystem.Instance.CurrentDay}";
            }
        }

        void InitializeBars()
        {
            if (energyBar != null) energyBar.Initialize(new Color(0.957f, 0.769f, 0.188f), 200f);
            if (hungerBar != null) hungerBar.Initialize(new Color(0.910f, 0.604f, 0.290f), 200f);
            if (thirstBar != null) thirstBar.Initialize(new Color(0.302f, 0.659f, 0.847f), 200f);

            if (playerStats != null)
                HandleStatsChanged(playerStats.Energy, playerStats.Hunger, playerStats.Thirst);

            if (GameManager.Instance != null)
                HandleMoneyChanged(GameManager.Instance.CurrentMoney);

            if (interactPromptText != null) interactPromptText.gameObject.SetActive(false);
            if (tiredText != null) tiredText.gameObject.SetActive(false);
        }

        void SubscribeEvents()
        {
            if (playerStats != null) playerStats.OnStatsChanged += HandleStatsChanged;
            if (GameManager.Instance != null) GameManager.Instance.OnMoneyChanged += HandleMoneyChanged;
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
            if (playerInteraction != null)
            {
                playerInteraction.OnInteractableInView += HandleInteractableInView;
                playerInteraction.OnNoInteractable += HandleNoInteractable;
            }
        }

        void UnsubscribeEvents()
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
            if (playerInteraction != null)
            {
                playerInteraction.OnInteractableInView -= HandleInteractableInView;
                playerInteraction.OnNoInteractable -= HandleNoInteractable;
            }
        }

        void HandleStatsChanged(float energy, float hunger, float thirst)
        {
            if (energyBar != null) energyBar.SetValue(energy);
            if (hungerBar != null) hungerBar.SetValue(hunger);
            if (thirstBar != null) thirstBar.SetValue(thirst);
        }

        void HandleMoneyChanged(int money)
        {
            if (moneyText != null) moneyText.text = $"💰 {money:N0} ₺";
        }

        void HandleToolChanged(DigTool tool)
        {
            if (toolText == null || tool == null) return;
            string icon = tool.DisplayName == "Kazma" ? "⛏" : tool.DisplayName == "Kurek" ? "🪣" : "🖌";
            toolText.text = $"{icon} {tool.DisplayName}";
        }

        void HandleDepthChanged(int depthMeters)
        {
            if (depthText == null) return;
            depthText.text = $"📏 Derinlik: {depthMeters}m";
        }

        void HandleDepthTierReached(int tier)
        {
            ShowPickupNotification($"Tier {tier} açıldı", new Color(1f, 0.85f, 0.3f));
        }

        void HandleLootCollected(ArtifactData art, float cleanMul)
        {
            if (art == null) return;
            string label = cleanMul > 1f ? $"+ {art.displayName} (temiz)" : $"+ {art.displayName}";
            ShowPickupNotification(label, LootSpawner.RarityColor(art.rarity));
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

        void HandleInteractableInView(IInteractable target, string prompt)
        {
            if (interactPromptText == null) return;
            interactPromptText.text = prompt;
            interactPromptText.gameObject.SetActive(true);
            if (crosshairImage != null) crosshairImage.color = new Color(1f, 0.85f, 0.3f, 0.9f);
        }

        void HandleNoInteractable()
        {
            if (interactPromptText != null) interactPromptText.gameObject.SetActive(false);
            if (crosshairImage != null) crosshairImage.color = new Color(1f, 1f, 1f, 0.7f);
        }

        void ShowPickupNotification(string text, Color color)
        {
            if (pickupNotificationContainer == null) return;
            StartCoroutine(PickupAnim(text, color));
        }

        IEnumerator PickupAnim(string text, Color color)
        {
            // Container altina yeni bir TMP olustur
            var go = new GameObject("PickupItem", typeof(RectTransform));
            go.transform.SetParent(pickupNotificationContainer, false);
            var rt = (RectTransform)go.transform;
            rt.sizeDelta = new Vector2(400, 42);

            var bg = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(rt, false);
            var bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            var bgImg = bg.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.65f);

            var border = new GameObject("Border", typeof(RectTransform), typeof(Image));
            border.transform.SetParent(rt, false);
            var brt = (RectTransform)border.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.sizeDelta = Vector2.zero;
            var bImg = border.GetComponent<Image>();
            bImg.color = new Color(color.r, color.g, color.b, 0f); // kenar simulasyonu icin later

            var txtGo = new GameObject("Text", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(rt, false);
            var trt = (RectTransform)txtGo.transform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.sizeDelta = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = 20f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = color;
            tmp.fontStyle = FontStyles.Bold;

            // Fade in
            float t = 0f;
            const float fadeIn = 0.2f, hold = 1f, fadeOut = 0.5f;
            while (t < fadeIn)
            {
                t += Time.deltaTime;
                float a = t / fadeIn;
                bgImg.color = new Color(0f, 0f, 0f, 0.65f * a);
                tmp.color = new Color(color.r, color.g, color.b, a);
                yield return null;
            }
            yield return new WaitForSeconds(hold);
            t = 0f;
            while (t < fadeOut)
            {
                t += Time.deltaTime;
                float a = 1f - (t / fadeOut);
                bgImg.color = new Color(0f, 0f, 0f, 0.65f * a);
                tmp.color = new Color(color.r, color.g, color.b, a);
                yield return null;
            }
            Destroy(go);
        }
    }
}
