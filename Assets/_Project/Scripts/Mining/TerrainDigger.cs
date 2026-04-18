using System.Collections.Generic;
using UnityEngine;

namespace Define.Mining
{
    /// <summary>
    /// Unity Terrain heightmap'i ile gercek kazma deformasyonu.
    /// ToolManager OnBlockHit event'i yerine kendi raycast'iyle calisir (Terrain ile VoxelBlock ayri sistemler).
    /// Gaussian brush ile merkez noktasi ve cevresini asagi cekiyor.
    /// </summary>
    [RequireComponent(typeof(Terrain))]
    public class TerrainDigger : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Terrain terrain;

        [Header("Dig Brush")]
        [SerializeField] private float brushRadius = 2f;          // world units
        [SerializeField] private float digDepthPerHit = 0.3f;     // heightmap unit (0..1)
        [SerializeField] private float maxDigDepth = 0.95f;       // normalized heightmap, 0=en derin, 1=yuzey

        [Header("Init")]
        [SerializeField] private bool flattenOnStart = true;
        [SerializeField] private float initialHeight = 1f;         // 1 = yuzey tam yukarida (kazilacak zemin)
        [SerializeField] private float forcedSizeY = 3f;           // m, tam derinlik

        [Header("Layer painting")]
        [SerializeField] private bool paintLayersOnDig = true;
        [SerializeField] private int digLayerIndex = 1;     // kazılan zemin layer
        [SerializeField] private int deepLayerIndex = 2;    // çok derin layer

        [Header("Buried Artifacts")]
        [SerializeField] private List<BuriedArtifactPoint> buriedPoints = new List<BuriedArtifactPoint>();

        private TerrainData terrainData;
        private int hmRes;
        private int alphaRes;
        private Vector3 terrainSize;
        private Vector3 terrainWorldOrigin;
        private float baseHeight;

        void Awake()
        {
            if (terrain == null) terrain = GetComponent<Terrain>();
            if (terrain == null || terrain.terrainData == null) return;
            terrainData = terrain.terrainData;
            hmRes = terrainData.heightmapResolution;
            alphaRes = terrainData.alphamapResolution;
            terrainSize = terrainData.size;
            terrainWorldOrigin = terrain.transform.position;
            baseHeight = initialHeight;
        }

        void Start()
        {
            if (flattenOnStart && terrainData != null)
            {
                terrainData.size = new Vector3(terrainSize.x, forcedSizeY, terrainSize.z);
                terrainSize = terrainData.size;

                int hr = hmRes;
                float[,] flat = new float[hr, hr];
                for (int i = 0; i < hr; i++)
                    for (int j = 0; j < hr; j++)
                        flat[i, j] = initialHeight;
                terrainData.SetHeights(0, 0, flat);
            }
        }

        /// <summary>World pozisyonundan brush uygula. Returns: kaz edilen hacim (m^3 yaklasik).</summary>
        public float DigAtWorld(Vector3 worldPoint)
        {
            if (terrainData == null) return 0f;

            // Convert world pos to heightmap coords
            Vector3 local = worldPoint - terrainWorldOrigin;
            float u = local.x / terrainSize.x;
            float v = local.z / terrainSize.z;
            if (u < 0f || u > 1f || v < 0f || v > 1f) return 0f;

            int cx = Mathf.RoundToInt(u * (hmRes - 1));
            int cz = Mathf.RoundToInt(v * (hmRes - 1));

            float brushUvRadius = brushRadius / Mathf.Max(terrainSize.x, terrainSize.z);
            int brushHmRadius = Mathf.Max(1, Mathf.RoundToInt(brushUvRadius * (hmRes - 1)));

            int x0 = Mathf.Clamp(cx - brushHmRadius, 0, hmRes - 1);
            int z0 = Mathf.Clamp(cz - brushHmRadius, 0, hmRes - 1);
            int w = Mathf.Clamp(brushHmRadius * 2 + 1, 1, hmRes - x0);
            int h = Mathf.Clamp(brushHmRadius * 2 + 1, 1, hmRes - z0);

            float[,] heights = terrainData.GetHeights(x0, z0, w, h);
            float totalDugNormalized = 0f;
            for (int iz = 0; iz < h; iz++)
            {
                for (int ix = 0; ix < w; ix++)
                {
                    int hx = x0 + ix - cx;
                    int hz = z0 + iz - cz;
                    float distN = Mathf.Sqrt(hx * hx + hz * hz) / Mathf.Max(0.001f, brushHmRadius);
                    if (distN > 1f) continue;
                    float falloff = Mathf.Exp(-distN * distN * 3f); // Gaussian
                    float delta = digDepthPerHit * falloff;
                    float newY = heights[iz, ix] - delta / Mathf.Max(0.001f, terrainSize.y); // normalize
                    float minHeight = Mathf.Max(0f, initialHeight - maxDigDepth);
                    if (newY < minHeight) newY = minHeight;
                    float actual = heights[iz, ix] - newY;
                    heights[iz, ix] = newY;
                    totalDugNormalized += actual;
                }
            }
            terrainData.SetHeights(x0, z0, heights);

            if (paintLayersOnDig) PaintLayers(cx, cz, brushHmRadius);

            CheckBuriedRevealed(worldPoint);

            return totalDugNormalized * terrainSize.y * (brushRadius * brushRadius * 0.5f);
        }

        void PaintLayers(int cx, int cz, int brushHmRadius)
        {
            if (terrainData.terrainLayers == null || terrainData.terrainLayers.Length < 2) return;

            // Heightmap coords -> alphamap coords
            float ratio = (float)alphaRes / hmRes;
            int acx = Mathf.RoundToInt(cx * ratio);
            int acz = Mathf.RoundToInt(cz * ratio);
            int abr = Mathf.Max(1, Mathf.RoundToInt(brushHmRadius * ratio));

            int ax0 = Mathf.Clamp(acx - abr, 0, alphaRes - 1);
            int az0 = Mathf.Clamp(acz - abr, 0, alphaRes - 1);
            int aw = Mathf.Clamp(abr * 2 + 1, 1, alphaRes - ax0);
            int ah = Mathf.Clamp(abr * 2 + 1, 1, alphaRes - az0);

            int layerCount = terrainData.terrainLayers.Length;
            var alphas = terrainData.GetAlphamaps(ax0, az0, aw, ah);

            for (int iz = 0; iz < ah; iz++)
                for (int ix = 0; ix < aw; ix++)
                {
                    int hx = ax0 + ix - acx;
                    int hz = az0 + iz - acz;
                    float distN = Mathf.Sqrt(hx * hx + hz * hz) / Mathf.Max(0.001f, abr);
                    if (distN > 1f) continue;
                    float weight = Mathf.Clamp01(1f - distN);
                    // Tum layer'i sifirla, dig layer'ini artir
                    for (int l = 0; l < layerCount; l++)
                    {
                        float cur = alphas[iz, ix, l];
                        if (l == digLayerIndex) alphas[iz, ix, l] = Mathf.Max(cur, weight);
                        else if (l == deepLayerIndex) alphas[iz, ix, l] = Mathf.Min(cur, 1f - weight * 0.5f);
                        else alphas[iz, ix, l] = cur * (1f - weight);
                    }
                    // Normalize
                    float sum = 0f;
                    for (int l = 0; l < layerCount; l++) sum += alphas[iz, ix, l];
                    if (sum > 0.0001f)
                        for (int l = 0; l < layerCount; l++) alphas[iz, ix, l] /= sum;
                }
            terrainData.SetAlphamaps(ax0, az0, alphas);
        }

        void CheckBuriedRevealed(Vector3 worldPoint)
        {
            foreach (var bp in buriedPoints)
            {
                if (bp == null || bp.revealed || bp.artifact == null) continue;
                float dist = Vector2.Distance(new Vector2(worldPoint.x, worldPoint.z),
                    new Vector2(bp.worldPosition.x, bp.worldPosition.z));
                if (dist > brushRadius + 1f) continue;

                // O noktadaki mevcut terrain yuksekligi
                float y = terrain.SampleHeight(bp.worldPosition);
                if (y <= bp.buriedDepth)
                {
                    bp.revealed = true;
                    LootSpawner.Instance?.SpawnPickup(new Vector3(bp.worldPosition.x, y + 0.3f, bp.worldPosition.z), bp.artifact);
                }
            }
        }

        /// <summary>Disaridan (ToolManager) cagirilir: hit point -> dig brush.</summary>
        public void HandleExternalHit(RaycastHit hit)
        {
            DigAtWorld(hit.point);
        }

        public void SetBuriedPoints(List<BuriedArtifactPoint> points)
        {
            buriedPoints = points;
        }
    }
}
