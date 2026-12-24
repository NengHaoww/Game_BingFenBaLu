using UnityEngine;

/// <summary>
/// 全局鼠标指针状态集中管理。
/// 三种状态：
/// 1. 菜单 / 暂停等 UI 操作模式（UIMode）→ 鼠标释放并可见；
/// 2. 技能瞄准中（Aiming）→ 鼠标可见，并限制在游戏窗口内（可选落点）；
/// 3. 正常游玩 → 鼠标隐藏并锁定在窗口中央，转动视角时不会移出游戏界面。
/// 由 UIManager（切换 UI / Player 操作模式）和 PlayerController（技能瞄准）共同驱动。
/// </summary>
public static class CursorState
{
    /// <summary>是否处于菜单 / 暂停等 UI 操作模式</summary>
    public static bool UIMode { get; private set; }

    /// <summary>是否正在瞄准技能（瞄准期间强制显示鼠标、固定镜头旋转）</summary>
    public static bool Aiming { get; private set; }

    /// <summary>由 UIManager 在切换操作模式时调用；进入 UI 模式会同时退出瞄准</summary>
    public static void SetUIMode(bool uiMode)
    {
        UIMode = uiMode;
        if (uiMode) Aiming = false;
        Refresh();
    }

    /// <summary>由 PlayerController 在开始 / 结束（取消或释放）技能瞄准时调用</summary>
    public static void SetAiming(bool aiming)
    {
        Aiming = aiming && !UIMode;
        Refresh();
    }

    /// <summary>按当前状态刷新系统鼠标</summary>
    public static void Refresh()
    {
        if (UIMode)
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Aiming)
        {
            Cursor.lockState = CursorLockMode.Confined;
            Cursor.visible = true;
        }
        else
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    /// <summary>释放鼠标（窗口失焦 / 退出播放时调用，避免鼠标被锁在窗口外）</summary>
    public static void Release()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
