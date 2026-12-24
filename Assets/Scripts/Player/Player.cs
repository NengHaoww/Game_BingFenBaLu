using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.InputSystem.XR;
using UnityEngine.TextCore.Text;
using static ItemInfo;

/// <summary>
/// 可控角色类
/// </summary>
public class Player : MonoBehaviour,IDamage
{
    //角色信息
    public Animator animator;
    public Vector3 playerVelocity=> animator.velocity + alterVelocity;
    public Vector3 alterVelocity;
    public float hpLimit;
    [DisplayOnly]public float hpDisplay;
    private float Hp;
    public float hp
    {
        get { return Hp; }
        set 
        {
            if(value<=0) value = 0;
            if(value>=hpLimit) value = hpLimit;
            Hp = value; 
            if(PlayerController.Instance.playerScript!=null)//确保首次进入游戏时playerScript不为空
                EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnHpChange, PlayerController.Instance.playerScript.hp);
        }
    }
    private bool isDamaging = false;
    private bool isStepBack = false;

    [SerializeField]
    public ItemInfo[] items = new ItemInfo[3];

    /// <summary>
    /// 控制角色的OnAnimatorMove函数
    /// </summary>
    [DisplayOnly]public bool aniMoveOn = false;
    [DisplayOnly]public bool itemRangeOn = false;

    public NavMeshAgent agent;
    public CharacterController controller;

    private void Awake()
    {
        InitItemsArray();

        gameObject.tag = TagName.Player.ToString();

        if(animator == null )
            animator = GetComponent<Animator>();

        if (agent == null)
            agent = GetComponent<PlayerAI>().agent;
        if (controller == null)
            controller = GetComponent<CharacterController>();
    }
    private void Start()
    {
        hp = hpLimit;
    }

    private void OnEnable()
    {
        //重置受击变色（只清除属性块，不改共享材质）
        RendererTint.Clear(GetTintRenderers());
    }

    /// <summary>
    /// 受击变色只应作用于角色本体，排除视野锥 / 范围指示器这类挂在角色下的辅助渲染器
    /// </summary>
    private Renderer[] GetTintRenderers()
    {
        Renderer[] all = GetComponentsInChildren<Renderer>(true);
        List<Renderer> result = new List<Renderer>(all.Length);
        foreach (Renderer r in all)
        {
            if (r.GetComponentInParent<VisionConeView>() != null) continue;
            if (r.GetComponentInParent<SectorIndicator>() != null) continue;
            result.Add(r);
        }
        return result.ToArray();
    }
    private void Update()
    {
        hpDisplay = hp;
        //if (itemRangeOn) ReleaseRange();
    }

    void InitItemsArray()
    {
        foreach (var item in items)
        {
            item.IsCD = false;
            if (item.type == ItemType.Skill && item.ItemPrefab == null) Debug.LogWarning(GetType().Name + "has no prefab");
        }
    }


    #region 技能周期
    /// <summary>
    /// 显示技能范围
    /// </summary>
    //public void ReleaseRange()
    //{
    //    Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);

    //}
    public void ItemRelease(int itemNum, Vector3 itemPosition)
    {
        //冷却中
        if (items[itemNum].IsCD) return;
        //生成技能obj
        items[itemNum].ItemPrefab.GetComponent<ItemBase>().origin = transform.position;
        items[itemNum].ItemPrefab.GetComponent<ItemBase>().target = itemPosition;
        GameObject itemObj = Instantiate(items[itemNum].ItemPrefab);
        //跟随角色
        if (items[itemNum].isFollow)
        {
            itemObj.transform.SetParent(gameObject.transform);
            itemObj.GetComponent<ItemBase>().target = transform.InverseTransformPoint(itemPosition);
        }
            //0范围
            //if (items[itemNum].range == 0) itemPosition = gameObject.transform.position;
            //itemObj.transform.position = itemPosition;
        if (itemNum == 3)
        {
            itemObj.GetComponent<Sprint>().PlayerSprint(gameObject);
        }

        CoolDown(itemNum);
        if(items[itemNum].type == ItemType.Item)
        {
            items[itemNum].ItemPrefab = null;
            items[itemNum].itemSprite = null;
            EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventGetItem, items[itemNum]);
        }
    }

    /// <summary>
    /// 技能冷却方法
    /// </summary>
    /// <param name="num">技能序号</param>
    public void CoolDown(int num)
    {
        items[num].IsCD = true;
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventItemOnRelease, num);
        StartCoroutine(WaitCD(num, items[num].CD));
    }
    public IEnumerator WaitCD(int num, float time)
    {

        for (; time >= 1; time--)
        {
            EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventItemOnCD, num, (float)(int)time);
            yield return YieldTool.WaitForSeconds(1f);
        }
        for (; time > 0; time -= 0.1f)
        {
            EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventItemOnCD, num, (float)Math.Round(time, 1));
            yield return YieldTool.WaitForSeconds(0.1f);
        }
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventItemOnCD, num, 0f);
        ItemReady(num);
    }
    void ItemReady(int num)
    {
        items[num].IsCD = false;
        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventItemOnReady, null);
    }
    #endregion


    /// <summary>
    /// 动画移动触发
    /// </summary>
    private void OnAnimatorMove()
    {
        if (aniMoveOn)
        {
            PlayerController.Instance.OnAnimatorMove();
            //print(gameObject.name);
        }
        else
        {
            Vector3 rootPosition = animator.rootPosition;
            agent.nextPosition = rootPosition;

            controller.SimpleMove(playerVelocity);
        }
    }

    #region IDamage接口
    public void Damage(float value)
    {
        if (isDamaging)
            return;

        hp -= value;
        if (!gameObject.activeSelf) return;
        StartCoroutine(WaitDamage(0.6f));
        StartCoroutine(PlayerColorChange(Color.red, 0.3f, true));
    }
    /// <summary>
    /// 给予某方向的瞬时速度(用于击退效果)
    /// </summary>
    /// <param name="direction">方向</param>
    /// <param name="value">初始速度</param>
    /// <param name="a">阻尼加速度</param>
    /// <param name="t">持续时间</param>
    public void StepBack(Vector3 direction, float value = 5, float a = 2f, float t = 0.2f, float CDt = 0.6f)
    {
        if (!gameObject.activeSelf) return;
        if (isStepBack)
            return;
        StartCoroutine(AddvVelocity(direction, value, a, t, CDt));
    }
    #endregion
    /// <summary>
    /// 改变角色材质颜色
    /// </summary>
    /// <param name="targetColor"></param>
    /// <param name="costTime"></param>
    /// <param name="isReturn">改色后是否回到原来颜色</param>
    /// <param name="staticTime">改色后等待时间</param>
    /// <returns></returns>
    IEnumerator PlayerColorChange(Color targetColor, float costTime, bool isReturn=false, float staticTime=0)
    {
        //通过 MaterialPropertyBlock 染色，只影响当前角色，不修改共享材质
        Renderer[] renderers = GetTintRenderers();

        float elapsedTime = 0;
        while (elapsedTime < costTime)
        {
            RendererTint.SetColor(renderers, Color.Lerp(Color.white, targetColor, elapsedTime / costTime));
            elapsedTime += Time.deltaTime;
            yield return null;
        }
        RendererTint.SetColor(renderers, targetColor);

        if (isReturn)
        {
            yield return YieldTool.WaitForSeconds(staticTime);
            while (elapsedTime > 0)
            {
                RendererTint.SetColor(renderers, Color.Lerp(Color.white, targetColor, elapsedTime / costTime));
                elapsedTime -= Time.deltaTime;
                yield return null;
            }
            RendererTint.Clear(renderers);
        }
    }

    /// <summary>
    /// 受伤间隔，尽量与改变颜色时间相等，isReturn若为true时记得waitTime为costTime*2
    /// </summary>
    /// <param name="waitTime"></param>
    /// <returns></returns>
    IEnumerator WaitDamage(float waitTime)
    {
        isDamaging = true;
        yield return YieldTool.WaitForSeconds(waitTime);
        isDamaging = false;
    }

    IEnumerator AddvVelocity(Vector3 d, float v, float a, float t, float CDt)
    {
        isStepBack = true;

        //CharacterController controller = gameObject.GetComponent<CharacterController>();
        //for (float i=t; i>0&&v>0;i-= Time.deltaTime)
        while (t > 0 && v > 0)
        {
            //controller.Move(d * v * Time.deltaTime + controller.velocity * Time.deltaTime);
            //print(d * v * Time.deltaTime + controller.velocity * Time.deltaTime);
            //t -= Time.deltaTime;
            //v -= a * Time.deltaTime;
            //yield return null;

            alterVelocity = d * v;
            t -= Time.deltaTime;
            v -= a * Time.deltaTime;
            yield return null;
        }
        alterVelocity = Vector3.zero;
        yield return YieldTool.WaitForSeconds(CDt);
        isStepBack = false;
    }
}
