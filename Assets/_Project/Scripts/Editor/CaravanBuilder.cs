#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Define.Player;
using Define.Mining;

namespace Define.EditorTools
{
    /// <summary>
    /// Karavan dis detay + ic mekan sahnesi + gece aydinlatma.
    /// Menu:
    ///   Define > Scene > Enhance Caravan Exterior
    ///   Define > Scene > Build Caravan Interior Scene
    /// </summary>
    public static class CaravanBuilder
    {
        private const string MatDir = "Assets/_Project/Materials";
        private const string InteriorScenePath = "Assets/_Project/Scenes/CaravanInterior.unity";

        [MenuItem("Define/Scene/Enhance Caravan Exterior")]
        public static void Enhance()
        {
            ZoneMaterialsBuilder.Build();

            var caravanZone = GameObject.Find("CaravanZone");
            if (caravanZone == null)
            {
                EditorUtility.DisplayDialog("CaravanZone yok",
                    "Once Define > Scene > Build Zoned Map calistir.", "Tamam");
                return;
            }

            // Eski detail'leri temizle
            for (int i = caravanZone.transform.childCount - 1; i >= 0; i--)
            {
                var c = caravanZone.transform.GetChild(i);
                if (c.name.StartsWith("CE_") || c.name.StartsWith("CD_")) Object.DestroyImmediate(c.gameObject);
            }

            var woodMat = Load("M_Wood");
            var blueMat = Load("M_CaravanBlue");
            var whiteMat = Load("M_CaravanWhite");
            var panelMat = EnsureMat("M_CaravanPanel", "#C9BAA0");
            var darkMat = EnsureMat("M_CaravanDark", "#4A3020");
            var tireMat = EnsureMat("M_Tire", "#1A1A1A");
            var metalMat = EnsureMat("M_Metal", "#5A5A5A");
            var darkDoor = EnsureMat("M_CaravanDoor", "#6B4028");

            var caravan = GameObject.Find("CaravanPlaceholder");

            // Karavan ana gövde (mevcut), sadece material guncelle
            if (caravan != null)
            {
                var rend = caravan.GetComponent<Renderer>();
                if (rend != null && whiteMat != null) rend.sharedMaterial = whiteMat;
            }

            // Panel cizgileri
            for (int p = 0; p < 3; p++)
            {
                float y = 0.8f + p * 0.7f;
                Box(caravanZone.transform, $"CD_PanelLine_{p}_L", new Vector3(0, y, 1.2f), new Vector3(5.1f, 0.08f, 0.05f), panelMat);
                Box(caravanZone.transform, $"CD_PanelLine_{p}_R", new Vector3(0, y, -1.2f), new Vector3(5.1f, 0.08f, 0.05f), panelMat);
            }

            // Kapi
            Box(caravanZone.transform, "CD_Door", new Vector3(-2.2f, 1.0f, 0), new Vector3(0.15f, 1.8f, 0.9f), darkDoor);
            Box(caravanZone.transform, "CD_DoorStep", new Vector3(-2.65f, 0.15f, 0), new Vector3(0.7f, 0.2f, 0.5f), woodMat);

            // Pencereler: 2 yan + 1 on
            Box(caravanZone.transform, "CD_WindowL_Main", new Vector3(0, 1.8f, 1.15f), new Vector3(1.5f, 0.7f, 0.05f), blueMat);
            AddWindowFrame(caravanZone.transform, "CD_WindowL", new Vector3(0, 1.8f, 1.15f), new Vector3(1.5f, 0.7f, 0.05f), darkMat);
            Box(caravanZone.transform, "CD_WindowR_Main", new Vector3(0, 1.8f, -1.15f), new Vector3(1.5f, 0.7f, 0.05f), blueMat);
            AddWindowFrame(caravanZone.transform, "CD_WindowR", new Vector3(0, 1.8f, -1.15f), new Vector3(1.5f, 0.7f, 0.05f), darkMat);
            Box(caravanZone.transform, "CD_WindowFront_Main", new Vector3(2.55f, 1.8f, 0), new Vector3(0.05f, 0.6f, 0.8f), blueMat);

            // Cati: 5 tahta
            for (int i = 0; i < 5; i++)
            {
                Box(caravanZone.transform, $"CD_RoofPlank_{i}", new Vector3(-2f + i * 1f, 3.05f, 0), new Vector3(0.9f, 0.08f, 2.4f), woodMat);
            }

            // Gunes paneli
            Box(caravanZone.transform, "CD_SolarPanel", new Vector3(0, 3.18f, 0), new Vector3(2f, 0.08f, 1.5f), EnsureMat("M_SolarPanel", "#2A4A6B"));
            // 6 ince cizgi
            for (int i = 0; i < 6; i++)
                Box(caravanZone.transform, $"CD_SolarLine_{i}", new Vector3(-0.9f + i * 0.36f, 3.22f, 0), new Vector3(0.02f, 0.01f, 1.45f), panelMat);

            // Tekerlekler + camurluk
            for (int w = -1; w <= 1; w += 2)
            {
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = $"CD_Wheel_{w}";
                wheel.transform.SetParent(caravanZone.transform, false);
                wheel.transform.localPosition = new Vector3(w * 1.5f, 0.35f, 1.2f);
                wheel.transform.localScale = new Vector3(0.6f, 0.15f, 0.6f);
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                if (tireMat != null) wheel.GetComponent<Renderer>().sharedMaterial = tireMat;
                // Camurluk
                Box(caravanZone.transform, $"CD_Fender_{w}", new Vector3(w * 1.5f, 0.7f, 1.2f), new Vector3(0.8f, 0.15f, 0.2f), whiteMat, new Vector3(10, 0, 0));
            }

            // Ceki oku V sekli
            var metal = metalMat;
            Box(caravanZone.transform, "CD_TowRodL", new Vector3(0.3f, 0.25f, 2.5f), new Vector3(0.08f, 0.08f, 1f), metal, new Vector3(0, -10, 0));
            Box(caravanZone.transform, "CD_TowRodR", new Vector3(-0.3f, 0.25f, 2.5f), new Vector3(0.08f, 0.08f, 1f), metal, new Vector3(0, 10, 0));
            var ball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            ball.name = "CD_TowBall";
            ball.transform.SetParent(caravanZone.transform, false);
            ball.transform.localPosition = new Vector3(0, 0.25f, 3.1f);
            ball.transform.localScale = Vector3.one * 0.1f;
            if (metal != null) ball.GetComponent<Renderer>().sharedMaterial = metal;

            // Yan dukkan tezgahi (acik kanat)
            Box(caravanZone.transform, "CD_ShopShelf", new Vector3(2.8f, 1.4f, 0), new Vector3(0.8f, 0.08f, 1.8f), woodMat, new Vector3(0, 0, -5));
            // 3 urun placeholder (su, tshirt, magnet)
            Box(caravanZone.transform, "CD_ProductWater", new Vector3(2.8f, 1.6f, -0.7f), new Vector3(0.15f, 0.3f, 0.15f), blueMat);
            Box(caravanZone.transform, "CD_ProductTshirt", new Vector3(2.8f, 1.55f, 0), new Vector3(0.25f, 0.1f, 0.3f), EnsureMat("M_Tshirt", "#C94848"));
            Box(caravanZone.transform, "CD_ProductMagnet", new Vector3(2.8f, 1.55f, 0.6f), new Vector3(0.2f, 0.08f, 0.15f), EnsureMat("M_Magnet", "#4DA8D8"));
            // Tabela
            Box(caravanZone.transform, "CD_ShopSignBoard", new Vector3(2.8f, 2.4f, 0), new Vector3(0.08f, 0.5f, 1.5f), woodMat);
            var tgo = new GameObject("CD_ShopSignText");
            tgo.transform.SetParent(caravanZone.transform, false);
            tgo.transform.localPosition = new Vector3(2.9f, 2.4f, 0);
            tgo.transform.localRotation = Quaternion.Euler(0, 90, 0);
            var tmp = tgo.AddComponent<TextMeshPro>();
            tmp.text = "KARAVAN MARKET";
            tmp.fontSize = 0.9f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.85f, 0.7f);
            tmp.fontStyle = FontStyles.Bold;

            // Semsiye
            var umbrella = new GameObject("CD_Umbrella");
            umbrella.transform.SetParent(caravanZone.transform, false);
            umbrella.transform.localPosition = new Vector3(4.5f, 0, 0);
            Box(umbrella.transform, "Pole", new Vector3(0, 1.3f, 0), new Vector3(0.08f, 2.6f, 0.08f), woodMat);
            var canvas = GameObject.CreatePrimitive(PrimitiveType.Plane);
            canvas.name = "Canvas";
            canvas.transform.SetParent(umbrella.transform, false);
            canvas.transform.localPosition = new Vector3(0, 2.5f, 0);
            canvas.transform.localScale = new Vector3(0.22f, 1f, 0.22f);
            var umbMat = Load("M_Tent");
            if (umbMat != null) canvas.GetComponent<Renderer>().sharedMaterial = umbMat;

            // 2 katlanir sandalye
            for (int c = 0; c < 2; c++)
            {
                Box(caravanZone.transform, $"CD_Chair_{c}", new Vector3(4.5f + c * 1f - 0.5f, 0.3f, -1.2f), new Vector3(0.5f, 0.6f, 0.5f), woodMat);
            }

            // Masa
            Box(caravanZone.transform, "CD_OutdoorTable", new Vector3(5f, 0.4f, 0.5f), new Vector3(0.6f, 0.75f, 0.6f), woodMat);

            // Jenerator + kablo topu
            Box(caravanZone.transform, "CD_Generator", new Vector3(-2.5f, 0.4f, -1.3f), new Vector3(0.7f, 0.8f, 0.6f), metal);
            var coil = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            coil.name = "CD_CableCoil";
            coil.transform.SetParent(caravanZone.transform, false);
            coil.transform.localPosition = new Vector3(-1.8f, 0.15f, -1.3f);
            coil.transform.localScale = new Vector3(0.4f, 0.1f, 0.4f);
            if (metal != null) coil.GetComponent<Renderer>().sharedMaterial = metal;

            // Anten + baca
            Box(caravanZone.transform, "CD_Antenna", new Vector3(-2f, 3.95f, 0), new Vector3(0.05f, 1.5f, 0.05f), woodMat);
            var chim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            chim.name = "CD_Chimney";
            chim.transform.SetParent(caravanZone.transform, false);
            chim.transform.localPosition = new Vector3(1.5f, 3.45f, 0);
            chim.transform.localScale = new Vector3(0.18f, 0.3f, 0.18f);
            if (woodMat != null) chim.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Gece aydinlatma: pencere light + string lights
            AddWindowLight(caravanZone.transform, "CD_WindowLight_L", new Vector3(0, 1.8f, 1.2f));
            AddWindowLight(caravanZone.transform, "CD_WindowLight_R", new Vector3(0, 1.8f, -1.2f));
            AddStringLights(caravanZone.transform);

            // Karavan kapisina CaravanDoor component
            if (caravan != null && caravan.GetComponent<CaravanDoor>() == null)
                caravan.AddComponent<CaravanDoor>();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[CaravanBuilder] Karavan detaylandirildi.");
        }

        static void AddWindowFrame(Transform parent, string name, Vector3 pos, Vector3 mainScale, Material darkMat)
        {
            // 4 ince cube etrafinda
            float frameT = 0.04f;
            Box(parent, $"{name}_FrameT", pos + new Vector3(0, mainScale.y * 0.5f, 0), new Vector3(mainScale.x + frameT, frameT, mainScale.z + 0.02f), darkMat);
            Box(parent, $"{name}_FrameB", pos + new Vector3(0, -mainScale.y * 0.5f, 0), new Vector3(mainScale.x + frameT, frameT, mainScale.z + 0.02f), darkMat);
            Box(parent, $"{name}_FrameL", pos + new Vector3(mainScale.x * 0.5f, 0, 0), new Vector3(frameT, mainScale.y, mainScale.z + 0.02f), darkMat);
            Box(parent, $"{name}_FrameR", pos + new Vector3(-mainScale.x * 0.5f, 0, 0), new Vector3(frameT, mainScale.y, mainScale.z + 0.02f), darkMat);
        }

        static void AddWindowLight(Transform parent, string name, Vector3 pos)
        {
            var go = new GameObject(name);
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            var light = go.AddComponent<Light>();
            light.type = LightType.Point;
            light.intensity = 2f;
            light.range = 5f;
            if (ColorUtility.TryParseHtmlString("#FFC878", out Color c)) light.color = c;
            light.enabled = false;
            go.AddComponent<DigSiteLamp>(); // saat bazli on/off
        }

        static void AddStringLights(Transform parent)
        {
            var root = new GameObject("CD_StringLights");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(3.5f, 2.8f, 0);

            var emissive = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            emissive.color = new Color(1f, 0.96f, 0.83f);
            emissive.EnableKeyword("_EMISSION");
            if (emissive.HasProperty("_EmissionColor"))
                emissive.SetColor("_EmissionColor", new Color(1f, 0.96f, 0.83f) * 2f);

            for (int i = 0; i < 8; i++)
            {
                var bulb = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                bulb.name = $"Bulb_{i}";
                bulb.transform.SetParent(root.transform, false);
                bulb.transform.localPosition = new Vector3(0, -Mathf.Sin(i / 7f * Mathf.PI) * 0.2f, -1.2f + i * 0.3f);
                bulb.transform.localScale = Vector3.one * 0.07f;
                bulb.GetComponent<Renderer>().sharedMaterial = emissive;
                var col = bulb.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }

            var lightGo = new GameObject("StringLight");
            lightGo.transform.SetParent(root.transform, false);
            lightGo.transform.localPosition = Vector3.zero;
            var light = lightGo.AddComponent<Light>();
            light.type = LightType.Point;
            light.intensity = 1.5f;
            light.range = 6f;
            if (ColorUtility.TryParseHtmlString("#FFF4D4", out Color c)) light.color = c;
            light.enabled = false;
            lightGo.AddComponent<DigSiteLamp>();
        }

        static GameObject Box(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat, Vector3? rot = null)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (rot.HasValue) go.transform.localRotation = Quaternion.Euler(rot.Value);
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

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

        [MenuItem("Define/Scene/Build Caravan Interior Scene")]
        public static void BuildInterior()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            var sunGo = new GameObject("InteriorLight");
            var light = sunGo.AddComponent<Light>();
            light.type = LightType.Directional;
            if (ColorUtility.TryParseHtmlString("#FFE4B5", out Color c)) light.color = c;
            light.intensity = 0.9f;
            sunGo.transform.rotation = Quaternion.Euler(60, -30, 0);

            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0, 1.6f, -2.5f);
            camGo.transform.rotation = Quaternion.Euler(15, 0, 0);

            var room = new GameObject("CaravanRoom");
            var woodMat = Load("M_Wood");
            var whiteMat = Load("M_CaravanWhite");

            Box(room.transform, "Floor", new Vector3(0, -0.05f, 0), new Vector3(5, 0.1f, 3), woodMat);
            Box(room.transform, "Ceiling", new Vector3(0, 2.5f, 0), new Vector3(5, 0.1f, 3), whiteMat);
            Box(room.transform, "WallN", new Vector3(0, 1.25f, 1.5f), new Vector3(5, 2.5f, 0.1f), whiteMat);
            Box(room.transform, "WallS", new Vector3(0, 1.25f, -1.5f), new Vector3(5, 2.5f, 0.1f), whiteMat);
            Box(room.transform, "WallE", new Vector3(2.5f, 1.25f, 0), new Vector3(0.1f, 2.5f, 3), whiteMat);
            Box(room.transform, "WallW", new Vector3(-2.5f, 1.25f, 0), new Vector3(0.1f, 2.5f, 3), whiteMat);

            Box(room.transform, "Bed_Base", new Vector3(-1.5f, 0.2f, 1f), new Vector3(1.8f, 0.4f, 0.8f), woodMat);
            Box(room.transform, "Bed_Mattress", new Vector3(-1.5f, 0.5f, 1f), new Vector3(1.7f, 0.2f, 0.7f), whiteMat);
            Box(room.transform, "Desk", new Vector3(1.5f, 0.45f, 1f), new Vector3(1.3f, 0.9f, 0.6f), woodMat);
            Box(room.transform, "Laptop", new Vector3(1.5f, 1f, 1f), new Vector3(0.5f, 0.05f, 0.35f), whiteMat);
            Box(room.transform, "CraftingStation", new Vector3(-1.5f, 0.5f, -1f), new Vector3(1.5f, 1f, 0.6f), woodMat);
            Box(room.transform, "Closet", new Vector3(2f, 1f, -1f), new Vector3(0.8f, 2f, 0.5f), woodMat);

            EditorSceneManager.SaveScene(scene, InteriorScenePath);
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Catalhoyuk.unity", OpenSceneMode.Single);
            Debug.Log("[CaravanBuilder] Interior sahnesi kuruldu.");
        }
    }
}
#endif
