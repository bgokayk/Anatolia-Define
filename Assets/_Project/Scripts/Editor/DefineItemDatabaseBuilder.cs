#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using Define.Core.Data;

namespace Define.EditorTools
{
    /// <summary>
    /// Ornek ScriptableObject instance'larini tek tikla uretir.
    /// Menu: Define > Data > Build Example Items
    /// Mevcut dosyalarin uzerine yazmaz (skip).
    /// </summary>
    public static class DefineItemDatabaseBuilder
    {
        private const string ProductsDir = "Assets/_Project/ScriptableObjects/Products";
        private const string ArtifactsDir = "Assets/_Project/ScriptableObjects/Artifacts";
        private const string RegionsDir = "Assets/_Project/ScriptableObjects/Regions";

        [MenuItem("Define/Data/Build Example Items")]
        public static void BuildExamples()
        {
            Directory.CreateDirectory(ProductsDir);
            Directory.CreateDirectory(ArtifactsDir);
            Directory.CreateDirectory(RegionsDir);

            CreateProduct("Water", "Su", "Turistler icin sise suyu.", purchase: 5, sell: 10, license: 50);
            CreateProduct("Tshirt", "Tshirt", "Catalhoyuk temali souvenir tshirt.", purchase: 30, sell: 75, license: 150);
            CreateProduct("Magnet", "Buzdolabi Magneti", "Hediyelik magnet.", purchase: 15, sell: 35, license: 80);

            var catalhoyuk = CreateRegion("Catalhoyuk", "Çatalhöyük", "Konya ovasinda bulunan neolitik köy yerlesimi. MO 7400 civari.");

            CreatePotteryShard(catalhoyuk);
            CreateStoneFigurine(catalhoyuk);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[DefineItemDatabaseBuilder] Ornek itemler olusturuldu.");
        }

        private static void CreateProduct(string id, string name, string desc, int purchase, int sell, int license)
        {
            string path = $"{ProductsDir}/{id}.asset";
            if (AssetDatabase.LoadAssetAtPath<ProductData>(path) != null) return;

            var p = ScriptableObject.CreateInstance<ProductData>();
            p.itemID = id;
            p.displayName = name;
            p.description = desc;
            p.type = ItemType.Product;
            p.baseValue = sell;
            p.isStackable = true;
            p.maxStack = 99;
            p.purchasePrice = purchase;
            p.sellPrice = sell;
            p.requiresLicense = true;
            p.licenseCost = license;
            AssetDatabase.CreateAsset(p, path);
        }

        private static void CreatePotteryShard(RegionData region)
        {
            string path = $"{ArtifactsDir}/PotteryShard.asset";
            if (AssetDatabase.LoadAssetAtPath<ArtifactData>(path) != null) return;

            var a = ScriptableObject.CreateInstance<ArtifactData>();
            a.itemID = "artifact_pottery_shard";
            a.displayName = "Kirik Çömlek Parçasi";
            a.description = "Neolitik döneme ait pisirilmis kil parcasi. Desen izleri görünüyor.";
            a.type = ItemType.Artifact;
            a.baseValue = 50;
            a.rarity = ArtifactRarity.Common;
            a.originRegion = region;
            a.dropWeight = 1.5f;
            a.historicalNote = "Çatalhöyük kazilarinda en sik rastlanan buluntu turudur.";
            a.isStackable = false;
            AssetDatabase.CreateAsset(a, path);
        }

        private static void CreateStoneFigurine(RegionData region)
        {
            string path = $"{ArtifactsDir}/StoneFigurine.asset";
            if (AssetDatabase.LoadAssetAtPath<ArtifactData>(path) != null) return;

            var a = ScriptableObject.CreateInstance<ArtifactData>();
            a.itemID = "artifact_stone_figurine";
            a.displayName = "Taş Figürin";
            a.description = "Ana tanriça sembolu olabilecek kucuk tas heykelcik.";
            a.type = ItemType.Artifact;
            a.baseValue = 500;
            a.rarity = ArtifactRarity.Rare;
            a.originRegion = region;
            a.dropWeight = 0.2f;
            a.historicalNote = "Catalhoyuk'un oturan kadin figurinleri muzelerde ikonik bicimde sergilenir.";
            a.isStackable = false;
            AssetDatabase.CreateAsset(a, path);
        }

        private static RegionData CreateRegion(string id, string name, string desc)
        {
            string path = $"{RegionsDir}/{id}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<RegionData>(path);
            if (existing != null) return existing;

            var r = ScriptableObject.CreateInstance<RegionData>();
            r.regionName = name;
            r.regionDescription = desc;
            r.sceneName = id;
            AssetDatabase.CreateAsset(r, path);
            return r;
        }
    }
}
#endif
