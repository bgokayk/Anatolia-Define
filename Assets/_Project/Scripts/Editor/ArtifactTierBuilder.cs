#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;
using Define.Core.Data;

namespace Define.EditorTools
{
    /// <summary>
    /// Tum katman eserlerini olusturur. Mevcut varsa atlar.
    /// Menu: Define > Data > Build Artifact Tiers
    /// </summary>
    public static class ArtifactTierBuilder
    {
        private const string Dir = "Assets/_Project/ScriptableObjects/Artifacts";

        [MenuItem("Define/Data/Build Artifact Tiers")]
        public static void Build()
        {
            Directory.CreateDirectory(Dir);

            RegionData region = AssetDatabase.LoadAssetAtPath<RegionData>("Assets/_Project/ScriptableObjects/Regions/Catalhoyuk.asset");

            // Yuzey (Common) — value 10-30
            Create("BoncukParcasi", "Boncuk Parcasi", "Toprak yuzeyinde bulunmus eski bir boncuk.", 20, ArtifactRarity.Common, 1.5f, region);
            Create("KucukKemik", "Kucuk Kemik", "Kemik parcasi, cok eskide kalmadi.", 10, ArtifactRarity.Common, 1.8f, region);
            Create("KirikTasAleti", "Kirik Tas Aleti", "Yontma tas aleti kalintisi.", 30, ArtifactRarity.Common, 1.0f, region);

            // Ust Kerpic (Uncommon) — value 50-100
            Create("ComlekParcasi", "Comlek Parcasi", "Desen izleri olan kirik comlek parcasi.", 70, ArtifactRarity.Uncommon, 1.5f, region);
            Create("ObsidyenParca", "Obsidyen Parcasi", "Parlak siyah obsidyen kirintisi.", 100, ArtifactRarity.Uncommon, 0.8f, region);
            Create("BronzIgne", "Bronz Igne", "Kuresel bronz igne. Tekstil uretimi izleri.", 90, ArtifactRarity.Uncommon, 0.6f, region);

            // Alt Kerpic (Rare) — value 200-400
            Create("KucukFigurin", "Kucuk Figurin", "Kil figurin, hayvan veya insan figuru.", 300, ArtifactRarity.Rare, 0.5f, region);
            Create("KolyeParcasi", "Kolye Parcasi", "Tas boncuklardan kolye kalintisi.", 250, ArtifactRarity.Rare, 0.6f, region);
            Create("MuhurTasi", "Muhur Tasi", "Mulkiyet mührü icin kullanilmis oyma tas.", 400, ArtifactRarity.Rare, 0.3f, region);

            // Kadim Tas (Legendary) — value 800-2000
            Create("OturanKadin", "Oturan Kadin Figurini", "Catalhoyuk Ana Tanrica figurini — bolgenin kilit eseri.", 2000, ArtifactRarity.Legendary, 0.1f, region, isKey: true);
            Create("FreskParcasi", "Fresk Parcasi", "Duvar freski kalintisi, boya izleri hala gorunur.", 1200, ArtifactRarity.Legendary, 0.2f, region);
            Create("Tablet", "Tablet", "Cizik yazili kil tablet.", 800, ArtifactRarity.Legendary, 0.3f, region);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ArtifactTierBuilder] 12 eser olusturuldu/guncellendi.");
        }

        static void Create(string id, string name, string desc, int value, ArtifactRarity rarity, float dropWeight, RegionData region, bool isKey = false)
        {
            string path = $"{Dir}/{id}.asset";
            var existing = AssetDatabase.LoadAssetAtPath<ArtifactData>(path);
            if (existing != null) return;

            var a = ScriptableObject.CreateInstance<ArtifactData>();
            a.itemID = "artifact_" + id.ToLower();
            a.displayName = name;
            a.description = desc;
            a.type = ItemType.Artifact;
            a.baseValue = value;
            a.isStackable = false;
            a.rarity = rarity;
            a.originRegion = region;
            a.dropWeight = dropWeight;
            AssetDatabase.CreateAsset(a, path);

            if (isKey && region != null)
            {
                region.keyArtifact = a;
                EditorUtility.SetDirty(region);
            }
        }
    }
}
#endif
