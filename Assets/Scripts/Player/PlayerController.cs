//using Cinemachine;
using System.Collections;
using System.Collections.Generic;
using Unity.Mathematics;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Interactions;
using UnityEngine.InputSystem.XR;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;


public class PlayerController : SingletonMono<PlayerController>
{
    /// <summary>
    /// 角色控件类
    /// </summary>
    [System.Serializable]
    public class PlayerControllerInfo
    {
        [Header("角色名")]
        public CharacterName.PlayerEnum playerName;

        [Header("角色本体")]
        public GameObject playerObj;
        
        [Header("定位目标(可用于气泡定位)")]
        public Transform cameraTargetTransform;

        /// <summary>
        /// 角色动画组件
        /// </summary>
        [HideInInspector]public Animator animator;
        /// <summary>
        /// 角色控制器组件
        /// </summary>
        [HideInInspector]public CharacterController controller;
        /// <summary>
        /// 角色脚本
        /// </summary>
        [HideInInspector]public Player playerScript;
    }
    public List<PlayerControllerInfo> playerList;
    public PlayerControllerInfo[] playerArray;

    public GameObject playerObj;
    public Player playerScript;
    /// <summary>
    /// 控制中动画器
    /// </summary>
    Animator animator;
    /// <summary>
    /// 控制中控制器
    /// </summary>
    public CharacterController controller;
    public Transform cameraTargetTransform;
    public Transform cameraTransform;

    private Coroutine itemRangeCoroutine;
    private float lastItem;
    public GameObject itemRange;
    public GameObject itemTarget;

    /// <summary>E 键切换：固定镜头旋转（不再跟随鼠标转动）</summary>
    [DisplayOnly] public bool cameraRotationLocked = false;
    /// <summary>是否正在瞄准技能（瞄准期间强制固定镜头旋转并显示鼠标）</summary>
    [DisplayOnly] public bool isAiming = false;

    public float sprintValue=10f;

    float walkSpeed = 1f;
    float runSpeed = 2f;
    float turnSpeed = 7f;
    float mouseSensitivityX = 10f;
    float mouseSensitivityY = 20f;

    Vector2 moveInput;
    Vector2 deltaMouse;

    bool isRunning = false;

    protected override void Awake()
    {
        base.Awake();
        InitPlayerList();
    }
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        AniMove();
        AniRotate();
        HandleCameraLockInput();
        SyncCameraLookInput();
    }

    /// <summary>把「镜头是否允许旋转」同步给 Cinemachine 的鼠标输入源</summary>
    void SyncCameraLookInput()
    {
        if (CameraManager.Instance != null)
            CameraManager.Instance.SetLookInputEnabled(CanRotateCamera);
    }

    /// <summary>
    /// E 键切换镜头旋转是否固定；同时监控 UI 模式（打开菜单/暂停面板时退出瞄准）
    /// </summary>
    void HandleCameraLockInput()
    {
        if (CursorState.UIMode)
        {
            if (isAiming) CancelAiming();
            return;
        }

        if (Input.GetKeyDown(KeyCode.E))
            ToggleCameraLock();
    }

    /// <summary>切换镜头旋转锁定状态（E 键）</summary>
    public void ToggleCameraLock()
    {
        cameraRotationLocked = !cameraRotationLocked;
    }

    /// <summary>当前是否允许鼠标转动镜头：瞄准中或手动固定时不转</summary>
    public bool CanRotateCamera => !isAiming && !cameraRotationLocked && !CursorState.UIMode;

    private void FixedUpdate()
    {
        
    }
    /// <summary>
    /// 初始化角色列表
    /// </summary>
    void InitPlayerList()
    {
        foreach(var player in playerList)
        {
            player.animator = player.playerObj.GetComponent<Animator>();
            player.controller = player.playerObj.GetComponent<CharacterController>();
            player.playerScript = player.playerObj.GetComponent<Player>();
        }

        playerArray = playerList.ToArray();
        //Debug.Log("初始化完成");
    }

    /// <summary>
    /// 使用/切换 控制角色
    /// </summary>
    /// <param name="playerName"></param>
    public void ControlPlayer(CharacterName.PlayerEnum playerName)
    {
        PlayerControllerInfo player = playerList.Find(p => p.playerName == playerName);
        //修改唯一控制器中的控件
        PlayerController.Instance.playerObj = player.playerObj;
        if (playerScript != null) playerScript.aniMoveOn = false;//关闭前角色的移动控制
        PlayerController.Instance.playerScript = player.playerScript;
        playerScript.aniMoveOn = true;
        PlayerController.Instance.animator = player.animator;
        PlayerController.Instance.controller = player.controller;
        cameraTargetTransform = player.cameraTargetTransform;
        CameraManager.Instance.ChangeFollowAndLookat(CameraManager.Instance.PlayerCamera,player.playerObj.transform);

        EventManager.Instance.TriggerEvent(EventManager.GameEvent.EventPlayerChange, player.playerObj);
    }

    

    #region 获取输入函数
    public void GetMoveInput(InputAction.CallbackContext ctx)
    {
        moveInput = ctx.ReadValue<Vector2>();

    }

    public void GetRunInput(InputAction.CallbackContext ctx)
    {
        //if(isRunning) return;
        //if (ctx.ReadValueAsButton())
        //{
        //    StartCoroutine(Run)
        //}
    }

    public void GetLookInput(InputAction.CallbackContext ctx)
    {
        deltaMouse = ctx.ReadValue<Vector2>();

        //瞄准时强制固定镜头旋转；E 键可手动固定；菜单模式下不转
        if (!CanRotateCamera) return;

        PlayerCameraRotate();
    }

    public void ItemRelease(InputAction.CallbackContext ctx)
    {
        //获取按键
        int itemNum = ctx.control.name switch
        {
            "1" => 0,
            "2" => 1,
            "3" => 2,
            "leftShift"=>3,
            _ => 4
        };
        //按下后
        if (ctx.started)
        {
            //数字不能大于技能列表长度
            if (itemNum >= playerScript.items.Length)
                return;
            //判断技能是否为空
            if (playerScript.items[itemNum].ItemPrefab == null) return;


            //冲刺则直接释放(速度方向*冲刺系数)
            if (itemNum == 3)
            {
                playerScript.ItemRelease(itemNum, (playerObj.transform.position + (playerScript.playerVelocity.normalized * sprintValue)));
                
                return;
            }
            //若重复按下则取消瞄准，恢复镜头与鼠标状态
            if (lastItem == itemNum && itemRangeCoroutine != null)
            {
                CancelAiming();
                return;
            }
            //记录与范围
            lastItem = itemNum;
            if (itemRangeCoroutine != null)
                StopCoroutine(itemRangeCoroutine);
            SetAiming(true);
            itemRangeCoroutine = StartCoroutine(ShowRange(itemNum,playerScript.items[itemNum].range));
        }
            //if (playerScript.items[itemNum].range != 0)
            //{
            //    itemRange.transform.position = playerObj.transform.position;
            //    playerScript.itemRangeOn = true;
            //}


        //if (ctx.canceled)
        //{
        //    playerScript.itemRangeOn = false;
        //    playerScript.ItemRelease(itemNum);
        //}


    }

    IEnumerator ShowRange(int itemNum, float radius = 4f, float range = 180f)
    {
        //每帧让范围圈跟踪角色,释放地点跟踪鼠标
        itemRange.GetComponent<SectorIndicator>().radius = radius;
        itemRange.GetComponent<SectorIndicator>().angle = range;
        itemRange.SetActive(true);
        while (!Input.GetMouseButtonDown(0))
        {
            itemRange.transform.position = playerObj.transform.position;
            Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
            RaycastHit hitInfo;
            if (Physics.Raycast(ray, out hitInfo, 1000, (1 << 6)| (1 << 3)))
                itemTarget.transform.position = hitInfo.point;
            yield return null;
        }
        playerScript.ItemRelease(itemNum, itemTarget.transform.position);
        itemRange.SetActive(false);
        itemRangeCoroutine = null;
        SetAiming(false);
    }

    /// <summary>进入 / 退出瞄准状态（同步鼠标可见性与镜头旋转锁定）</summary>
    void SetAiming(bool aiming)
    {
        isAiming = aiming;
        CursorState.SetAiming(aiming);
    }

    /// <summary>取消当前技能瞄准（重复按键 / 打开菜单 / 被中断时）</summary>
    public void CancelAiming()
    {
        if (itemRangeCoroutine != null)
        {
            StopCoroutine(itemRangeCoroutine);
            itemRangeCoroutine = null;
        }
        if (itemRange != null) itemRange.SetActive(false);

        if (isAiming) SetAiming(false);
    }
    #endregion

    private void OnDisable()
    {
        //退出播放 / 禁用时把鼠标还给系统
        CursorState.Release();
    }

    private void OnApplicationFocus(bool hasFocus)
    {
        //窗口失焦时释放鼠标，重新获得焦点时恢复当前状态
        if (!hasFocus) CursorState.Release();
        else CursorState.Refresh();
    }

    /// <summary>
    /// 移动动画
    /// </summary>
    void AniMove()
    {
        float targetSpeed = walkSpeed;

        //animator.SetFloat("Vertical Speed", moveInput.magnitude * targetSpeed, 0.1f, Time.fixedDeltaTime);
        animator.SetFloat("Vertical Speed", moveInput.y * targetSpeed, 0.1f, Time.fixedDeltaTime);

    }

    void AniRotate()
    {
        animator.SetFloat("Turn Speed", moveInput.x * 0.8f, 0.1f, Time.fixedDeltaTime);

    }

    /// <summary>
    /// 角色相机旋转
    /// </summary>
    void PlayerCameraRotate()
    {
        if (cameraTargetTransform.eulerAngles.x - deltaMouse.y * mouseSensitivityX * Time.deltaTime > 88 && cameraTargetTransform.eulerAngles.x - deltaMouse.y * mouseSensitivityX * Time.deltaTime < 91 ||
            cameraTargetTransform.eulerAngles.x - deltaMouse.y * mouseSensitivityX * Time.deltaTime > 260 && cameraTargetTransform.eulerAngles.x - deltaMouse.y * mouseSensitivityX * Time.deltaTime < 280)
            return;

        cameraTargetTransform.Rotate(new Vector3(-deltaMouse.y * mouseSensitivityX * Time.deltaTime, 0, 0));
        cameraTargetTransform.Rotate(new Vector3(0, deltaMouse.x * mouseSensitivityY * Time.deltaTime, 0), Space.World);
    }

    /// <summary>
    /// 自定义角色移动、旋转
    /// </summary>
    public void OnAnimatorMove()
    {
        //Vector3 v = animator.velocity;
        //修正左右走动画的角度 //直接修改了动画clip的offset
        //if (Mathf.Abs(animator.GetFloat("Turn Speed")) >= 0.6)
        //{
        //    Matrix4x4 Rmatrix4X4 = Matrix4x4.Rotate(Quaternion.Euler(0, Mathf.Sign(moveInput.x) * 55, 0));
        //    v = Rmatrix4X4.MultiplyVector(v);
        //    //print(v);
        //}
        //controller.SimpleMove(v);
        controller.SimpleMove(playerScript.playerVelocity);

        #region//根据相机y轴角度，变换 输入向量
        Vector3 dir;
        dir = new Vector3(moveInput.x, 0f, moveInput.y);
        Matrix4x4 rotationMatrix = Matrix4x4.Rotate(Quaternion.Euler(0, cameraTransform.localEulerAngles.y, 0));
        dir = rotationMatrix.MultiplyVector(dir);

        //求角色方向向量与输入向量的夹角
        float rad = Vector3.SignedAngle(dir, playerObj.transform.forward, -playerObj.transform.up);
        //该项目下角色没有旋转动画，所以直接旋转相机偏移量
        float Trad = Vector3.SignedAngle(dir, new Vector3(cameraTransform.forward.x, 0, cameraTransform.forward.z).normalized, -playerObj.transform.up);
        rad = rad - Trad;

        #endregion
        //旋转
        if (Mathf.Abs(rad) < 180)
            playerObj.transform.Rotate(0, rad * turnSpeed * Time.fixedDeltaTime, 0);

    }

}
