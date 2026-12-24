using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StartPanel : UIBase<StartPanel>
{
    public Vector3 characterPos = Vector3.zero;
    /// <summary>
    /// 角色间距
    /// </summary>
    public Vector3 distence = new Vector3(2,0,0);
    [DisplayOnly]private int playerNum=0;
    public GameObject nextButton;
    public GameObject lastButton;
    public override void OnShow()
    {
        base.OnShow();

        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnStartPanel,true);

        //重置序号
        playerNum = 0;
        OnButtonClick();
        //移动角色模型位置
        for (int i = 0; i < PlayerController.Instance.playerArray.Length; i++)
        {
            PlayerController.Instance.playerArray[i].playerObj.SetActive(true);
            PlayerController.Instance.playerArray[i].playerScript.controller.enabled = false;
            PlayerController.Instance.playerArray[i].playerObj.gameObject.transform.position = characterPos + i * distence;
            PlayerController.Instance.playerArray[i].playerObj.gameObject.transform.forward = Vector3.forward;
            PlayerController.Instance.playerArray[i].playerScript.controller.enabled = true;
        }
        //开启Level相机
        CameraManager.Instance.LevelCamera.gameObject.SetActive(true);
        CameraManager.Instance.LevelCamera.gameObject.transform.position = characterPos + new Vector3(0, 1, 2);

    }
    public override void OnClose()
    {
        CameraManager.Instance.LevelCamera.SetActive(false);
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnStartPanel, false);
    }
    public void GameStart()
    {
        UIManager.Instance.Show(uiName.GamePanel);
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnStartGame, playerNum);
        UIManager.Instance.Close(uiName.StartPanel);
    }

    public void NextPlayer()
    {
        if (playerNum == PlayerController.Instance.playerArray.Length - 1) return;

        playerNum++;
        OnButtonClick();

        //移动相机
        CameraManager.Instance.MoveCamera(CameraManager.Instance.LevelCamera, distence);
    }
    public void LastPlayer()
    {
        if (playerNum == 0) return;

        playerNum--;
        OnButtonClick();

        //移动相机
        CameraManager.Instance.MoveCamera(CameraManager.Instance.LevelCamera, -distence);
    }

    public void OnButtonClick()
    {
        //按键显示或隐藏
        nextButton.SetActive(true);
        lastButton.SetActive(true);
        if (playerNum == PlayerController.Instance.playerArray.Length - 1) nextButton.SetActive(false);
        if (playerNum == 0) lastButton.SetActive(false);
        //切换控制角色
        PlayerController.Instance.ControlPlayer(PlayerController.Instance.playerArray[playerNum].playerName);
    }
    public void GameExit()
    {
        //UnityEditor.EditorApplication.isPlaying = false;
        Application.Quit();
    }
}
