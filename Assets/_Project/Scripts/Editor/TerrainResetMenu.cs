#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Define.EditorTools
{
    public static class TerrainResetMenu
    {
        [MenuItem("Define/Scene/Reset Deformable Terrain")]
        public static void Reset()
        {
            var go = GameObject.Find("DeformableTerrain");
            if (go == null)
            {
                EditorUtility.DisplayDialog("Yok", "DeformableTerrain sahnede yok.", "Tamam");
                return;
            }

            var t = go.GetComponent<Terrain>();
            var tc = go.GetComponent<TerrainCollider>();
            if (t == null || t.terrainData == null) return;

            var td = t.terrainData;
            td.size = new Vector3(30, 250, 30);

            int hr = td.heightmapResolution;
            float[,] h = new float[hr, hr];
            for (int i = 0; i < hr; i++)
                for (int j = 0; j < hr; j++)
                    h[i, j] = 1f;     // TEPE yuzey
            td.SetHeights(0, 0, h);

            // Alphamap'i de yenile
            int ar = td.alphamapResolution;
            int layerCount = td.terrainLayers != null ? td.terrainLayers.Length : 1;
            float[,,] a = new float[ar, ar, Mathf.Max(1, layerCount)];
            for (int i = 0; i < ar; i++)
                for (int j = 0; j < ar; j++)
                    a[i, j, 0] = 1f;
            if (layerCount > 0)
                td.SetAlphamaps(0, 0, a);

            // Terrain collider tekrar bagla
            if (tc != null)
            {
                tc.terrainData = null;
                tc.terrainData = td;
            }

            // Terrain pos duzelt: yuzey y=0.05 icin pos.y = 0.05 - size.y * 1.0 = -249.95
            go.transform.position = new Vector3(-35f, -249.95f, -15f);

            EditorUtility.SetDirty(td);
            AssetDatabase.SaveAssets();
            EditorSceneManager.MarkSceneDirty(EditorSceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(EditorSceneManager.GetActiveScene());

            EditorUtility.DisplayDialog("Tamam",
                "Terrain sifirlandi.\n- size: 30x250x30\n- heights: 1.0 (flat tepe)\n- pos.y: -249.95\n- yuzey y: 0.05\n- max kazma: 250m", "Tamam");
        }
    }
}
#endif
