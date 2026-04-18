#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Define.EditorTools
{
    /// <summary>
    /// Haritanin zon/yol/cevre materyallerini olusturur.
    /// Menu: Define > Data > Build Zone Materials
    /// </summary>
    public static class ZoneMaterialsBuilder
    {
        private const string Dir = "Assets/_Project/Materials";

        [MenuItem("Define/Data/Build Zone Materials")]
        public static void Build()
        {
            Directory.CreateDirectory(Dir);
            Create("M_DryGrass", "#E8C478");
            Create("M_DigGround", "#8B5A3C");
            Create("M_DigDeep", "#5C3A20");
            Create("M_DigLayer3", "#B07848");
            Create("M_MarketGround", "#A89378");
            Create("M_DirtPath", "#9C7048");
            Create("M_Wood", "#8B6B3D");
            Create("M_FarHill", "#C9A878");
            Create("M_Tent", "#D4A878");
            Create("M_CaravanWhite", "#E8DCC4");
            Create("M_CaravanBlue", "#6B8AA8");
            Create("M_Wheel", "#2A2A2A");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[ZoneMaterialsBuilder] Zone material'lari guncellendi.");
        }

        static void Create(string name, string hex)
        {
            string path = $"{Dir}/{name}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urp = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urp);
                AssetDatabase.CreateAsset(mat, path);
            }
            else
            {
                mat.shader = urp;
            }
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                else mat.color = c;
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
        }
    }
}
#endif
