using UnityEngine;

namespace Define.Core.Data
{
    public enum ArtifactRarity
    {
        Common,
        Uncommon,
        Rare,
        Legendary
    }

    /// <summary>
    /// Kazidan cikan eserler. ItemData'dan turetilmistir.
    /// Muzede sergilenebilir veya koleksiyonere satilabilir.
    /// </summary>
    [CreateAssetMenu(fileName = "NewArtifact", menuName = "Define/Items/Artifact", order = 1)]
    public class ArtifactData : ItemData
    {
        [Header("Artifact Specific")]
        public ArtifactRarity rarity = ArtifactRarity.Common;
        public RegionData originRegion;
        [TextArea(3, 6)] public string historicalNote;

        [Header("Dropping")]
        [Range(0f, 1f)] public float dropWeight = 1f;

        void OnValidate()
        {
            type = ItemType.Artifact;
        }
    }
}
