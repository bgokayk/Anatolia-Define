#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Define.Mining;

namespace Define.EditorTools
{
    /// <summary>
    /// Kazi alanina arkeolog sitesi dekoru: tentler, merdivenler, sepetler, sandik,
    /// masa, tas yigini, tabela, 2 direkli lamba (gece icin).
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

            // Eski detail'leri temizle
            for (int i = digZone.transform.childCount - 1; i >= 0; i--)
            {
                var c = digZone.transform.GetChild(i);
                if (c.name.StartsWith("DD_")) Object.DestroyImmediate(c.gameObject);
            }

            ZoneMaterialsBuilder.Build();

            BuildTents(digZone.transform);
            BuildLadders(digZone.transform);
            BuildCarts(digZone.transform);
            BuildCrates(digZone.transform);
            BuildTable(digZone.transform);
            BuildSignboard(digZone.transform);
            BuildLamps(digZone.transform);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[DigZoneDetailer] Kazi alani detaylandirildi.");
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

        static void BuildTents(Transform parent)
        {
            var woodMat = Load("M_Wood");
            var tentMat = Load("M_Tent");

            Vector3[] positions = { new Vector3(-9, 0, 8), new Vector3(8, 0, -8) };
            for (int t = 0; t < positions.Length; t++)
            {
                var tent = new GameObject($"DD_Tent_{t}");
                tent.transform.SetParent(parent, false);
                tent.transform.localPosition = positions[t];

                // 4 direk
                for (int px = -1; px <= 1; px += 2)
                    for (int pz = -1; pz <= 1; pz += 2)
                    {
                        var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        pole.name = "Pole";
                        pole.transform.SetParent(tent.transform, false);
                        pole.transform.localPosition = new Vector3(px * 1.5f, 1.3f, pz * 1.5f);
                        pole.transform.localScale = new Vector3(0.1f, 2.6f, 0.1f);
                        if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;
                    }

                var canvas = GameObject.CreatePrimitive(PrimitiveType.Plane);
                canvas.name = "Canvas";
                canvas.transform.SetParent(tent.transform, false);
                canvas.transform.localPosition = new Vector3(0, 2.7f, 0);
                canvas.transform.localScale = new Vector3(0.35f, 1f, 0.35f);
                if (tentMat != null) canvas.GetComponent<Renderer>().sharedMaterial = tentMat;
            }
        }

        static void BuildLadders(Transform parent)
        {
            var woodMat = Load("M_Wood");
            Vector3[] positions = { new Vector3(-2, 0, -5), new Vector3(3, 0, 5), new Vector3(-5, 0, 2) };
            int id = 0;
            foreach (var p in positions)
            {
                var ladder = new GameObject($"DD_Ladder_{id++}");
                ladder.transform.SetParent(parent, false);
                ladder.transform.localPosition = p;
                ladder.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 15f);

                // 2 direk
                for (int side = -1; side <= 1; side += 2)
                {
                    var rail = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    rail.name = "Rail";
                    rail.transform.SetParent(ladder.transform, false);
                    rail.transform.localPosition = new Vector3(side * 0.2f, 1.2f, 0);
                    rail.transform.localScale = new Vector3(0.06f, 2.4f, 0.06f);
                    if (woodMat != null) rail.GetComponent<Renderer>().sharedMaterial = woodMat;
                }
                // 5 basamak
                for (int s = 0; s < 5; s++)
                {
                    var step = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    step.name = $"Step_{s}";
                    step.transform.SetParent(ladder.transform, false);
                    step.transform.localPosition = new Vector3(0, 0.3f + s * 0.45f, 0);
                    step.transform.localScale = new Vector3(0.4f, 0.05f, 0.05f);
                    if (woodMat != null) step.GetComponent<Renderer>().sharedMaterial = woodMat;
                }
            }
        }

        static void BuildCarts(Transform parent)
        {
            var woodMat = Load("M_Wood");
            var wheelMat = Load("M_Wheel");

            Vector3[] positions = { new Vector3(5, 0, 8), new Vector3(-6, 0, -4) };
            int id = 0;
            foreach (var p in positions)
            {
                var cart = new GameObject($"DD_Cart_{id++}");
                cart.transform.SetParent(parent, false);
                cart.transform.localPosition = p;
                cart.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 360f), 0);

                // Kasa
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = "Box";
                box.transform.SetParent(cart.transform, false);
                box.transform.localPosition = new Vector3(0, 0.5f, 0);
                box.transform.localScale = new Vector3(1.2f, 0.6f, 0.8f);
                if (woodMat != null) box.GetComponent<Renderer>().sharedMaterial = woodMat;

                // 2 tekerlek
                for (int w = -1; w <= 1; w += 2)
                {
                    var wheel = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                    wheel.name = $"Wheel_{w}";
                    wheel.transform.SetParent(cart.transform, false);
                    wheel.transform.localPosition = new Vector3(w * 0.7f, 0.3f, 0);
                    wheel.transform.localScale = new Vector3(0.25f, 0.08f, 0.25f);
                    wheel.transform.rotation = Quaternion.Euler(0, 0, 90);
                    if (wheelMat != null) wheel.GetComponent<Renderer>().sharedMaterial = wheelMat;
                }

                // Kol
                var handle = GameObject.CreatePrimitive(PrimitiveType.Cube);
                handle.name = "Handle";
                handle.transform.SetParent(cart.transform, false);
                handle.transform.localPosition = new Vector3(0, 0.8f, 0.8f);
                handle.transform.localScale = new Vector3(0.05f, 0.05f, 0.8f);
                if (woodMat != null) handle.GetComponent<Renderer>().sharedMaterial = woodMat;
            }
        }

        static void BuildCrates(Transform parent)
        {
            var woodMat = Load("M_Wood");
            // 1 buyuk sandik + etrafinda 2 kucuk
            var crate = GameObject.CreatePrimitive(PrimitiveType.Cube);
            crate.name = "DD_SupplyCrate";
            crate.transform.SetParent(parent, false);
            crate.transform.localPosition = new Vector3(10, 0.5f, 6);
            crate.transform.localScale = new Vector3(1.4f, 1f, 1f);
            if (woodMat != null) crate.GetComponent<Renderer>().sharedMaterial = woodMat;

            for (int i = 0; i < 2; i++)
            {
                var small = GameObject.CreatePrimitive(PrimitiveType.Cube);
                small.name = $"DD_SmallCrate_{i}";
                small.transform.SetParent(parent, false);
                small.transform.localPosition = new Vector3(10.5f + i * 0.7f, 0.3f, 7.3f);
                small.transform.localScale = new Vector3(0.55f, 0.55f, 0.55f);
                small.transform.localRotation = Quaternion.Euler(0, Random.Range(0f, 40f), 0);
                if (woodMat != null) small.GetComponent<Renderer>().sharedMaterial = woodMat;
            }
        }

        static void BuildTable(Transform parent)
        {
            var woodMat = Load("M_Wood");
            var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
            table.name = "DD_ArtifactTable";
            table.transform.SetParent(parent, false);
            table.transform.localPosition = new Vector3(-10, 0.5f, 6);
            table.transform.localScale = new Vector3(1.6f, 1f, 0.8f);
            if (woodMat != null) table.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Kücük taş yığını (masa yaninda)
            var rockMat = Load("M_Rock");
            for (int i = 0; i < 5; i++)
            {
                var rock = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                rock.name = $"DD_StonePile_{i}";
                rock.transform.SetParent(parent, false);
                rock.transform.localPosition = new Vector3(-10 + i * 0.3f, 0.2f, 7.8f);
                rock.transform.localScale = Vector3.one * Random.Range(0.2f, 0.5f);
                if (rockMat != null) rock.GetComponent<Renderer>().sharedMaterial = rockMat;
            }
        }

        static void BuildSignboard(Transform parent)
        {
            var woodMat = Load("M_Wood");

            var signRoot = new GameObject("DD_Signboard");
            signRoot.transform.SetParent(parent, false);
            signRoot.transform.localPosition = new Vector3(14, 0, 0);
            signRoot.transform.localRotation = Quaternion.Euler(0, -90, 0);

            var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
            pole.name = "Pole";
            pole.transform.SetParent(signRoot.transform, false);
            pole.transform.localPosition = new Vector3(0, 1.2f, 0);
            pole.transform.localScale = new Vector3(0.1f, 2.4f, 0.1f);
            if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;

            var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
            board.name = "Board";
            board.transform.SetParent(signRoot.transform, false);
            board.transform.localPosition = new Vector3(0, 2.1f, 0);
            board.transform.localScale = new Vector3(3f, 1f, 0.1f);
            if (woodMat != null) board.GetComponent<Renderer>().sharedMaterial = woodMat;

            var tGo = new GameObject("Text");
            tGo.transform.SetParent(board.transform, false);
            tGo.transform.localPosition = new Vector3(0, 0, -0.55f);
            tGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var tmp = tGo.AddComponent<TextMeshPro>();
            tmp.text = "KAZI ALANI\nGİRİLMEZ";
            tmp.fontSize = 1.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.85f, 0.7f);
            tmp.fontStyle = FontStyles.Bold;
            var rt = tmp.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = new Vector2(6f, 3f);
        }

        static void BuildLamps(Transform parent)
        {
            var woodMat = Load("M_Wood");
            Vector3[] positions = { new Vector3(-12, 0, -8), new Vector3(12, 0, 9) };
            int id = 0;
            foreach (var p in positions)
            {
                var lamp = new GameObject($"DD_Lamp_{id++}");
                lamp.transform.SetParent(parent, false);
                lamp.transform.localPosition = p;

                // Direk
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
                pole.name = "Pole";
                pole.transform.SetParent(lamp.transform, false);
                pole.transform.localPosition = new Vector3(0, 1.5f, 0);
                pole.transform.localScale = new Vector3(0.1f, 3f, 0.1f);
                if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;

                // Lamp head
                var head = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                head.name = "Head";
                head.transform.SetParent(lamp.transform, false);
                head.transform.localPosition = new Vector3(0, 3.1f, 0);
                head.transform.localScale = Vector3.one * 0.4f;
                var headRend = head.GetComponent<Renderer>();
                if (headRend != null)
                {
                    var mat = new Material(headRend.sharedMaterial);
                    mat.color = new Color(1f, 0.78f, 0.47f);
                    mat.EnableKeyword("_EMISSION");
                    if (mat.HasProperty("_EmissionColor"))
                        mat.SetColor("_EmissionColor", new Color(1f, 0.78f, 0.47f) * 1.5f);
                    headRend.material = mat;
                }

                // Light
                var lightGo = new GameObject("PointLight");
                lightGo.transform.SetParent(lamp.transform, false);
                lightGo.transform.localPosition = new Vector3(0, 3.1f, 0);
                var light = lightGo.AddComponent<Light>();
                light.type = LightType.Point;
                light.range = 8f;
                light.intensity = 2.5f;
                if (ColorUtility.TryParseHtmlString("#FFC878", out Color c)) light.color = c;
                light.enabled = false; // gunduz kapali

                // DigSiteLamp component
                lightGo.AddComponent<DigSiteLamp>();
            }
        }
    }
}
#endif
