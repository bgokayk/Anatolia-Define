using System.Collections.Generic;
using UnityEngine;

namespace Define.Mining
{
    /// <summary>
    /// Tum voxel terrain'i yonetir. 20x20x15 blok grid = 6000 blok, 5x5x5 chunk sistemi = 48 chunk.
    /// Katmanli yapi: derinlige gore blok tipi degisir.
    /// </summary>
    public class VoxelTerrain : MonoBehaviour
    {
        public static VoxelTerrain Instance { get; private set; }

        [Header("Grid")]
        [SerializeField] private Vector3Int gridSize = new Vector3Int(20, 15, 20);   // x=width, y=depth, z=length
        [SerializeField] private Vector3Int chunkSize = new Vector3Int(5, 5, 5);
        [SerializeField] private float blockSize = 1f;

        [Header("Layer Materials")]
        [SerializeField] private Material mSurface;
        [SerializeField] private Material mUpperMudbrick;
        [SerializeField] private Material mLowerMudbrick;
        [SerializeField] private Material mAncientStone;

        [Header("Generation")]
        [SerializeField] private bool generateOnStart = true;

        [Header("Colors (fallback)")]
        [SerializeField] private Color colorSurface = new Color(0.788f, 0.659f, 0.471f);      // #C9A878
        [SerializeField] private Color colorUpperMud = new Color(0.690f, 0.471f, 0.282f);     // #B07848
        [SerializeField] private Color colorLowerMud = new Color(0.545f, 0.290f, 0.169f);     // #8B4A2B
        [SerializeField] private Color colorAncient = new Color(0.361f, 0.227f, 0.118f);      // #5C3A1E

        private readonly Dictionary<Vector3Int, VoxelBlock> blockGrid = new Dictionary<Vector3Int, VoxelBlock>();
        private readonly Dictionary<Vector3Int, VoxelChunk> chunks = new Dictionary<Vector3Int, VoxelChunk>();

        public Vector3Int GridSize => gridSize;
        public int TotalBlocks => blockGrid.Count;

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        void Start()
        {
            if (generateOnStart) Generate();
        }

        public void Generate()
        {
            Clear();

            // Chunk sayisi = gridSize / chunkSize, yukari yuvarla
            Vector3Int chunkCount = new Vector3Int(
                Mathf.CeilToInt((float)gridSize.x / chunkSize.x),
                Mathf.CeilToInt((float)gridSize.y / chunkSize.y),
                Mathf.CeilToInt((float)gridSize.z / chunkSize.z));

            // Chunks olustur
            for (int cx = 0; cx < chunkCount.x; cx++)
                for (int cy = 0; cy < chunkCount.y; cy++)
                    for (int cz = 0; cz < chunkCount.z; cz++)
                    {
                        var cc = new Vector3Int(cx, cy, cz);
                        var chunkGo = new GameObject($"Chunk_{cx}_{cy}_{cz}");
                        chunkGo.transform.SetParent(transform, false);
                        chunkGo.transform.localPosition = Vector3.zero;
                        var chunk = chunkGo.AddComponent<VoxelChunk>();
                        chunk.chunkCoord = cc;
                        chunk.chunkSize = chunkSize;
                        chunk.ownerTerrain = this;
                        chunks[cc] = chunk;
                    }

            // Blocks olustur (y=0 yuzey, negatif y asagi dogru derinlik)
            for (int x = 0; x < gridSize.x; x++)
                for (int z = 0; z < gridSize.z; z++)
                    for (int d = 0; d < gridSize.y; d++)
                    {
                        int y = -d;    // 0, -1, -2, ... -14
                        SpawnBlock(new Vector3Int(x, y, z));
                    }

            // Initial culling
            foreach (var ch in chunks.Values) ch.UpdateCullingInitial();

            Debug.Log($"[VoxelTerrain] Uretildi: {blockGrid.Count} blok, {chunks.Count} chunk");
        }

        private void SpawnBlock(Vector3Int gridPos)
        {
            var layer = GetLayerForDepth(gridPos.y);
            int hp = GetHpForLayer(layer);
            Color color = GetColorForLayer(layer);
            Material mat = GetMaterialForLayer(layer);

            var chunkCoord = WorldToChunkCoord(gridPos);
            chunks.TryGetValue(chunkCoord, out var chunk);
            if (chunk == null) return;

            var go = GameObject.CreatePrimitive(PrimitiveType.Cube);
            go.name = $"Block_{gridPos.x}_{gridPos.y}_{gridPos.z}";
            go.transform.SetParent(chunk.transform, false);
            go.transform.localPosition = new Vector3(gridPos.x * blockSize, gridPos.y * blockSize, gridPos.z * blockSize);

            var block = go.AddComponent<VoxelBlock>();
            block.Initialize(layer, hp, color, mat, gridPos, chunk);
            blockGrid[gridPos] = block;
            chunk.AddBlock(gridPos, block);

            // GPU Instancing: material zaten enableInstancing ile gelsin (material asset'inde)
        }

        public static BlockLayer GetLayerForDepth(int y)
        {
            // y=0 en yuzey, y=-14 en derin
            int depth = -y; // 0..14
            if (depth <= 1) return BlockLayer.Surface;       // 0..-1 yuzey (2 birim)
            if (depth <= 4) return BlockLayer.UpperMudbrick; // -2..-4 ust kerpic (3 birim)
            if (depth <= 8) return BlockLayer.LowerMudbrick; // -5..-8 alt kerpic (4 birim)
            return BlockLayer.AncientStone;                  // -9..-14 kadim (6 birim)
        }

        public static int GetHpForLayer(BlockLayer l)
        {
            switch (l)
            {
                case BlockLayer.Surface: return 1;
                case BlockLayer.UpperMudbrick: return 2;
                case BlockLayer.LowerMudbrick: return 3;
                case BlockLayer.AncientStone: return 5;
            }
            return 1;
        }

        private Color GetColorForLayer(BlockLayer l)
        {
            switch (l)
            {
                case BlockLayer.Surface: return colorSurface;
                case BlockLayer.UpperMudbrick: return colorUpperMud;
                case BlockLayer.LowerMudbrick: return colorLowerMud;
                case BlockLayer.AncientStone: return colorAncient;
            }
            return Color.white;
        }

        private Material GetMaterialForLayer(BlockLayer l)
        {
            switch (l)
            {
                case BlockLayer.Surface: return mSurface;
                case BlockLayer.UpperMudbrick: return mUpperMudbrick;
                case BlockLayer.LowerMudbrick: return mLowerMudbrick;
                case BlockLayer.AncientStone: return mAncientStone;
            }
            return null;
        }

        public VoxelBlock GetBlockGlobal(Vector3Int gridPos)
        {
            blockGrid.TryGetValue(gridPos, out var b);
            return b;
        }

        private Vector3Int WorldToChunkCoord(Vector3Int gridPos)
        {
            // y negatif oldugundan ceiling/floor dikkat
            int cx = Mathf.FloorToInt((float)gridPos.x / chunkSize.x);
            int cy = Mathf.FloorToInt((float)-gridPos.y / chunkSize.y);
            int cz = Mathf.FloorToInt((float)gridPos.z / chunkSize.z);
            return new Vector3Int(cx, cy, cz);
        }

        public void Clear()
        {
            foreach (var ch in chunks.Values)
            {
                if (ch != null) Destroy(ch.gameObject);
            }
            chunks.Clear();
            blockGrid.Clear();
        }
    }
}
