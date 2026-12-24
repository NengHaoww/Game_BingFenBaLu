using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpikedBall : ItemBase
{
    public float damage = 7f;

    public float duration = 1f;
    public AnimationCurve accelerationCurve; // 在Inspector中编辑曲线

    private float elapsedTime = 0f;

    void Start()
    {
        transform.position = origin+new Vector3(0,1.314f,0);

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

        if(isFollow)
            transform.localPosition = Vector3.Lerp(origin, target, curveValue);
        else
            transform.position = Vector3.Lerp(origin, target, curveValue);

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
            other.GetComponent<IDamage>().StepBack(-other.GetComponent<Animator>().velocity.normalized, 5, 2f, 0.2f);
        }
    }
}
