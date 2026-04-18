using UnityEngine;

namespace Define.Core.Data
{
    /// <summary>
    /// Dukkan urunu. Ornek: Su, Ayran, Tshirt, Magnet.
    /// Bilgisayardan lisans alinir sonsuz satilabilir.
    /// </summary>
    [CreateAssetMenu(fileName = "NewProduct", menuName = "Define/Items/Product", order = 2)]
    public class ProductData : ItemData
    {
        [Header("Economy")]
        public int purchasePrice = 5;
        public int sellPrice = 10;

        [Header("License")]
        public bool requiresLicense = true;
        public int licenseCost = 50;

        void OnValidate()
        {
            type = ItemType.Product;
        }
    }
}
