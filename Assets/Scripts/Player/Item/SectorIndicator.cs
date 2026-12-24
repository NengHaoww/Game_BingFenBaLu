using UnityEngine;

[ExecuteInEditMode]
public class SectorIndicator : MonoBehaviour
{
    [Header("扇形指示器设置")]
    public float radius = 4f;
    public float angle = 60f;
    public int segments = 20;
    public Material indicatorMaterial;
    public bool showInEditMode = true;

    [Header("颜色设置")]
    public Color editModeColor = new Color(0, 1, 1, 0.3f);
    public Color playModeColor = new Color(0, 1, 0, 0.5f);

    private MeshFilter meshFilter;
    private MeshRenderer meshRenderer;
    private Mesh sectorMesh;
    private Material runtimeMaterial;

    // 用于跟踪参数变化，避免频繁更新
    private float lastRadius;
    private float lastAngle;
    private int lastSegments;
    private bool lastShowInEditMode;

    void OnEnable()
    {
        InitializeComponents();
        UpdateVisual();
    }

    void InitializeComponents()
    {
        EnsureComponents();

        // 初始化跟踪变量
        lastRadius = radius;
        lastAngle = angle;
        lastSegments = segments;
        lastShowInEditMode = showInEditMode;

        CreateSectorMesh();
    }

    void OnValidate()
    {
        // 延迟调用，避免在OnValidate期间直接修改Mesh
        if (this == null) return;

#if UNITY_EDITOR
        if (!UnityEditor.EditorApplication.isPlayingOrWillChangePlaymode)
        {
            // 使用EditorApplication.delayCall来延迟执行
            UnityEditor.EditorApplication.delayCall += () =>
            {
                if (this != null)
                {
                    HandleParameterChanges();
                }
            };
        }
        else
        {
            HandleParameterChanges();
        }
#else
        HandleParameterChanges();
#endif
    }

    void HandleParameterChanges()
    {
        if (this == null) return;

        bool needsUpdate = false;

        // 检查哪些参数发生了变化
        if (!Mathf.Approximately(radius, lastRadius) ||
            !Mathf.Approximately(angle, lastAngle) ||
            segments != lastSegments ||
            showInEditMode != lastShowInEditMode)
        {
            needsUpdate = true;

            // 更新跟踪变量
            lastRadius = radius;
            lastAngle = angle;
            lastSegments = segments;
            lastShowInEditMode = showInEditMode;
        }

        if (needsUpdate && meshFilter != null)
        {
            CreateSectorMesh();
            UpdateVisual();
        }
    }

    void Update()
    {
        // 编辑模式下通过Update来检测变化，避免OnValidate的问题
        if (!Application.isPlaying)
        {
            if (!Mathf.Approximately(radius, lastRadius) ||
                !Mathf.Approximately(angle, lastAngle) ||
                segments != lastSegments)
            {
                HandleParameterChanges();
            }

            UpdateEditModeVisual();
        }
    }

    void CreateSectorMesh()
    {
        if (meshFilter == null) return;

        if (sectorMesh == null)
        {
            sectorMesh = new Mesh();
            sectorMesh.name = "SectorIndicatorMesh";
        }

        UpdateSectorMeshData();
        meshFilter.mesh = sectorMesh;
        SetupMaterial();
    }

    void EnsureComponents()
    {
        if (meshFilter == null)
            meshFilter = GetComponent<MeshFilter>();
        if (meshFilter == null)
            meshFilter = gameObject.AddComponent<MeshFilter>();

        if (meshRenderer == null)
            meshRenderer = GetComponent<MeshRenderer>();
        if (meshRenderer == null)
            meshRenderer = gameObject.AddComponent<MeshRenderer>();
    }

    void UpdateSectorMeshData()
    {
        if (sectorMesh == null) return;

        int vertexCount = segments + 2;
        Vector3[] vertices = new Vector3[vertexCount];
        Vector2[] uvs = new Vector2[vertexCount];
        int[] triangles = new int[segments * 3];
        Color[] colors = new Color[vertexCount];

        // 中心点
        vertices[0] = Vector3.zero;
        uvs[0] = new Vector2(0.5f, 0.5f);
        colors[0] = GetCenterColor();

        // 扇形边缘点
        float startAngle = -angle / 2;
        float angleStep = angle / segments;

        for (int i = 0; i <= segments; i++)
        {
            float currentAngle = Mathf.Deg2Rad * (startAngle + i * angleStep);
            float x = Mathf.Sin(currentAngle) * radius;
            float z = Mathf.Cos(currentAngle) * radius;

            vertices[i + 1] = new Vector3(x, 0.1f, z);
            uvs[i + 1] = new Vector2(
                (x / radius + 1) * 0.5f,
                (z / radius + 1) * 0.5f
            );
            colors[i + 1] = GetEdgeColor();
        }

        // 构建三角形
        for (int i = 0; i < segments; i++)
        {
            triangles[i * 3] = 0;
            triangles[i * 3 + 1] = i + 1;
            triangles[i * 3 + 2] = i + 2;
        }

        sectorMesh.Clear();
        sectorMesh.vertices = vertices;
        sectorMesh.uv = uvs;
        sectorMesh.triangles = triangles;
        sectorMesh.colors = colors;
        sectorMesh.RecalculateNormals();
    }

    void SetupMaterial()
    {
        if (meshRenderer == null) return;

        if (indicatorMaterial != null)
        {
            if (Application.isPlaying)
            {
                if (runtimeMaterial == null)
                {
                    runtimeMaterial = new Material(indicatorMaterial);
                }
                meshRenderer.material = runtimeMaterial;
            }
            else
            {
                meshRenderer.sharedMaterial = indicatorMaterial;
            }
        }
        else
        {
            CreateDefaultMaterial();
        }
    }

    void CreateDefaultMaterial()
    {
        if (Application.isPlaying)
        {
            Shader shader = Shader.Find("Standard");
            if (shader != null && meshRenderer != null)
            {
                runtimeMaterial = new Material(shader);
                SetupTransparentMaterial(runtimeMaterial);
                meshRenderer.material = runtimeMaterial;
            }
        }
        else
        {
            meshRenderer.sharedMaterial = null;
        }
    }

    void SetupTransparentMaterial(Material material)
    {
        if (material == null) return;

        material.SetInt("_SrcBlend", (int)UnityEngine.Rendering.BlendMode.SrcAlpha);
        material.SetInt("_DstBlend", (int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
        material.SetInt("_ZWrite", 0);
        material.DisableKeyword("_ALPHATEST_ON");
        material.EnableKeyword("_ALPHABLEND_ON");
        material.DisableKeyword("_ALPHAPREMULTIPLY_ON");
        material.renderQueue = 3000;
    }

    void UpdateVisual()
    {
        if (meshRenderer != null)
        {
            bool shouldShow = Application.isPlaying || showInEditMode;
            meshRenderer.enabled = shouldShow;
        }
    }

    void UpdateEditModeVisual()
    {
        if (!Application.isPlaying && showInEditMode && meshRenderer != null)
        {
            meshRenderer.enabled = true;
        }
    }

    Color GetCenterColor()
    {
        Color baseColor = Application.isPlaying ? playModeColor : editModeColor;
        return new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * 0.8f);
    }

    Color GetEdgeColor()
    {
        Color baseColor = Application.isPlaying ? playModeColor : editModeColor;
        return new Color(baseColor.r, baseColor.g, baseColor.b, baseColor.a * 0.3f);
    }

    // 公共方法 - 在运行时安全调用
    public void UpdateSector(float newRadius, float newAngle, Vector3 direction)
    {
        if (!Application.isPlaying) return;

        radius = newRadius;
        angle = newAngle;
        UpdateSectorMeshData();

        if (direction != Vector3.zero)
        {
            transform.rotation = Quaternion.LookRotation(direction);
        }

        if (sectorMesh != null)
        {
            sectorMesh.RecalculateBounds();
        }
    }

    public void SetValidity(bool isValid)
    {
        if (!Application.isPlaying || runtimeMaterial == null) return;

        runtimeMaterial.color = isValid ? playModeColor : new Color(1, 0, 0, 0.5f);
    }

    public void SetVisible(bool visible)
    {
        if (meshRenderer != null)
        {
            meshRenderer.enabled = visible;
        }
    }

    // Gizmo绘制 - 只在编辑模式下显示，不涉及Mesh操作
    void OnDrawGizmosSelected()
    {
        if (!showInEditMode || !enabled) return;

        DrawSectorGizmo(0.5f);
    }

    void OnDrawGizmos()
    {
        if (!showInEditMode || !enabled) return;

        DrawSectorGizmo(0.1f);
    }

    void DrawSectorGizmo(float alpha)
    {
        Gizmos.color = new Color(editModeColor.r, editModeColor.g, editModeColor.b, alpha);
        Gizmos.matrix = transform.localToWorldMatrix;

        float startAngle = -angle / 2;
        float endAngle = angle / 2;
        Vector3 prevPoint = GetSectorPoint(startAngle);

        // 绘制扇形轮廓
        for (int i = 1; i <= segments; i++)
        {
            float currentAngle = startAngle + (angle / segments) * i;
            Vector3 currentPoint = GetSectorPoint(currentAngle);

            Gizmos.DrawLine(prevPoint, currentPoint);
            prevPoint = currentPoint;
        }

        // 绘制两条边线
        Gizmos.DrawLine(Vector3.zero, GetSectorPoint(startAngle));
        Gizmos.DrawLine(Vector3.zero, GetSectorPoint(endAngle));
    }

    Vector3 GetSectorPoint(float angleInDegrees)
    {
        float angleInRadians = Mathf.Deg2Rad * angleInDegrees;
        return new Vector3(
            Mathf.Sin(angleInRadians) * radius,
            0.1f,
            Mathf.Cos(angleInRadians) * radius
        );
    }

    // 清理资源
    void OnDisable()
    {
        if (!Application.isPlaying && sectorMesh != null)
        {
            DestroyImmediate(sectorMesh);
        }
    }

    void OnDestroy()
    {
        if (Application.isPlaying)
        {
            if (runtimeMaterial != null)
            {
                Destroy(runtimeMaterial);
            }
            if (sectorMesh != null)
            {
                Destroy(sectorMesh);
            }
        }
        else
        {
            if (sectorMesh != null)
            {
                DestroyImmediate(sectorMesh);
            }
            if (runtimeMaterial != null)
            {
                DestroyImmediate(runtimeMaterial);
            }
        }
    }

    // 在编辑器重置时调用
    void Reset()
    {
        InitializeComponents();
    }
}