using UnityEngine;
using UnityEngine.InputSystem;
using TMPro;

public enum ToolType { Shovel, Pickaxe }

public class MiningController : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] private Camera playerCamera;
    [SerializeField] private TMP_Text dirtText;
    [SerializeField] private TMP_Text toolText;

    [Header("Dig Settings")]
    [SerializeField] private float digRange = 4f;
    [SerializeField] private float digCooldown = 0.12f;

    [Header("Dirt Splatter")]
    [SerializeField] private int dirtSplatterCount = 6;
    [SerializeField] private float dirtSplatterSize = 0.14f;
    [SerializeField] private float dirtSplatterForce = 3f;
    [SerializeField] private float splatterLifetime = 1.2f;
    [SerializeField] private Color dirtColor = new Color(0.45f, 0.28f, 0.15f, 1f);

    [Header("Units")]
    [SerializeField] private float volumePerDirt = 0.1f; // 1 birim toprak icin gereken kazi hacmi

    private float accumulatedVolume = 0f;
    private int dirtCount = 0;
    private float lastDigTime = -999f;
    private ToolType activeTool = ToolType.Shovel;

    void Start()
    {
        if (playerCamera == null) playerCamera = Camera.main;

        if (dirtText == null)
        {
            var o = GameObject.Find("DirtText");
            if (o != null) dirtText = o.GetComponent<TMP_Text>();
        }
        if (toolText == null)
        {
            var o = GameObject.Find("ToolText");
            if (o != null) toolText = o.GetComponent<TMP_Text>();
        }

        RefreshUI();
    }

    void Update()
    {
        HandleToolSwitch();
        HandleDigInput();
    }

    void HandleToolSwitch()
    {
        if (Keyboard.current == null) return;
        if (Keyboard.current.digit1Key.wasPressedThisFrame)
        {
            activeTool = ToolType.Shovel;
            RefreshUI();
        }
        else if (Keyboard.current.digit2Key.wasPressedThisFrame)
        {
            activeTool = ToolType.Pickaxe;
            RefreshUI();
        }
    }

    void HandleDigInput()
    {
        if (Mouse.current == null) return;
        bool held = Mouse.current.leftButton.isPressed;
        if (!held) return;
        if (Time.time - lastDigTime < digCooldown) return;

        Ray ray = playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0));
        if (!Physics.Raycast(ray, out RaycastHit hit, digRange)) return;

        var terrain = hit.collider.GetComponent<DiggableTerrain>();
        if (terrain != null)
        {
            float volume = terrain.DigAt(hit.point);
            if (volume > 0f)
            {
                accumulatedVolume += volume;
                while (accumulatedVolume >= volumePerDirt)
                {
                    accumulatedVolume -= volumePerDirt;
                    dirtCount++;
                }
                SpawnSplatter(hit.point, hit.normal, dirtSplatterCount, dirtSplatterSize, dirtSplatterForce, dirtColor);
                lastDigTime = Time.time;
                RefreshUI();
            }
        }
    }

    void SpawnSplatter(Vector3 position, Vector3 normal, int count, float size, float force, Color color)
    {
        for (int i = 0; i < count; i++)
        {
            GameObject chunk = GameObject.CreatePrimitive(PrimitiveType.Cube);
            chunk.name = "Chunk";
            chunk.transform.position = position + normal * 0.1f;
            chunk.transform.localScale = Vector3.one * size * Random.Range(0.6f, 1.2f);
            chunk.transform.rotation = Random.rotation;

            Destroy(chunk.GetComponent<Collider>());

            var rend = chunk.GetComponent<Renderer>();
            if (rend != null)
            {
                var mat = new Material(rend.sharedMaterial);
                mat.color = color * Random.Range(0.85f, 1.1f);
                rend.material = mat;
            }

            var rb = chunk.AddComponent<Rigidbody>();
            rb.mass = 0.1f;
            Vector3 randomDir = (normal + Random.insideUnitSphere * 0.7f).normalized;
            rb.AddForce(randomDir * force, ForceMode.Impulse);
            rb.AddTorque(Random.insideUnitSphere * 2f, ForceMode.Impulse);

            Destroy(chunk, splatterLifetime);
        }
    }

    void RefreshUI()
    {
        if (dirtText != null) dirtText.text = "Toprak: " + dirtCount;
        if (toolText != null) toolText.text = "Alet: " + (activeTool == ToolType.Shovel ? "Kurek [1]" : "Kazma [2]");
    }
}
