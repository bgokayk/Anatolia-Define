using System;
using System.Collections.Generic;
using UnityEngine;

namespace Define.Core.Data
{
    [Serializable]
    public class ItemRequirement
    {
        public ItemData item;
        public int amount = 1;
    }

    /// <summary>
    /// Karavan icindeki calisma masasinda uretilen el isi urunleri.
    /// Ornek: 3 boncuk + 1 kemik = 1 Kolye
    /// </summary>
    [CreateAssetMenu(fileName = "NewRecipe", menuName = "Define/Data/Recipe", order = 10)]
    public class RecipeData : ScriptableObject
    {
        [Header("Inputs")]
        public List<ItemRequirement> inputs = new List<ItemRequirement>();

        [Header("Output")]
        public ItemData output;
        public int outputAmount = 1;

        [Header("Cost")]
        public float craftTime = 5f;      // saniye
        public int energyCost = 5;         // player energy drain
    }
}
