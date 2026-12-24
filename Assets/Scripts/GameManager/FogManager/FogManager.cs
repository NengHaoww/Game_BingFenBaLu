using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using static EventManager;

public class FogManager : SingletonMono<FogManager>
{
    public Transform FogStart;
    public Transform FogEnd;

    //[Reload("Assets/Resources/Shader/Fog/NewLit.shader")]
    //public Shader FogShaderOn;
    //[Reload("Packages/com.unity.render-pipelines.universal/Shaders/Lit.shader")]
    //public Shader FogShaderOff;
    public bool b=false;//开关

    public Shader CurrentShader;

    [Range(0, 360f)] public float ConeAngle;
    public float ConeDistance;

    protected override void Awake()
    {
        base.Awake();
        //CurrentShader = FogShaderOn;
    }

    void Update()
    {
        Shader.SetGlobalVector("_Origin", FogStart.position);
        Shader.SetGlobalVector("_Target", FogEnd.position);

        Shader.SetGlobalFloat("_Angle", ConeAngle);
        Shader.SetGlobalFloat("_Distance", ConeDistance);

        //E 键让给「固定镜头旋转」使用，雾模式开关（原型）改到 T 键
        if (Input.GetKeyDown(KeyCode.T))
            SwitchFog();
    }

    public void SwitchFog()
    {
        //if (b) CurrentShader = FogShaderOn;
        //else CurrentShader = FogShaderOff;
        //if (b) Shader.SetGlobalInt("_bool", 1);
        //else Shader.SetGlobalInt("_bool", 0);
        FogManager.Instance.b = !FogManager.Instance.b;
        EventManager.Instance.TriggerEvent(GameEvent.FogModeChange, FogManager.Instance.b);//触发切换fog模式时事件
        print(b);
    }
}
