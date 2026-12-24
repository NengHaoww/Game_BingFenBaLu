using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Sprint : ItemBase
{
    public float duration = 0.5f;
    public AnimationCurve accelerationCurve; // 在Inspector中编辑曲线

    private float elapsedTime = 0f;
    private Coroutine coroutine;

    void Start()
    {
        // 确保有一个默认的加速曲线
        if (accelerationCurve == null || accelerationCurve.length == 0)
        {
            accelerationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        }
    }

    void Update()
    {

    }

    public void PlayerSprint(GameObject sprintPlayer)
    {
        if (coroutine != null) { Debug.Log("return"); return; }
        coroutine = StartCoroutine(SprintCoroutine(sprintPlayer));
    }

    IEnumerator SprintCoroutine(GameObject sprintPlayer)
    {
        //Animator ani = sprintPlayer.GetComponent<Animator>();
        //ani.SetTrigger("Sprint");

        sprintPlayer.GetComponent<CharacterController>().enabled = false;
        while (true)
        {
            elapsedTime += Time.deltaTime;
            float t = elapsedTime / duration;

            // 使用动画曲线控制加速度
            float curveValue = accelerationCurve.Evaluate(t);

            sprintPlayer.transform.position = Vector3.Lerp(origin, target, curveValue);

            //if (ani.GetCurrentAnimatorStateInfo(0).normalizedTime < 0.8f)
            //    ani.speed = 0f;
            // 到达目的地后销毁
            if (t >= 1f)
            {
                Destroy(gameObject);
                sprintPlayer.GetComponent<CharacterController>().enabled = true;
                coroutine = null;
                break;
            }
            yield return null;
        }
        

    }
}
