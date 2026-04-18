using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using Define.Core.Data;
using Define.Player;

namespace Define.UI
{
    /// <summary>
    /// InventorySystem'deki itemleri basit yatay bar olarak gosterir.
    /// slotContainer altina slotPrefab instance edilir (yoksa runtime uretilir).
    /// </summary>
    public class InventoryUI : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private RectTransform slotContainer;
        [SerializeField] private GameObject slotPrefab;   // opsiyonel
        [SerializeField] private int visibleSlots = 8;

        private readonly List<InventorySlotUI> slots = new List<InventorySlotUI>();

        void Start()
        {
            BuildSlots();
            if (InventorySystem.Instance != null)
            {
                InventorySystem.Instance.OnInventoryChanged += Refresh;
                Refresh();
            }
        }

        void OnDestroy()
        {
            if (InventorySystem.Instance != null)
                InventorySystem.Instance.OnInventoryChanged -= Refresh;
        }

        private void BuildSlots()
        {
            if (slotContainer == null) return;
            for (int i = 0; i < visibleSlots; i++)
            {
                GameObject go;
                if (slotPrefab != null)
                {
                    go = Instantiate(slotPrefab, slotContainer);
                }
                else
                {
                    go = new GameObject($"Slot_{i}", typeof(RectTransform), typeof(Image));
                    go.transform.SetParent(slotContainer, false);
                    var rt = (RectTransform)go.transform;
                    rt.sizeDelta = new Vector2(48, 48);
                    go.GetComponent<Image>().color = new Color(0, 0, 0, 0.4f);

                    var countGo = new GameObject("Count", typeof(RectTransform), typeof(TextMeshProUGUI));
                    countGo.transform.SetParent(go.transform, false);
                    var crt = (RectTransform)countGo.transform;
                    crt.anchorMin = new Vector2(1, 0);
                    crt.anchorMax = new Vector2(1, 0);
                    crt.pivot = new Vector2(1, 0);
                    crt.anchoredPosition = new Vector2(-2, 2);
                    crt.sizeDelta = new Vector2(40, 16);
                    var tmp = countGo.GetComponent<TextMeshProUGUI>();
                    tmp.text = "";
                    tmp.fontSize = 14;
                    tmp.alignment = TextAlignmentOptions.BottomRight;
                }
                var slotUI = go.GetComponent<InventorySlotUI>();
                if (slotUI == null) slotUI = go.AddComponent<InventorySlotUI>();
                slots.Add(slotUI);
            }
        }

        private void Refresh()
        {
            var inv = InventorySystem.Instance;
            if (inv == null) return;

            int i = 0;
            foreach (var pair in inv.Items)
            {
                if (i >= slots.Count) break;
                slots[i].Show(pair.Key, pair.Value);
                i++;
            }
            for (; i < slots.Count; i++) slots[i].Clear();
        }
    }

    /// <summary>Tek bir envanter slotunun gorsel temsili.</summary>
    public class InventorySlotUI : MonoBehaviour
    {
        private Image iconImage;
        private TextMeshProUGUI countText;

        void Awake()
        {
            // icon image = kendi uzerindeki Image veya "Icon" adli child
            iconImage = GetComponent<Image>();
            var countGo = transform.Find("Count");
            if (countGo != null) countText = countGo.GetComponent<TextMeshProUGUI>();
        }

        public void Show(ItemData item, int count)
        {
            if (iconImage != null)
            {
                iconImage.sprite = item != null ? item.icon : null;
                var c = iconImage.color;
                c.a = item != null && item.icon != null ? 1f : 0.4f;
                iconImage.color = c;
            }
            if (countText != null)
                countText.text = count > 1 ? count.ToString() : "";
        }

        public void Clear()
        {
            if (iconImage != null)
            {
                iconImage.sprite = null;
                var c = iconImage.color; c.a = 0.4f; iconImage.color = c;
            }
            if (countText != null) countText.text = "";
        }
    }
}
