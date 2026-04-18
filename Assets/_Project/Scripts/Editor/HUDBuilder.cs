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
    /// HUD Canvas'i tek tikla sahneye kurar.
    /// Menu: Define > UI > Build HUD
    /// Icerigi: Canvas + EventSystem, ortada Crosshair, sag ust Para/Saat/Gun,
    /// sol alt Enerji Slider + Aclik/Susuzluk, alt orta etkilesim prompt, alt orta envanter bari.
    /// </summary>
    public static class HUDBuilder
    {
        [MenuItem("Define/UI/Build HUD")]
        public static void BuildHUD()
        {
            // Eger zaten HUD varsa uyar
            var existing = GameObject.Find("DefineHUD");
            if (existing != null)
            {
                if (!EditorUtility.DisplayDialog("HUD Zaten Var",
                    "'DefineHUD' zaten sahnede. Uzerine yazilsin mi?", "Evet, yenile", "Iptal"))
                    return;
                Object.DestroyImmediate(existing);
            }

            // EventSystem (New Input System uyumlu)
            if (Object.FindFirstObjectByType<EventSystem>() == null)
            {
                var es = new GameObject("EventSystem", typeof(EventSystem), typeof(InputSystemUIInputModule));
                Undo.RegisterCreatedObjectUndo(es, "Create EventSystem");
            }

            var canvasGo = new GameObject("DefineHUD", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            Undo.RegisterCreatedObjectUndo(canvasGo, "Create HUD");
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.matchWidthOrHeight = 0.5f;

            BuildCrosshair(canvasGo.transform);
            var moneyText = BuildCornerText(canvasGo.transform, "MoneyText", new Vector2(1, 1), new Vector2(-30, -30), "₺ 0", 36, TextAlignmentOptions.TopRight);
            var clockText = BuildCornerText(canvasGo.transform, "ClockText", new Vector2(1, 1), new Vector2(-30, -80), "07:00", 28, TextAlignmentOptions.TopRight);
            var dayText = BuildCornerText(canvasGo.transform, "DayText", new Vector2(1, 1), new Vector2(-30, -120), "Gün 1", 22, TextAlignmentOptions.TopRight);
            var energyText = BuildCornerText(canvasGo.transform, "EnergyText", new Vector2(0, 0), new Vector2(30, 100), "Enerji: 100", 22, TextAlignmentOptions.BottomLeft);
            var hungerText = BuildCornerText(canvasGo.transform, "HungerText", new Vector2(0, 0), new Vector2(30, 70), "Açlık: 100", 22, TextAlignmentOptions.BottomLeft);
            var thirstText = BuildCornerText(canvasGo.transform, "ThirstText", new Vector2(0, 0), new Vector2(30, 40), "Susuzluk: 100", 22, TextAlignmentOptions.BottomLeft);
            var energySlider = BuildSlider(canvasGo.transform, "EnergyBar", new Vector2(0, 0), new Vector2(30, 20), new Vector2(250, 14));
            var promptText = BuildCornerText(canvasGo.transform, "InteractPrompt", new Vector2(0.5f, 0.35f), new Vector2(0, 0), "", 28, TextAlignmentOptions.Center);
            BuildInventoryBar(canvasGo.transform);

            // HUDController ata
            var hud = canvasGo.AddComponent<HUDController>();
            var so = new SerializedObject(hud);
            so.FindProperty("energyBar").objectReferenceValue = energySlider;
            so.FindProperty("energyText").objectReferenceValue = energyText;
            so.FindProperty("hungerText").objectReferenceValue = hungerText;
            so.FindProperty("thirstText").objectReferenceValue = thirstText;
            so.FindProperty("moneyText").objectReferenceValue = moneyText;
            so.FindProperty("clockText").objectReferenceValue = clockText;
            so.FindProperty("dayText").objectReferenceValue = dayText;
            so.ApplyModifiedProperties();

            var prompt = canvasGo.AddComponent<InteractPromptUI>();
            var pso = new SerializedObject(prompt);
            pso.FindProperty("promptText").objectReferenceValue = promptText;
            pso.ApplyModifiedProperties();

            Debug.Log("[HUDBuilder] DefineHUD kuruldu. Sahneyi kaydetmeyi unutma (Ctrl+S).");
            Selection.activeGameObject = canvasGo;
        }

        private static void BuildCrosshair(Transform parent)
        {
            var go = new GameObject("Crosshair", typeof(RectTransform), typeof(Image));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = new Vector2(0.5f, 0.5f);
            rt.pivot = new Vector2(0.5f, 0.5f);
            rt.anchoredPosition = Vector2.zero;
            rt.sizeDelta = new Vector2(8, 8);
            go.GetComponent<Image>().color = Color.white;
        }

        private static TMP_Text BuildCornerText(Transform parent, string name, Vector2 anchor, Vector2 offset, string text, int size, TextAlignmentOptions align)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = new Vector2(400, 48);
            var tmp = go.GetComponent<TextMeshProUGUI>();
            tmp.text = text;
            tmp.fontSize = size;
            tmp.alignment = align;
            tmp.color = Color.white;
            return tmp;
        }

        private static Slider BuildSlider(Transform parent, string name, Vector2 anchor, Vector2 offset, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform), typeof(Slider));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = rt.anchorMax = anchor;
            rt.pivot = anchor;
            rt.anchoredPosition = offset;
            rt.sizeDelta = size;

            // Background
            var bg = new GameObject("Background", typeof(RectTransform), typeof(Image));
            bg.transform.SetParent(go.transform, false);
            var bgRt = (RectTransform)bg.transform;
            bgRt.anchorMin = Vector2.zero; bgRt.anchorMax = Vector2.one;
            bgRt.sizeDelta = Vector2.zero;
            bg.GetComponent<Image>().color = new Color(0, 0, 0, 0.5f);

            // Fill area + fill
            var fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(go.transform, false);
            var faRt = (RectTransform)fillArea.transform;
            faRt.anchorMin = Vector2.zero; faRt.anchorMax = Vector2.one;
            faRt.sizeDelta = Vector2.zero;

            var fill = new GameObject("Fill", typeof(RectTransform), typeof(Image));
            fill.transform.SetParent(fillArea.transform, false);
            var fRt = (RectTransform)fill.transform;
            fRt.anchorMin = Vector2.zero; fRt.anchorMax = Vector2.one;
            fRt.sizeDelta = Vector2.zero;
            fill.GetComponent<Image>().color = new Color(0.95f, 0.75f, 0.2f, 1f);

            var slider = go.GetComponent<Slider>();
            slider.fillRect = fRt;
            slider.direction = Slider.Direction.LeftToRight;
            slider.minValue = 0f; slider.maxValue = 1f; slider.value = 1f;
            slider.interactable = false;
            return slider;
        }

        private static void BuildInventoryBar(Transform parent)
        {
            var go = new GameObject("InventoryBar", typeof(RectTransform));
            go.transform.SetParent(parent, false);
            var rt = (RectTransform)go.transform;
            rt.anchorMin = new Vector2(0.5f, 0f);
            rt.anchorMax = new Vector2(0.5f, 0f);
            rt.pivot = new Vector2(0.5f, 0f);
            rt.anchoredPosition = new Vector2(0, 30);
            rt.sizeDelta = new Vector2(480, 60);

            // HorizontalLayoutGroup
            var h = go.AddComponent<HorizontalLayoutGroup>();
            h.spacing = 4;
            h.childAlignment = TextAnchor.MiddleCenter;
            h.childControlHeight = true; h.childControlWidth = true;
            h.childForceExpandWidth = false; h.childForceExpandHeight = false;

            var invUI = go.AddComponent<InventoryUI>();
            var so = new SerializedObject(invUI);
            so.FindProperty("slotContainer").objectReferenceValue = rt;
            so.FindProperty("visibleSlots").intValue = 8;
            so.ApplyModifiedProperties();
        }
    }
}
#endif
