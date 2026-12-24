using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;
public enum uiName//ui预制体枚举
    {
        None,
        StartPanel,
        TipsPanel,
        SettingPanel,
        GamePanel,
        StopPanel,
        InteractiveButton
}

public class UIManager : SingletonMono<UIManager>
{
    public PlayerInput playerInput;
    [SerializeField] List<GameObject> uiList;// 获取ui预制体
    Dictionary<String, GameObject> uiDic;// 通过名字索引ui预制体
    [HideInInspector]
    public Transform parentCanvas;

    protected override void Awake()
    {
        base.Awake();
        Initialize();
    }
    private void Start()
    {

    }

    private void Initialize()
    {
        // 初始化字典
        uiDic = new Dictionary<String, GameObject>();
    }

    public GameObject Show(uiName uiName)
    {
        if (uiName != uiName.GamePanel&&
            uiName != uiName.InteractiveButton && playerInput != null)
        {
            playerInput.SwitchCurrentActionMap("UI");
            CursorState.SetUIMode(true);
        }

        //查找字典中是否已存在（生成过）ui
        String name = uiName.ToString();
        if (!uiDic.TryGetValue(name, out GameObject ui))
        {
            GameObject prefab = uiList.Find(n => n.name == name);
            if (prefab == null)
            {
                Debug.LogWarning(name + "ui预制体不存在");
                return null;
            }
            ui = Instantiate(prefab, parentCanvas);
            uiDic.Add(name, ui);
        }
        else if (!ui.activeSelf)
        {
            ui.SetActive(true);
        }

        if (ui.TryGetComponent<IUIBehavior>(out IUIBehavior behavior))
            behavior.OnShow();
        //EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventUIOnShow);
        return ui;
    }

    public void Close(uiName uiName)
    {
        String name = uiName.ToString();
        if (!uiDic.TryGetValue(name, out GameObject ui) || ui == null) return;

        ui.SetActive(false);
        if (ui.TryGetComponent<IUIBehavior>(out IUIBehavior behavior))
            behavior.OnClose();
        //EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventUIOnClose);

        if (uiName != uiName.GamePanel &&
            uiName != uiName.InteractiveButton && playerInput != null)
        {
            //关闭后若还有其他菜单面板在显示（例如主菜单上叠的注意事项），继续保持 UI 模式；
            //否则切回玩家操作（会同时恢复游玩时的鼠标锁定状态）
            bool stillInMenu = IsPanelOpen(uiName.StartPanel) || IsPanelOpen(uiName.StopPanel) || IsPanelOpen(uiName.TipsPanel);
            if (stillInMenu)
            {
                playerInput.SwitchCurrentActionMap("UI");
                CursorState.SetUIMode(true);
            }
            else
            {
                playerInput.SwitchCurrentActionMap("Player");
                CursorState.SetUIMode(false);
            }
        }
    }

    /// <summary>指定的 UI 面板是否正在显示</summary>
    public bool IsPanelOpen(uiName panelName)
    {
        return uiDic != null
            && uiDic.TryGetValue(panelName.ToString(), out GameObject ui)
            && ui != null
            && ui.activeInHierarchy;
    }

    public void Stop()
    {
        Time.timeScale = 0.0f;
        Show(uiName.StopPanel);
    }
}
