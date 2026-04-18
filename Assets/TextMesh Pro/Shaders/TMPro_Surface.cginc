using UnityEngine;
using UnityEngine.
InputSystem;
usingTMPro;

public
class MiningController : MonoBehaviour
{
    [SerializeField]
    private CameraplayerCamera;
    [SerializeField] private
    float digRange = 3f;
    [SerializeField]
    private TMP_TextdirtText;

    private
    int dirtCount = 0;

    void Start()
    {
        if (playerCamera == null)
            playerCamera = Camera.main;

        if (dirtText == null)
        {
            GameObject textObj = GameObject.Find("DirtText");
            if (textObj != null)
                dirtText = textObj.GetComponent < TMP_Text > ();
        }

        UpdateUI();
    }

    void Update()
    {
        if (Mouse.current == null)
            return;
        if (!Mouse.current.leftButton.wasPressedThisFrame)
            return;

        Ray ray = playerCamera.ViewportPointToRay(new
        Vector3(0.5f, 0.5f, 0));
        if (Physics.Raycast(ray, out RaycastHit
        hit, digRange))
        {
            if (hit.collider.CompareTag("Diggable"))
            {
                Destroy(hit.collider.gameObject);
                dirtCount++;
                UpdateUI();
                Debug.Log($"Kazildi: {hit.collider.name}");
            }
        }
    }

    void UpdateUI()
    {
        if (dirtText != null)
            dirtText.text = $"Toprak: {dirtCount}";
    }
}