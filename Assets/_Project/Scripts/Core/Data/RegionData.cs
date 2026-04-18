using System.Collections.Generic;
using UnityEngine;

namespace Define.Core.Data
{
    /// <summary>
    /// Anadolu'daki bir arkeoloji bolgesi (Catalhoyuk, Gobeklitepe, Truva...).
    /// Sahne adi, bulunabilecek eserler, ve kilit eser (bolge tamamlama) icerir.
    /// </summary>
    [CreateAssetMenu(fileName = "NewRegion", menuName = "Define/Data/Region", order = 20)]
    public class RegionData : ScriptableObject
    {
        [Header("Identity")]
        public string regionName;
        [TextArea(2, 5)] public string regionDescription;
        public string sceneName;     // Unity Build Settings'teki scene adi

        [Header("Archeology")]
        public List<ArtifactData> possibleFinds = new List<ArtifactData>();
        /// <summary>Bu bolge icin kilit eser. Bulununca bolge tamamlanir.</summary>
        public ArtifactData keyArtifact;

        [Header("Visual")]
        public Color ambientTint = new Color(0.75f, 0.85f, 0.95f, 1f);
        public Sprite thumbnail;
    }
}
