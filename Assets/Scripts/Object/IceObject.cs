using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IceObject : MonoBehaviour
{
    public float pickUpTime = 4;
    public ItemInfo itemInfo;

    GameObject uiObj;
    InteractiveButton uiScript;
    private bool isButtonDown;
    private Coroutine coroutine;
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == TagName.Player.ToString() && other.gameObject == PlayerController.Instance.playerObj)
        {
            uiObj = UIManager.Instance.Show(uiName.InteractiveButton);
            if (uiObj == null) return;
            uiScript = uiObj.GetComponent<InteractiveButton>();
            isButtonDown = false;
        }
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.tag == TagName.Player.ToString())
        {
            CancelPickUp();
            uiObj = null;
            UIManager.Instance.Close(uiName.InteractiveButton);
        }
    }

    private void Update()
    {
        if (uiObj == null) return;

        uiObj.transform.position = Camera.main.WorldToScreenPoint(transform.position);

        if (!isButtonDown)
        {
            // 按下 F 开始读条
            if (Input.GetKeyDown(KeyCode.F))
                BeginPickUp();
        }
        else if (!Input.GetKey(KeyCode.F))
        {
            // 中途松开 F：取消拾取并恢复可操作状态
            CancelPickUp();
        }

        if (isButtonDown && uiScript != null)
            uiScript.image.fillAmount += Time.deltaTime / pickUpTime;
    }

    private void BeginPickUp()
    {
        if (isButtonDown) return;

        isButtonDown = true;
        UIManager.Instance.playerInput.SwitchCurrentActionMap("LookOnly");
        coroutine = StartCoroutine(PickUp());
    }

    /// <summary>
    /// 取消拾取：停止读条协程、清空进度并切回玩家操作
    /// </summary>
    private void CancelPickUp()
    {
        isButtonDown = false;
        if (coroutine != null)
        {
            StopCoroutine(coroutine);
            coroutine = null;
        }
        if (uiScript != null)
            uiScript.image.fillAmount = 0f;
        if (UIManager.Instance.playerInput != null)
            UIManager.Instance.playerInput.SwitchCurrentActionMap("Player");
    }

    IEnumerator PickUp()
    {
        yield return YieldTool.WaitForSeconds(pickUpTime);

        coroutine = null;
        isButtonDown = false;
        if (uiScript != null)
            uiScript.image.fillAmount = 0f;
        UIManager.Instance.playerInput.SwitchCurrentActionMap("Player");

        for (int i = 0; i < PlayerController.Instance.playerScript.items.Length; i++)
        {
            if (PlayerController.Instance.playerScript.items[i].ItemPrefab != null)
                continue;
            PlayerController.Instance.playerScript.items[i] = itemInfo;
            EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventGetItem, itemInfo);
            break;
        }

        UIManager.Instance.Close(uiName.InteractiveButton);
        Destroy(gameObject);
    }
}
