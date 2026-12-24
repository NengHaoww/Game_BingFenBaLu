using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;
using UnityEngine.UIElements;

public class NormalEnemyAI : MonoBehaviour
{
    private BTNode behaviorTree;

    public Animator animator;
    public NavMeshAgent agent;
    public EnemyBase enemyScript;
    public CharacterController controller;

    //状态
    enum EnemyStatus
    {
        None,
        isIdle,
        isPursue,
        isAttack
    }
    EnemyStatus currentStatus = EnemyStatus.None;
    Coroutine currentIEnumerator;

    [Header("随机移动范围")]
    public Vector3 min = new Vector3(-10f, -100f, -10f);
    public Vector3 max = new Vector3(10f, 100f, 10f);

    [Header("距离目标点距离")]
    public float distance = 0.1f;

    private float attackRange = 5f;
    private float detectionRange = 10f;

    private void Awake()
    {
        if (animator is null)
            animator = GetComponent<Animator>();
        if (agent is null)
            agent = GetComponent<NavMeshAgent>();
        if (enemyScript is null)
            enemyScript = GetComponent<EnemyBase>();

        // 关键：让NavMeshAgent不自动更新位置和旋转
        agent.updatePosition = false;
        //agent.updateRotation = false;

    }
    void Start()
    {
        BuildBehaviorTree();
    }

    private void OnEnable()
    {
        currentStatus = EnemyStatus.None;
        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = null;
    }

    void BuildBehaviorTree()
    {
        // 根节点 - 选择器
        var root = new Selector();

        // 攻击序列
        //var attackSequence = new Sequence();
        //attackSequence.AddChild(new Condition(IsPlayerInAttackRange));
        //attackSequence.AddChild(new ActionNode(AttackPlayer));

        // 追击序列
        //var chaseSequence = new Sequence();
        //chaseSequence.AddChild(new Condition(IsPlayerVisible));
        //chaseSequence.AddChild(new ActionNode(ChasePlayer));

        // 巡逻
        var randomIdleAndMove = new Sequence();
        randomIdleAndMove.AddChild(new ActionNode(RandomMove));
        //randomIdleOrMove.AddChild(new ActionNode(RandomIdle));

        // 追击
        var pursueAction = new ActionNode(EnemyPursue);

        // 攻击
        var attackAction = new ActionNode(EnemyAttack);

        // 构建完整树结构
        //root.AddChild(attackSequence);
        //root.AddChild(chaseSequence);
        //root.AddChild(patrolAction);
        root.AddChild(randomIdleAndMove);
        root.AddChild(pursueAction);
        root.AddChild(attackAction);

        behaviorTree = root;
    }

    void FixedUpdate()
    {
        behaviorTree?.Execute();
    }

    // 条件检查方法
    bool IsPlayerInAttackRange() =>
        Vector3.Distance(transform.position, enemyScript.transform.position) <= attackRange;

    bool IsPlayerVisible() =>
        Vector3.Distance(transform.position, enemyScript.transform.position) <= detectionRange;

    // 行为方法
    BTStatus AttackPlayer()
    {
        // 攻击逻辑
        return BTStatus.Success;
    }

    BTStatus ChasePlayer()
    {
        // 追击逻辑
        Vector3 direction = (enemyScript.transform.position - transform.position).normalized;
        transform.position += direction * 3f * Time.deltaTime;
        return BTStatus.Running;
    }

    BTStatus RandomIdle()
    {
        if (enemyScript.isDetectPlayer)
        {
            animator.SetBool("Move", false);
            agent.updateRotation = false;
            agent.SetDestination(transform.position);
            return BTStatus.Failure;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Move") ||
            animator.GetBool("Move") ||
            currentStatus == EnemyStatus.isIdle)
        {
            return BTStatus.Running;
        }

        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = StartCoroutine(Idle());
        return BTStatus.Success;
    }
    IEnumerator Idle()
    {
        currentStatus = EnemyStatus.isIdle;
        animator.SetBool("Move", false);
        agent.updateRotation = false;
        agent.SetDestination(transform.position);
        while (!agent.isOnNavMesh)
        {
            // 延迟一帧确保Agent已初始化
            agent.enabled = false;
            yield return null;
            agent.enabled = true;
        }
        yield return YieldTool.WaitForSeconds(4f);
        agent.updateRotation = true;
        currentStatus = EnemyStatus.None;
    }
    BTStatus RandomMove()
    {
        // 巡逻逻辑
        if (enemyScript.isDetectPlayer)
        {
            //animator.SetBool("Move", false);
            //isIdle = false;
            //agent.updateRotation = false;
            //agent.SetDestination(transform.position);
            return BTStatus.Failure;
        }

        if (animator.GetCurrentAnimatorStateInfo(0).IsName("Move") ||
            animator.GetBool("Move") ||
            currentStatus == EnemyStatus.isIdle)
        {
            return BTStatus.Running;
        }

        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = StartCoroutine(Move());
        return BTStatus.Success;
    }
    Vector3 FindValidPosition()
    {
        NavMeshHit hit;
        if (NavMesh.SamplePosition(transform.position, out hit, 5.0f, NavMesh.AllAreas))
        {
            return hit.position;
        }
        return transform.position;
    }
    IEnumerator Move()
    {

        Vector3 randomPoint = GetRandomPointOnNavMesh();

        while (!agent.isOnNavMesh)
        {
            // 延迟一帧确保Agent已初始化
            Debug.Log("等待中");
            agent.enabled = false;
            yield return null;
            agent.enabled = true;
        }
        //animator.SetBool("Move", true);
        //agent.updateRotation = true;
        //agent.SetDestination(transform.position + randomPoint);
        //while (agent.pathPending || agent.remainingDistance > distance)
        //{
        //    yield return YieldTool.WaitForSeconds(0.2f);
        //}
        //animator.SetBool("Move",false);
        //agent.updateRotation = false;
        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);

        yield return currentIEnumerator = StartCoroutine(ToPosition(transform.position + randomPoint));

        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = StartCoroutine(Idle());
    }

    /// <summary>
    /// 怪物追击
    /// </summary>
    /// <returns></returns>
    BTStatus EnemyPursue()
    {
        if (enemyScript.isAttackOK || enemyScript.targetPlayer == null)
            return BTStatus.Failure;

        if (currentStatus >= EnemyStatus.isPursue)
            return BTStatus.Running;

        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = StartCoroutine(Pursue());
        return BTStatus.Success;
    }
    IEnumerator Pursue()
    {
        currentStatus = EnemyStatus.isPursue;

        animator.SetBool("Move", true);
        agent.updateRotation = true;
        agent.SetDestination(enemyScript.targetPlayer.transform.position);
        //目标丢失（玩家阵亡 / 敌人回池）时要能退出追击
        while (enemyScript.targetPlayer != null && (agent.pathPending || agent.remainingDistance > distance))
        {
            yield return YieldTool.WaitForSeconds(0.5f);
            //Debug.Log("角色坐标" + enemyScript.targetPlayer.transform.position);
            if (enemyScript.targetPlayer == null) break;
            agent.SetDestination(enemyScript.targetPlayer.transform.position);
            //yield return YieldTool.WaitForSeconds(0.2f);
        }
        animator.SetBool("Move", false);
        agent.updateRotation = false;
        currentStatus = EnemyStatus.None;
        //while (true)
        //    yield return StartCoroutine(ToPosition(enemyScript.targetPlayer.transform.position));

    }

    BTStatus EnemyAttack()
    {
        if (currentStatus >= EnemyStatus.isAttack)
            return BTStatus.Running;

        if (currentIEnumerator != null)
            StopCoroutine(currentIEnumerator);
        currentIEnumerator = StartCoroutine(Attack());
        return BTStatus.Success;
    }
    IEnumerator Attack()
    {
        currentStatus = EnemyStatus.isAttack;
        animator.SetBool("Move", false);
        agent.updateRotation = false;
        //agent.SetDestination(enemyScript.targetPlayer.transform.position);
        //enemyScript.NormalAttack();
        animator.SetTrigger("NormalAttack");
        while (
            enemyScript.animator.GetCurrentAnimatorStateInfo(1).normalizedTime < 0.9f)
        {
            yield return YieldTool.WaitForSeconds(0.2f);
        }
        animator.SetBool("Move", false);
        agent.updateRotation = false;
        currentStatus = EnemyStatus.None;
    }

    void OnAnimatorMove()
    {
        // 将来自动画系统的根运动位移应用于NavMeshAgent
        Vector3 rootPosition = animator.rootPosition;
        agent.nextPosition = rootPosition;

        // 让Agent控制朝向


        // 可选：直接使用根运动位移更新角色位置（确保与动画同步）
        // transform.position = rootPosition;

        controller.SimpleMove(enemyScript.EnemyVelocity);
    }

    public IEnumerator ToPosition(Vector3 position)
    {
        //Debug.Log(position);

        animator.SetBool("Move", true);
        agent.updateRotation = true;
        agent.SetDestination(position);
        while (agent.pathPending || agent.remainingDistance > distance)
        {
            yield return YieldTool.WaitForSeconds(0.2f);
        }
        animator.SetBool("Move", false);
        agent.updateRotation = false;
    }

    /// <summary>
    /// 获取限制在烘培地图范围内的随机点
    /// </summary>
    /// <returns></returns>
    Vector3 GetRandomPointOnNavMesh()
    {
        Vector3 randomPoint = new Vector3(
        Random.Range(min.x, max.x),
        0,
        Random.Range(min.z, max.z)
        );
        // 使用SamplePosition将随机点映射到最近的导航网格有效位置
        NavMeshHit hit; // 用于存储采样结果的信息
        float maxSampleDistance = max.magnitude; // 最大采样距离，可以理解为"搜索半径"

        // 进行采样：在randomPoint为中心，maxSampleDistance为半径的球体内，寻找最近的导航网格点
        if (NavMesh.SamplePosition(randomPoint, out hit, maxSampleDistance, NavMesh.AllAreas))
        {
            // 采样成功，返回找到的有效位置 (hit.position)
            return hit.position;
        }
        else
        {
            // 采样失败 如，随机点落在所有导航网格岛屿之外，返回初始位置作为保底
            Debug.LogWarning("未能找到有效的导航网格点，返回初始位置。");
            return Vector3.zero;
        }


    }

}
