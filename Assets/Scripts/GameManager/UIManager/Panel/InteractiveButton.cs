using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InteractiveButton : UIBase<InteractiveButton>
{
    public TextMeshProUGUI Text;
    public Image image;

    protected override void Awake()
    {
        base.Awake();
        if (Text == null)
            Text = GetComponentInChildren<TextMeshProUGUI>();
    }
    public override void OnShow()
    {
        base.OnShow();
        Text.text = "F拾取";
        image.fillAmount = 0;
    }
    //private void Update()
    //{



    //}


    public void AlterText(string text)
    {
        Text.text = text;
    }
}
