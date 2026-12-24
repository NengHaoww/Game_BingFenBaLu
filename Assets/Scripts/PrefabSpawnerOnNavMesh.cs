using UnityEngine;
using UnityEngine.AI;
using System.Collections.Generic;
using Unity.AI.Navigation;

public class PrefabSpawnerOnNavMesh : MonoBehaviour
{
    public NavMeshSurface navMeshSurface; // 引用你的NavMeshSurface组件
    public List<GameObject> prefabList = new List<GameObject>(); // 预制体列表
    public int spawnCount = 10; // 要生成的预制体总数量
    public float spawnRadius = 10f; // 生成范围的半径
    public int maxAttemptsPerSpawn = 30; // 每个预制体生成的最大尝试次数

    [Header("生成选项")]
    public bool randomRotation = false; // 是否随机旋转
    public bool spawnOnStart = true; // 是否在开始时自动生成

    private List<GameObject> spawnedPrefabs = new List<GameObject>();

    void Start()
    {
        // 确保在开始生成前，NavMeshSurface已经烘焙完毕
        //if (navMeshSurface != null)
        //{
        //    navMeshSurface.BuildNavMesh();
        //}

        //if (spawnOnStart)
        //{
        //    SpawnPrefabsRandomly();
        //}
        EventManager.Instance.Subscribe<int>(EventManager.GameEvent.EventOnStartGame, SpawnPrefabsRandomly);
    }
    private void OnDestroy()
    {
        EventManager.Instance.Unsubscribe<int>(EventManager.GameEvent.EventOnStartGame, SpawnPrefabsRandomly);
    }

    public void SpawnPrefabsRandomly(int num)
    {


        // 检查预制体列表是否为空
        if (prefabList == null || prefabList.Count == 0)
        {
            Debug.LogError("Prefab list is empty! Please assign prefabs to the list.");
            return;
        }

        // 清除之前生成的预制体（如果存在）
        ClearSpawnedPrefabs();

        for (int i = 0; i < spawnCount; i++)
        {
            Vector3 spawnPoint = FindRandomPointOnNavMesh(transform.position, spawnRadius, maxAttemptsPerSpawn);
            if (spawnPoint != Vector3.zero)
            {
                // 从列表中随机选择一个预制体
                GameObject randomPrefab = GetRandomPrefab();
                Quaternion spawnRotation = randomRotation ? Random.rotation : Quaternion.identity;

                GameObject spawnedObject = Instantiate(randomPrefab, spawnPoint, spawnRotation);
                spawnedPrefabs.Add(spawnedObject);
            }
            else
            {
                Debug.LogWarning($"Failed to find a valid spawn point for prefab {i + 1}.");
            }
        }

        Debug.Log($"Spawn process completed. Successfully spawned {spawnedPrefabs.Count} prefabs.");
    }

    GameObject GetRandomPrefab()
    {
        if (prefabList.Count == 0) return null;

        int randomIndex = Random.Range(0, prefabList.Count);
        return prefabList[randomIndex];
    }

    Vector3 FindRandomPointOnNavMesh(Vector3 center, float range, int maxAttempts)
    {
        for (int i = 0; i < maxAttempts; i++)
        {
            // 在范围内随机一个方向并计算目标点
            Vector3 randomDirection = Random.insideUnitSphere * range;
            randomDirection += center;

            // 尝试在NavMesh上采样这个点
            if (NavMesh.SamplePosition(randomDirection, out NavMeshHit hit, range, NavMesh.AllAreas))
            {
                return hit.position;
            }
        }
        return Vector3.zero;
    }

    public void ClearSpawnedPrefabs()
    {
        foreach (GameObject prefab in spawnedPrefabs)
        {
            if (prefab != null)
            {
                if (Application.isPlaying) Destroy(prefab);
                else DestroyImmediate(prefab);
            }
        }
        spawnedPrefabs.Clear();
    }

    // 在Scene视图中绘制一个Gizmo以可视化生成范围（可选，便于调试）
    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireSphere(transform.position, spawnRadius);
    }
}