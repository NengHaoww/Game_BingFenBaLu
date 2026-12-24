using UnityEngine;
using UnityEngine.AI;
using System.Collections;
using System.Collections.Generic;

public class NormalEnemySpawner : MonoBehaviour
{
    [Header("刷新区域设置")]
    [SerializeField] private Transform spawnCenterObject; // 刷新区域中心点的物体
    [SerializeField] private Vector3 spawnAreaSize = new Vector3(10f, 0f, 10f);
    [SerializeField] private float spawnHeight = 0f; // 生成高度
    [SerializeField] private float navMeshSampleRadius = 15f; // 落点吸附到 NavMesh 的搜索半径（要大于刷新点到地面的高度差）

    [Header("刷新设置")]
    [SerializeField] private int maxEnemyCount = 10;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float initialSpawnDelay = 1f; // 初始延迟

    [Header("对象池引用")]
    [SerializeField] private BasePool<EnemyBase> enemyPool;

    [Header("敌人类型设置")]
    [SerializeField] private EnemyName[] spawnableEnemies; // 可生成的敌人类型

    private List<EnemyBase> activeEnemies = new List<EnemyBase>();
    private Coroutine spawnCoroutine;
    private Coroutine startCoroutine;

    // 敌人属性配置
    [System.Serializable]
    public class EnemyConfig
    {
        public EnemyName enemyType;
        public float health = 100f;
        public float spawnWeight = 1f; // 生成权重
    }

    [SerializeField] private EnemyConfig[] enemyConfigs;

    private void Awake()
    {
        // 验证必要组件
        if (spawnCenterObject == null)
        {
            Debug.LogError("SpawnCenterObject 未设置！", this);
            return;
        }

        if (enemyPool != null)
        {
            enemyPool.Initialize();
        }
        else
        {
            Debug.LogError("EnemyPool 未设置！", this);
            return;
        }
    }
    private void Start()
    {

    }

    private IEnumerator StartSpawning()
    {
        // 初始延迟
        yield return new WaitForSeconds(initialSpawnDelay);
        startCoroutine = null;

        // 开始持续刷新
        spawnCoroutine = StartCoroutine(SpawnRoutine());
    }

    private void OnEnable()
    {
        // 开始刷新协程
        startCoroutine = StartCoroutine(StartSpawning());
    }

    private void OnDisable()
    {
        // 停止刷新协程（初始延迟协程也要停，否则禁用期间到期后会在重新启用时多开一条刷怪循环）
        if (startCoroutine != null)
        {
            StopCoroutine(startCoroutine);
            startCoroutine = null;
        }
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }

        // 清空所有敌人
        ClearAllEnemies();
    }

    private void OnDestroy()
    {
        // 确保在销毁时也清空敌人
        ClearAllEnemies();
    }

    private IEnumerator SpawnRoutine()
    {
        while (true)
        {
            // 清理死亡敌人
            CleanupDeadEnemies();

            // 如果当前敌人数量少于最大数量，尝试刷新
            if (activeEnemies.Count < maxEnemyCount)
            {
                TrySpawnEnemy();
            }

            yield return new WaitForSeconds(spawnInterval);
        }
    }

    private void TrySpawnEnemy()
    {
        if (enemyPool == null || enemyPool.ActiveCount >= maxEnemyCount)
            return;

        // 从对象池获取敌人（此时 NavMeshAgent 已在池里被关掉，避免在池子位置初始化失败）
        EnemyBase enemy = enemyPool.Get();
        if (enemy != null)
        {
            // 设置敌人位置（区域内随机落点，已吸附到 NavMesh）
            Vector3 spawnPosition = GetRandomSpawnPosition();
            enemy.controller.enabled = false;
            enemy.transform.position = spawnPosition;
            enemy.controller.enabled = true;

            // 摆到落点后再启用 Agent，让它直接绑定在 NavMesh 上
            NavMeshAgent agent = enemy.GetComponent<NavMeshAgent>();
            if (agent != null)
            {
                agent.enabled = true;
                if (!agent.isOnNavMesh)
                    agent.Warp(spawnPosition);
            }

            // 初始化敌人属性
            InitializeEnemy(enemy);

            // 注册死亡事件
            enemy.OnDeathEvent += HandleEnemyDeath;

            // 添加到活跃敌人列表
            activeEnemies.Add(enemy);
        }
    }

    private Vector3 GetRandomSpawnPosition()
    {
        if (spawnCenterObject == null)
            return Vector3.zero;

        Vector3 centerPosition = spawnCenterObject.position;

        Vector3 randomOffset = new Vector3(
            Random.Range(-spawnAreaSize.x / 2, spawnAreaSize.x / 2),
            spawnHeight,
            Random.Range(-spawnAreaSize.z / 2, spawnAreaSize.z / 2)
        );

        Vector3 point = centerPosition + randomOffset;

        // 刷新区域中心通常在导航网格上方（本场景高 8 米），直接拿这个点初始化 Agent 会报
        // "Failed to create agent because it is not close enough to the NavMesh"，
        // 所以先采样到最近的 NavMesh 上，再作为生成坐标返回。
        if (NavMesh.SamplePosition(point, out NavMeshHit hit, navMeshSampleRadius, NavMesh.AllAreas))
            return hit.position;

        return point;
    }

    private void InitializeEnemy(EnemyBase enemy)
    {
        // 设置敌人类型（如果有多种类型）
        if (spawnableEnemies != null && spawnableEnemies.Length > 0)
        {
            EnemyName randomType = spawnableEnemies[Random.Range(0, spawnableEnemies.Length)];
            enemy.enemyName = randomType;
        }

        // 根据配置设置敌人属性
        EnemyConfig config = GetEnemyConfig(enemy.enemyName);
        if (config != null)
        {
            enemy.hpLimit = config.health;
            enemy.hp = config.health;
        }

        // 设置目标玩家（如果需要）
        if (enemy.targetPlayer == null)
        {
            // 这里你可以设置玩家引用，例如：
            // enemy.targetPlayer = PlayerController.Instance.gameObject;
        }
    }

    private EnemyConfig GetEnemyConfig(EnemyName enemyType)
    {
        if (enemyConfigs == null) return null;

        foreach (var config in enemyConfigs)
        {
            if (config.enemyType == enemyType)
                return config;
        }
        return null;
    }

    private void HandleEnemyDeath(GameObject enemyObject)
    {
        EnemyBase enemy = enemyObject.GetComponent<EnemyBase>();
        if (enemy != null)
        {
            // 移除事件监听
            enemy.OnDeathEvent -= HandleEnemyDeath;

            // 从活跃列表中移除
            activeEnemies.Remove(enemy);

            // 回收到对象池
            enemyPool.Release(enemy);
        }
    }

    // 公共方法：从触发区域回收敌人
    public void RecycleEnemyFromTrigger(EnemyBase enemy)
    {
        if (enemy != null && activeEnemies.Contains(enemy))
        {
            Debug.Log($"从触发区域回收敌人: {enemy.name}");
            enemy.OnDeathEvent -= HandleEnemyDeath;
            activeEnemies.Remove(enemy);
            enemyPool.Release(enemy);
        }
    }

    private void CleanupDeadEnemies()
    {
        for (int i = activeEnemies.Count - 1; i >= 0; i--)
        {
            if (activeEnemies[i] == null || activeEnemies[i].gameObject == null)
            {
                activeEnemies.RemoveAt(i);
            }
        }
    }

    // 在Scene视图中显示刷新区域
    private void OnDrawGizmosSelected()
    {
        if (spawnCenterObject == null) return;

        Vector3 center = spawnCenterObject.position;
        center.y += spawnHeight;

        Gizmos.color = new Color(1f, 0f, 0f, 0.3f);
        Gizmos.DrawCube(center, spawnAreaSize);

        Gizmos.color = Color.red;
        Gizmos.DrawWireCube(center, spawnAreaSize);

        // 绘制中心点连线
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, center);
    }

    // 公共方法
    public void SetMaxEnemyCount(int newMaxCount)
    {
        maxEnemyCount = Mathf.Max(0, newMaxCount);
    }

    public void SetSpawnCenter(Transform newCenter)
    {
        spawnCenterObject = newCenter;
    }

    public int GetCurrentEnemyCount()
    {
        return activeEnemies.Count;
    }

    public void StopSpawning()
    {
        if (spawnCoroutine != null)
        {
            StopCoroutine(spawnCoroutine);
            spawnCoroutine = null;
        }
    }

    public void ClearAllEnemies()
    {
        foreach (var enemy in activeEnemies)
        {
            if (enemy != null)
            {
                enemy.OnDeathEvent -= HandleEnemyDeath;
                enemyPool.Release(enemy);
            }
        }
        activeEnemies.Clear();
    }

    // 动态调整刷新区域大小
    public void SetSpawnAreaSize(Vector3 newSize)
    {
        spawnAreaSize = newSize;
    }
}