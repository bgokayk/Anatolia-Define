#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEngine;

namespace Define.EditorTools
{
    /// <summary>
    /// Primitive-composite agac/kaya/ot prefab'larini olusturur.
    /// Menu: Define > Assets > Build Environment Prefabs
    /// Kenney Nature Kit veya benzeri varsa oradan alinir (TODO: replace with real asset).
    /// </summary>
    public static class EnvironmentPrefabBuilder
    {
        private const string PrefabDir = "Assets/_Project/Prefabs/Environment";
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Assets/Build Environment Prefabs")]
        public static void Build()
        {
            Directory.CreateDirectory(PrefabDir);
            ZoneMaterialsBuilder.Build();

            BuildTree();
            BuildRockSmall();
            BuildRockMedium();
            BuildGrassTuft();
            BuildBush();

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            Debug.Log("[EnvPrefabs] 5 primitive composite prefab olusturuldu.");
        }

        static Material EnsureMat(string name, string hex)
        {
            string path = $"{MatDir}/{name}.mat";
            var mat = AssetDatabase.LoadAssetAtPath<Material>(path);
            Shader urp = Shader.Find("Universal Render Pipeline/Lit");
            if (mat == null)
            {
                mat = new Material(urp);
                AssetDatabase.CreateAsset(mat, path);
            }
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                if (mat.HasProperty("_BaseColor")) mat.SetColor("_BaseColor", c);
                else mat.color = c;
            }
            mat.enableInstancing = true;
            EditorUtility.SetDirty(mat);
            return mat;
        }

        static GameObject CreateChildMesh(Transform parent, string name, PrimitiveType type, Vector3 pos, Vector3 scale, Material mat, Vector3? rotation = null)
        {
            var go = GameObject.CreatePrimitive(type);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (rotation.HasValue) go.transform.localRotation = Quaternion.Euler(rotation.Value);
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static void SavePrefab(GameObject root, string name)
        {
            string path = $"{PrefabDir}/{name}.prefab";
            PrefabUtility.SaveAsPrefabAsset(root, path);
            Object.DestroyImmediate(root);
        }

        static void BuildTree()
        {
            var trunkMat = EnsureMat("M_TreeTrunk", "#6B4028");
            var leavesMat = EnsureMat("M_TreeLeaves", "#4A7848");
            var topMat = EnsureMat("M_TreeTop", "#5A8858");

            var root = new GameObject("Tree_Primitive");
            CreateChildMesh(root.transform, "Trunk", PrimitiveType.Cylinder, new Vector3(0, 1f, 0), new Vector3(0.3f, 1f, 0.3f), trunkMat);
            CreateChildMesh(root.transform, "Leaves", PrimitiveType.Sphere, new Vector3(0, 2.0f, 0), new Vector3(1.5f, 1.5f, 1.5f), leavesMat);
            CreateChildMesh(root.transform, "Top", PrimitiveType.Sphere, new Vector3(0, 2.8f, 0), new Vector3(1.0f, 1.0f, 1.0f), topMat);
            SavePrefab(root, "Tree_Primitive");
        }

        static void BuildRockSmall()
        {
            var mat = EnsureMat("M_Rock", "#7A7165");
            var root = new GameObject("Rock_Small_Primitive");
            CreateChildMesh(root.transform, "Base", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.5f, 0.3f, 0.5f), mat, new Vector3(0, Random.Range(0f, 360f), 0));
            SavePrefab(root, "Rock_Small_Primitive");
        }

        static void BuildRockMedium()
        {
            var mat = EnsureMat("M_Rock", "#7A7165");
            var root = new GameObject("Rock_Medium_Primitive");
            CreateChildMesh(root.transform, "BaseA", PrimitiveType.Sphere, Vector3.zero, new Vector3(1.0f, 0.7f, 1.0f), mat);
            CreateChildMesh(root.transform, "BaseB", PrimitiveType.Sphere, new Vector3(0.5f, 0.1f, 0.2f), new Vector3(0.6f, 0.5f, 0.6f), mat);
            SavePrefab(root, "Rock_Medium_Primitive");
        }

        static void BuildGrassTuft()
        {
            var mat = EnsureMat("M_GrassTuft", "#A8BC58");
            var root = new GameObject("GrassTuft_Primitive");
            for (int i = 0; i < 4; i++)
            {
                float a = i * 90f + Random.Range(-20f, 20f);
                CreateChildMesh(root.transform, $"Blade_{i}", PrimitiveType.Cube,
                    new Vector3(Mathf.Cos(a * Mathf.Deg2Rad) * 0.05f, 0.2f, Mathf.Sin(a * Mathf.Deg2Rad) * 0.05f),
                    new Vector3(0.05f, 0.4f, 0.05f), mat,
                    new Vector3(Random.Range(-10f, 10f), a, Random.Range(-10f, 10f)));
            }
            SavePrefab(root, "GrassTuft_Primitive");
        }

        static void BuildBush()
        {
            var mat = EnsureMat("M_Bush", "#587A4A");
            var root = new GameObject("Bush_Primitive");
            CreateChildMesh(root.transform, "A", PrimitiveType.Sphere, Vector3.zero, new Vector3(0.8f, 0.6f, 0.8f), mat);
            CreateChildMesh(root.transform, "B", PrimitiveType.Sphere, new Vector3(0.3f, 0.1f, 0.2f), new Vector3(0.6f, 0.5f, 0.6f), mat);
            CreateChildMesh(root.transform, "C", PrimitiveType.Sphere, new Vector3(-0.2f, 0.0f, -0.3f), new Vector3(0.5f, 0.4f, 0.5f), mat);
            SavePrefab(root, "Bush_Primitive");
        }
    }
}
#endif
