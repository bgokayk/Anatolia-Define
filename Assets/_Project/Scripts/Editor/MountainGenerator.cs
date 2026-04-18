#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Define.EditorTools
{
    /// <summary>
    /// 15-18 compound dag silueti, 3 renk tonu perspektif.
    /// Menu: Define > Scene > Generate Mountains
    /// </summary>
    public static class MountainGenerator
    {
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Generate Mountains")]
        public static void Generate()
        {
            // Eski
            var old = GameObject.Find("DistantMountains");
            if (old != null) Object.DestroyImmediate(old);

            var nearMat = EnsureMat("M_MountainNear", "#B89060");
            var midMat = EnsureMat("M_MountainMid", "#C9A878");
            var farMat = EnsureMat("M_MountainFar", "#D4B890");

            var root = new GameObject("DistantMountains");
            Random.InitState(777);

            int count = 16;
            for (int i = 0; i < count; i++)
            {
                float angle = ((float)i / count) * Mathf.PI * 2f + Random.Range(-0.08f, 0.08f);
                float dist = Random.Range(85f, 150f);
                float x = Mathf.Sin(angle) * dist;
                float z = Mathf.Cos(angle) * dist;

                Material mat = dist < 100f ? nearMat : (dist < 125f ? midMat : farMat);

                var mg = new GameObject($"Mountain_{i:00}");
                mg.transform.SetParent(root.transform, false);
                mg.transform.position = new Vector3(x, 0, z);

                // 3-5 birlesik cube
                int pieces = Random.Range(3, 6);
                for (int p = 0; p < pieces; p++)
                {
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"Piece_{p}";
                    cube.transform.SetParent(mg.transform, false);

                    float h = Random.Range(8f, 15f);
                    float w = Random.Range(15f, 25f);
                    float d = Random.Range(15f, 25f);

                    cube.transform.localPosition = new Vector3(
                        Random.Range(-7f, 7f),
                        h * 0.5f,
                        Random.Range(-7f, 7f));
                    cube.transform.localScale = new Vector3(w, h, d);
                    cube.transform.localRotation = Quaternion.Euler(
                        Random.Range(-8f, 8f),
                        Random.Range(0f, 360f),
                        Random.Range(-8f, 8f));

                    var col = cube.GetComponent<Collider>();
                    if (col != null) col.enabled = false;
                    var rend = cube.GetComponent<Renderer>();
                    if (rend != null)
                    {
                        rend.sharedMaterial = mat;
                        rend.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    cube.isStatic = true;
                }
                mg.isStatic = true;
            }
            root.isStatic = true;

            // Fog'u dagin solmasi icin guclendir
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f;
            if (ColorUtility.TryParseHtmlString("#D8C4A0", out Color fc))
                RenderSettings.fogColor = fc;

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[MountainGenerator] 16 compound dag yaratildi.");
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
    }
}
#endif
