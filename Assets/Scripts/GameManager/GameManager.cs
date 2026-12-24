using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{

    private void Start()
    {
        //设置帧率
        Application.targetFrameRate = 60;

        PlayerController.Instance.ControlPlayer(CharacterName.PlayerEnum.Human);

        UIManager.Instance.Show(uiName.StartPanel);
    }
}
