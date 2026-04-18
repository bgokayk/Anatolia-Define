using UnityEngine;
using Define.Core;
using Define.Core.Data;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Kazilabilir kup tabanli blok. IInteractable — E tusu ile kazilir.
    /// Belirli hitPoints sonra kirilir, LootSpawner.SpawnLootAt cagirilir.
    /// "Avuç toprak" splatter efektini MiningController zaten halleder, bu sadece
    /// blok-bazli prototype icin — Terrain deformation sistemi ayrica var.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class DiggableBlock : MonoBehaviour, IInteractable
    {
        [SerializeField] private int hitPoints = 3;
        [SerializeField] private ItemData lootOverride; // null ise LootSpawner'dan rastgele

        private int currentHp;
        private Vector3 originalScale;

        void Awake()
        {
            currentHp = hitPoints;
            originalScale = transform.localScale;
        }

        public string GetInteractPrompt()
        {
            return $"[E] Kaz ({currentHp}/{hitPoints})";
        }

        public void Interact(GameObject interactor)
        {
            currentHp--;
            // Kucuk scale shake
            transform.localScale = originalScale * 0.9f;
            Invoke(nameof(RestoreScale), 0.08f);

            var playerStats = interactor != null ? interactor.GetComponent<PlayerStats>() : null;
            if (playerStats != null) playerStats.DrainEnergy(0.5f);

            if (currentHp <= 0)
                BreakBlock(interactor);
        }

        void RestoreScale()
        {
            transform.localScale = originalScale;
        }

        private void BreakBlock(GameObject interactor)
        {
            // Loot spawn
            if (lootOverride != null)
            {
                LootSpawner.Instance?.SpawnSpecificLootAt(transform.position + Vector3.up * 0.5f, lootOverride);
            }
            else
            {
                LootSpawner.Instance?.SpawnLootAt(transform.position + Vector3.up * 0.5f);
            }

            EventBus.Publish("BlockBroken", this);
            Destroy(gameObject);
        }
    }
}
