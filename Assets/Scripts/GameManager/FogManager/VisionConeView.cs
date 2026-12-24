using UnityEngine;

/// <summary>
/// 玩家视野锥的可视化：按 <see cref="FogManager"/> 的 ConeAngle / ConeDistance 生成一个扇形网格，
/// 挂在角色（Human）下随角色移动、转向（角色正前方即 FogStart → FogEnd 的视野方向）。
/// 只负责显示，不参与任何判定。
/// </summary>
[RequireComponent(typeof(MeshFilter), typeof(MeshRenderer))]
public class VisionConeView : MonoBehaviour
{
    [Header("数据来源（留空时取 FogManager.Instance）")]
    public FogManager fogManager;

    [Header("显示参数")]
    [Range(3, 64)] public int segments = 16;
    [Tooltip("扇形相对角色原点的抬高，避免与地面穿插")]
    public float heightOffset = 0.12f;
    public Material coneMaterial;

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Mesh mesh;

    private float lastAngle = float.NaN;
    private float lastDistance = float.NaN;

    private void Awake()
    {
        meshFilter = GetComponent<MeshFilter>();
        meshRenderer = GetComponent<MeshRenderer>();

        mesh = new Mesh { name = "VisionConeMesh" };
        mesh.MarkDynamic();
        meshFilter.sharedMesh = mesh;

        if (coneMaterial != null)
            meshRenderer.sharedMaterial = coneMaterial;
        meshRenderer.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
        meshRenderer.receiveShadows = false;
    }

    private void OnEnable()
    {
        // 重新激活时强制重建
        lastAngle = float.NaN;
        lastDistance = float.NaN;
    }

    private void LateUpdate()
    {
        FogManager fm = fogManager != null ? fogManager : FogManager.Instance;
        if (fm == null) return;

        // Inspector 里改了角度/距离时随时同步
        if (!Mathf.Approximately(lastAngle, fm.ConeAngle) || !Mathf.Approximately(lastDistance, fm.ConeDistance))
        {
            lastAngle = fm.ConeAngle;
            lastDistance = fm.ConeDistance;
            BuildMesh(lastAngle, lastDistance);
        }
    }

    /// <summary>
    /// 生成以 +Z 为中心、张角 angleDeg、半径 radius 的扇形（顶点朝角色原点）
    /// </summary>
    private void BuildMesh(float angleDeg, float radius)
    {
        if (mesh == null) return;

        int seg = Mathf.Max(1, segments);
        Vector3[] vertices = new Vector3[seg + 2];
        int[] triangles = new int[seg * 3];

        vertices[0] = new Vector3(0f, heightOffset, 0f);

        float startAngle = -angleDeg * 0.5f;
        float step = angleDeg / seg;
        for (int i = 0; i <= seg; i++)
        {
            float rad = (startAngle + i * step) * Mathf.Deg2Rad;
            vertices[i + 1] = new Vector3(Mathf.Sin(rad) * radius, heightOffset, Mathf.Cos(rad) * radius);
        }

        for (int i = 0; i < seg; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        mesh.Clear();
        mesh.vertices = vertices;
        mesh.triangles = triangles;
        mesh.RecalculateBounds();
    }
}
