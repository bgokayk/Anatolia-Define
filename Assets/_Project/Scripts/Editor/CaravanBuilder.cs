#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using TMPro;
using Define.Player;

namespace Define.EditorTools
{
    /// <summary>
    /// Karavan dis detaylarini ve ic mekan sahnesini kurar.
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

            // Eski ekstra detaylari temizle
            for (int i = caravanZone.transform.childCount - 1; i >= 0; i--)
            {
                var c = caravanZone.transform.GetChild(i);
                if (c.name.StartsWith("CE_")) Object.DestroyImmediate(c.gameObject);
            }

            var woodMat = Load("M_Wood");
            var blueMat = Load("M_CaravanBlue");
            var whiteMat = Load("M_CaravanWhite");

            // Ana karavan hala "CaravanPlaceholder" — position (15, 1.4, -20)
            var caravan = GameObject.Find("CaravanPlaceholder");

            // Yan pencereler (emissive)
            for (int side = -1; side <= 1; side += 2)
            {
                var win = GameObject.CreatePrimitive(PrimitiveType.Cube);
                win.name = $"CE_Window_{side}";
                win.transform.SetParent(caravanZone.transform, false);
                win.transform.localPosition = new Vector3(0, 1.6f, side * 1.2f);
                win.transform.localScale = new Vector3(1.2f, 0.7f, 0.05f);
                if (blueMat != null)
                {
                    var rend = win.GetComponent<Renderer>();
                    var mat = new Material(blueMat);
                    mat.EnableKeyword("_EMISSION");
                    if (mat.HasProperty("_EmissionColor"))
                        mat.SetColor("_EmissionColor", new Color(0.45f, 0.55f, 0.7f) * 0.3f);
                    rend.sharedMaterial = mat;
                }
            }

            // Anten
            var antenna = GameObject.CreatePrimitive(PrimitiveType.Cube);
            antenna.name = "CE_Antenna";
            antenna.transform.SetParent(caravanZone.transform, false);
            antenna.transform.localPosition = new Vector3(-2f, 3.8f, 0);
            antenna.transform.localScale = new Vector3(0.05f, 1.5f, 0.05f);
            if (woodMat != null) antenna.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Baca
            var chim = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            chim.name = "CE_Chimney";
            chim.transform.SetParent(caravanZone.transform, false);
            chim.transform.localPosition = new Vector3(1.5f, 3.4f, 0);
            chim.transform.localScale = new Vector3(0.18f, 0.3f, 0.18f);
            if (woodMat != null) chim.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Merdiven - basamaklar
            for (int i = 0; i < 3; i++)
            {
                var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                step.name = $"CE_Step_{i}";
                step.transform.SetParent(caravanZone.transform, false);
                step.transform.localPosition = new Vector3(-2.2f, 0.1f + i * 0.2f, 0);
                step.transform.localScale = new Vector3(0.8f, 0.08f, 0.6f - i * 0.1f);
                if (woodMat != null) step.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Yan dukkan tezgahi (Kanal 1)
            var shopCounter = GameObject.CreatePrimitive(PrimitiveType.Cube);
            shopCounter.name = "CE_CaravanShopCounter";
            shopCounter.transform.SetParent(caravanZone.transform, false);
            shopCounter.transform.localPosition = new Vector3(2.3f, 0.5f, 0);
            shopCounter.transform.localScale = new Vector3(0.5f, 1f, 2f);
            if (woodMat != null) shopCounter.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Gunes semsiyesi + sandalye
            var umbrellaRoot = new GameObject("CE_Umbrella");
            umbrellaRoot.transform.SetParent(caravanZone.transform, false);
            umbrellaRoot.transform.localPosition = new Vector3(3.5f, 0, 0);

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pole.name = "Pole";
            pole.transform.SetParent(umbrellaRoot.transform, false);
            pole.transform.localPosition = new Vector3(0, 1.3f, 0);
            pole.transform.localScale = new Vector3(0.08f, 2.6f, 0.08f);
            if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;

            var canvas = GameObject.CreatePrimitive(PrimitiveType.Plane);
            canvas.name = "Canvas";
            canvas.transform.SetParent(umbrellaRoot.transform, false);
            canvas.transform.localPosition = new Vector3(0, 2.6f, 0);
            canvas.transform.localScale = new Vector3(0.22f, 1f, 0.22f);
            var tentMat = Load("M_Tent");
            if (tentMat != null) canvas.GetComponent<Renderer>().sharedMaterial = tentMat;

            for (int i = 0; i < 2; i++)
            {
                var chair = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chair.name = $"Chair_{i}";
                chair.transform.SetParent(umbrellaRoot.transform, false);
                chair.transform.localPosition = new Vector3(0.8f - i * 1.6f, 0.4f, 0);
                chair.transform.localScale = new Vector3(0.5f, 0.8f, 0.5f);
                if (woodMat != null) chair.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Karavan kapisina CaravanDoor component
            if (caravan != null && caravan.GetComponent<CaravanDoor>() == null)
                caravan.AddComponent<CaravanDoor>();

            // Interactable layer (layer 6) for door — player raycast detects it
            // Tag yerine hierarchy bazli yaklasim — PlayerInteraction zaten IInteractable ariyor
            // Sahne kaydet
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[CaravanBuilder] Karavan dis detayi eklendi.");
        }

        [MenuItem("Define/Scene/Build Caravan Interior Scene")]
        public static void BuildInterior()
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);

            // Light
            var sunGo = new GameObject("InteriorLight");
            var light = sunGo.AddComponent<Light>();
            light.type = LightType.Directional;
            if (ColorUtility.TryParseHtmlString("#FFE4B5", out Color c)) light.color = c;
            light.intensity = 0.9f;
            sunGo.transform.rotation = Quaternion.Euler(60, -30, 0);

            // Camera (geciici)
            var camGo = new GameObject("Main Camera");
            camGo.tag = "MainCamera";
            var cam = camGo.AddComponent<Camera>();
            camGo.AddComponent<AudioListener>();
            camGo.transform.position = new Vector3(0, 1.6f, -2.5f);
            camGo.transform.rotation = Quaternion.Euler(15, 0, 0);

            // Oda: 5x3x2.5
            var room = new GameObject("CaravanRoom");
            var woodMat = Load("M_Wood");
            var whiteMat = Load("M_CaravanWhite");

            BuildBox(room.transform, "Floor", new Vector3(0, -0.05f, 0), new Vector3(5, 0.1f, 3), woodMat);
            BuildBox(room.transform, "Ceiling", new Vector3(0, 2.5f, 0), new Vector3(5, 0.1f, 3), whiteMat);
            BuildBox(room.transform, "WallN", new Vector3(0, 1.25f, 1.5f), new Vector3(5, 2.5f, 0.1f), whiteMat);
            BuildBox(room.transform, "WallS", new Vector3(0, 1.25f, -1.5f), new Vector3(5, 2.5f, 0.1f), whiteMat);
            BuildBox(room.transform, "WallE", new Vector3(2.5f, 1.25f, 0), new Vector3(0.1f, 2.5f, 3), whiteMat);
            BuildBox(room.transform, "WallW", new Vector3(-2.5f, 1.25f, 0), new Vector3(0.1f, 2.5f, 3), whiteMat);

            // Yatak
            BuildBox(room.transform, "Bed_Base", new Vector3(-1.5f, 0.2f, 1f), new Vector3(1.8f, 0.4f, 0.8f), woodMat);
            var bedding = BuildBox(room.transform, "Bed_Mattress", new Vector3(-1.5f, 0.5f, 1f), new Vector3(1.7f, 0.2f, 0.7f), whiteMat);

            // Masa + laptop
            BuildBox(room.transform, "Desk", new Vector3(1.5f, 0.45f, 1f), new Vector3(1.3f, 0.9f, 0.6f), woodMat);
            BuildBox(room.transform, "Laptop", new Vector3(1.5f, 1f, 1f), new Vector3(0.5f, 0.05f, 0.35f), whiteMat);

            // Crafting masasi
            BuildBox(room.transform, "CraftingStation", new Vector3(-1.5f, 0.5f, -1f), new Vector3(1.5f, 1f, 0.6f), woodMat);
            BuildBox(room.transform, "CraftTools", new Vector3(-1.5f, 1.1f, -1f), new Vector3(0.4f, 0.2f, 0.3f), whiteMat);

            // Dolap
            BuildBox(room.transform, "Closet", new Vector3(2f, 1f, -1f), new Vector3(0.8f, 2f, 0.5f), woodMat);

            // Harita duvarda
            var map = BuildBox(room.transform, "TurkeyMap", new Vector3(0, 1.6f, 1.4f), new Vector3(1.4f, 0.9f, 0.02f), woodMat);
            var mapLabelGo = new GameObject("MapLabel");
            mapLabelGo.transform.SetParent(map.transform, false);
            mapLabelGo.transform.localPosition = new Vector3(0, 0, -0.55f);
            mapLabelGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var mapTmp = mapLabelGo.AddComponent<TextMeshPro>();
            mapTmp.text = "TÜRKİYE";
            mapTmp.fontSize = 0.6f;
            mapTmp.alignment = TextAlignmentOptions.Center;
            mapTmp.color = new Color(0.95f, 0.85f, 0.7f);

            // Cikis kapisi marker
            var exitDoor = BuildBox(room.transform, "ExitDoor", new Vector3(0, 1f, -1.45f), new Vector3(1f, 2f, 0.08f), woodMat);

            EditorSceneManager.SaveScene(scene, InteriorScenePath);

            // Catalhoyuk.unity'yi geri yukle
            EditorSceneManager.OpenScene("Assets/_Project/Scenes/Catalhoyuk.unity", OpenSceneMode.Single);

            Debug.Log("[CaravanBuilder] Interior sahnesi kuruldu: " + InteriorScenePath);
        }

        static GameObject BuildBox(Transform parent, string name, Vector3 pos, Vector3 scale, Material mat)
        {
            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = name;
            go.transform.SetParent(parent, false);
            go.transform.localPosition = pos;
            go.transform.localScale = scale;
            if (mat != null) go.GetComponent<Renderer>().sharedMaterial = mat;
            return go;
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");
    }
}
#endif
