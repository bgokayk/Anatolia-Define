#if UNITY_EDITOR
using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Define.Mining;

namespace Define.EditorTools
{
    /// <summary>
    /// Sabah kullanici Unity'yi acinca tek tuslu sahne kurucu.
    /// Menu: Define > Scene > Build Catalhoyuk
    /// Ne yapar:
    ///   - Assets/_Project/Scenes/Catalhoyuk.unity olarak yeni sahne olusturur
    ///   - Camera + Directional Light + Global Volume + Plane + DigSite + Karavan placeholder
    ///   - PlayerSpawn point, test DiggableBlock gridi, LootSpawner, GameManager, TimeSystem
    ///   - Sahneyi kaydeder
    /// Mevcut Playground sahnesine dokunmaz.
    /// </summary>
    public static class CatalhoyukSceneBuilder
    {
        private const string ScenePath = "Assets/_Project/Scenes/Catalhoyuk.unity";

        [MenuItem("Define/Scene/Build Catalhoyuk")]
        public static void BuildCatalhoyuk()
        {
            if (!EditorUtility.DisplayDialog("Catalhoyuk Scene Build",
                "Bu islem Catalhoyuk.unity sahnesini sifirdan olusturur.\n\n" +
                "Mevcut Catalhoyuk sahnesi varsa uzerine yazilir.\n" +
                "Playground sahnesine dokunulmaz.\n\nDevam?", "Evet, olustur", "Iptal"))
                return;

            // Klasorleri garanti et
            Directory.CreateDirectory(Path.GetDirectoryName(ScenePath));

            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            BuildLighting();
            var ground = BuildGround();
            var digSite = BuildDigSite();
            BuildCaravanPlaceholder();
            BuildPlayerSpawn();
            BuildSystems();
            BuildBlockGrid(digSite.transform);

            EditorSceneManager.SaveScene(scene, ScenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Debug.Log("[CatalhoyukSceneBuilder] Sahne kuruldu: " + ScenePath);
        }

        private static void BuildLighting()
        {
            // Sun
            var sunGo = new GameObject("SunLight");
            var light = sunGo.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(1f, 0.9f, 0.72f); // sicak sari #FFE4B5-ish
            light.intensity = 1.2f;
            sunGo.transform.rotation = Quaternion.Euler(60f, -30f, 0f);

            // Camera (gecici scene camera; FirstPersonController girince bu silinecek)
            var camGo = new GameObject("Main Camera");
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            camGo.tag = "MainCamera";
            camGo.transform.position = new Vector3(0, 2f, -5f);
            camGo.transform.rotation = Quaternion.Euler(15f, 0f, 0f);
        }

        private static GameObject BuildGround()
        {
            var plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Ground";
            plane.transform.position = Vector3.zero;
            plane.transform.localScale = new Vector3(10f, 1f, 10f); // 100x100m

            var mat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/M_Dirt.mat");
            if (mat != null)
                plane.GetComponent<Renderer>().sharedMaterial = mat;

            return plane;
        }

        private static GameObject BuildDigSite()
        {
            var digSiteRoot = new GameObject("DigSite");
            digSiteRoot.transform.position = new Vector3(0f, -2f, 5f);

            // Kazi cukuru zemini (daha koyu kahverengi plane)
            var pit = GameObject.CreatePrimitive(PrimitiveType.Plane);
            pit.name = "DigSiteGround";
            pit.transform.SetParent(digSiteRoot.transform, false);
            pit.transform.localPosition = Vector3.zero;
            pit.transform.localScale = new Vector3(1f, 1f, 1f); // 10x10m

            var pitMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            pitMat.color = new Color(0.36f, 0.23f, 0.12f); // koyu kahverengi
            pit.GetComponent<Renderer>().sharedMaterial = pitMat;

            // 4 yanda parmaklik simülasyonu kucuk kupler
            float border = 5f;
            float h = 0.5f;
            Vector3[] positions =
            {
                new Vector3(-border, h, 0), new Vector3(border, h, 0),
                new Vector3(0, h, -border), new Vector3(0, h, border)
            };
            foreach (var p in positions)
            {
                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = "BorderPost";
                post.transform.SetParent(digSiteRoot.transform, false);
                post.transform.localPosition = p;
                post.transform.localScale = new Vector3(0.3f, 1f, 0.3f);
                var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
                mat.color = new Color(0.55f, 0.52f, 0.48f);
                post.GetComponent<Renderer>().sharedMaterial = mat;
            }

            // Spot light
            var spotGo = new GameObject("DigSiteSpot");
            spotGo.transform.SetParent(digSiteRoot.transform, false);
            spotGo.transform.localPosition = new Vector3(0f, 4f, 0f);
            spotGo.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            var spot = spotGo.AddComponent<Light>();
            spot.type = LightType.Spot;
            spot.range = 10f;
            spot.spotAngle = 60f;
            spot.intensity = 2.5f;
            spot.color = new Color(1f, 0.95f, 0.75f);

            return digSiteRoot;
        }

        private static void BuildCaravanPlaceholder()
        {
            var caravan = GameObject.CreatePrimitive(PrimitiveType.Cube);
            caravan.name = "CaravanPlaceholder";
            caravan.transform.position = new Vector3(20f, 1.5f, 0f);
            caravan.transform.localScale = new Vector3(5f, 3f, 2.5f);
            var mat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            mat.color = Color.white;
            caravan.GetComponent<Renderer>().sharedMaterial = mat;
        }

        private static void BuildPlayerSpawn()
        {
            var spawn = new GameObject("PlayerSpawn");
            spawn.transform.position = new Vector3(0f, 1f, 0f);
            spawn.tag = "Respawn";
        }

        private static void BuildSystems()
        {
            // GameManager
            var gm = new GameObject("GameManager");
            gm.AddComponent<Define.Core.GameManager>();
            gm.AddComponent<Define.Core.TimeSystem>();

            // LootSpawner (artifact listesi sabah kullanici Inspector'dan doldurur)
            var ls = new GameObject("LootSpawner");
            ls.AddComponent<LootSpawner>();
        }

        private static void BuildBlockGrid(Transform digSiteRoot)
        {
            EnsureTagExists("Diggable");

            var blocksRoot = new GameObject("DigBlocks");
            blocksRoot.transform.SetParent(digSiteRoot, false);
            blocksRoot.transform.localPosition = new Vector3(0f, 0.25f, 0f); // cukurun ustu

            var blockMat = AssetDatabase.LoadAssetAtPath<Material>("Assets/_Project/Materials/M_Dirt.mat");
            float start = -2f;
            float step = 1f;
            int size = 5;

            for (int z = 0; z < size; z++)
            {
                for (int x = 0; x < size; x++)
                {
                    var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    cube.name = $"DigBlock_{x:00}_{z:00}";
                    cube.transform.SetParent(blocksRoot.transform, false);
                    cube.transform.localPosition = new Vector3(start + x * step, 0.25f, start + z * step);
                    cube.transform.localScale = Vector3.one * 0.5f;
                    cube.tag = "Diggable";

                    if (blockMat != null)
                        cube.GetComponent<Renderer>().sharedMaterial = blockMat;

                    // DiggableBlock kaldirildi — voxel sistemi artik VoxelTerrain tabanli.
                    // Bu demo grid'i sadece gorsel placeholder.
                }
            }
        }

        private static void EnsureTagExists(string tag)
        {
            SerializedObject tagManager = new SerializedObject(AssetDatabase.LoadAllAssetsAtPath("ProjectSettings/TagManager.asset")[0]);
            SerializedProperty tagsProp = tagManager.FindProperty("tags");
            bool found = false;
            for (int i = 0; i < tagsProp.arraySize; i++)
            {
                if (tagsProp.GetArrayElementAtIndex(i).stringValue == tag) { found = true; break; }
            }
            if (!found)
            {
                tagsProp.InsertArrayElementAtIndex(tagsProp.arraySize);
                tagsProp.GetArrayElementAtIndex(tagsProp.arraySize - 1).stringValue = tag;
                tagManager.ApplyModifiedProperties();
            }
        }
    }
}
#endif
