using System;
using UnityEngine;

namespace Define.Core
{
    /// <summary>
    /// Oyun zamanini ilerletir. 1 gercek saniye = TIME_SCALE oyun saniyesi.
    /// 07:00 OnDayStart, 22:00 OnSleepTime event'i yayilir.
    /// </summary>
    public class TimeSystem : MonoBehaviour
    {
        public static TimeSystem Instance { get; private set; }

        [SerializeField] private float timeScale = GameConstants.TIME_SCALE;
        [SerializeField] private float currentHour = GameConstants.DAY_START_HOUR;
        [SerializeField] private int currentDay = 1;

        public float CurrentHour => currentHour;
        public int CurrentDay => currentDay;
        public bool IsDaytime => currentHour >= GameConstants.DAY_START_HOUR && currentHour < GameConstants.DAY_END_HOUR;

        /// <summary>Gunun basladigi an (07:00).</summary>
        public event Action<int> OnDayStart;
        /// <summary>Uyku saati basladi (22:00).</summary>
        public event Action<int> OnSleepTime;
        /// <summary>Her saat basi (int saat).</summary>
        public event Action<int> OnHourChanged;

        private int lastEmittedHour = -1;

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        void Update()
        {
            // Gercek saniye basina timeScale oyun saniyesi
            float deltaGameSeconds = Time.deltaTime * timeScale;
            currentHour += deltaGameSeconds / 3600f;

            int currentIntHour = Mathf.FloorToInt(currentHour);
            if (currentIntHour != lastEmittedHour)
            {
                lastEmittedHour = currentIntHour;
                OnHourChanged?.Invoke(currentIntHour);

                if (Mathf.Approximately(currentHour, GameConstants.DAY_END_HOUR) || currentIntHour == (int)GameConstants.DAY_END_HOUR)
                {
                    OnSleepTime?.Invoke(currentDay);
                }
            }

            // Gunu bitir: 24'u asarsa yeni gune gec ve 07:00'e atla
            if (currentHour >= 24f)
            {
                currentHour -= 24f;
                // Uyku simulasyonu: dogrudan 07:00'e atla
                if (currentHour < GameConstants.DAY_START_HOUR)
                    currentHour = GameConstants.DAY_START_HOUR;
                currentDay++;
                lastEmittedHour = -1;
                OnDayStart?.Invoke(currentDay);
            }
        }

        /// <summary>"15:42" gibi hizli format.</summary>
        public string FormatClock()
        {
            int h = Mathf.FloorToInt(currentHour);
            int m = Mathf.FloorToInt((currentHour - h) * 60f);
            return string.Format("{0:00}:{1:00}", h, m);
        }

        /// <summary>Uyku tusu / itemiyle zorla yeni gune gec (test icin).</summary>
        public void ForceSleep()
        {
            currentDay++;
            currentHour = GameConstants.DAY_START_HOUR;
            lastEmittedHour = -1;
            OnDayStart?.Invoke(currentDay);
        }
    }
}
