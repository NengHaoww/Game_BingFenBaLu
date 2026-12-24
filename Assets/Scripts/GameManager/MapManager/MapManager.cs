using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Audio;

public class MapManager : SingletonMono<MapManager>
{
    /// <summary>
    /// 地图信息类
    /// </summary>
    [System.Serializable]
    public class Map
    {
        [Header("地图")]
        public GameObject mapObj;

        [Header("出生点")]
        public GameObject birthPoint;

        [Header("终点")]
        public GameObject mapGoal;
    }

    public Map[] maps;
    public GameObject mapObj;
    public GameObject birthPoint;
    public GameObject mapGoal;
    public string misionDescription = "";

    //关卡任务需求
    public int mision1=5;
    int mision1now=0;

    protected override void Awake()
    {
        base.Awake();
    }

    private void Start()
    {
        EventManager.Instance.Subscribe<int>(EventManager.GameEvent.EventOnStartGame, MapChange);
        EventManager.Instance.Subscribe<bool>(EventManager.GameEvent.EventOnStartPanel, LeaveMap);
        EventManager.Instance.Subscribe<GameObject>(EventManager.GameEvent.EventOnEnemyDeath, Map1Mision);
    }
    private void Update()
    {

    }

    private void OnDestroy()
    {
        EventManager.Instance.Unsubscribe<int>(EventManager.GameEvent.EventOnStartGame, MapChange);
        EventManager.Instance.Unsubscribe<bool>(EventManager.GameEvent.EventOnStartPanel, LeaveMap);
        EventManager.Instance.Unsubscribe<GameObject>(EventManager.GameEvent.EventOnEnemyDeath, Map1Mision);

    }
    /// <summary>
    /// 切换地图
    /// </summary>
    /// <param name="i">地图编号</param>
    public void MapChange(int i)
    {
        if (maps.Length <= i){ Debug.Log("未设置该编号的地图"); return; }

        mapObj = maps[i].mapObj;
        birthPoint = maps[i].birthPoint;
        mapGoal = maps[i].mapGoal;
        mapGoal.SetActive(false);

        //设置到重生点
        PlayerController.Instance.playerArray[i].playerScript.controller.enabled = false;
        //PlayerController.Instance.playerObj.transform.position = birthPoint.transform.position;
        PlayerController.Instance.playerArray[i].playerObj.gameObject.transform.position = birthPoint.transform.position;
        PlayerController.Instance.playerArray[i].playerScript.controller.enabled = true;

        ResetMision();

        misionDescription = i switch
        {
            0 => $"击败骷髅{mision1now}/{mision1}",

            _ => ""
        };
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnMisionDescriptionChange, misionDescription);
    }

    /// <summary>
    /// 离开地图
    /// </summary>
    /// <param name="isLeave"></param>
    public void LeaveMap(bool isLeave)
    {
        if (isLeave)
        {
            mapObj = null;
            birthPoint = null;
            mapGoal = null;
        }
    }


    /// <summary>
    /// 地图任务
    /// </summary>
    /// 
    public void ResetMision()
    {
        mision1now = 0;
    }

    public void Map1Mision(GameObject enemyObj)
    {
        if (mapObj != maps[0].mapObj) return;
        if (enemyObj.GetComponent<EnemyBase>().enemyName==EnemyName.Skeleton)
        {
            mision1now++;
            misionDescription = $"击败骷髅{mision1now}/{mision1}";
            EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnMisionDescriptionChange, misionDescription);
        }

        if(mision1now == mision1)
            mapGoal.SetActive(true);
    }

}
