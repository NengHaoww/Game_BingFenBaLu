using System.Collections;
using System.Collections.Generic;
using UnityEngine;


public enum EnemyName
{
    Skeleton,
}


public abstract class EnemyBase : MonoBehaviour, IDamage
{
    //自身属性
    public EnemyName enemyName = EnemyName.Skeleton;
    public Vector3 EnemyVelocity => animator.velocity + alterVelocity;
    public Vector3 alterVelocity;
    public float hpLimit;
    [DisplayOnly] public float hpDisplay;
    private float Hp;
    public float hp
    {
        get { return Hp; }
        set
        {
            if (value <= 0) { value = 0; OnDeath(); }
            if (value >= hpLimit) value = hpLimit;
            Hp = value;
            //if (PlayerController.Instance.playerScript != null)//确保首次进入游戏时playerScript不为空
            //    EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnHpChange, PlayerController.Instance.playerScript.hp);
        }
    }
    private bool isDamaging = false;
    private bool isStepBack = false;

    public System.Action<GameObject> OnDeathEvent;

    //对玩家状态
    public bool isDetectPlayer;
    public bool isAttackOK;
    //所需挂载
    public GameObject[] weaponBoxArray1;
    public Animator animator;
    public CharacterController controller;

    public GameObject targetPlayer;

    /// <summary>缓存子渲染器，受击变色时不用每次 GetComponentInChildren</summary>
    private Renderer[] renderers;

    protected virtual void Awake()
    {
        //缓存渲染器（排除侦测范围扇形等辅助渲染器，受击变色只作用在敌人本体上）
        List<Renderer> tintRenderers = new List<Renderer>();
        foreach (Renderer r in GetComponentsInChildren<Renderer>(true))
        {
            if (r.GetComponentInParent<SectorIndicator>() != null) continue;
            tintRenderers.Add(r);
        }
        renderers = tintRenderers.ToArray();

        //添加tag
        gameObject.tag = TagName.Enemy.ToString();

        //初始化攻击Trigger数组
        foreach (var weapon in weaponBoxArray1)
        {
            weapon.tag = TagName.EnemyWeapon.ToString();
        }

        //防空
        if(animator == null)
            animator = GetComponent<Animator>();
        if (controller == null)
            controller = GetComponent<CharacterController>();

        //初始化材质颜色
        //Renderer renderer = gameObject.GetComponentInChildren<Renderer>();
        //for (int i = 0; i < renderer.sharedMaterials.Length; i++)
        //{
        //    renderer.sharedMaterials[i].color = Color.white;
        //}
    }

    private void Start()
    {
        //初始化血量
        //hp = hpLimit;
    }

    private void OnEnable()
    {
        //初始化血量
        hp = hpLimit;
        //清除受击变色（只清除属性块，不改共享材质）
        RendererTint.Clear(renderers);
        //敌人从对象池取出时回到初始状态，避免携带上一次生命的检测结果 / 目标
        targetPlayer = null;
        isDetectPlayer = false;
        isAttackOK = false;
        alterVelocity = Vector3.zero;

        animator.speed = 1;
    }
    private void Update()
    {
        //实时显示血量
        hpDisplay = hp;
    }

    protected virtual void OnDeath()
    {
        // 触发死亡事件
        OnDeathEvent?.Invoke(gameObject);

        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventOnEnemyDeath, gameObject);
        //Destroy(gameObject);
    }

    public virtual void NormalAttack()
    {
        animator.SetTrigger("NormalAttack");
    }

    #region IDamage接口
    public void Damage(float value)
    {
        if (isDamaging)
            return;
        if (hp <= 0f)
            return; //已经死亡，避免重复触发死亡事件（任务计数 / 回池）

        hp -= value;
        if (!gameObject.activeSelf) return;
        StartCoroutine(WaitDamage(1f));
        StartCoroutine(PlayerColorChange(Color.red, 0.5f, true));
    }
    /// <summary>
    /// 给予某方向的瞬时速度(用于击退效果)
    /// </summary>
    /// <param name="direction">方向</param>
    /// <param name="value">初始速度</param>
    /// <param name="a">阻尼加速度</param>
    /// <param name="t">持续时间</param>
    public void StepBack(Vector3 direction, float value, float a, float t, float CDt)
    {
        if(!gameObject.activeSelf) return;
        if (isStepBack)
            return;
        StartCoroutine(AddvVelocity(direction, value, a, t, CDt));
    }
    #endregion

    IEnumerator PlayerColorChange(Color targetColor, float costTime, bool isReturn = true, float staticTime = 0)
    {
        //通过 MaterialPropertyBlock 染色，避免每次受击实例化两份材质（会泄漏）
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
