#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Define.EditorTools
{
    /// <summary>
    /// Prefab-oncelikli scatter. Varsa Kenney/Nature Kit modelleri, yoksa
    /// Assets/_Project/Prefabs/Environment/ altindaki primitive composite prefab'lar.
    /// Menu: Define > Scene > Scatter Environment
    /// </summary>
    public static class EnvironmentScatterer
    {
        private const string PrefabDir = "Assets/_Project/Prefabs/Environment";
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Scatter Environment")]
        public static void Scatter()
        {
            // Eski temizlik
            string[] toRemove = { "DistantHills", "EnvironmentScatter", "GlobalPostVolume", "DistantMountains" };
            foreach (var n in toRemove)
            {
                var go = GameObject.Find(n);
                if (go != null) Object.DestroyImmediate(go);
            }

            // Prefablar + materialler
            EnvironmentPrefabBuilder.Build();
            ZoneMaterialsBuilder.Build();

            ScatterVegetation();
            BuildPostProcessingVolume();
            ConfigureLighting();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[EnvironmentScatterer] Cevre zenginlestirildi.");
        }

        static GameObject LoadPrefab(string name)
        {
            return AssetDatabase.LoadAssetAtPath<GameObject>($"{PrefabDir}/{name}.prefab");
        }

        static void ScatterVegetation()
        {
            var root = new GameObject("EnvironmentScatter");
            root.isStatic = true;

            var treePrefab = LoadPrefab("Tree_Primitive");
            var rockSmallPrefab = LoadPrefab("Rock_Small_Primitive");
            var rockMediumPrefab = LoadPrefab("Rock_Medium_Primitive");
            var grassPrefab = LoadPrefab("GrassTuft_Primitive");
            var bushPrefab = LoadPrefab("Bush_Primitive");

            Random.InitState(42);

            // 28 agac
            for (int i = 0; i < 28; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var tree = InstantiateOrFallbackTree(treePrefab, root.transform);
                tree.transform.position = pos;
                tree.transform.localScale = Vector3.one * Random.Range(0.8f, 1.3f);
                tree.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                MarkStatic(tree);
            }

            // 45 cali
            for (int i = 0; i < 45; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var bush = bushPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(bushPrefab, root.transform) : CreatePrimitiveBush(root.transform);
                bush.transform.position = pos + Vector3.up * 0.2f;
                bush.transform.localScale *= Random.Range(0.8f, 1.2f);
                bush.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                MarkStatic(bush);
            }

            // 70 tas (small + medium karisik)
            for (int i = 0; i < 70; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var prefab = Random.value > 0.3f ? rockSmallPrefab : rockMediumPrefab;
                var rock = prefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(prefab, root.transform) : CreatePrimitiveRock(root.transform);
                rock.transform.position = pos + Vector3.up * 0.1f;
                rock.transform.localScale *= Random.Range(0.7f, 1.3f);
                rock.transform.localRotation = Random.rotation;
                MarkStatic(rock);
            }

            // 50 ot tutami
            for (int i = 0; i < 50; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var grass = grassPrefab != null ? (GameObject)PrefabUtility.InstantiatePrefab(grassPrefab, root.transform) : CreatePrimitiveGrass(root.transform);
                grass.transform.position = pos;
                grass.transform.localScale *= Random.Range(0.7f, 1.3f);
                grass.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                MarkStatic(grass);
            }
        }

        static GameObject InstantiateOrFallbackTree(GameObject prefab, Transform parent)
        {
            if (prefab != null) return (GameObject)PrefabUtility.InstantiatePrefab(prefab, parent);
            // TODO: replace with real asset
            return CreatePrimitiveTree(parent);
        }

        static GameObject CreatePrimitiveTree(Transform parent)
        {
            var root = new GameObject("Tree_Fallback");
            root.transform.SetParent(parent, false);
            // Trunk + leaves
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(root.transform, false);
            trunk.transform.localScale = new Vector3(0.3f, 1f, 0.3f);
            trunk.transform.localPosition = new Vector3(0, 1f, 0);
            DisableCollider(trunk);
            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Leaves";
            leaves.transform.SetParent(root.transform, false);
            leaves.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
            leaves.transform.localPosition = new Vector3(0, 2f, 0);
            DisableCollider(leaves);
            return root;
        }

        static GameObject CreatePrimitiveBush(Transform parent)
        {
            var b = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            b.transform.SetParent(parent, false);
            b.transform.localScale = new Vector3(0.7f, 0.5f, 0.7f);
            DisableCollider(b);
            return b;
        }

        static GameObject CreatePrimitiveRock(Transform parent)
        {
            var r = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            r.transform.SetParent(parent, false);
            r.transform.localScale = new Vector3(0.5f, 0.3f, 0.5f);
            DisableCollider(r);
            return r;
        }

        static GameObject CreatePrimitiveGrass(Transform parent)
        {
            var g = GameObject.CreatePrimitive(PrimitiveType.Cube);
            g.transform.SetParent(parent, false);
            g.transform.localScale = new Vector3(0.1f, 0.4f, 0.1f);
            DisableCollider(g);
            return g;
        }

        static Vector3 RandomPointInMap()
        {
            float x = Random.Range(-55f, 55f);
            float z = Random.Range(-40f, 55f);
            return new Vector3(x, 0, z);
        }

        static bool IsInsideZone(Vector3 pos)
        {
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(-20f, 0f)) < 17f) return true;
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(20f, 0f)) < 15f) return true;
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(15f, -20f)) < 10f) return true;
            // Yol bolgesi
            if (Mathf.Abs(pos.z) < 3f && Mathf.Abs(pos.x) < 22f) return true;
            return false;
        }

        static void DisableCollider(GameObject go)
        {
            var col = go.GetComponent<Collider>();
            if (col != null) Object.DestroyImmediate(col);
        }

        static void MarkStatic(GameObject go)
        {
            go.isStatic = true;
            foreach (Transform child in go.transform)
            {
                child.gameObject.isStatic = true;
                MarkStatic(child.gameObject);
            }
        }

        static void BuildPostProcessingVolume()
        {
            var existing = GameObject.Find("GlobalPostVolume");
            if (existing != null) return;

            var go = new GameObject("GlobalPostVolume");
            var volume = go.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 0f;

            var profile = ScriptableObject.CreateInstance<VolumeProfile>();
            string pPath = "Assets/_Project/Art/GlobalVolumeProfile.asset";
            if (AssetDatabase.LoadAssetAtPath<VolumeProfile>(pPath) != null)
                AssetDatabase.DeleteAsset(pPath);
            AssetDatabase.CreateAsset(profile, pPath);

            TryAddURPPost(profile);
            volume.sharedProfile = profile;
            AssetDatabase.SaveAssets();
        }

        static void TryAddURPPost(VolumeProfile profile)
        {
            try
            {
                var colorAdj = System.Type.GetType("UnityEngine.Rendering.Universal.ColorAdjustments, Unity.RenderPipelines.Universal.Runtime");
                if (colorAdj != null) profile.Add(colorAdj, true);
                var bloom = System.Type.GetType("UnityEngine.Rendering.Universal.Bloom, Unity.RenderPipelines.Universal.Runtime");
                if (bloom != null) profile.Add(bloom, true);
                var vignette = System.Type.GetType("UnityEngine.Rendering.Universal.Vignette, Unity.RenderPipelines.Universal.Runtime");
                if (vignette != null) profile.Add(vignette, true);
                var tonemap = System.Type.GetType("UnityEngine.Rendering.Universal.Tonemapping, Unity.RenderPipelines.Universal.Runtime");
                if (tonemap != null) profile.Add(tonemap, true);
            }
            catch { }
        }

        static void ConfigureLighting()
        {
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.012f; // Uzak daglar solsun
            if (ColorUtility.TryParseHtmlString("#D8C4A0", out Color fogC))
                RenderSettings.fogColor = fogC;

            RenderSettings.ambientMode = AmbientMode.Trilight;
            if (ColorUtility.TryParseHtmlString("#A8C8E0", out Color sky)) RenderSettings.ambientSkyColor = sky;
            if (ColorUtility.TryParseHtmlString("#C9A878", out Color eq)) RenderSettings.ambientEquatorColor = eq;
            if (ColorUtility.TryParseHtmlString("#6B4832", out Color gr)) RenderSettings.ambientGroundColor = gr;

            var sun = GameObject.Find("SunLight");
            if (sun != null)
            {
                var light = sun.GetComponent<Light>();
                if (light != null)
                {
                    light.type = LightType.Directional;
                    if (ColorUtility.TryParseHtmlString("#FFE4B5", out Color c)) light.color = c;
                    light.intensity = 1.3f;
                    light.shadows = LightShadows.Soft;
                }
                sun.transform.rotation = Quaternion.Euler(50f, -30f, 0f);
            }
        }
    }
}
#endif
