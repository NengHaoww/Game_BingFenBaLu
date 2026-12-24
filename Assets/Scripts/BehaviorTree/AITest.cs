using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AITest : MonoBehaviour
{
    private BTNode behaviorTree;
    private Transform player;
    private float attackRange = 5f;
    private float detectionRange = 10f;

    void Start()
    {
        BuildBehaviorTree();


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

        // 巡逻行为
        var patrolAction = new ActionNode(Patrol);

        // 构建完整树结构
        //root.AddChild(attackSequence);
        //root.AddChild(chaseSequence);
        root.AddChild(patrolAction);

        behaviorTree = root;
    }

    void FixedUpdate()
    {
        behaviorTree?.Execute();
    }

    // 条件检查方法
    bool IsPlayerInAttackRange() =>
        Vector3.Distance(transform.position, player.position) <= attackRange;

    bool IsPlayerVisible() =>
        Vector3.Distance(transform.position, player.position) <= detectionRange;

    // 行为方法
    BTStatus AttackPlayer()
    {
        // 攻击逻辑
        Debug.Log("攻击玩家！");
        return BTStatus.Success;
    }

    BTStatus ChasePlayer()
    {
        // 追击逻辑
        Vector3 direction = (player.position - transform.position).normalized;
        transform.position += direction * 3f * Time.deltaTime;
        return BTStatus.Running;
    }

    BTStatus Patrol()
    {
        // 巡逻逻辑
        Debug.Log("执行巡逻");
        Animator ani = gameObject.GetComponent<Animator>();
        if (ani.GetCurrentAnimatorStateInfo(0).IsName("Walk") &&
        ani.GetCurrentAnimatorStateInfo(0).normalizedTime < 1.0f)
        {
            Debug.Log("Running");
            return BTStatus.Running;
        }
        ani.SetLayerWeight(0, 0);
        ani.SetLayerWeight(1, 1);
        ani.SetTrigger("Walk");
        return BTStatus.Running;
    }
}
