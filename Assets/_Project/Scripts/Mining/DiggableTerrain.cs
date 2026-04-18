using UnityEngine;

[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer), typeof(MeshCollider))]
public class DiggableTerrain : MonoBehaviour
{
    [Header("Mesh Grid")]
    [SerializeField] private int gridResolution = 120;     // vertex sayisi bir kenar
    [SerializeField] private float gridSize = 30f;         // metre (toplam)

    [Header("Dig Settings")]
    [SerializeField] private float digRadius = 0.9f;
    [SerializeField] private float digDepthPerHit = 0.25f;
    [SerializeField] private float maxDepth = 200f;

    [Header("Build")]
    [SerializeField] private bool autoRebuild = true;

    private Mesh mesh;
    private Vector3[] baseVertices;
    private Vector3[] vertices;
    private MeshCollider mc;

    void Awake()
    {
        if (autoRebuild) BuildMesh();
    }

    public void BuildMesh()
    {
        int res = Mathf.Max(2, gridResolution);
        int vertCount = (res + 1) * (res + 1);
        vertices = new Vector3[vertCount];
        Vector2[] uvs = new Vector2[vertCount];
        int[] triangles = new int[res * res * 6];

        float half = gridSize * 0.5f;
        float step = gridSize / res;

        for (int z = 0, i = 0; z <= res; z++)
        {
            for (int x = 0; x <= res; x++, i++)
            {
                vertices[i] = new Vector3(-half + x * step, 0f, -half + z * step);
                uvs[i] = new Vector2((float)x / res, (float)z / res);
            }
        }

        int t = 0;
        for (int z = 0; z < res; z++)
        {
            for (int x = 0; x < res; x++)
            {
                int bl = z * (res + 1) + x;
                int br = bl + 1;
                int tl = bl + (res + 1);
                int tr = tl + 1;
                triangles[t++] = bl;
                triangles[t++] = tl;
                triangles[t++] = br;
                triangles[t++] = br;
                triangles[t++] = tl;
                triangles[t++] = tr;
            }
        }

        mesh = new Mesh();
        mesh.name = "DiggableTerrainMesh";
        mesh.indexFormat = vertCount > 65000 ? UnityEngine.Rendering.IndexFormat.UInt32 : UnityEngine.Rendering.IndexFormat.UInt16;
        mesh.vertices = vertices;
        mesh.uv = uvs;
        mesh.triangles = triangles;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();

        baseVertices = (Vector3[])vertices.Clone();

        var mf = GetComponent<MeshFilter>();
        mf.sharedMesh = mesh;

        mc = GetComponent<MeshCollider>();
        mc.sharedMesh = null;
        mc.sharedMesh = mesh;
    }

    // Dunya koordinati al, orada delik ac. Kazilan yaklasik hacmi metrekup olarak dondurur.
    public float DigAt(Vector3 worldPoint)
    {
        if (vertices == null) return 0f;

        Vector3 local = transform.InverseTransformPoint(worldPoint);
        float radiusSqr = digRadius * digRadius;
        float digVolume = 0f;
        bool modified = false;

        for (int i = 0; i < vertices.Length; i++)
        {
            float dx = vertices[i].x - local.x;
            float dz = vertices[i].z - local.z;
            float distSqr = dx * dx + dz * dz;
            if (distSqr > radiusSqr) continue;

            float falloff = 1f - Mathf.Sqrt(distSqr) / digRadius;
            falloff = falloff * falloff; // smooth
            float delta = digDepthPerHit * falloff;

            float newY = vertices[i].y - delta;
            if (newY < -maxDepth) newY = -maxDepth;
            float actualDelta = vertices[i].y - newY;
            if (actualDelta > 0.0001f)
            {
                vertices[i].y = newY;
                digVolume += actualDelta;
                modified = true;
            }
        }

        if (modified)
        {
            mesh.vertices = vertices;
            mesh.RecalculateNormals();
            mesh.RecalculateBounds();
            mc.sharedMesh = null;
            mc.sharedMesh = mesh;
        }

        return digVolume;
    }

    public void ResetTerrain()
    {
        if (baseVertices == null) return;
        vertices = (Vector3[])baseVertices.Clone();
        mesh.vertices = vertices;
        mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        mc.sharedMesh = null;
        mc.sharedMesh = mesh;
    }
}
