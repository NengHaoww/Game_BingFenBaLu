using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyRecycle : MonoBehaviour
{
    public NormalEnemySpawner spawner;

    public void Initialize(NormalEnemySpawner enemySpawner)
    {
        spawner = enemySpawner;
    }

    private void OnTriggerEnter(Collider other)
    {
        // 检查是否是敌人
        if (other.CompareTag(TagName.Enemy.ToString()))
        {
            EnemyBase enemy = other.GetComponent<EnemyBase>();
            if (enemy != null && spawner != null)
            {
                // 回收敌人到对象池
                spawner.RecycleEnemyFromTrigger(enemy);
            }
        }
    }
}
