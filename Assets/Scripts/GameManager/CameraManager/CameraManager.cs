using Cinemachine;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraManager : SingletonMono<CameraManager>
{
    public CinemachineVirtualCamera PlayerCamera;
    public CinemachineVirtualCamera WorldCamera;
    public GameObject WorldPoint;
    public float rotateSpeed=1;
    public GameObject LevelCamera;

    [Header("镜头随鼠标旋转的输入（PlayerCamera 上的 CinemachineInputProvider）")]
    public CinemachineInputProvider[] lookInputProviders;

    private bool lookInputEnabled = true;

    protected override void Awake()
    {
        base.Awake();
        EventManager.Instance.Subscribe<bool>(EventManager.GameEvent.EventOnStartPanel, SwitchWorldCamera);
    }

    /// <summary>
    /// 开启 / 冻结镜头随鼠标水平旋转。
    /// 镜头环绕角度由 Cinemachine 的 OrbitalTransposer.m_XAxis 经 CinemachineInputProvider 读取鼠标驱动，
    /// 所以必须从输入源上关掉，光拦 PlayerController 里的旋转是拦不住的。
    /// </summary>
    public void SetLookInputEnabled(bool enabled)
    {
        if (lookInputEnabled == enabled) return;
        lookInputEnabled = enabled;

        if (lookInputProviders == null) return;
        foreach (CinemachineInputProvider provider in lookInputProviders)
        {
            if (provider != null) provider.enabled = enabled;
        }
    }
    private void Update()
    {
        RotateWorldCamera();
    }

    private void OnDestroy()
    {
        EventManager.Instance.Unsubscribe<bool>(EventManager.GameEvent.EventOnStartPanel, SwitchWorldCamera);
    }

    public void SwitchWorldCamera(bool isWorld)
    {
        WorldCamera.Priority = isWorld ? 100:0 ;
    }
    public void ChangeFollowAndLookat(CinemachineVirtualCamera camera,Transform Target)
    {
        camera.Follow = Target;
        camera.LookAt = Target;
    }

    public void MoveCamera(GameObject camera,Vector3 vector3)
    {
        camera.gameObject.transform.position += vector3;
    }

    private void RotateWorldCamera()
    {
        WorldPoint.transform.Rotate(Vector3.up * rotateSpeed * Time.deltaTime);
    }
}
