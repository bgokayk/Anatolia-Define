#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;

namespace Define.EditorTools
{
    /// <summary>
    /// Catalhoyuk haritasinin cevresini zenginlestirir:
    /// 12-15 uzak dag, 25-30 agac, 40-50 cali, 60-80 tas, 30-40 kuru ot.
    /// Kazı + market + karavan zonlari icinden uzak durur.
    /// Menu: Define > Scene > Scatter Environment
    /// </summary>
    public static class EnvironmentScatterer
    {
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Scatter Environment")]
        public static void Scatter()
        {
            // Eski temizlik
            string[] toRemove = { "DistantHills", "EnvironmentScatter", "GlobalPostVolume" };
            foreach (var n in toRemove)
            {
                var go = GameObject.Find(n);
                if (go != null) Object.DestroyImmediate(go);
            }

            // Materialleri garantile
            ZoneMaterialsBuilder.Build();
            EnsureEnvMaterials();

            BuildMountainRing();
            ScatterVegetation();
            BuildPostProcessingVolume();
            ConfigureLighting();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[EnvironmentScatterer] Cevre zenginlestirildi.");
        }

        static void EnsureEnvMaterials()
        {
            CreateMat("M_TreeTrunk", "#6B4A2A");
            CreateMat("M_TreeLeaves", "#4A6B3A");
            CreateMat("M_Bush", "#587A4A");
            CreateMat("M_Rock", "#7A7165");
            CreateMat("M_Grass", "#C9A858");
            CreateMat("M_NearHill", "#B89060");
            AssetDatabase.SaveAssets();
        }

        static void CreateMat(string name, string hex)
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
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

        static void BuildMountainRing()
        {
            var root = new GameObject("DistantMountains");

            var farMat = Load("M_FarHill");
            var nearMat = Load("M_NearHill");
            int count = 14;
            Random.InitState(42);
            for (int i = 0; i < count; i++)
            {
                float angle = ((float)i / count) * Mathf.PI * 2f + Random.Range(-0.1f, 0.1f);
                float distance = Random.Range(90f, 140f);
                float x = Mathf.Sin(angle) * distance;
                float z = Mathf.Cos(angle) * distance;
                float height = Random.Range(8f, 16f);

                var mg = new GameObject($"Mountain_{i}");
                mg.transform.SetParent(root.transform, false);
                mg.transform.position = new Vector3(x, 0, z);

                // 3-4 primitive birlestir (dugusuz silüet)
                int pieces = Random.Range(3, 5);
                for (int p = 0; p < pieces; p++)
                {
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"Piece_{p}";
                    cube.transform.SetParent(mg.transform, false);
                    float px = Random.Range(-6f, 6f);
                    float pz = Random.Range(-6f, 6f);
                    float ph = height * Random.Range(0.6f, 1f);
                    cube.transform.localPosition = new Vector3(px, ph * 0.5f, pz);
                    cube.transform.localScale = new Vector3(Random.Range(8f, 14f), ph, Random.Range(8f, 14f));
                    cube.transform.localRotation = Quaternion.Euler(Random.Range(-6f, 6f), Random.Range(0f, 360f), Random.Range(-6f, 6f));
                    var col = cube.GetComponent<Collider>();
                    if (col != null) col.enabled = false;
                    var rend = cube.GetComponent<Renderer>();
                    if (rend != null)
                    {
                        rend.sharedMaterial = distance > 110f ? farMat : nearMat;
                        rend.shadowCastingMode = ShadowCastingMode.Off;
                    }
                    cube.isStatic = true;
                }
            }
        }

        static void ScatterVegetation()
        {
            var root = new GameObject("EnvironmentScatter");
            root.isStatic = true;

            var trunkMat = Load("M_TreeTrunk");
            var leavesMat = Load("M_TreeLeaves");
            var bushMat = Load("M_Bush");
            var rockMat = Load("M_Rock");
            var grassMat = Load("M_Grass");

            Random.InitState(123);

            // 28 agac
            for (int i = 0; i < 28; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var tree = BuildTree(trunkMat, leavesMat);
                tree.transform.SetParent(root.transform, false);
                tree.transform.position = pos;
                tree.transform.localScale *= Random.Range(0.8f, 1.2f);
                tree.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                MarkStatic(tree);
            }

            // 45 cali
            for (int i = 0; i < 45; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var bush = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bush.name = "Bush";
                bush.transform.SetParent(root.transform, false);
                bush.transform.position = pos + Vector3.up * 0.3f;
                bush.transform.localScale = new Vector3(Random.Range(0.6f, 1f), Random.Range(0.4f, 0.7f), Random.Range(0.6f, 1f));
                if (bushMat != null) bush.GetComponent<Renderer>().sharedMaterial = bushMat;
                DisableCollider(bush);
                MarkStatic(bush);
            }

            // 70 tas
            for (int i = 0; i < 70; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = "Rock";
                rock.transform.SetParent(root.transform, false);
                rock.transform.position = pos + Vector3.up * 0.15f;
                float s = Random.Range(0.3f, 0.8f);
                rock.transform.localScale = new Vector3(s, s * Random.Range(0.5f, 0.8f), s);
                rock.transform.localRotation = Random.rotation;
                if (rockMat != null) rock.GetComponent<Renderer>().sharedMaterial = rockMat;
                DisableCollider(rock);
                MarkStatic(rock);
            }

            // 35 kuru ot tutami
            for (int i = 0; i < 35; i++)
            {
                Vector3 pos = RandomPointInMap();
                if (IsInsideZone(pos)) { i--; continue; }
                var grass = GameObject.CreatePrimitive(PrimitiveType.Cube);
                grass.name = "Grass";
                grass.transform.SetParent(root.transform, false);
                grass.transform.position = pos + Vector3.up * 0.15f;
                grass.transform.localScale = new Vector3(0.1f, Random.Range(0.3f, 0.6f), 0.1f);
                grass.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);
                if (grassMat != null) grass.GetComponent<Renderer>().sharedMaterial = grassMat;
                DisableCollider(grass);
                MarkStatic(grass);
            }
        }

        static GameObject BuildTree(Material trunkMat, Material leavesMat)
        {
            var tree = new GameObject("Tree");
            var trunk = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            trunk.name = "Trunk";
            trunk.transform.SetParent(tree.transform, false);
            trunk.transform.localScale = new Vector3(0.2f, 1.2f, 0.2f);
            trunk.transform.localPosition = new Vector3(0, 1.2f, 0);
            if (trunkMat != null) trunk.GetComponent<Renderer>().sharedMaterial = trunkMat;
            DisableCollider(trunk);

            var leaves = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leaves.name = "Leaves";
            leaves.transform.SetParent(tree.transform, false);
            leaves.transform.localPosition = new Vector3(0, 2.6f, 0);
            leaves.transform.localScale = new Vector3(1.3f, 1.5f, 1.3f);
            if (leavesMat != null) leaves.GetComponent<Renderer>().sharedMaterial = leavesMat;
            DisableCollider(leaves);

            return tree;
        }

        static Vector3 RandomPointInMap()
        {
            float x = Random.Range(-55f, 55f);
            float z = Random.Range(-40f, 55f);
            return new Vector3(x, 0, z);
        }

        static bool IsInsideZone(Vector3 pos)
        {
            // Kazı (-20, 0, 0) r=17
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(-20f, 0f)) < 17f) return true;
            // Market (20, 0, 0) r=14
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(20f, 0f)) < 14f) return true;
            // Caravan (15, 0, -20) r=10
            if (Vector2.Distance(new Vector2(pos.x, pos.z), new Vector2(15f, -20f)) < 10f) return true;
            // Yolu da bos tut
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
            // Global Volume + Profile
            var go = new GameObject("GlobalPostVolume");
            var volume = go.AddComponent<UnityEngine.Rendering.Volume>();
            volume.isGlobal = true;
            volume.priority = 0f;

            var profile = ScriptableObject.CreateInstance<UnityEngine.Rendering.VolumeProfile>();
            string pPath = "Assets/_Project/Art/GlobalVolumeProfile.asset";
            AssetDatabase.DeleteAsset(pPath);
            AssetDatabase.CreateAsset(profile, pPath);

            // Post processing override'lari try ile ekle — URP paket yuklu varsa calisir
            TryAddURPPost(profile);

            volume.sharedProfile = profile;
            AssetDatabase.SaveAssets();
        }

        static void TryAddURPPost(UnityEngine.Rendering.VolumeProfile profile)
        {
            // URP Volume Overrides reflection ile — URP yuklu degilse sessizce gec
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
            catch (System.Exception e) { Debug.LogWarning("[Environment] URP post override ekleme hatasi: " + e.Message); }
        }

        static void ConfigureLighting()
        {
            // Fog
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.008f;
            if (ColorUtility.TryParseHtmlString("#D8C4A0", out Color fogC))
                RenderSettings.fogColor = fogC;

            // Ambient
            RenderSettings.ambientMode = AmbientMode.Trilight;
            if (ColorUtility.TryParseHtmlString("#A8C8E0", out Color sky)) RenderSettings.ambientSkyColor = sky;
            if (ColorUtility.TryParseHtmlString("#C9A878", out Color eq)) RenderSettings.ambientEquatorColor = eq;
            if (ColorUtility.TryParseHtmlString("#6B4832", out Color gr)) RenderSettings.ambientGroundColor = gr;

            // SunLight ayar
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
