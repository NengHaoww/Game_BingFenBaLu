using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Unity.VisualScripting;
using UnityEngine;

public class FogObject : MonoBehaviour
{
    [Header("注意为物体添加新材质")]public Material material;
    [Header("原材质")]public Material materialOrigin;
    Renderer[] rendererList;
    private void Awake()
    {

    }
    private void OnDestroy()
    {

    }


    private void Start()
    {
        if (material == null)
        {
            Debug.Log(gameObject.name + " No New Material");
            return;
        }
        if (materialOrigin == null)
        {
            Debug.Log(gameObject.name + " No Origin Material");
            return;
        }
        //ShaderOn(FogManager.Instance.b);

        //EventManager.Instance.Subscribe<bool>(EventManager.GameEvent.FogModeChange, ShaderOn);//注册切换fog模式时事件
    }
    void Update()
    {

    }

    /// <summary>
    /// 修改物品的FogShader
    /// </summary>
    /// <param name="b"></param>
    void ShaderOn(bool b)
    {
        foreach (Renderer renderer in rendererList)
        {
            if (b)
            {
                renderer.material = material;
            }
            else
                renderer.material = materialOrigin;

        }
    }
}
