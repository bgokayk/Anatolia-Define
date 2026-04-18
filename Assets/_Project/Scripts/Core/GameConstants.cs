namespace Define.Core
{
    /// <summary>
    /// Oyun genelinde kullanilan sabitler.
    /// Ayarlar degistirilmek isteniyorsa ScriptableObject tabanli
    /// config'e tasinmali, sabitler yalnizca dallanma disi pure degerler.
    /// </summary>
    public static class GameConstants
    {
        public const int MAX_INVENTORY_SLOTS = 20;
        public const float DAY_START_HOUR = 7f;
        public const float DAY_END_HOUR = 22f;
        /// <summary>1 gercek saniye = 60 oyun saniyesi (1 dakika).</summary>
        public const float TIME_SCALE = 60f;

        // Player stat decay rates (per gercek saniye)
        public const float ENERGY_DECAY_PER_SEC = 0.01f;   // cok yavas
        public const float HUNGER_DECAY_PER_SEC = 0.05f;   // orta
        public const float THIRST_DECAY_PER_SEC = 0.12f;   // hizli

        // Mining
        public const float DIG_RANGE_DEFAULT = 4f;
        public const float DIG_COOLDOWN_DEFAULT = 0.12f;
    }
}
