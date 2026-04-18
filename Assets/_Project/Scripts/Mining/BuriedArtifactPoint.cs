using UnityEngine;
using Define.Core.Data;

namespace Define.Mining
{
    /// <summary>
    /// Terrain'de gömülü tek bir eserin noktasi. Oyuncu bu noktayi (x,z)
    /// buriedDepth kadar alcaltirsa eser yuzeye cikar.
    /// </summary>
    [System.Serializable]
    public class BuriedArtifactPoint
    {
        public Vector3 worldPosition;
        public ArtifactData artifact;
        public float buriedDepth = 0.4f;  // world units, terrain y'nin bu degere dusmesi gerek
        [HideInInspector] public bool revealed = false;
    }
}
