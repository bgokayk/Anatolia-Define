using System.Collections.Generic;
using UnityEngine;
using Define.Core.Data;

namespace Define.Mining
{
    /// <summary>
    /// Kazidan cikan esya spawn'lari icin basit singleton.
    /// possibleLoot listesinden agirlikli rastgele secer, PickupItem prefabi spawn eder.
    /// Eger pickupPrefab atanmamissa primitive cube uzerine item ikonu yapistirir (placeholder).
    /// </summary>
    public class LootSpawner : MonoBehaviour
    {
        public static LootSpawner Instance { get; private set; }

        [Header("Loot")]
        [SerializeField] private List<ArtifactData> possibleLoot = new List<ArtifactData>();
        [Range(0f, 1f)]
        [SerializeField] private float baseDropChance = 0.25f;

        [Header("Pickup")]
        [SerializeField] private GameObject pickupPrefab; // opsiyonel — yoksa placeholder

        void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
        }

        /// <summary>Rastgele agirlikli loot drop.</summary>
        public void SpawnLootAt(Vector3 position)
        {
            if (Random.value > baseDropChance) return;
            if (possibleLoot == null || possibleLoot.Count == 0) return;

            var chosen = WeightedPick(possibleLoot);
            if (chosen != null) SpawnSpecificLootAt(position, chosen);
        }

        public void SpawnSpecificLootAt(Vector3 position, ItemData item)
        {
            if (item == null) return;
            GameObject go;
            if (pickupPrefab != null)
            {
                go = Instantiate(pickupPrefab, position, Quaternion.identity);
            }
            else
            {
                go = GameObject.CreatePrimitive(PrimitiveType.Cube);
                go.transform.position = position;
                go.transform.localScale = Vector3.one * 0.25f;
                var rend = go.GetComponent<Renderer>();
                if (rend != null)
                {
                    var mat = new Material(rend.sharedMaterial);
                    mat.color = new Color(0.9f, 0.78f, 0.3f); // altin-sari loot rengi
                    rend.material = mat;
                }
                var rb = go.AddComponent<Rigidbody>();
                rb.mass = 0.2f;
            }
            go.name = $"Pickup_{item.displayName}";

            var pickup = go.GetComponent<PickupItem>();
            if (pickup == null) pickup = go.AddComponent<PickupItem>();
            pickup.SetItem(item, 1);
        }

        private static ArtifactData WeightedPick(List<ArtifactData> list)
        {
            float total = 0f;
            foreach (var a in list) if (a != null) total += Mathf.Max(0.001f, a.dropWeight);
            if (total <= 0f) return null;

            float r = Random.value * total;
            float acc = 0f;
            foreach (var a in list)
            {
                if (a == null) continue;
                acc += Mathf.Max(0.001f, a.dropWeight);
                if (r <= acc) return a;
            }
            return list[list.Count - 1];
        }
    }
}
