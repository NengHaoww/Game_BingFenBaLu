using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class GamePanel : UIBase<GamePanel>
{
    public Slider hpSlider;
    public TMP_Text hpText;

    public TMP_Text description;

    public RectTransform arrow;
    public float arrowDistance;
    public ItemInfo[] items => PlayerController.Instance.playerScript.items;
    public Image[] ItemIcon;
    public Image[] ItemWhiteImage;
    public TMP_Text[] ItemText;

    protected override void Awake()
    {
        base.Awake();
        PlayerChange(PlayerController.Instance.playerObj);
        arrow.sizeDelta = new Vector2(Screen.width*100/1920, Screen.height*100/1080);
    }
    private void OnEnable()
    {
        EventManager.Instance.Subscribe<float>(EventManager.GameEvent.EventOnHpChange, HpChange);
        EventManager.Instance.Subscribe<GameObject>(EventManager.GameEvent.EventPlayerChange, PlayerChange);
        EventManager.Instance.Subscribe<int, float>(EventManager.GameEvent.EventItemOnCD, UpdateItemCD);
        EventManager.Instance.Subscribe<ItemInfo>(EventManager.GameEvent.EventGetItem, UpdateItem);
        EventManager.Instance.Subscribe<string>(EventManager.GameEvent.EventOnMisionDescriptionChange, DescriptionChange);
    }
    private void OnDisable()
    {
        EventManager.Instance.Unsubscribe<float>(EventManager.GameEvent.EventOnHpChange, HpChange);
        EventManager.Instance.Unsubscribe<GameObject>(EventManager.GameEvent.EventPlayerChange, PlayerChange);
        EventManager.Instance.Unsubscribe<int, float>(EventManager.GameEvent.EventItemOnCD, UpdateItemCD);
        EventManager.Instance.Unsubscribe<ItemInfo>(EventManager.GameEvent.EventGetItem, UpdateItem);
        EventManager.Instance.Unsubscribe<string>(EventManager.GameEvent.EventOnMisionDescriptionChange, DescriptionChange);
    }

    public void Start()
    {

    }
    //缓存上一次血量显示，避免每帧拼接字符串（每帧会白白产生 GC）
    private int lastHpValue = -1;
    private int lastHpLimit = -1;

    private void Update()
    {
        UpdateGoal();

        int hpValue = Mathf.RoundToInt(hpSlider.value);
        int hpLimit = Mathf.RoundToInt(hpSlider.maxValue);
        if (hpValue == lastHpValue && hpLimit == lastHpLimit) return;

        lastHpValue = hpValue;
        lastHpLimit = hpLimit;
        hpText.text = (hpValue != 0 && hpLimit != 0) ? hpValue + "/" + hpLimit : "";
    }

    /// <summary>
    /// 切换角色时修改UI图标与参数
    /// </summary>
    /// <param name="playerObj"></param>
    public void PlayerChange(GameObject playerObj)
    {
        Player playerScript = playerObj.GetComponent<Player>();
        SliderChange(playerScript.hpLimit);
        HpChange(playerScript.hp);
        for(int i = 0; i < items.Length; i++)
        {
            ItemIcon[i].sprite = items[i].itemSprite;
            ItemWhiteImage[i].fillAmount = 0;
            ItemText[i].text = "";
        }
    }
    public void HpChange(float hp)
    {
        hpSlider.value = hp;
    }
    public void SliderChange(float hpLimit)
    {

        hpSlider.maxValue = hpLimit;
    }

    public void DescriptionChange(string description)
    {
        this.description.text = description;
    }

    public void UpdateItem(ItemInfo itemInfo)
    {
        for (int i = 0; i < items.Length; i++)
        {
            ItemIcon[i].sprite = items[i].itemSprite;
            ItemWhiteImage[i].fillAmount = 0;
            ItemText[i].text = "";
        }
    }
    public void UpdateItemCD(int num, float cd)
    {
        ItemText[num].text = cd.ToString();
        if (cd == 0f)
            ItemText[num].text = "";
        ItemWhiteImage[num].fillAmount = cd / items[num].CD;
    }

    public void UpdateGoal()
    {
        if(MapManager.Instance.mapGoal!=null)
        {
            arrow.position = Camera.main.WorldToScreenPoint(MapManager.Instance.mapGoal.transform.position);
            arrow.position = new Vector3(Mathf.Max(0 + arrowDistance, arrow.position.x), Mathf.Max(0 + arrowDistance, arrow.position.y), 0);
            arrow.position = new Vector3(Mathf.Min(Screen.width - arrowDistance, arrow.position.x), Mathf.Min(Screen.height - arrowDistance, arrow.position.y), 0);
        }
        else
            arrow.gameObject.SetActive(false);
    }
}
