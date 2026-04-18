using UnityEngine;
using UnityEngine.UI;
using TMPro;

namespace Define.UI
{
    /// <summary>
    /// Tek bir stat bar. Fill image'in width'ini 0..100 range'inde kontrol eder.
    /// </summary>
    public class StatBarUI : MonoBehaviour
    {
        [SerializeField] private RectTransform fillRect;
        [SerializeField] private Image fillImage;
        [SerializeField] private TMP_Text valueText;
        [SerializeField] private string label = "Stat";

        private float maxFillWidth = 200f;

        public void Initialize(Color fillColor, float maxWidth)
        {
            if (fillImage != null) fillImage.color = fillColor;
            maxFillWidth = maxWidth;
        }

        public void SetValue(float current, float max = 100f)
        {
            float ratio = Mathf.Clamp01(current / max);
            if (fillRect != null)
            {
                var s = fillRect.sizeDelta;
                s.x = maxFillWidth * ratio;
                fillRect.sizeDelta = s;
            }
            if (valueText != null) valueText.text = $"{Mathf.RoundToInt(current)}/{Mathf.RoundToInt(max)}";
        }

        public void SetRefs(RectTransform fr, Image fi, TMP_Text vt)
        {
            fillRect = fr;
            fillImage = fi;
            valueText = vt;
        }
    }
}
