using UnityEngine;

namespace Define.Mining
{
    public enum BlockLayer
    {
        Surface,         // Y 0..-2, kuru cim/toprak
        UpperMudbrick,   // Y -2..-5, ust kerpic
        LowerMudbrick,   // Y -5..-9, alt kerpic
        AncientStone     // Y -9..-15, kadim tas
    }

    /// <summary>
    /// Tek bir voxel blok. HP, katman tipi, kirilma davranisi.
    /// VoxelChunk tarafindan spawn edilir, VoxelTerrain'e geri raporlar.
    /// </summary>
    [RequireComponent(typeof(MeshRenderer), typeof(BoxCollider))]
    public class VoxelBlock : MonoBehaviour
    {
        [SerializeField] private BlockLayer layer = BlockLayer.Surface;
        [SerializeField] private int maxHp = 1;
        private int currentHp;

        public Vector3Int gridPosition;      // Terrain grid koordinati
        public VoxelChunk ownerChunk;

        public BlockLayer Layer => layer;
        public int MaxHp => maxHp;
        public int CurrentHp => currentHp;

        private MeshRenderer rend;
        private MaterialPropertyBlock propBlock;
        private Color originalColor;
        private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
        private static readonly int ColorId = Shader.PropertyToID("_Color");

        void Awake()
        {
            rend = GetComponent<MeshRenderer>();
            propBlock = new MaterialPropertyBlock();
        }

        public void Initialize(BlockLayer lyr, int hp, Color color, Material sharedMat, Vector3Int gridPos, VoxelChunk owner)
        {
            layer = lyr;
            maxHp = hp;
            currentHp = hp;
            gridPosition = gridPos;
            ownerChunk = owner;
            if (rend != null)
            {
                if (sharedMat != null) rend.sharedMaterial = sharedMat;
                originalColor = color;
                rend.GetPropertyBlock(propBlock);
                if (rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(BaseColorId))
                    propBlock.SetColor(BaseColorId, color);
                else
                    propBlock.SetColor(ColorId, color);
                rend.SetPropertyBlock(propBlock);
            }
        }

        /// <summary>Hasar al. True donerse blok bu vurusta kirildi.</summary>
        public bool TakeDamage(int damage)
        {
            if (damage <= 0) return false;
            currentHp -= damage;

            // Hasar feedback: rengi biraz karart
            if (rend != null)
            {
                float ratio = Mathf.Clamp01((float)currentHp / maxHp);
                Color hit = Color.Lerp(Color.black * 0.3f + originalColor * 0.3f, originalColor, ratio);
                rend.GetPropertyBlock(propBlock);
                if (rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(BaseColorId))
                    propBlock.SetColor(BaseColorId, hit);
                else
                    propBlock.SetColor(ColorId, hit);
                rend.SetPropertyBlock(propBlock);
            }

            if (currentHp <= 0)
            {
                Break();
                return true;
            }
            return false;
        }

        private void Break()
        {
            // Particle: 8 kucuk kup parcasi
            SpawnBreakParticles();

            // Ses
            PlayBreakSound();

            // Loot
            LootSpawner.Instance?.SpawnForLayer(transform.position + Vector3.up * 0.5f, layer);

            // DigSite bildiri
            DigSiteController.Instance?.NotifyBlockBroken(gridPosition, layer);

            // Chunk'a rapor
            ownerChunk?.OnBlockBroken(this);

            Destroy(gameObject);
        }

        private void SpawnBreakParticles()
        {
            for (int i = 0; i < 7; i++)
            {
                var chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
                chunk.name = "BlockChunk";
                chunk.transform.position = transform.position + Random.insideUnitSphere * 0.15f;
                chunk.transform.localScale = Vector3.one * Random.Range(0.12f, 0.2f);
                chunk.transform.rotation = Random.rotation;
                Destroy(chunk.GetComponent<Collider>());

                var r = chunk.GetComponent<Renderer>();
                if (r != null)
                {
                    var mat = new Material(r.sharedMaterial);
                    mat.color = originalColor * Random.Range(0.85f, 1.1f);
                    r.material = mat;
                }

                var rb = chunk.AddComponent<Rigidbody>();
                rb.mass = 0.1f;
                rb.AddForce((Vector3.up + Random.insideUnitSphere).normalized * Random.Range(2f, 4f), ForceMode.Impulse);
                rb.AddTorque(Random.insideUnitSphere * 3f, ForceMode.Impulse);
                Destroy(chunk, 1.2f);
            }
        }

        private void PlayBreakSound()
        {
            AudioClip clip = Resources.Load<AudioClip>("Audio/block_break");
            if (clip == null) return;
            AudioSource.PlayClipAtPoint(clip, transform.position, 0.7f);
        }
    }
}
