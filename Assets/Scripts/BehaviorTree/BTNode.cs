using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// 1. 基础节点类
public abstract class BTNode
{
    public BTNode nextNode;
    public abstract BTStatus Execute();
}

public enum BTStatus
{
    Success,
    Failure,
    Running
}

// 带运行节点记忆的行为树管理器
//public class BehaviorTree
//{
//    private BTNode root;
//    private BTNode runningNode; // 记录当前运行中的节点
//    private BTStatus treeStatus;

//    public BehaviorTree(BTNode rootNode)
//    {
//        root = rootNode;
//        runningNode = null;
//        treeStatus = BTStatus.Success;
//    }

//    public BTStatus UpdateTree()
//    {
//        //// 如果有正在运行的节点，先执行它
//        //if (runningNode != null)
//        //{
//        //    treeStatus = runningNode.Execute();

//        //    // 如果运行节点完成了，清理它
//        //    if (treeStatus != BTStatus.Running)
//        //    {
//        //        runningNode = null;
//        //    }

//        //    return treeStatus;
//        //}

//        // 否则从根节点开始执行
//        treeStatus = root.Execute();

//        return treeStatus;
//    }

    //public void ReturnRunningNode(BTNode node)
    //{
    //    if (runningNode != null)
    //        return;
    //    runningNode = node;
    //}
//}

/// <summary>
/// 控制节点 - 选择器（OR逻辑）
/// </summary>
public class Selector : BTNode
{
    private List<BTNode> children = new List<BTNode>();

    public void AddChild(BTNode node) => children.Add(node);

    public override BTStatus Execute()
    {
        foreach (var child in children)
        {
            var result = child.Execute();
            if (result != BTStatus.Failure)
                return result;
        }
        return BTStatus.Failure;
    }
}

/// <summary>
/// 控制节点 - 序列（AND逻辑）
/// </summary>
public class Sequence : BTNode
{
    private List<BTNode> children = new List<BTNode>();

    public void AddChild(BTNode node) => children.Add(node);

    public override BTStatus Execute()
    {
        foreach (var child in children)
        {
            var result = child.Execute();
            if (result != BTStatus.Success)
                return result;
        }
        return BTStatus.Success;
    }
}

/// <summary>
/// 条件节点
/// </summary>
public class Condition : BTNode
{
    private Func<bool> checkFunction;

    public Condition(Func<bool> check) => checkFunction = check;

    public override BTStatus Execute()
    {
        return checkFunction() ? BTStatus.Success : BTStatus.Failure;
    }
}

/// <summary>
/// 行为节点
/// </summary>
public class ActionNode : BTNode
{
    private Func<BTStatus> actionFunction;

    public ActionNode(Func<BTStatus> action) => actionFunction = action;

    public override BTStatus Execute()
    {
        return actionFunction?.Invoke() ?? BTStatus.Failure;
    }
}

// 随机选择节点 - 随机执行一个成功子节点
public class RandomSelector : BTNode
{
    private List<BTNode> children = new List<BTNode>();
    private System.Random random;
    private int lastSelectedIndex = -1;

    public RandomSelector(int seed = 0)
    {
        random = seed == 0 ? new System.Random() : new System.Random(seed);
    }

    public void AddChild(BTNode node) => children.Add(node);

    public override BTStatus Execute()
    {
        if (children.Count == 0)
            return BTStatus.Failure;

        // 随机选择一个子节点执行
        int index = random.Next(0, children.Count);
        lastSelectedIndex = index;

        return children[index].Execute();
    }

    public int GetLastSelectedIndex() => lastSelectedIndex;
}