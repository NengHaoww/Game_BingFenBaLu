using UnityEngine;

/// <summary>
/// 注意事项面板。只需给「关闭」按钮绑定 <see cref="CloseTips"/> 即可。
/// </summary>
public class TipsPanel : UIBase<TipsPanel>
{
    /// <summary>
    /// 关闭注意事项面板。该面板通常叠在主菜单上，关闭后仍应停留在 UI 操作模式（鼠标可见、不切回玩家操作）。
    /// </summary>
    public void CloseTips()
    {
        UIManager.Instance.Close(uiName.TipsPanel);

        //兵底：确保关闭后仍在 UI 模式与可见鼠标
        if (UIManager.Instance.playerInput != null)
            UIManager.Instance.playerInput.SwitchCurrentActionMap("UI");
        CursorState.SetUIMode(true);
    }
}
