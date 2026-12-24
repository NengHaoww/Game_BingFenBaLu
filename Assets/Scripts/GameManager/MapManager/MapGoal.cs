using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapGoal : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == TagName.Player.ToString())
        {
            UIManager.Instance.Show(uiName.StartPanel);
            UIManager.Instance.Close(uiName.GamePanel);
        }
    }
}
