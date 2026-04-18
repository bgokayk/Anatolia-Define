#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Define.Mining;

namespace Define.EditorTools
{
    /// <summary>
    /// Kazi alanina arkeolog sitesi dekoru: tent, merdiven, el arabasi, sandik,
    /// on-kazilmis cukurlar, tabela, gece lambalari, ahsap iskele.
    /// Menu: Define > Scene > Detail Dig Zone
    /// </summary>
    public static class DigZoneDetailer
    {
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Detail Dig Zone")]
        public static void Detail()
        {
            var digZone = GameObject.Find("DigZone");
            if (digZone == null)
            {
                EditorUtility.DisplayDialog("DigZone yok",
                    "Once Define > Scene > Build Zoned Map calistir.", "Tamam");
                return;
            }

            for (int i = digZone.transform.childCount - 1; i >= 0; i--)
            {
                var c = digZone.transform.GetChild(i);
                if (c.name.StartsWith("DD_")) Object.DestroyImmediate(c.gameObject);
            }

            ZoneMaterialsBuilder.Build();

            BuildTents(digZone.transform);
            BuildLadders(digZone.transform);
            BuildWheelbarrows(digZone.transform);
            BuildCrates(digZone.transform);
            BuildSignboard(digZone.transform);
            BuildLamps(digZone.transform);
            BuildWoodPlatforms(digZone.transform);
            PreDigTerrainPits();

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[DigZoneDetailer] Kazi alani detaylandirildi.");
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

        static void BuildTents(Transform parent)
        {
            var woodMat = Load("M_Wood");
            var tentMat = EnsureMat("M_CanvasBeige", "#D4A878");

            Vector3[] positions = { new Vector3(-9, 0, 8), new Vector3(9, 0, -8) };
            for (int t = 0; t < positions.Length; t++)
            {
                var tent = new GameObject($"DD_Tent_{t}");
                tent.transform.SetParent(parent, false);
                tent.transform.localPosition = positions[t];

                for (int px = -1; px <= 1; px += 2)
                    for (int pz = -1; pz <= 1; pz += 2)
                        Box(tent.transform, "Pole", new Vector3(px * 1.5f, 1.25f, pz * 1.5f), new Vector3(0.1f, 2.5f, 0.1f), woodMat);

                var canvas = GameObject.CreatePrimitive(PrimitiveType.Plane);
                canvas.name = "Canvas";
                canvas.transform.SetParent(tent.transform, false);
                canvas.transform.localPosition = new Vector3(0, 2.6f, 0);
                canvas.transform.localScale = new Vector3(0.35f, 1f, 0.35f);
                if (tentMat != null) canvas.GetComponent<Renderer>().sharedMaterial = tentMat;

                var spawn = new GameObject("ExcavatorSpawn");
                spawn.transform.SetParent(tent.transform, false);
                spawn.transform.localPosition = Vector3.zero;
            }
        }

        static void BuildLadders(Transform parent)
        {
            var woodMat = Load("M_Wood");
            Vector3[] positions = { new Vector3(-2, 0, -5), new Vector3(3, 0, 5), new Vector3(-5, 0, 2), new Vector3(5, 0, -3) };

            for (int id = 0; id < positions.Length; id++)
            {
                var ladder = new GameObject($"DD_Ladder_{id}");
                ladder.transform.SetParent(parent, false);
                ladder.transform.localPosition = positions[id];
                ladder.transform.localRotation = Quaternion.Euler(0, id * 90f, 15f);

                // 2 yanak
                for (int side = -1; side <= 1; side += 2)
                    Box(ladder.transform, $"Side_{side}", new Vector3(side * 0.3f, 1f, 0), new Vector3(0.08f, 2f, 0.08f), woodMat);
                // 6 basamak
                for (int s = 0; s < 6; s++)
                    Box(ladder.transform, $"Step_{s}", new Vector3(0, 0.2f + s * 0.35f, 0), new Vector3(0.65f, 0.06f, 0.06f), woodMat);
            }
        }

        static void BuildWheelbarrows(Transform parent)
        {
            var grayMat = EnsureMat("M_MetalGray", "#5A5A5A");
            var woodMat = Load("M_Wood");
            var rockMat = Load("M_Rock");

            Vector3[] positions = { new Vector3(5, 0, 8), new Vector3(-6, 0, -4) };

            for (int id = 0; id < positions.Length; id++)
            {
                var cart = new GameObject($"DD_Wheelbarrow_{id}");
                cart.transform.SetParent(parent, false);
                cart.transform.localPosition = positions[id];
                cart.transform.localRotation = Quaternion.Euler(0, id * 60f, 0);

                Box(cart.transform, "Body", new Vector3(0, 0.5f, 0), new Vector3(1f, 0.5f, 0.5f), grayMat);
                // 1 on tekerlek
                var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                wheel.name = "Wheel";
                wheel.transform.SetParent(cart.transform, false);
                wheel.transform.localPosition = new Vector3(0.7f, 0.3f, 0);
                wheel.transform.localScale = new Vector3(0.35f, 0.08f, 0.35f);
                wheel.transform.localRotation = Quaternion.Euler(0, 0, 90);
                if (grayMat != null) wheel.GetComponent<Renderer>().sharedMaterial = grayMat;

                // 2 sap
                for (int hh = -1; hh <= 1; hh += 2)
                {
                    Box(cart.transform, $"Handle_{hh}", new Vector3(-0.7f, 0.7f, hh * 0.2f), new Vector3(0.05f, 0.05f, 0.8f), woodMat, new Vector3(0, 0, 20));
                }
                // Icinde stone rubble
                for (int s = 0; s < 4; s++)
                {
                    var st = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    st.name = $"Rubble_{s}";
                    st.transform.SetParent(cart.transform, false);
                    st.transform.localPosition = new Vector3(Random.Range(-0.3f, 0.3f), 0.8f, Random.Range(-0.15f, 0.15f));
                    st.transform.localScale = Vector3.one * Random.Range(0.12f, 0.2f);
                    st.transform.localRotation = Random.rotation;
                    if (rockMat != null) st.GetComponent<Renderer>().sharedMaterial = rockMat;
                }
            }
        }

        static void BuildCrates(Transform parent)
        {
            var woodMat = Load("M_Wood");
            var darkWoodMat = EnsureMat("M_DarkWood", "#6B4028");

            Vector3[] positions = {
                new Vector3(10, 0, 6), new Vector3(11, 0, 7), new Vector3(-11, 0, 5)
            };

            foreach (var p in positions)
            {
                var crate = new GameObject("DD_Crate");
                crate.transform.SetParent(parent, false);
                crate.transform.localPosition = p;
                crate.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

                Box(crate.transform, "Body", new Vector3(0, 0.3f, 0), new Vector3(0.8f, 0.6f, 0.6f), woodMat);
                // Kapak acik
                Box(crate.transform, "Lid", new Vector3(0, 0.6f, -0.35f), new Vector3(0.8f, 0.05f, 0.6f), darkWoodMat, new Vector3(-25f, 0, 0));
                // Bevel hissi
                for (int e = 0; e < 4; e++)
                {
                    float xx = (e % 2 == 0) ? -0.4f : 0.4f;
                    float zz = (e < 2) ? -0.3f : 0.3f;
                    Box(crate.transform, $"Edge_{e}", new Vector3(xx, 0.3f, zz), new Vector3(0.05f, 0.6f, 0.05f), darkWoodMat);
                }
            }
        }

        static void BuildSignboard(Transform parent)
        {
            var woodMat = Load("M_Wood");

            var signRoot = new GameObject("DD_Signboard");
            signRoot.transform.SetParent(parent, false);
            signRoot.transform.localPosition = new Vector3(13, 0, 0);
            signRoot.transform.localRotation = Quaternion.Euler(0, -90, 0);

            for (int i = -1; i <= 1; i += 2)
                Box(signRoot.transform, $"Pole_{i}", new Vector3(i * 1.5f, 1.5f, 0), new Vector3(0.15f, 3f, 0.15f), woodMat);

            Box(signRoot.transform, "Board", new Vector3(0, 2.4f, 0), new Vector3(4f, 1.2f, 0.1f), woodMat);

            var tGo = new GameObject("Text");
            tGo.transform.SetParent(signRoot.transform, false);
            tGo.transform.localPosition = new Vector3(0, 2.55f, -0.06f);
            tGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var tmp = tGo.AddComponent<TextMeshPro>();
            tmp.text = "ÇATALHÖYÜK\nNEOLİTİK KAZI ALANI";
            tmp.fontSize = 1.3f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.85f, 0.7f);
            tmp.fontStyle = FontStyles.Bold;
            var rt = tmp.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = new Vector2(7f, 4f);

            var subGo = new GameObject("SubText");
            subGo.transform.SetParent(signRoot.transform, false);
            subGo.transform.localPosition = new Vector3(0, 2.0f, -0.06f);
            subGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var stmp = subGo.AddComponent<TextMeshPro>();
            stmp.text = "Girilmez bölge";
            stmp.fontSize = 0.7f;
            stmp.alignment = TextAlignmentOptions.Center;
            stmp.color = new Color(0.8f, 0.6f, 0.5f);
        }

        static void BuildLamps(Transform parent)
        {
            var woodMat = Load("M_Wood");

            Vector3[] positions = {
                new Vector3(-12, 0, -8), new Vector3(12, 0, 9),
                new Vector3(-12, 0, 9), new Vector3(12, 0, -8)
            };

            for (int id = 0; id < positions.Length; id++)
            {
                var lamp = new GameObject($"DD_Lamp_{id}");
                lamp.transform.SetParent(parent, false);
                lamp.transform.localPosition = positions[id];

                // Direk
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pole.name = "Pole";
                pole.transform.SetParent(lamp.transform, false);
                pole.transform.localPosition = new Vector3(0, 1.5f, 0);
                pole.transform.localScale = new Vector3(0.1f, 1.5f, 0.1f);
                if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;

                // Lamp head
                Box(lamp.transform, "Head", new Vector3(0, 3.05f, 0), new Vector3(0.3f, 0.15f, 0.3f), woodMat);

                var lightGo = new GameObject("PointLight");
                lightGo.transform.SetParent(lamp.transform, false);
                lightGo.transform.localPosition = new Vector3(0, 3.0f, 0);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 8f;
                light.intensity = 2.5f;
                if (ColorUtility.TryParseHtmlString("#FFC878", out Color c)) light.color = c;
                light.enabled = false;
                lightGo.AddComponent<DigSiteLamp>();
            }
        }

        static void BuildWoodPlatforms(Transform parent)
        {
            var woodMat = Load("M_Wood");

            // Terrain kenarlarina 3-4 yatay iskele tahtasi
            Vector3[] positions = {
                new Vector3(-3, 0.1f, 4), new Vector3(-6, 0.1f, -2), new Vector3(4, 0.1f, -5)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                Box(parent, $"DD_WoodPlank_{i}", positions[i], new Vector3(1.2f, 0.15f, 0.5f), woodMat, new Vector3(0, i * 25f, 0));
            }
        }

        static void PreDigTerrainPits()
        {
            // Terrain'de 3-4 onceden kazilmis kucuk cukur
            var digger = Object.FindAnyObjectByType<TerrainDigger>();
            if (digger == null) return;

            Vector3[] pits = {
                new Vector3(-22, 0, 3), new Vector3(-18, 0, -4),
                new Vector3(-24, 0, -2), new Vector3(-16, 0, 6)
            };
            foreach (var p in pits)
            {
                // Birkaç kez vur derinlesmesi icin
                for (int k = 0; k < 3; k++) digger.DigAtWorld(p + new Vector3(Random.Range(-0.3f, 0.3f), 0, Random.Range(-0.3f, 0.3f)));
            }
        }
    }
}
#endif
