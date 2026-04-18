using UnityEngine;
using Define.Core.Data;
using Define.Player;

namespace Define.Mining
{
    /// <summary>
    /// Yerde duran eser. RigidBody ile dustukten sonra bob animation + glow.
    /// Oyuncu 2m'den yakina gelince magnet, temasta envantere.
    /// </summary>
    public class LootPickup : MonoBehaviour
    {
        [Header("Data")]
        [SerializeField] private ArtifactData artifact;
        [SerializeField] private int amount = 1;
        [SerializeField] private float cleanBonusMultiplier = 1f; // 1.5 olursa temizlenmis

        [Header("Behaviour")]
        [SerializeField] private float bobAmplitude = 0.12f;
        [SerializeField] private float bobSpeed = 2f;
        [SerializeField] private float magnetRange = 2f;
        [SerializeField] private float pickupRange = 0.6f;
        [SerializeField] private float magnetSpeed = 6f;

        private float settleTimer = 1.2f;   // RigidBody dustukten sonra bob
        private Vector3 bobOrigin;
        private Rigidbody rb;
        private Light glow;

        public ArtifactData Artifact => artifact;
        public bool IsCleaned => cleanBonusMultiplier > 1f;

        public void Initialize(ArtifactData art, int amt = 1)
        {
            artifact = art;
            amount = Mathf.Max(1, amt);
            SetupGlow();
        }

        void Awake()
        {
            rb = GetComponent<Rigidbody>();
        }

        void Start()
        {
            SetupGlow();
        }

        void SetupGlow()
        {
            if (glow != null || artifact == null) return;
            var glowGo = new GameObject("Glow");
            glowGo.transform.SetParent(transform, false);
            glowGo.transform.localPosition = Vector3.up * 0.2f;
            glow = glowGo.AddComponent<Light>();
            glow.type = LightType.Point;
            glow.range = 2.5f;
            glow.intensity = 1.2f;
            glow.color = LootSpawner.RarityColor(artifact.rarity);
        }

        void Update()
        {
            // Oyuncu yakinda mi?
            var player = FindPlayerCapsule();
            if (player != null)
            {
                float d = Vector3.Distance(transform.position, player.position);
                if (d < pickupRange)
                {
                    Collect(player.gameObject);
                    return;
                }
                if (d < magnetRange && settleTimer <= 0f)
                {
                    // Magnet modu
                    if (rb != null) rb.isKinematic = true;
                    transform.position = Vector3.MoveTowards(transform.position, player.position + Vector3.up * 0.5f, magnetSpeed * Time.deltaTime);
                    return;
                }
            }

            if (settleTimer > 0f)
            {
                settleTimer -= Time.deltaTime;
                if (settleTimer <= 0f)
                {
                    if (rb != null) rb.isKinematic = true;
                    bobOrigin = transform.position + Vector3.up * 0.15f;
                }
                return;
            }

            // Bob
            float y = Mathf.Sin(Time.time * bobSpeed) * bobAmplitude;
            transform.position = new Vector3(bobOrigin.x, bobOrigin.y + y, bobOrigin.z);
            transform.Rotate(Vector3.up, 45f * Time.deltaTime, Space.World);
        }

        Transform FindPlayerCapsule()
        {
            var go = GameObject.FindWithTag("Player");
            return go != null ? go.transform : null;
        }

        void Collect(GameObject collector)
        {
            var inv = InventorySystem.Instance;
            if (inv != null && artifact != null)
            {
                inv.AddItem(artifact, amount);
                DigSiteController.Instance?.NotifyLootCollected(artifact, cleanBonusMultiplier);
                PlayPickupSound();
            }
            Destroy(gameObject);
        }

        public void Clean()
        {
            cleanBonusMultiplier = 1.5f;
            if (glow != null) glow.intensity = 2f;
            // Visual feedback: scale pulse
            transform.localScale *= 1.1f;
        }

        void PlayPickupSound()
        {
            AudioClip clip = Resources.Load<AudioClip>("Audio/pickup");
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, transform.position, 0.8f);
        }
    }
}
