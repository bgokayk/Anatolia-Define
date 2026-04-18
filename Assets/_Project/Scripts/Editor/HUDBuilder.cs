#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem.UI;
using UnityEngine.UI;
using TMPro;
using Define.UI;

namespace Define.EditorTools
{
    /// <summary>
    /// HUD Canvas'i temiz ve modern bir sekilde kurar.
    /// Menu: Define > UI > Build HUD
    /// </summary>
    public static class HUDBuilder
    {
        [MenuItem("Define/UI/Build HUD")]
        public static void BuildHUD()
        {
            var existing = GameObject.Find("DefineHUD");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("HUD Yeniden Kur",
                    "'DefineHUD' var. Uzerine yazilsin mi?", "Evet", "Iptal"))
                    return;
                Object.DestroyImmediate(existing);
            }

            EnsureEventSystem();

            var canvasGo = new GameObject("DefineHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Create HUD");
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            // Crosshair (center)
            var crosshair = BuildCrosshair(canvasGo.transform);

            // Sol alt — stat bars
            var statPanel = BuildPanel(canvasGo.transform, "StatPanel", new Vector2(0, 0), new Vector2(20, 20), new Vector2(240, 100));
            var energyBar = BuildStatBar(statPanel, "EnergyBar", new Vector2(0, 70), "Enerji", new Color(0.957f, 0.769f, 0.188f));
            var hungerBar = BuildStatBar(statPanel, "HungerBar", new Vector2(0, 40), "Aclik", new Color(0.910f, 0.604f, 0.290f));
            var thirstBar = BuildStatBar(statPanel, "ThirstBar", new Vector2(0, 10), "Susuzluk", new Color(0.302f, 0.659f, 0.847f));

            // Tool pill (stat panel'in ustu)
            var toolText = BuildPill(canvasGo.transform, "ToolText", new Vector2(0, 0), new Vector2(20, 160), new Vector2(240, 40), "⛏ Kazma", 22, TextAlignmentOptions.Left, Color.white);

            // Sag ust — info pills
            var clockText = BuildPill(canvasGo.transform, "ClockText", new Vector2(1, 1), new Vector2(-20, -20), new Vector2(160, 44), "⏱ 07:00", 26, TextAlignmentOptions.Center, Color.white);
            var dayText = BuildPill(canvasGo.transform, "DayText", new Vector2(1, 1), new Vector2(-20, -72), new Vector2(160, 38), "Gün 1", 22, TextAlignmentOptions.Center, Color.white);
            var moneyText = BuildPill(canvasGo.transform, "MoneyText", new Vector2(1, 1), new Vector2(-20, -120), new Vector2(180, 44), "💰 0 ₺", 26, TextAlignmentOptions.Center, new Color(0.957f, 0.769f, 0.188f));

            // Sag alt — depth pill
            var depthText = BuildPill(canvasGo.transform, "DepthText", new Vector2(1, 0), new Vector2(-20, 160), new Vector2(240, 40), "📏 Derinlik: 0m", 22, TextAlignmentOptions.Right, Color.white);

            // Interact prompt (crosshair alti)
            var interactPrompt = BuildPill(canvasGo.transform, "InteractPrompt", new Vector2(0.5f, 0.5f), new Vector2(0, -60), new Vector2(280, 40), "E — Kaz", 20, TextAlignmentOptions.Center, Color.white);

            // Tired text
            var tiredText = BuildPill(canvasGo.transform, "TiredText", new Vector2(0.5f, 0.5f), new Vector2(0, -120), new Vector2(200, 42), "Yorgun", 24, TextAlignmentOptions.Center, new Color(1f, 0.45f, 0.3f));

            // Pickup notification container (ekran orta-ustu)
            var pickupContainer = BuildPickupContainer(canvasGo.transform);

            // Inventory hotbar (alt orta)
            BuildInventoryBar(canvasGo.transform);

            // HUDController ata + referanslari bagla
            var hud = canvasGo.AddComponent<HUDController>();
            var so = new SerializedObject(hud);
            so.FindProperty("energyBar").objectReferenceValue = energyBar;
            so.FindProperty("hungerBar").objectReferenceValue = hungerBar;
            so.FindProperty("thirstBar").objectReferenceValue = thirstBar;
            so.FindProperty("clockText").objectReferenceValue = clockText;
            so.FindProperty("dayText").objectReferenceValue = dayText;
            so.FindProperty("moneyText").objectReferenceValue = moneyText;
            so.FindProperty("toolText").objectReferenceValue = toolText;
            so.FindProperty("depthText").objectReferenceValue = depthText;
            so.FindProperty("interactPromptText").objectReferenceValue = interactPrompt;
            so.FindProperty("tiredText").objectReferenceValue = tiredText;
            so.FindProperty("pickupNotificationContainer").objectReferenceValue = pickupContainer;
            so.FindProperty("crosshairImage").objectReferenceValue = crosshair.GetComponent<Image>();
            so.ApplyModifiedProperties();

            Debug.Log("[HUDBuilder] Modern HUD olusturuldu.");
            Selection.activeGameObject = canvasGo;
        }

        static void EnsureEventSystem()
        {
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
            }
        }

        static RectTransform BuildPanel(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;
            return rt;
        }

        static Image BuildCrosshair(Transform parent)
        {
            var go = new GameObject("Crosshair", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(20, 20);
            var img = go.GetComponent<Image>();
            img.color = new Color(1f, 1f, 1f, 0.7f);
            // Simple plus sign = white square scaled thin (h) + thin (v)
            // Yerine basit tek image — UI Builtin sprite yok, solid karekok. Isteyen + ikonu texture ekler.
            return img;
        }

        static TMP_Text BuildPill(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size,
                                   string text, int size_, TextAlignmentOptions align, Color color)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;

            // Arka plan pill
            var bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(rt, false);
            var brt = (RectTransform)bgGo.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.sizeDelta = Vector2.zero;
            var bgImg = bgGo.GetComponent<Image>();
            bgImg.color = new Color(0f, 0f, 0f, 0.65f);

            // Text
            var txtGo = new GameObject("Label", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(rt, false);
            var trt = (RectTransform)txtGo.transform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.sizeDelta = new Vector2(-20, 0);
            trt.anchoredPosition = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size_;
            tmp.alignment = align;
            tmp.color = color;
            tmp.fontStyle = FontStyles.Bold;
            return tmp;
        }

        static StatBarUI BuildStatBar(Transform parent, string name, Vector2 position, string label, Color fill)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0, 0);
            rt.pivot = new Vector2(0, 0);
            rt.anchoredPosition = position;
            rt.sizeDelta = new Vector2(220, 22);

            // Bg
            var bgGo = new GameObject("Bg", typeof(RectTransform), typeof(Image));
            bgGo.transform.SetParent(rt, false);
            var brt = (RectTransform)bgGo.transform;
            brt.anchorMin = Vector2.zero; brt.anchorMax = Vector2.one;
            brt.sizeDelta = Vector2.zero;
            var bg = bgGo.GetComponent<Image>();
            bg.color = new Color(0f, 0f, 0f, 0.6f);

            // Fill
            var fillGo = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fillGo.transform.SetParent(rt, false);
            var frt = (RectTransform)fillGo.transform;
            frt.anchorMin = new Vector2(0, 0); frt.anchorMax = new Vector2(0, 1);
            frt.pivot = new Vector2(0, 0.5f);
            frt.anchoredPosition = new Vector2(2, 0);
            frt.sizeDelta = new Vector2(200, -4);
            var fillImg = fillGo.GetComponent<Image>();
            fillImg.color = fill;

            // Value text
            var txtGo = new GameObject("Value", typeof(RectTransform), typeof(TextMeshProUGUI));
            txtGo.transform.SetParent(rt, false);
            var trt = (RectTransform)txtGo.transform;
            trt.anchorMin = Vector2.zero; trt.anchorMax = Vector2.one;
            trt.sizeDelta = Vector2.zero;
            var tmp = txtGo.GetComponent<TextMeshProUGUI>();
            tmp.text = "100/100";
            tmp.fontSize = 14f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = Color.white;
            tmp.fontStyle = FontStyles.Bold;

            var stat = go.AddComponent<StatBarUI>();
            stat.SetRefs(frt, fillImg, tmp);
            stat.Initialize(fill, 216f);

            return stat;
        }

        static RectTransform BuildPickupContainer(Transform parent)
        {
            var go = new GameObject("PickupNotifications", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 1f);
            rt.anchorMax = new Vector2(0.5f, 1f);
            rt.pivot = new Vector2(0.5f, 1f);
            rt.anchoredPosition = new Vector2(0, -200);
            rt.sizeDelta = new Vector2(400, 200);

            var vlg = go.AddComponent<VerticalLayoutGroup>();
            vlg.spacing = 4;
            vlg.childAlignment = TextAnchor.UpperCenter;
            vlg.childControlWidth = true; vlg.childControlHeight = false;
            vlg.childForceExpandWidth = false; vlg.childForceExpandHeight = false;
            return rt;
        }

        static void BuildInventoryBar(Transform parent)
        {
            var go = new GameObject("InventoryBar", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0, 30);
            rt.sizeDelta = new Vector2(8 * 68 + 28, 72);

            var hlg = go.AddComponent<HorizontalLayoutGroup>();
            hlg.spacing = 4;
            hlg.childAlignment = TextAnchor.MiddleCenter;
            hlg.childControlWidth = true; hlg.childControlHeight = true;
            hlg.childForceExpandWidth = false; hlg.childForceExpandHeight = false;
            hlg.padding = new RectOffset(4, 4, 4, 4);

            var invUI = go.AddComponent<InventoryUI>();
            var so = new SerializedObject(invUI);
            so.FindProperty("slotContainer").objectReferenceValue = rt;
            so.FindProperty("visibleSlots").intValue = 8;
            so.ApplyModifiedProperties();
        }
    }
}
#endif
