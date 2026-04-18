using UnityEngine;

namespace Define.Core.Data
{
    public enum ItemType
    {
        Raw,        // Hammadde: toprak, tas, bakir parca
        Artifact,   // Eser: comlek, figurin, mühür
        Product,    // Dukkan urunü: su, ayran, tshirt, magnet
        Tool        // Alet: kurek, kazma, firca, karavan ekipmani
    }

    /// <summary>
    /// Tum itemlerin temel datasi. ScriptableObject tabanli — yeni item eklemek
    /// icin kod yazmaya gerek yok, Right-click > Create > Define > ItemData.
    /// </summary>
    [CreateAssetMenu(fileName = "NewItem", menuName = "Define/Items/Item", order = 0)]
    public class ItemData : ScriptableObject
    {
        [Header("Identity")]
        public string itemID;
        public string displayName;
        [TextArea(2, 4)] public string description;

        [Header("Visual")]
        public Sprite icon;

        [Header("Gameplay")]
        public ItemType type = ItemType.Raw;
        public int baseValue = 1;
        public bool isStackable = true;
        public int maxStack = 99;
    }
}
