#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Define.EditorTools
{
    /// <summary>
    /// 4 katmanlik voxel material setini olusturur. GPU Instancing aktif.
    /// Menu: Define > Data > Build Voxel Materials
    /// </summary>
    public static class VoxelMaterialBuilder
    {
        private const string Dir = "Assets/_Project/Materials";

        [MenuItem("Define/Data/Build Voxel Materials")]
        public static void Build()
        {
            Directory.CreateDirectory(Dir);
            Create("M_Voxel_Surface", "#C9824A");
            Create("M_Voxel_Surface_Light", "#D4A062");
            Create("M_Voxel_UpperMudbrick", "#B87850");
            Create("M_Voxel_LowerMudbrick", "#8C5432");
            Create("M_Voxel_AncientStone", "#5C3A20");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[VoxelMaterialBuilder] 5 material olusturuldu/guncellendi.");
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
