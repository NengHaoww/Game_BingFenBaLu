using System.Collections;
using System.Collections.Generic;
using System.Threading;
using UnityEngine;
using UnityEngine.AI;

public class NormalEnemyPool : BasePool<EnemyBase>
{
    /// <summary>
    /// 对象池所在位置不在导航网格上（刷怪区域在空中），直接在池里激活预物体会让
    /// NavMeshAgent 初始化失败。所以池里创建 / 取出时先把 Agent 关掉，
    /// 由 NormalEnemySpawner 摆到合法落点后再启用。
    /// </summary>
    protected override EnemyBase OnCreatePoolItem()
    {
        bool prefabWasActive = prefab != null && prefab.gameObject.activeSelf;
        if (prefabWasActive) prefab.gameObject.SetActive(false);
        EnemyBase enemy = Instantiate(prefab, transform);
        if (prefabWasActive) prefab.gameObject.SetActive(true);

        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;
        return enemy;
    }

    protected override void OnGetPoolItem(EnemyBase enemy)
    {
        NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
        if (agent != null) agent.enabled = false;

        base.OnGetPoolItem(enemy);
        // 可以在这里添加敌人被取出时的额外初始化
        enemy.gameObject.SetActive(true);
    }

    protected override void OnReleasePoolItem(EnemyBase enemy)
    {
        // 重置敌人状态
        if (enemy != null)
        {
            // 移除所有事件监听
            enemy.OnDeathEvent = null;
            enemy.gameObject.SetActive(false);
        }
        base.OnReleasePoolItem(enemy);
    }
}