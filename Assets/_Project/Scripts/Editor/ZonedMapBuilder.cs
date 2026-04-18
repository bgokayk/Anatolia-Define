#if UNITY_EDITOR
using System.Collections.Generic;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using Define.Mining;
using Define.Core.Data;

namespace Define.EditorTools
{
    /// <summary>
    /// Catalhoyuk haritasini zonlari, yollari, Unity Terrain'i ile birlikte kurar.
    /// Menu: Define > Scene > Build Zoned Map
    /// Varolan Ground'u yeniden boyutlandirir, Dig/Market/Caravan zonlarini ekler,
    /// yollari ve sinirlari kurar, Unity Terrain deformable kazi alanini yerlestirir.
    /// </summary>
    public static class ZonedMapBuilder
    {
        private const string TerrainLayerDir = "Assets/_Project/ScriptableObjects/TerrainLayers";
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Build Zoned Map")]
        public static void Build()
        {
            if (!EditorUtility.DisplayDialog("Build Zoned Map",
                "Harita yeniden kurulacak. Mevcut zon objeleri varsa silinir (player/HUD/voxel stays).\n\nDevam?", "Evet", "Iptal"))
                return;

            // Materialsler garantile
            ZoneMaterialsBuilder.Build();

            // Ana ground'u 120x120 yap
            ResizeGround();

            // Eski zon'lari temizle
            CleanOldZones();

            // Zonlar
            BuildDigZone();
            BuildMarketZone();
            BuildCaravanZone();

            // Yollar
            BuildRoads();

            // Guney sinir
            BuildSouthBoundary();

            // Uzak tepeler
            BuildDistantHills();

            // Unity Terrain (deformable)
            BuildDeformableTerrain();

            // Sahneyi kaydet
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

            EditorUtility.DisplayDialog("Done", "Zoned map olusturuldu.\nPlay basip test et.", "Tamam");
        }

        static Material LoadMat(string name)
        {
            return AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");
        }

        static void ResizeGround()
        {
            var ground = GameObject.Find("Ground");
            if (ground == null)
            {
                ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
                ground.name = "Ground";
            }
            ground.transform.position = Vector3.zero;
            ground.transform.localScale = new Vector3(12, 1, 12); // 120x120
            var mat = LoadMat("M_DryGrass");
            if (mat != null) ground.GetComponent<Renderer>().sharedMaterial = mat;
        }

        static void CleanOldZones()
        {
            string[] names = {
                "DigZone", "MarketZone", "CaravanZone",
                "DigZone_Fence", "MarketZone_Stalls",
                "Road_Dig_Market", "Road_Market_Caravan",
                "SouthBoundary", "DistantHills", "DeformableTerrain"
            };
            foreach (var n in names)
            {
                var go = GameObject.Find(n);
                if (go != null) Object.DestroyImmediate(go);
            }
        }

        static void BuildDigZone()
        {
            var root = new GameObject("DigZone");
            root.transform.position = new Vector3(-20, 0, 0);

            // Zemin daire — 30x30 plane, disc icindeyiz
            var disc = GameObject.CreatePrimitive(PrimitiveType.Plane);
            disc.name = "DigZone_Ground";
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0, 0.01f, 0);
            disc.transform.localScale = new Vector3(3, 1, 3); // 30x30
            var mat = LoadMat("M_DigGround");
            if (mat != null) disc.GetComponent<Renderer>().sharedMaterial = mat;

            // Parmaklik cevreyi — 10 direk
            var fenceRoot = new GameObject("DigZone_Fence");
            fenceRoot.transform.SetParent(root.transform, false);
            var woodMat = LoadMat("M_Wood");
            int posts = 12;
            float r = 15f;
            for (int i = 0; i < posts; i++)
            {
                float t = (float)i / posts;
                // Saat 3 yonune (sag, market'e donus) bir kapi bosluk — 2 direk atla
                if (t > 0.9f || t < 0.03f) continue;
                float a = t * Mathf.PI * 2f;
                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = $"Fence_{i}";
                post.transform.SetParent(fenceRoot.transform, false);
                post.transform.localPosition = new Vector3(Mathf.Sin(a) * r, 0.6f, Mathf.Cos(a) * r);
                post.transform.localScale = new Vector3(0.25f, 1.2f, 0.25f);
                if (woodMat != null) post.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Kova prop
            var bucket = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            bucket.name = "DigProp_Bucket";
            bucket.transform.SetParent(root.transform, false);
            bucket.transform.localPosition = new Vector3(12, 0.3f, 2);
            bucket.transform.localScale = new Vector3(0.3f, 0.3f, 0.3f);
            if (woodMat != null) bucket.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Merdiven prop (yatik)
            var ladder = GameObject.CreatePrimitive(PrimitiveType.Cube);
            ladder.name = "DigProp_Ladder";
            ladder.transform.SetParent(root.transform, false);
            ladder.transform.localPosition = new Vector3(-12, 0.1f, -3);
            ladder.transform.localScale = new Vector3(0.3f, 0.1f, 4f);
            if (woodMat != null) ladder.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Tente — plane
            var tent = GameObject.CreatePrimitive(PrimitiveType.Plane);
            tent.name = "DigProp_Tent";
            tent.transform.SetParent(root.transform, false);
            tent.transform.localPosition = new Vector3(0, 2.5f, -10);
            tent.transform.localScale = new Vector3(0.4f, 1f, 0.3f);
            var tentMat = LoadMat("M_Tent");
            if (tentMat != null) tent.GetComponent<Renderer>().sharedMaterial = tentMat;
        }

        static void BuildMarketZone()
        {
            var root = new GameObject("MarketZone");
            root.transform.position = new Vector3(20, 0, 0);

            var disc = GameObject.CreatePrimitive(PrimitiveType.Plane);
            disc.name = "MarketZone_Ground";
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0, 0.01f, 0);
            disc.transform.localScale = new Vector3(2.4f, 1, 2.4f); // 24x24
            var mat = LoadMat("M_MarketGround");
            if (mat != null) disc.GetComponent<Renderer>().sharedMaterial = mat;

            // Tezgah placeholders
            var woodMat = LoadMat("M_Wood");
            Vector3[] stallPositions = {
                new Vector3(-5, 0.5f, 0), new Vector3(5, 0.5f, 0),
                new Vector3(0, 0.5f, -5), new Vector3(0, 0.5f, 5)
            };
            int si = 0;
            foreach (var sp in stallPositions)
            {
                var stall = GameObject.CreatePrimitive(PrimitiveType.Cube);
                stall.name = $"Stall_{si++}";
                stall.transform.SetParent(root.transform, false);
                stall.transform.localPosition = sp;
                stall.transform.localScale = new Vector3(2f, 1f, 1f);
                if (woodMat != null) stall.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Turist spawn points (sadece marker)
            for (int i = 0; i < 3; i++)
            {
                var p = new GameObject($"TouristSpawn_{i}");
                p.transform.SetParent(root.transform, false);
                p.transform.localPosition = new Vector3(Mathf.Cos(i * 2f) * 10f, 0, Mathf.Sin(i * 2f) * 10f);
            }
        }

        static void BuildCaravanZone()
        {
            // Mevcut karavani tasirken yeni bir root olustur
            var root = new GameObject("CaravanZone");
            root.transform.position = new Vector3(15, 0, -20);

            // Zemin
            var disc = GameObject.CreatePrimitive(PrimitiveType.Plane);
            disc.name = "CaravanZone_Ground";
            disc.transform.SetParent(root.transform, false);
            disc.transform.localPosition = new Vector3(0, 0.01f, 0);
            disc.transform.localScale = new Vector3(1.6f, 1, 1.6f);
            var mat = LoadMat("M_DirtPath");
            if (mat != null) disc.GetComponent<Renderer>().sharedMaterial = mat;

            // Karavan detayli placeholder
            var caravan = GameObject.Find("CaravanPlaceholder");
            if (caravan != null)
            {
                caravan.transform.position = new Vector3(15, 1.4f, -20);
                caravan.transform.localScale = new Vector3(5f, 2.8f, 2.3f);
                var cMat = LoadMat("M_CaravanWhite");
                if (cMat != null) caravan.GetComponent<Renderer>().sharedMaterial = cMat;
            }

            // Tekerlek x2
            var wheelMat = LoadMat("M_Wheel");
            for (int i = -1; i <= 1; i += 2)
            {
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = $"Wheel_{i}";
                wheel.transform.SetParent(root.transform, false);
                wheel.transform.localPosition = new Vector3(i * 1.5f, 0.35f, 1f);
                wheel.transform.localScale = new Vector3(0.6f, 0.15f, 0.6f);
                wheel.transform.rotation = Quaternion.Euler(0, 0, 90);
                if (wheelMat != null) wheel.GetComponent<Renderer>().sharedMaterial = wheelMat;
            }

            // Cati detayi
            var roof = GameObject.CreatePrimitive(PrimitiveType.Cube);
            roof.name = "Caravan_Roof";
            roof.transform.SetParent(root.transform, false);
            roof.transform.localPosition = new Vector3(0, 3f, 0);
            roof.transform.localScale = new Vector3(5.2f, 0.3f, 2.5f);
            var woodMat = LoadMat("M_Wood");
            if (woodMat != null) roof.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Gunes paneli
            var panel = GameObject.CreatePrimitive(PrimitiveType.Cube);
            panel.name = "Caravan_SolarPanel";
            panel.transform.SetParent(root.transform, false);
            panel.transform.localPosition = new Vector3(0, 3.25f, 0);
            panel.transform.localScale = new Vector3(2f, 0.1f, 1.5f);
            var blueMat = LoadMat("M_CaravanBlue");
            if (blueMat != null) panel.GetComponent<Renderer>().sharedMaterial = blueMat;

            // Pencere
            var window = GameObject.CreatePrimitive(PrimitiveType.Cube);
            window.name = "Caravan_Window";
            window.transform.SetParent(root.transform, false);
            window.transform.localPosition = new Vector3(1.5f, 1.8f, 1.2f);
            window.transform.localScale = new Vector3(1.2f, 0.8f, 0.05f);
            if (blueMat != null) window.GetComponent<Renderer>().sharedMaterial = blueMat;
        }

        static void BuildRoads()
        {
            var mat = LoadMat("M_DirtPath");

            // Kazı -> Market (yatay, y=0.02)
            var road1 = GameObject.CreatePrimitive(PrimitiveType.Plane);
            road1.name = "Road_Dig_Market";
            road1.transform.position = new Vector3(0, 0.02f, 0);
            road1.transform.localScale = new Vector3(4.5f, 1, 0.3f);  // 45x3 m (kazı merkezi -20, market +20 = 40m arası)
            if (mat != null) road1.GetComponent<Renderer>().sharedMaterial = mat;

            // Market -> Karavan (diagonal, kısaltılmış)
            var road2 = GameObject.CreatePrimitive(PrimitiveType.Plane);
            road2.name = "Road_Market_Caravan";
            road2.transform.position = new Vector3(17.5f, 0.02f, -10f);
            road2.transform.localScale = new Vector3(0.3f, 1, 2f);   // 3x20
            if (mat != null) road2.GetComponent<Renderer>().sharedMaterial = mat;
        }

        static void BuildSouthBoundary()
        {
            var root = new GameObject("SouthBoundary");
            root.transform.position = new Vector3(0, 0, -45);

            // Gorunmez collider
            var wall = GameObject.CreatePrimitive(PrimitiveType.Cube);
            wall.name = "BoundaryWall_Invisible";
            wall.transform.SetParent(root.transform, false);
            wall.transform.localPosition = new Vector3(0, 5f, 0);
            wall.transform.localScale = new Vector3(120f, 10f, 2f);
            var r = wall.GetComponent<Renderer>();
            if (r != null) r.enabled = false;

            // Dusuk cit gorsel (alt kenar)
            var woodMat = LoadMat("M_Wood");
            for (int i = -10; i <= 10; i++)
            {
                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = $"BoundaryPost_{i}";
                post.transform.SetParent(root.transform, false);
                post.transform.localPosition = new Vector3(i * 5f, 0.5f, 0.5f);
                post.transform.localScale = new Vector3(0.2f, 1f, 0.2f);
                if (woodMat != null) post.GetComponent<Renderer>().sharedMaterial = woodMat;
            }
        }

        static void BuildDistantHills()
        {
            var root = new GameObject("DistantHills");
            var mat = LoadMat("M_FarHill");
            Vector3[] hills = {
                new Vector3(-60, 3, 50), new Vector3(-20, 4, 60), new Vector3(30, 3.5f, 55),
                new Vector3(60, 3, 45), new Vector3(-40, 2.5f, 55)
            };
            foreach (var pos in hills)
            {
                var h = GameObject.CreatePrimitive(PrimitiveType.Cube);
                h.name = "Hill";
                h.transform.SetParent(root.transform, false);
                h.transform.position = pos;
                h.transform.localScale = new Vector3(Random.Range(15f, 25f), pos.y * 2f, Random.Range(10f, 18f));
                h.transform.rotation = Quaternion.Euler(Random.Range(-5f, 5f), Random.Range(0f, 360f), Random.Range(-5f, 5f));
                if (mat != null) h.GetComponent<Renderer>().sharedMaterial = mat;
                // Collider kapat, uzakta
                var col = h.GetComponent<Collider>();
                if (col != null) col.enabled = false;
            }
        }

        static void BuildDeformableTerrain()
        {
            // Terrain data olustur
            var tdPath = "Assets/_Project/Art/Textures/DigTerrainData.asset";
            AssetDatabase.DeleteAsset(tdPath);
            var td = new TerrainData();
            td.heightmapResolution = 257;
            td.size = new Vector3(30, 3f, 30);
            td.alphamapResolution = 256;
            td.baseMapResolution = 512;

            // Terrain layer'lari (3 adet)
            var layerBase = CreateTerrainLayer("TL_DigBase", "M_DigGround", "#8B5A3C");
            var layerDig = CreateTerrainLayer("TL_DigDeep", "M_DigDeep", "#5C3A20");
            var layerMid = CreateTerrainLayer("TL_DigMid", "M_DigLayer3", "#B07848");
            td.terrainLayers = new TerrainLayer[] { layerBase, layerDig, layerMid };

            // Baslangic heights: sabit 0.5 (orta)
            int hr = td.heightmapResolution;
            float[,] heights = new float[hr, hr];
            for (int i = 0; i < hr; i++)
                for (int j = 0; j < hr; j++)
                    heights[i, j] = 1f; // tamamen yukselmis (max)
            td.SetHeights(0, 0, heights);

            // Alphamap: hepsi layer 0
            int ar = td.alphamapResolution;
            float[,,] alphas = new float[ar, ar, 3];
            for (int i = 0; i < ar; i++)
                for (int j = 0; j < ar; j++)
                {
                    alphas[i, j, 0] = 1f;
                    alphas[i, j, 1] = 0f;
                    alphas[i, j, 2] = 0f;
                }
            td.SetAlphamaps(0, 0, alphas);

            AssetDatabase.CreateAsset(td, tdPath);
            AssetDatabase.SaveAssets();

            // GameObject olustur
            var go = new GameObject("DeformableTerrain");
            go.transform.position = new Vector3(-35, -3f, -15); // DigZone merkezi (-20,0,0), terrain 30x30 → offset (-15,-3,-15)
            var terrain = go.AddComponent<Terrain>();
            var tc = go.AddComponent<TerrainCollider>();
            terrain.terrainData = td;
            tc.terrainData = td;
            terrain.drawHeightmap = true;
            terrain.drawInstanced = true;

            var digger = go.AddComponent<TerrainDigger>();

            // Gomulu eserler — random 10 nokta kazı zonu içinde
            var buried = new List<BuriedArtifactPoint>();
            string[] artifactPaths = {
                "Assets/_Project/ScriptableObjects/Artifacts/BoncukParcasi.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/KucukKemik.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/KirikTasAleti.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/ComlekParcasi.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/ObsidyenParca.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/BronzIgne.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/KucukFigurin.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/KolyeParcasi.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/Tablet.asset",
                "Assets/_Project/ScriptableObjects/Artifacts/OturanKadin.asset"
            };
            for (int i = 0; i < artifactPaths.Length; i++)
            {
                var art = AssetDatabase.LoadAssetAtPath<ArtifactData>(artifactPaths[i]);
                if (art == null) continue;
                float x = -35f + Random.Range(3f, 27f);  // terrain coordinates
                float z = -15f + Random.Range(3f, 27f);
                float depth = 3f - Random.Range(0.8f, 1.8f); // terrain y 3, gomulu seviyesi 1.2-2.2
                buried.Add(new BuriedArtifactPoint
                {
                    worldPosition = new Vector3(x, 0, z),
                    artifact = art,
                    buriedDepth = depth
                });
            }
            digger.SetBuriedPoints(buried);
        }

        static TerrainLayer CreateTerrainLayer(string name, string matName, string hex)
        {
            string path = $"{TerrainLayerDir}/{name}.terrainlayer";
            System.IO.Directory.CreateDirectory(TerrainLayerDir);
            var existing = AssetDatabase.LoadAssetAtPath<TerrainLayer>(path);
            if (existing != null) return existing;

            var layer = new TerrainLayer();
            layer.tileSize = new Vector2(4, 4);

            // Basit 1x1 renkli texture olustur
            if (ColorUtility.TryParseHtmlString(hex, out Color c))
            {
                var tex = new Texture2D(1, 1);
                tex.SetPixel(0, 0, c);
                tex.Apply();
                string texPath = $"{TerrainLayerDir}/{name}_diffuse.png";
                System.IO.File.WriteAllBytes(texPath, tex.EncodeToPNG());
                AssetDatabase.ImportAsset(texPath);
                var loadedTex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
                layer.diffuseTexture = loadedTex;
            }

            AssetDatabase.CreateAsset(layer, path);
            return layer;
        }
    }
}
#endif
