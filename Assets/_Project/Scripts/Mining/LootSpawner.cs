using System.Collections.Generic;
using UnityEngine;
using Define.Core.Data;

namespace Define.Mining
{
    /// <summary>
    /// Katmana gore drop table. Block kirildigi zaman cagirir: SpawnForLayer(pos, layer).
    /// </summary>
    public class LootSpawner : MonoBehaviour
    {
        public static LootSpawner Instance { get; private set; }

        [System.Serializable]
        public class LayerLoot
        {
            public BlockLayer layer;
            [Range(0f, 1f)] public float dropChance = 0.3f;
            public List<ArtifactData> possibleArtifacts = new List<ArtifactData>();
        }

        [Header("Loot Tables")]
        [SerializeField] private List<LayerLoot> tables = new List<LayerLoot>();

        [Header("Pickup Prefab")]
        [SerializeField] private GameObject lootPickupPrefab;   // Opsiyonel. Yoksa runtime cube

        void Awake()
        {
            if (Instance != null && Instance != this) { Destroy(gameObject); return; }
            Instance = this;
        }

        public void SpawnForLayer(Vector3 position, BlockLayer layer)
        {
            var table = GetTable(layer);
            if (table == null) return;
            if (Random.value > table.dropChance) return;
            if (table.possibleArtifacts == null || table.possibleArtifacts.Count == 0) return;

            var artifact = WeightedPick(table.possibleArtifacts);
            if (artifact == null) return;

            SpawnPickup(position, artifact);
        }

        public void SpawnPickup(Vector3 position, ArtifactData artifact)
        {
            GameObject go;
            if (lootPickupPrefab != null)
            {
                go = Instantiate(lootPickupPrefab, position, Quaternion.identity);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.position = position;
                go.transform.localScale = Vector3.one * 0.28f;
                var r = go.GetComponent<Renderer>();
                if (r != null)
                {
                    var mat = new Material(r.sharedMaterial);
                    mat.color = RarityColor(artifact.rarity);
                    r.material = mat;
                }
                var rb = go.AddComponent<Rigidbody>();
                rb.mass = 0.2f;
                rb.AddForce(Vector3.up * 2f + Random.insideUnitSphere * 0.5f, ForceMode.Impulse);
            }

            go.name = $"Loot_{artifact.displayName}";
            var pickup = go.GetComponent<LootPickup>();
            if (pickup == null) pickup = go.AddComponent<LootPickup>();
            pickup.Initialize(artifact);
        }

        private LayerLoot GetTable(BlockLayer l)
        {
            foreach (var t in tables) if (t.layer == l) return t;
            return null;
        }

        private static ArtifactData WeightedPick(List<ArtifactData> list)
        {
            float total = 0f;
            foreach (var a in list) if (a != null) total += Mathf.Max(0.001f, a.dropWeight);
            if (total <= 0f) return list[0];
            float r = Random.value * total, acc = 0f;
            foreach (var a in list)
            {
                if (a == null) continue;
                acc += Mathf.Max(0.001f, a.dropWeight);
                if (r <= acc) return a;
            }
            return list[list.Count - 1];
        }

        public static Color RarityColor(ArtifactRarity r)
        {
            switch (r)
            {
                case ArtifactRarity.Common: return Color.white;
                case ArtifactRarity.Uncommon: return new Color(0.6f, 1f, 0.6f);
                case ArtifactRarity.Rare: return new Color(1f, 0.85f, 0.3f);     // altin
                case ArtifactRarity.Legendary: return new Color(0.35f, 0.6f, 1f); // mavi
            }
            return Color.white;
        }
    }
}
