using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//通用的提示面板
public class OneBtnTipPanel : BasePanel
{
    private Button btnSure; //确定按钮
    private Text txtInfo; //具体的提示内容

    protected override void Init()
    {
        base.Init();
        btnSure=GetControl<Button>("btnSure");
        txtInfo=GetControl<Text>("txtInfo");
    }

    public void SetTips(string text)=>txtInfo.text=text;

    protected override void ClickBtn(string btnName)
    {
        switch(btnName)
        {
            case "btnSure":
            UIMgr.Instance.HidePanel<OneBtnTipPanel>(false);
            break;
        }
    }

}
