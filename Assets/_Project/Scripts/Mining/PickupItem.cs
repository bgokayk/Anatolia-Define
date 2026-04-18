using UnityEngine;
using Define.Core.Data;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Yerden alinabilen esya. IInteractable — E tusuyla InventorySystem'e eklenir.
    /// LootSpawner tarafindan spawn edilir.
    /// </summary>
    public class PickupItem : MonoBehaviour, IInteractable
    {
        [SerializeField] private ItemData item;
        [SerializeField] private int amount = 1;

        public void SetItem(ItemData item, int amount)
        {
            this.item = item;
            this.amount = Mathf.Max(1, amount);
        }

        public string GetInteractPrompt()
        {
            if (item == null) return "[E] Topla";
            return $"[E] {item.displayName} topla (x{amount})";
        }

        public void Interact(GameObject interactor)
        {
            if (item == null) { Destroy(gameObject); return; }
            var inv = InventorySystem.Instance;
            if (inv == null) return;

            if (inv.AddItem(item, amount))
                Destroy(gameObject);
            // full ise biraknaz, oyuncu envanter acsin
        }
    }
}
