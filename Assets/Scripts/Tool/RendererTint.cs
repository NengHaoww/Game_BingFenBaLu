using UnityEngine;

/// <summary>
/// 用 MaterialPropertyBlock 给某个渲染器整体染色 / 恢复，不修改共享材质资源。
/// 受伤闪红、受击结束后恢复正常色都走这里：
/// 多个角色共用同一份材质时不会互相影响，也不会产生材质实例泄漏。
/// </summary>
public static class RendererTint
{
    private static readonly int BaseColorId = Shader.PropertyToID("_BaseColor");
    private static readonly int ColorId = Shader.PropertyToID("_Color");

    private static MaterialPropertyBlock block;

    /// <summary>把渲染器的所有材质整体染色为 color（只影响该渲染器实例）</summary>
    public static void SetColor(Renderer renderer, Color color)
    {
        if (renderer == null) return;

        block ??= new MaterialPropertyBlock();
        renderer.GetPropertyBlock(block);
        block.SetColor(BaseColorId, color);
        block.SetColor(ColorId, color);
        renderer.SetPropertyBlock(block);
    }

    /// <summary>清除染色，恢复材质本身的颜色</summary>
    public static void Clear(Renderer renderer)
    {
        if (renderer == null) return;

        renderer.SetPropertyBlock(null);
    }

    /// <summary>批量版本：给一组渲染器整体染色</summary>
    public static void SetColor(Renderer[] renderers, Color color)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
            SetColor(renderers[i], color);
    }

    /// <summary>批量版本：清除一组渲染器的染色</summary>
    public static void Clear(Renderer[] renderers)
    {
        if (renderers == null) return;
        for (int i = 0; i < renderers.Length; i++)
            Clear(renderers[i]);
    }
}
