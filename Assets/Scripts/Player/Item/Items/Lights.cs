using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 光球（1 号技能）：阳光驱散迷雾。
/// 施放后雾气浓度线性平滑消散到 0（同时把骷髅的视野锥遮罩淡入为全部可见），
/// 保持一段时间后雾气与敌人可见性再线性平滑恢复原状。
/// </summary>
public class Lights : ItemBase
{
    [Header("持续时间（秒）")]
    [Tooltip("雾气从当前浓度线性消散到 0 的时间")]
    public float clearDuration = 1.2f;
    [Tooltip("完全驱散后的保持时间")]
    public float holdDuration = 2.0f;
    [Tooltip("雾气与敌人可见性线性恢复的时间")]
    public float recoverDuration = 1.2f;

    private static readonly int RevealAllId = Shader.PropertyToID("_RevealAll");

    private Coroutine effectCoroutine;
    private float baseFogDensity = -1f;

    private void Start()
    {
        transform.position = origin + new Vector3(0, 2f, 0);
        baseFogDensity = RenderSettings.fogDensity;
        effectCoroutine = StartCoroutine(PlayEffect());
    }

    private IEnumerator PlayEffect()
    {
        // 1）雾气线性消散，敌人淡入可见
        float t = 0f;
        while (t < clearDuration)
        {
            t += Time.deltaTime;
            ApplyEffect(t / clearDuration);
            yield return null;
        }
        ApplyEffect(1f);

        // 2）完全驱散阶段
        yield return YieldTool.WaitForSeconds(holdDuration);

        // 3）雾气与敌人可见性线性恢复
        t = 0f;
        while (t < recoverDuration)
        {
            t += Time.deltaTime;
            ApplyEffect(1f - t / recoverDuration);
            yield return null;
        }
        ApplyEffect(0f);

        effectCoroutine = null;
        Destroy(gameObject);
    }

    /// <summary>
    /// k = 0：原始雾气浓度、敌人仅视野锥内可见；k = 1：雾气完全消散、所有敌人可见
    /// </summary>
    private void ApplyEffect(float k)
    {
        k = Mathf.Clamp01(k);

        if (baseFogDensity >= 0f)
            RenderSettings.fogDensity = Mathf.Lerp(baseFogDensity, 0f, k);

        Shader.SetGlobalFloat(RevealAllId, k);
    }

    private void OnDestroy()
    {
        // 效果被中途销毁时也把雾气与可见性恢复原状，避免雾气永远散不开
        if (effectCoroutine != null)
        {
            effectCoroutine = null;
            if (baseFogDensity >= 0f)
                RenderSettings.fogDensity = baseFogDensity;
            Shader.SetGlobalFloat(RevealAllId, 0f);
        }
    }
}
