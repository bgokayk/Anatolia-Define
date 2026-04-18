using System.Collections.Generic;
using UnityEngine;

namespace Define.Mining
{
    /// <summary>
    /// 5x5x5 = 125 blok tutan chunk. Komsuluk culling ile performans optimizasyonu.
    /// VoxelTerrain tarafindan olusturulur.
    /// </summary>
    public class VoxelChunk : MonoBehaviour
    {
        public Vector3Int chunkCoord;        // Terrain'deki chunk koordinati (0,0,0) (1,0,0) vb.
        public Vector3Int chunkSize = new Vector3Int(5, 5, 5);
        public VoxelTerrain ownerTerrain;

        private readonly Dictionary<Vector3Int, VoxelBlock> blocks = new Dictionary<Vector3Int, VoxelBlock>();

        public int BlockCount => blocks.Count;

        public void AddBlock(Vector3Int localPos, VoxelBlock block)
        {
            if (block == null) return;
            if (blocks.ContainsKey(localPos))
            {
                Destroy(blocks[localPos].gameObject);
            }
            blocks[localPos] = block;
        }

        public VoxelBlock GetBlock(Vector3Int localPos)
        {
            blocks.TryGetValue(localPos, out var b);
            return b;
        }

        public bool HasBlock(Vector3Int localPos) => blocks.ContainsKey(localPos);

        /// <summary>Bloklar spawn edildikten sonra tek seferde culling yap.</summary>
        public void UpdateCullingInitial()
        {
            foreach (var kvp in blocks)
            {
                UpdateBlockVisibility(kvp.Value);
            }
        }

        /// <summary>Bu blokun tum komsulari dolu mu? Dolu ise bloku gizle (ic kisim, gorunmez).</summary>
        public void UpdateBlockVisibility(VoxelBlock block)
        {
            if (block == null || ownerTerrain == null) return;
            bool exposed = IsExposed(block.gridPosition);
            var rend = block.GetComponent<MeshRenderer>();
            if (rend != null) rend.enabled = exposed;
            var col = block.GetComponent<Collider>();
            if (col != null) col.enabled = exposed;
        }

        private bool IsExposed(Vector3Int gridPos)
        {
            // 6 yonde en az bir komsu bos ise gorunur
            Vector3Int[] dirs = {
                Vector3Int.up, Vector3Int.down,
                Vector3Int.left, Vector3Int.right,
                Vector3Int.forward, Vector3Int.back
            };
            foreach (var d in dirs)
            {
                var neighbor = ownerTerrain.GetBlockGlobal(gridPos + d);
                if (neighbor == null) return true;
            }
            return false;
        }

        /// <summary>Blok kirildiginda cagirilir. Komsularin gorunurlugunu guncelle.</summary>
        public void OnBlockBroken(VoxelBlock block)
        {
            if (block == null) return;
            blocks.Remove(block.gridPosition);

            // 6 komsunun gorunurlugunu yeniden degerlendir
            Vector3Int[] dirs = {
                Vector3Int.up, Vector3Int.down,
                Vector3Int.left, Vector3Int.right,
                Vector3Int.forward, Vector3Int.back
            };
            foreach (var d in dirs)
            {
                var neighbor = ownerTerrain?.GetBlockGlobal(block.gridPosition + d);
                if (neighbor != null && neighbor.ownerChunk != null)
                    neighbor.ownerChunk.UpdateBlockVisibility(neighbor);
            }
        }
    }
}
