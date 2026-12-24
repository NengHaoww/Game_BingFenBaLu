using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StopPanel : UIBase<StopPanel>
{

    public void Continue()
    {
        Time.timeScale = 1.0f;
        UIManager.Instance.Close(uiName.StopPanel);
        UIManager.Instance.Show(uiName.GamePanel);
    }
    public void Return()
    {
        Time.timeScale = 1.0f;
        UIManager.Instance.Close(uiName.StopPanel);
        UIManager.Instance.Close(uiName.GamePanel);
        UIManager.Instance.Show(uiName.StartPanel);
    }
}
