using System.Collections;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 存储所有的角色名称
/// </summary>
public static class CharacterName
{
    public enum PlayerEnum
    {
        None,
        Human,
        Model
    }
    //下面或许不需要了
    
    /// <summary>
    /// 爱莉BGM
    /// </summary>
    public static string Elysia { get => "ElysiaAudio"; }

    /// <summary>
    /// 卢西娅EP
    /// </summary>
    public static string Lucia { get => "DAMIDAMI"; }
}

public static class Name
{
    public const string Elysia = "爱莉";
    public const string Lucia = "卢西娅";
}