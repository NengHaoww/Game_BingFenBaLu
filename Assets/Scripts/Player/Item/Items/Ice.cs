using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Ice : ItemBase
{
    public float damage = 7f;

    public float duration = 1f;
    public AnimationCurve accelerationCurve; // 在Inspector中编辑曲线

    private float elapsedTime = 0f;

    void Start()
    {
        transform.position = target;

        // 确保有一个默认的加速曲线
        if (accelerationCurve == null || accelerationCurve.length == 0)
        {
            accelerationCurve = AnimationCurve.EaseInOut(0, 0, 1, 1);
        }
    }

    void Update()
    {
        elapsedTime += Time.deltaTime;
        float t = elapsedTime / duration;

        // 使用动画曲线控制加速度
        float curveValue = accelerationCurve.Evaluate(t);

        transform.localScale = Vector3.Lerp(new Vector3(0.2f,0.2f,0.2f), new Vector3(1.1f, 1.1f, 1.1f), curveValue);

        // 到达目的地后销毁
        if (t >= 1f)
        {
            Destroy(gameObject);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == TagName.Enemy.ToString())
        {
            other.GetComponent<IDamage>().Damage(damage);
            Animator ani = other.GetComponent<Animator>();
            ani.speed = 0f;
            if (other.gameObject.activeSelf)
                StartCoroutine(IceCoroutine(ani));
        }
    }

    IEnumerator IceCoroutine(Animator ani)
    {
        float t=0;
        float value=0.5f;
        while (ani.speed < 1f)
        {
            t += Time.deltaTime * value;
            ani.speed += Time.deltaTime * value;
            yield return null;
        }
        ani.speed = 1;
    }
}
