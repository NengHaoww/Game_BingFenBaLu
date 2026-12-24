using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using Unity.VisualScripting;
using UnityEngine;

public class UIBase<T> : SingletonMono<UIBase<T>>,IUIBehavior
{
    public virtual void OnShow() { }
    public virtual void OnClose() { }

    protected override void Awake()
    {
        base.Awake();
    }
    //public void Show(string name) => UIManager.Instance.Show((uiName)System.Enum.Parse(typeof(uiName), name.ToString()));
    public void Close() => UIManager.Instance.Close((uiName)System.Enum.Parse(typeof(uiName), typeof(T).ToString()));

    public void Tips()
    {
        UIManager.Instance.Show(uiName.TipsPanel);
    }
    public void Set()
    {
        UIManager.Instance.Show(uiName.SettingPanel);
    }
}
