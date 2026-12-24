using System;
using System.Collections;
using System.Collections.Generic;
using System.Xml.Linq;
using UnityEngine;

public class EventManager : SingletonMono<EventManager>
{
    /// <summary>
    /// 事件字典：使用委托存储监听方法
    /// </summary>
    private Dictionary<GameEvent, Action<object>> _eventDictionary = new Dictionary<GameEvent, Action<object>>();
    private Dictionary<GameEvent, Action<object, object>> _eventDictionary2P = new Dictionary<GameEvent, Action<object, object>>();

    /// <summary>
    /// 泛型订阅时生成的包装委托缓存。
    /// 泛型 Subscribe/Unsubscribe 每次调用都会 new 一个 lambda，
    /// 必须记住同一个包装实例，否则退订时永远匹配不上原委托，监听器会越积越多。
    /// </summary>
    private readonly Dictionary<(GameEvent, Delegate), Action<object>> _singleWrappers =
        new Dictionary<(GameEvent, Delegate), Action<object>>();
    private readonly Dictionary<(GameEvent, Delegate), Action<object, object>> _pairWrappers =
        new Dictionary<(GameEvent, Delegate), Action<object, object>>();
    /// <summary>
    /// 事件枚举
    /// </summary>
    public enum GameEvent
    {
        EventLevelOnChange,
        EventPlayerChange,
        EventOnStartPanel,
        EventOnStartGame,
        EventUIOnShow,
        EventUIOnClose,
        EventOnHpChange,
        EventItemOnRelease,//int 技能序号
        EventItemOnCD,     //float 剩余冷却时间
        EventItemOnReady,  //object null
        EventGetItem,
        EventOnEnemyDeath,
        EventOnMisionDescriptionChange,
        FogModeChange
    }

    // 新增泛型方法
    public void Subscribe<T>(GameEvent eventName, Action<T> listener)
    {
        if (listener == null) return;

        var key = (eventName, (Delegate)listener);
        if (_singleWrappers.ContainsKey(key)) return; // 重复订阅同一个监听器：忽略

        Action<object> wrapper = data =>
        {
            if (data is T typedData) listener(typedData);
        };
        _singleWrappers.Add(key, wrapper);
        Subscribe(eventName, wrapper);
    }

    public void Subscribe<T, U>(GameEvent eventName, Action<T, U> listener)
    {
        if (listener == null) return;

        var key = (eventName, (Delegate)listener);
        if (_pairWrappers.ContainsKey(key)) return;

        Action<object, object> wrapper = (data1, data2) =>
        {
            if (data1 is T typedData1 && data2 is U typedData2)
                listener(typedData1, typedData2);
        };
        _pairWrappers.Add(key, wrapper);

        if (!_eventDictionary2P.ContainsKey(eventName))
            _eventDictionary2P[eventName] = null;
        _eventDictionary2P[eventName] += wrapper;
    }
    /// <summary>
    /// 订阅/添加事件
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="listener"></param>
    public void Subscribe(GameEvent eventName, Action<object> listener)
    {

        if (_eventDictionary.TryGetValue(eventName, out Action<object> thisEvent))
        {
            thisEvent += listener;
            _eventDictionary[eventName] = thisEvent;
        }
        else
        {
            thisEvent += listener;
            _eventDictionary.Add(eventName, thisEvent);
        }
    }


    public void Unsubscribe<T>(GameEvent eventName, Action<T> listener)
    {
        if (listener == null) return;

        var key = (eventName, (Delegate)listener);
        if (!_singleWrappers.TryGetValue(key, out Action<object> wrapper)) return;

        _singleWrappers.Remove(key);
        Unsubscribe(eventName, wrapper);
    }
    public void Unsubscribe<T, U>(GameEvent eventName, Action<T, U> listener)
    {
        if (listener == null) return;

        var key = (eventName, (Delegate)listener);
        if (!_pairWrappers.TryGetValue(key, out Action<object, object> wrapper)) return;

        _pairWrappers.Remove(key);
        if (_eventDictionary2P.TryGetValue(eventName, out Action<object, object> thisEvent))
        {
            thisEvent -= wrapper;
            if (thisEvent == null)
                _eventDictionary2P.Remove(eventName);
            else
                _eventDictionary2P[eventName] = thisEvent;
        }
    }
    /// <summary>
    /// 取消订阅
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="listener"></param>
    public void Unsubscribe(GameEvent eventName, Action<object> listener)
    {
        if (_eventDictionary.TryGetValue(eventName, out Action<object> thisEvent))
        {
            thisEvent -= listener;
            if (thisEvent == null)
            {
                _eventDictionary.Remove(eventName);
            }
            else
            {
                _eventDictionary[eventName] = thisEvent;
            }
        }
    }

    /// <summary>
    /// 触发事件
    /// </summary>
    /// <param name="eventName"></param>
    /// <param name="eventData"></param>
    public void TriggerEvent(GameEvent eventName, object eventData = null)
    {
        if (_eventDictionary.TryGetValue(eventName, out Action<object> thisEvent))
        {
            thisEvent?.Invoke(eventData);
        }
        else
        {
            Debug.LogWarning($"未注册的事件: {eventName}");
        }
    }
    public void TriggerEvent(GameEvent eventName, object eventData1 = null, object eventData2=null)
    {
        if (_eventDictionary2P.TryGetValue(eventName, out Action<object, object> thisEvent))
        {
            thisEvent?.Invoke(eventData1, eventData2);
        }
        else
        {
            Debug.LogWarning($"未注册的事件: {eventName}");
        }
    }

    /// <summary>
    /// 清空所有事件监听（场景切换时调用）
    /// </summary>
    public void ClearAllEvents()
    {
        _eventDictionary.Clear();
        _eventDictionary2P.Clear();
        _singleWrappers.Clear();
        _pairWrappers.Clear();
        Debug.Log("所有事件监听已清空");
    }
}
