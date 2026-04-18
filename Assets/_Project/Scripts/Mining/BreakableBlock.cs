using UnityEngine;

public class BreakableBlock : MonoBehaviour
{
    [SerializeField] private int hitsRequired = 3;
    [SerializeField] private float shakeAmount = 0.06f;
    [SerializeField] private float shakeDuration = 0.12f;

    private int currentHits = 0;
    private Vector3 originalLocalPosition;
    private float shakeTimer = 0f;
    private MaterialPropertyBlock propBlock;
    private Renderer rend;
    private Color baseColor = new Color(0.55f, 0.52f, 0.48f, 1f);
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");

    void Awake()
    {
        originalLocalPosition = transform.localPosition;
        rend = GetComponent<Renderer>();
        propBlock = new MaterialPropertyBlock();
        if (rend != null && rend.sharedMaterial != null && rend.sharedMaterial.HasProperty(BaseColorId))
        {
            baseColor = rend.sharedMaterial.GetColor(BaseColorId);
        }
    }

    void Update()
    {
        if (shakeTimer > 0f)
        {
            shakeTimer -= Time.deltaTime;
            transform.localPosition = originalLocalPosition + (Vector3)(Random.insideUnitSphere * shakeAmount);
            if (shakeTimer <= 0f)
                transform.localPosition = originalLocalPosition;
        }
    }

    // true = blok kirildi (yok edilmeli)
    public bool TakeHit()
    {
        currentHits++;
        shakeTimer = shakeDuration;

        if (rend != null)
        {
            float damage = Mathf.Clamp01((float)currentHits / hitsRequired);
            Color c = Color.Lerp(baseColor, new Color(0.25f, 0.22f, 0.18f), damage);
            rend.GetPropertyBlock(propBlock);
            propBlock.SetColor(BaseColorId, c);
            rend.SetPropertyBlock(propBlock);
        }

        return currentHits >= hitsRequired;
    }

    public int RemainingHits => Mathf.Max(0, hitsRequired - currentHits);
}
