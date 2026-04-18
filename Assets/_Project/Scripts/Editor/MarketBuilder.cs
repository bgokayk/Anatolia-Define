#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Define.Shop;

namespace Define.EditorTools
{
    /// <summary>
    /// MarketZone: gercek bir dukkan binasi, raflar, kasa, tabela, tente, depo.
    /// Menu: Define > Scene > Build Market
    /// </summary>
    public static class MarketBuilder
    {
        private const string MatDir = "Assets/_Project/Materials";

        [MenuItem("Define/Scene/Build Market")]
        public static void Build()
        {
            var market = GameObject.Find("MarketZone");
            if (market == null)
            {
                EditorUtility.DisplayDialog("MarketZone yok",
                    "Once Define > Scene > Build Zoned Map calistir.", "Tamam");
                return;
            }

            // Eski detaylari temizle
            for (int i = market.transform.childCount - 1; i >= 0; i--)
            {
                var c = market.transform.GetChild(i);
                if (c.name.StartsWith("Stall_") || c.name.StartsWith("MarketDetail") || c.name.StartsWith("MD_"))
                    Object.DestroyImmediate(c.gameObject);
            }

            ZoneMaterialsBuilder.Build();

            BuildMainShopBuilding(market.transform);
            BuildShelves(market.transform);
            BuildCheckout(market.transform);
            BuildEntranceSign(market.transform);
            BuildTentArea(market.transform);
            BuildStorageArea(market.transform);
            BuildFloorDetails(market.transform);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[MarketBuilder] Gercek dukkan kuruldu.");
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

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

        static void BuildMainShopBuilding(Transform parent)
        {
            var root = new GameObject("MD_ShopBuilding");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, 0, 2);

            var wallMat = Load("M_CaravanWhite"); // #E8DCC4
            var woodMat = Load("M_Wood");
            var blueMat = Load("M_CaravanBlue");

            // Arka duvar (kapi icin bosluk tek parca simulasyon)
            Box(root.transform, "BackWall", new Vector3(0, 2f, 2f), new Vector3(6f, 4f, 0.2f), wallMat);
            // Yan duvarlar
            Box(root.transform, "LeftWall", new Vector3(-3f, 2f, 0), new Vector3(0.2f, 4f, 4f), wallMat);
            Box(root.transform, "RightWall", new Vector3(3f, 2f, 0), new Vector3(0.2f, 4f, 4f), wallMat);
            // On cephe acik: sadece 2 kose direk
            Box(root.transform, "FrontPillarL", new Vector3(-2.9f, 2f, -2f), new Vector3(0.3f, 4f, 0.3f), woodMat);
            Box(root.transform, "FrontPillarR", new Vector3(2.9f, 2f, -2f), new Vector3(0.3f, 4f, 0.3f), woodMat);
            Box(root.transform, "FrontBeam", new Vector3(0, 3.85f, -2f), new Vector3(6f, 0.3f, 0.3f), woodMat);

            // Cati (hafif egimli)
            Box(root.transform, "Roof", new Vector3(0, 4.2f, 0), new Vector3(6.5f, 0.3f, 4.5f), woodMat, new Vector3(5, 0, 0));
            Box(root.transform, "RoofRidge", new Vector3(0, 4.6f, -0.5f), new Vector3(6.3f, 0.2f, 0.3f), woodMat);

            // Arka kapi
            Box(root.transform, "BackDoor", new Vector3(0, 1.2f, 2.1f), new Vector3(1.2f, 2.4f, 0.1f), woodMat);

            // Yan pencereler
            Box(root.transform, "WindowL", new Vector3(-2.9f, 2.5f, 0.5f), new Vector3(0.05f, 0.8f, 1.2f), blueMat);
            Box(root.transform, "WindowR", new Vector3(2.9f, 2.5f, 0.5f), new Vector3(0.05f, 0.8f, 1.2f), blueMat);
        }

        static void BuildShelves(Transform parent)
        {
            var root = new GameObject("MD_Shelves");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, 0, 2);

            var woodMat = Load("M_Wood");

            // U duzeni: sol duvar boyunca, sag duvar boyunca, arka duvara yakin
            Vector3[] shelfPositions = {
                new Vector3(-2.3f, 0, 0.5f),   // Sol 1
                new Vector3(-2.3f, 0, -0.5f),  // Sol 2
                new Vector3(2.3f, 0, 0.5f),    // Sag 1
                new Vector3(2.3f, 0, -0.5f),   // Sag 2
            };
            Vector3[] rotations = {
                new Vector3(0, 90, 0), new Vector3(0, 90, 0),
                new Vector3(0, -90, 0), new Vector3(0, -90, 0)
            };

            for (int s = 0; s < shelfPositions.Length; s++)
            {
                var shelf = new GameObject($"Shelf_{s}");
                shelf.transform.SetParent(root.transform, false);
                shelf.transform.localPosition = shelfPositions[s];
                shelf.transform.localRotation = Quaternion.Euler(rotations[s]);

                // Destekler
                for (int sp = -1; sp <= 1; sp += 2)
                {
                    Box(shelf.transform, $"Side_{sp}", new Vector3(sp * 0.9f, 0.75f, 0), new Vector3(0.12f, 1.5f, 0.5f), woodMat);
                }
                // 3 kat raf
                for (int tier = 0; tier < 3; tier++)
                {
                    Box(shelf.transform, $"Tier_{tier}", new Vector3(0, 0.3f + tier * 0.4f, 0), new Vector3(1.8f, 0.05f, 0.45f), woodMat);
                    // 5 slot her kat
                    for (int slot = 0; slot < 5; slot++)
                    {
                        var sGo = new GameObject($"Slot_{tier}_{slot}");
                        sGo.transform.SetParent(shelf.transform, false);
                        sGo.transform.localPosition = new Vector3(-0.7f + slot * 0.35f, 0.45f + tier * 0.4f, 0);
                        sGo.AddComponent<ShelfSlot>();
                    }
                }

                shelf.AddComponent<ShelfSystem>();
            }
        }

        static void BuildCheckout(Transform parent)
        {
            var root = new GameObject("MD_Checkout");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, 0, 0);

            var woodMat = Load("M_Wood");

            // L sekilli tezgah
            Box(root.transform, "Counter_H", new Vector3(0, 0.45f, 0), new Vector3(1.8f, 0.9f, 0.6f), woodMat);
            Box(root.transform, "Counter_V", new Vector3(-0.6f, 0.45f, 0.8f), new Vector3(0.6f, 0.9f, 1.2f), woodMat);

            // Kasa ekrani (siyah emissive)
            var registerMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            registerMat.color = new Color(0.05f, 0.05f, 0.05f);
            registerMat.EnableKeyword("_EMISSION");
            if (registerMat.HasProperty("_EmissionColor"))
                registerMat.SetColor("_EmissionColor", new Color(0.2f, 0.3f, 0.4f) * 0.8f);
            Box(root.transform, "Register", new Vector3(0.5f, 1.05f, 0.1f), new Vector3(0.5f, 0.3f, 0.15f), registerMat);

            // CashierSpawn marker
            var cs = new GameObject("CashierSpawn");
            cs.transform.SetParent(root.transform, false);
            cs.transform.localPosition = new Vector3(0, 0, 0.9f);

            // CheckoutStation component
            root.AddComponent<CheckoutStation>();
        }

        static void BuildEntranceSign(Transform parent)
        {
            var root = new GameObject("MD_EntranceSign");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, 0, -11);

            var woodMat = Load("M_Wood");

            // 2 direk (Cylinder)
            for (int i = -1; i <= 1; i += 2)
            {
                var pole = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
                pole.name = $"Pole_{i}";
                pole.transform.SetParent(root.transform, false);
                pole.transform.localPosition = new Vector3(i * 2.5f, 1.5f, 0);
                pole.transform.localScale = new Vector3(0.15f, 1.5f, 0.15f);
                if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Plaka
            Box(root.transform, "Board", new Vector3(0, 3.2f, 0), new Vector3(5.5f, 0.8f, 0.15f), woodMat);

            // Text
            var tGo = new GameObject("Text");
            tGo.transform.SetParent(root.transform, false);
            tGo.transform.localPosition = new Vector3(0, 3.2f, -0.08f);
            tGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var tmp = tGo.AddComponent<TextMeshPro>();
            tmp.text = "ÇATALHÖYÜK KAZI ALANI";
            tmp.fontSize = 2.2f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.94f, 0.85f);
            tmp.fontStyle = FontStyles.Bold;
            var rt = tmp.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = new Vector2(28f, 5f);
        }

        static void BuildTentArea(Transform parent)
        {
            var root = new GameObject("MD_TentArea");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-6, 0, -4);

            var woodMat = Load("M_Wood");
            var tentMat = Load("M_Tent");

            for (int t = 0; t < 2; t++)
            {
                var tent = new GameObject($"Tent_{t}");
                tent.transform.SetParent(root.transform, false);
                tent.transform.localPosition = new Vector3(t * 4f - 2f, 0, 0);

                for (int px = -1; px <= 1; px += 2)
                    for (int pz = -1; pz <= 1; pz += 2)
                        Box(tent.transform, "Pole", new Vector3(px * 1.3f, 1.3f, pz * 1.3f), new Vector3(0.1f, 2.6f, 0.1f), woodMat);

                var canvas = GameObject.CreatePrimitive(PrimitiveType.Plane);
                canvas.name = "Canvas";
                canvas.transform.SetParent(tent.transform, false);
                canvas.transform.localPosition = new Vector3(0, 2.7f, 0);
                canvas.transform.localScale = new Vector3(0.3f, 1f, 0.3f);
                if (tentMat != null) canvas.GetComponent<Renderer>().sharedMaterial = tentMat;
            }

            // 2 masa + 4 sandalye
            for (int m = 0; m < 2; m++)
            {
                Box(root.transform, $"Table_{m}", new Vector3(m * 3f - 1.5f, 0.45f, 2.5f), new Vector3(1.4f, 0.9f, 0.9f), woodMat);
                for (int cc = -1; cc <= 1; cc += 2)
                {
                    Box(root.transform, $"Chair_{m}_{cc}", new Vector3(m * 3f - 1.5f + cc * 0.8f, 0.35f, 2.5f), new Vector3(0.5f, 0.7f, 0.5f), woodMat);
                }
                // TouristSitSpawn
                var ts = new GameObject($"TouristSitSpawn_{m}");
                ts.transform.SetParent(root.transform, false);
                ts.transform.localPosition = new Vector3(m * 3f - 1.5f, 0.5f, 2.5f);
            }
            // 3. turist spawn
            var ts3 = new GameObject("TouristSitSpawn_2");
            ts3.transform.SetParent(root.transform, false);
            ts3.transform.localPosition = new Vector3(0, 0.5f, 3.5f);
        }

        static void BuildStorageArea(Transform parent)
        {
            var root = new GameObject("MD_Storage");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-6, 0, 6);

            var woodMat = Load("M_Wood");
            Box(root.transform, "Door", new Vector3(0, 1.25f, 0), new Vector3(1.5f, 2.5f, 0.15f), woodMat);

            var tGo = new GameObject("Label");
            tGo.transform.SetParent(root.transform, false);
            tGo.transform.localPosition = new Vector3(0, 2.8f, -0.1f);
            tGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var tmp = tGo.AddComponent<TextMeshPro>();
            tmp.text = "DEPO";
            tmp.fontSize = 1.2f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.85f, 0.7f);
            tmp.fontStyle = FontStyles.Bold;

            // 6 karton kutu yigini
            var cardboardMat = new Material(Shader.Find("Universal Render Pipeline/Lit"));
            cardboardMat.color = new Color(0.79f, 0.66f, 0.45f);
            for (int i = 0; i < 6; i++)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = $"Box_{i}";
                box.transform.SetParent(root.transform, false);
                int col = i % 3;
                int row = i / 3;
                box.transform.localPosition = new Vector3(1.5f + col * 0.65f, 0.3f + row * 0.6f, 0.3f);
                box.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
                box.transform.localRotation = Quaternion.Euler(0, Random.Range(-10f, 10f), 0);
                box.GetComponent<Renderer>().sharedMaterial = cardboardMat;
            }
        }

        static void BuildFloorDetails(Transform parent)
        {
            var root = new GameObject("MD_FloorDetails");
            root.transform.SetParent(parent, false);

            var rockMat = Load("M_Rock");

            // 5 kucuk tas
            for (int i = 0; i < 5; i++)
            {
                var stone = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                stone.name = $"Stone_{i}";
                stone.transform.SetParent(root.transform, false);
                float a = i * 72f * Mathf.Deg2Rad;
                stone.transform.localPosition = new Vector3(Mathf.Cos(a) * 9f, 0.1f, Mathf.Sin(a) * 9f);
                stone.transform.localScale = new Vector3(0.4f, 0.25f, 0.4f);
                if (rockMat != null) stone.GetComponent<Renderer>().sharedMaterial = rockMat;
                var col = stone.GetComponent<Collider>();
                if (col != null) Object.DestroyImmediate(col);
            }
        }
    }
}
#endif
