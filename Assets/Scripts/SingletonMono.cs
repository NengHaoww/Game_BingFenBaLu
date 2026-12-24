using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;


/// <summary>
/// 单例类基类
/// </summary>
/// <typeparam name="T"></typeparam>
public class SingletonMono<T> : MonoBehaviour where T : MonoBehaviour
{
    private static T instance;

    public static T Instance
    {
        get
        {
            if (instance == null)
            {
                //动态创建 动态挂载
                //在场景上创建空物体 为对象改名
                GameObject obj = new GameObject(typeof(T).ToString());
                //得到T脚本的类名 为对象改名
                //obj.name = typeof(T).ToString();
                //动态挂载对应的 脚本
                instance = obj.AddComponent<T>();
                //过场景时不移除对象
                DontDestroyOnLoad(obj);
            }
            return instance;
        }
    }

    protected virtual void Awake()
    {
        instance = this as T;
    }
}
