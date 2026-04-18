using UnityEngine;
using Define.Core;

namespace Define.Mining
{
    /// <summary>
    /// Kazi alanindaki direkli lamba. TimeSystem 20:00 sonrasi yakar, 07:00 onceleri kapatir.
    /// </summary>
    [RequireComponent(typeof(Light))]
    public class DigSiteLamp : MonoBehaviour
    {
        [SerializeField] private float turnOnHour = 19.5f;
        [SerializeField] private float turnOffHour = 6.5f;

        private Light lightComp;

        void Awake() => lightComp = GetComponent<Light>();

        void Update()
        {
            if (TimeSystem.Instance == null || lightComp == null) return;
            float h = TimeSystem.Instance.CurrentHour;
            bool shouldOn = (h >= turnOnHour || h < turnOffHour);
            if (lightComp.enabled != shouldOn) lightComp.enabled = shouldOn;
        }
    }
}
