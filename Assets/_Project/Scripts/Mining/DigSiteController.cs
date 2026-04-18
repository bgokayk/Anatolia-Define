using System;
using UnityEngine;
using Define.Core.Data;

namespace Define.Mining
{
    /// <summary>
    /// Kazi alaninin toplam istatistiklerini tutar: kac blok kirildi, su anki derinlik vs.
    /// HUD dinler.
    /// </summary>
    public class DigSiteController : MonoBehaviour
    {
        public static DigSiteController Instance { get; private set; }

        [SerializeField] private int blocksBroken = 0;
        [SerializeField] private int deepestY = 0;       // En derin kirilan blogun y'si (negatif)
        [SerializeField] private int currentDepthTier = 0; // 0, 1, 2, 3 ...

        public int BlocksBroken => blocksBroken;
        public int DepthMeters => -deepestY;
        public int CurrentDepthTier => currentDepthTier;

        public event Action<int> OnBlocksBrokenChanged;
        public event Action<int> OnDepthChanged;       // depth in meters
        public event Action<int> OnDepthTierReached;
        public event Action<ArtifactData, float> OnLootCollected; // (artifact, cleanMultiplier)

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void NotifyBlockBroken(Vector3Int gridPos, BlockLayer layer)
        {
            blocksBroken++;
            OnBlocksBrokenChanged?.Invoke(blocksBroken);

            if (gridPos.y < deepestY)
            {
                deepestY = gridPos.y;
                OnDepthChanged?.Invoke(DepthMeters);
            }

            // Tier: 50 blok = tier 1, 100 = tier 2, 200 = tier 3...
            int newTier = 0;
            if (blocksBroken >= 50) newTier = 1;
            if (blocksBroken >= 100) newTier = 2;
            if (blocksBroken >= 200) newTier = 3;
            if (blocksBroken >= 400) newTier = 4;

            if (newTier > currentDepthTier)
            {
                currentDepthTier = newTier;
                OnDepthTierReached?.Invoke(newTier);
                Debug.Log($"[DigSiteController] Depth Tier {newTier} aciklandi. Blok: {blocksBroken}, Derinlik: {DepthMeters}m");
            }
        }

        public void NotifyLootCollected(ArtifactData artifact, float cleanMultiplier)
        {
            OnLootCollected?.Invoke(artifact, cleanMultiplier);
        }

        public void ResetSite()
        {
            blocksBroken = 0;
            deepestY = 0;
            currentDepthTier = 0;
            OnBlocksBrokenChanged?.Invoke(0);
            OnDepthChanged?.Invoke(0);
        }
    }
}
