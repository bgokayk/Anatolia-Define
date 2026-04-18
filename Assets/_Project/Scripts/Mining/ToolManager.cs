using System;
using UnityEngine;
using UnityEngine.InputSystem;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Oyuncunun alet degisimini ve kullanim girdisini yonetir.
    /// 1=Kazma, 2=Kurek, 3=Firca. Mouse0=vur.
    /// </summary>
    [RequireComponent(typeof(PlayerStats))]
    public class ToolManager : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private Camera playerCamera;

        [Header("Settings")]
        [SerializeField] private float hitRange = 3f;
        [SerializeField] private LayerMask hitMask = ~0;

        [Header("Feedback")]
        [SerializeField] private float cameraShakeAmount = 0.02f;
        [SerializeField] private float cameraShakeDuration = 0.08f;

        public DigTool CurrentTool { get; private set; }
        public enum ToolSlot { Pickaxe, Shovel, Brush }
        public ToolSlot CurrentSlot { get; private set; } = ToolSlot.Pickaxe;

        public event Action<DigTool> OnToolChanged;
        public event Action<VoxelBlock, bool> OnBlockHit; // (target, destroyed)
        public event Action OnTooTired;

        private readonly Pickaxe pickaxe = new Pickaxe();
        private readonly Shovel shovel = new Shovel();
        private readonly Brush brush = new Brush();

        private float lastHitTime = -999f;
        private PlayerStats stats;

        private Vector3 shakeOriginLocal;
        private float shakeTimer = 0f;

        void Awake()
        {
            if (playerCamera == null) playerCamera = Camera.main;
            stats = GetComponent<PlayerStats>();
            SetTool(ToolSlot.Pickaxe);
        }

        void Update()
        {
            HandleSwitchInput();
            HandleFireInput();
            TickShake();
        }

        void HandleSwitchInput()
        {
            if (Keyboard.current == null) return;
            if (Keyboard.current.digit1Key.wasPressedThisFrame) SetTool(ToolSlot.Pickaxe);
            else if (Keyboard.current.digit2Key.wasPressedThisFrame) SetTool(ToolSlot.Shovel);
            else if (Keyboard.current.digit3Key.wasPressedThisFrame) SetTool(ToolSlot.Brush);
        }

        public void SetTool(ToolSlot slot)
        {
            CurrentSlot = slot;
            switch (slot)
            {
                case ToolSlot.Pickaxe: CurrentTool = pickaxe; break;
                case ToolSlot.Shovel: CurrentTool = shovel; break;
                case ToolSlot.Brush: CurrentTool = brush; break;
            }
            OnToolChanged?.Invoke(CurrentTool);
        }

        void HandleFireInput()
        {
            if (Mouse.current == null) return;
            if (!Mouse.current.leftButton.isPressed) return;
            if (CurrentTool == null) return;
            if (Time.time - lastHitTime < CurrentTool.Cooldown) return;

            if (stats != null && stats.Energy < CurrentTool.EnergyCost)
            {
                OnTooTired?.Invoke();
                return;
            }

            if (playerCamera == null) return;
            Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
            // RaycastAll — TerrainDigger olan varsa onu sec, yoksa en yakin
            RaycastHit[] allHits = Physics.RaycastAll(ray, hitRange, hitMask);
            if (allHits == null || allHits.Length == 0)
            {
                Debug.Log($"[Dig] Raycast hicbir sey bulamadi (range={hitRange})");
                return;
            }
            RaycastHit hit = allHits[0];
            float minDist = float.MaxValue;
            foreach (var h in allHits)
            {
                if (h.collider.GetComponentInParent<TerrainDigger>() != null)
                {
                    if (h.distance < minDist) { minDist = h.distance; hit = h; }
                }
            }
            if (minDist == float.MaxValue)
            {
                foreach (var h in allHits) if (h.distance < minDist) { minDist = h.distance; hit = h; }
            }
            Debug.Log($"[Dig] Hit: {hit.collider.name} (type={hit.collider.GetType().Name}) pos={hit.point}");

            // Brush varsa loot hedef
            if (CurrentTool is Brush b)
            {
                var loot = hit.collider.GetComponentInParent<LootPickup>();
                if (loot != null && b.TryCleanLoot(loot, stats))
                {
                    lastHitTime = Time.time;
                }
                return;
            }

            // Pickaxe/Shovel: once TerrainDigger var mi kontrol et
            var terrainDigger = hit.collider.GetComponent<TerrainDigger>();
            if (terrainDigger == null) terrainDigger = hit.collider.GetComponentInParent<TerrainDigger>();
            if (terrainDigger != null)
            {
                Debug.Log($"[Dig] TerrainDigger bulundu, DigAtWorld cagiriliyor. Enerji={stats?.Energy:F1}");
                if (stats != null)
                {
                    if (stats.Energy < CurrentTool.EnergyCost) { OnTooTired?.Invoke(); return; }
                    stats.DrainEnergy(CurrentTool.EnergyCost);
                }
                terrainDigger.HandleExternalHit(hit);
                lastHitTime = Time.time;
                StartShake();
                SpawnDirtPuff(hit.point, hit.normal);
                return;
            }

            // Fallback: eski voxel block sistemi
            var block = hit.collider.GetComponent<VoxelBlock>();
            if (block == null) return;
            if (!CurrentTool.CanAffect(block)) return;

            int hpBefore = block.CurrentHp;
            bool ok = CurrentTool.TryHit(block, stats);
            if (!ok) return;

            lastHitTime = Time.time;
            bool destroyed = block == null || block.CurrentHp <= 0;
            OnBlockHit?.Invoke(block, destroyed);

            StartShake();
        }

        void StartShake()
        {
            if (playerCamera == null) return;
            shakeOriginLocal = playerCamera.transform.localPosition;
            shakeTimer = cameraShakeDuration;
        }

        void SpawnDirtPuff(Vector3 position, Vector3 normal)
        {
            for (int i = 0; i < 5; i++)
            {
                var chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chunk.name = "DigPuff";
                chunk.transform.position = position + normal * 0.1f;
                chunk.transform.localScale = Vector3.one * UnityEngine.Random.Range(0.08f, 0.15f);
                chunk.transform.rotation = UnityEngine.Random.rotation;
                Destroy(chunk.GetComponent<Collider>());
                var r = chunk.GetComponent<Renderer>();
                if (r != null)
                {
                    var m = new Material(r.sharedMaterial);
                    m.color = new Color(0.55f, 0.38f, 0.25f) * UnityEngine.Random.Range(0.85f, 1.1f);
                    r.material = m;
                }
                var rb = chunk.AddComponent<Rigidbody>();
                rb.mass = 0.08f;
                rb.AddForce((Vector3.up + UnityEngine.Random.insideUnitSphere * 0.8f).normalized * 2.5f, ForceMode.Impulse);
                rb.AddTorque(UnityEngine.Random.insideUnitSphere * 2f, ForceMode.Impulse);
                Destroy(chunk, 1.0f);
            }
        }

        void TickShake()
        {
            if (shakeTimer <= 0f || playerCamera == null) return;
            shakeTimer -= Time.deltaTime;
            if (shakeTimer > 0f)
            {
                playerCamera.transform.localPosition = shakeOriginLocal + (Vector3)(UnityEngine.Random.insideUnitSphere * cameraShakeAmount);
            }
            else
            {
                playerCamera.transform.localPosition = shakeOriginLocal;
            }
        }
    }
}
