using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// 技能信息类
/// </summary>
[System.Serializable]
public class ItemInfo
{
    public enum ItemType { Item, Skill }
    public ItemType type = ItemType.Item;
    public Sprite itemSprite = null;
    [DisplayOnly] public bool IsCD = false;
    public float CD = 0;
    public float range = 0;
    public float radius = 0;
    public bool isFollow = true;
    public GameObject ItemPrefab;

    
    
}
