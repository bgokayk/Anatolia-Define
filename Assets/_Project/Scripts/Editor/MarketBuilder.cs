#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using TMPro;
using Define.Shop;
using Define.Core.Data;

namespace Define.EditorTools
{
    /// <summary>
    /// MarketZone icine detayli dukkan kurulumu:
    /// giris tabelasi, L-kasa tezgahi, 6 raf (her biri 3 kat x 4-6 slot),
    /// tente + masa sandalye, depo kapisi + karton kutu yigini.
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
                EditorUtility.DisplayDialog("Market Zone yok",
                    "Once Define > Scene > Build Zoned Map calistir.", "Tamam");
                return;
            }

            // Eski bilesenleri temizle (placeholder tezgahlari)
            for (int i = market.transform.childCount - 1; i >= 0; i--)
            {
                var c = market.transform.GetChild(i);
                if (c.name.StartsWith("Stall_") || c.name.StartsWith("MarketDetail"))
                    Object.DestroyImmediate(c.gameObject);
            }

            ZoneMaterialsBuilder.Build();

            BuildEntranceSign(market.transform);
            BuildCheckoutCounter(market.transform);
            BuildShelves(market.transform);
            BuildTentArea(market.transform);
            BuildStorageDoor(market.transform);

            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());
            Debug.Log("[MarketBuilder] Market detaylandirildi.");
        }

        static Material Load(string name) => AssetDatabase.LoadAssetAtPath<Material>($"{MatDir}/{name}.mat");

        static void BuildEntranceSign(Transform parent)
        {
            var root = new GameObject("MarketDetail_Entrance");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(0, 0, -11);

            var woodMat = Load("M_Wood");

            // 2 direk
            for (int i = -1; i <= 1; i += 2)
            {
                var post = GameObject.CreatePrimitive(PrimitiveType.Cube);
                post.name = $"Post_{i}";
                post.transform.SetParent(root.transform, false);
                post.transform.localPosition = new Vector3(i * 2.5f, 1.8f, 0);
                post.transform.localScale = new Vector3(0.25f, 3.6f, 0.25f);
                if (woodMat != null) post.GetComponent<Renderer>().sharedMaterial = woodMat;
            }

            // Tabela paneli
            var sign = GameObject.CreatePrimitive(PrimitiveType.Cube);
            sign.name = "SignBoard";
            sign.transform.SetParent(root.transform, false);
            sign.transform.localPosition = new Vector3(0, 3.2f, 0);
            sign.transform.localScale = new Vector3(5.5f, 0.8f, 0.15f);
            if (woodMat != null) sign.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Text Mesh (world space TMP)
            var textGo = new GameObject("SignText");
            textGo.transform.SetParent(sign.transform, false);
            textGo.transform.localPosition = new Vector3(0, 0, -0.55f);
            textGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            textGo.transform.localScale = new Vector3(0.2f, 1f, 1f);
            var tmp = textGo.AddComponent<TextMeshPro>();
            tmp.text = "ÇATALHÖYÜK KAZI ALANI";
            tmp.fontSize = 2.2f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(1f, 0.94f, 0.85f);
            tmp.fontStyle = FontStyles.Bold;
            var rt = tmp.GetComponent<RectTransform>();
            if (rt != null) rt.sizeDelta = new Vector2(26, 4);
        }

        static void BuildCheckoutCounter(Transform parent)
        {
            var root = new GameObject("MarketDetail_Checkout");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-6, 0, 6);

            var woodMat = Load("M_Wood");
            var whiteMat = Load("M_CaravanWhite");

            // L sekilli tezgah — 2 cube
            var c1 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c1.name = "Counter_A";
            c1.transform.SetParent(root.transform, false);
            c1.transform.localPosition = new Vector3(0, 0.5f, 0);
            c1.transform.localScale = new Vector3(4, 1, 1);
            if (woodMat != null) c1.GetComponent<Renderer>().sharedMaterial = woodMat;

            var c2 = GameObject.CreatePrimitive(PrimitiveType.Cube);
            c2.name = "Counter_B";
            c2.transform.SetParent(root.transform, false);
            c2.transform.localPosition = new Vector3(-2, 0.5f, -1.5f);
            c2.transform.localScale = new Vector3(1, 1, 3);
            if (woodMat != null) c2.GetComponent<Renderer>().sharedMaterial = woodMat;

            // Kasa monitor + klavye
            var monitor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            monitor.name = "Register_Monitor";
            monitor.transform.SetParent(root.transform, false);
            monitor.transform.localPosition = new Vector3(0.8f, 1.4f, 0.2f);
            monitor.transform.localScale = new Vector3(0.6f, 0.5f, 0.08f);
            if (whiteMat != null) monitor.GetComponent<Renderer>().sharedMaterial = whiteMat;

            // Kasiyer spawn marker
            var cs = new GameObject("CashierSpawn");
            cs.transform.SetParent(root.transform, false);
            cs.transform.localPosition = new Vector3(0, 0, -1.5f);

            // CheckoutStation component
            var station = root.AddComponent<CheckoutStation>();
        }

        static void BuildShelves(Transform parent)
        {
            var root = new GameObject("MarketDetail_Shelves");
            root.transform.SetParent(parent, false);

            var woodMat = Load("M_Wood");
            int shelfCount = 6;

            for (int i = 0; i < shelfCount; i++)
            {
                var shelf = new GameObject($"Shelf_{i}");
                shelf.transform.SetParent(root.transform, false);

                float angle = ((float)i / shelfCount) * Mathf.PI * 2f;
                float r = 7f;
                shelf.transform.localPosition = new Vector3(Mathf.Cos(angle) * r, 0, Mathf.Sin(angle) * r);
                shelf.transform.localRotation = Quaternion.LookRotation(-shelf.transform.localPosition, Vector3.up);

                // 3 kat
                for (int tier = 0; tier < 3; tier++)
                {
                    var board = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    board.name = $"Board_{tier}";
                    board.transform.SetParent(shelf.transform, false);
                    board.transform.localPosition = new Vector3(0, 0.4f + tier * 0.6f, 0);
                    board.transform.localScale = new Vector3(2.4f, 0.05f, 0.7f);
                    if (woodMat != null) board.GetComponent<Renderer>().sharedMaterial = woodMat;

                    // 5 slot (her kat)
                    for (int s = 0; s < 5; s++)
                    {
                        var slot = new GameObject($"Slot_{tier}_{s}");
                        slot.transform.SetParent(shelf.transform, false);
                        slot.transform.localPosition = new Vector3(-1f + s * 0.5f, 0.55f + tier * 0.6f, 0);
                        var ss = slot.AddComponent<ShelfSlot>();
                    }
                }

                // Yanindaki destek direkleri
                for (int s = -1; s <= 1; s += 2)
                {
                    var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
                    pole.name = $"Pole_{s}";
                    pole.transform.SetParent(shelf.transform, false);
                    pole.transform.localPosition = new Vector3(s * 1.2f, 1.05f, 0);
                    pole.transform.localScale = new Vector3(0.12f, 2.1f, 0.6f);
                    if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;
                }

                // ShelfSystem component
                var system = shelf.AddComponent<ShelfSystem>();
            }
        }

        static void BuildTentArea(Transform parent)
        {
            var root = new GameObject("MarketDetail_TentArea");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-5, 0, -4);

            var woodMat = Load("M_Wood");
            var tentMat = Load("M_Tent");

            // 2 tente
            for (int t = 0; t < 2; t++)
            {
                var tent = new GameObject($"Tent_{t}");
                tent.transform.SetParent(root.transform, false);
                tent.transform.localPosition = new Vector3(t * 4f - 2f, 0, 0);

                // 4 direk
                for (int px = -1; px <= 1; px += 2)
                    for (int pz = -1; pz <= 1; pz += 2)
                    {
                        var pole = GameObject.CreatePrimitive(PrimitiveType.Cube);
                        pole.name = "Pole";
                        pole.transform.SetParent(tent.transform, false);
                        pole.transform.localPosition = new Vector3(px * 1.2f, 1.2f, pz * 1.2f);
                        pole.transform.localScale = new Vector3(0.1f, 2.4f, 0.1f);
                        if (woodMat != null) pole.GetComponent<Renderer>().sharedMaterial = woodMat;
                    }

                // Cadir kumasi
                var roof = GameObject.CreatePrimitive(PrimitiveType.Plane);
                roof.name = "Canvas";
                roof.transform.SetParent(tent.transform, false);
                roof.transform.localPosition = new Vector3(0, 2.5f, 0);
                roof.transform.localScale = new Vector3(0.28f, 1f, 0.28f);
                if (tentMat != null) roof.GetComponent<Renderer>().sharedMaterial = tentMat;
            }

            // 3 masa
            for (int m = 0; m < 3; m++)
            {
                var table = GameObject.CreatePrimitive(PrimitiveType.Cube);
                table.name = $"Table_{m}";
                table.transform.SetParent(root.transform, false);
                table.transform.localPosition = new Vector3(m * 1.8f - 1.8f, 0.45f, 1.5f);
                table.transform.localScale = new Vector3(1f, 0.9f, 0.8f);
                if (woodMat != null) table.GetComponent<Renderer>().sharedMaterial = woodMat;
            }
        }

        static void BuildStorageDoor(Transform parent)
        {
            var root = new GameObject("MarketDetail_Storage");
            root.transform.SetParent(parent, false);
            root.transform.localPosition = new Vector3(-9, 0, 8);

            var woodMat = Load("M_Wood");

            var door = GameObject.CreatePrimitive(PrimitiveType.Cube);
            door.name = "StorageDoor";
            door.transform.SetParent(root.transform, false);
            door.transform.localPosition = new Vector3(0, 1f, 0);
            door.transform.localScale = new Vector3(1.6f, 2f, 0.12f);
            if (woodMat != null) door.GetComponent<Renderer>().sharedMaterial = woodMat;

            // DEPO tabela
            var labelGo = new GameObject("StorageLabel");
            labelGo.transform.SetParent(root.transform, false);
            labelGo.transform.localPosition = new Vector3(0, 2.3f, -0.08f);
            labelGo.transform.localRotation = Quaternion.Euler(0, 180, 0);
            var tmp = labelGo.AddComponent<TextMeshPro>();
            tmp.text = "DEPO";
            tmp.fontSize = 1.5f;
            tmp.alignment = TextAlignmentOptions.Center;
            tmp.color = new Color(0.95f, 0.85f, 0.7f);
            tmp.fontStyle = FontStyles.Bold;

            // 4 karton kutu
            for (int i = 0; i < 4; i++)
            {
                var box = GameObject.CreatePrimitive(PrimitiveType.Cube);
                box.name = $"Box_{i}";
                box.transform.SetParent(root.transform, false);
                box.transform.localPosition = new Vector3(-1.5f + i * 0.3f, 0.3f + (i % 2) * 0.6f, 1.2f);
                box.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);
                var rend = box.GetComponent<Renderer>();
                if (rend != null)
                {
                    var mat = new Material(rend.sharedMaterial);
                    mat.color = new Color(0.72f, 0.55f, 0.38f); // karton rengi
                    rend.material = mat;
                }
            }
        }
    }
}
#endif
