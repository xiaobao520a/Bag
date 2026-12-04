using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//提示面板
public class TipsPanel : BasePanel
{
    private Image imgIcon;
    private Text txtName;
    private Text txtNum;
    private Text txtTips;

    protected override void Init()
    {
        base.Init();

        imgIcon=GetControl<Image>("imgIcon");
        txtName=GetControl<Text>("txtName");
        txtNum=GetControl<Text>("txtNum");
        txtTips=GetControl<Text>("txtTips");

    }
    public void Init(Item item,Sprite sprite,int num)
    {
        imgIcon.sprite=sprite;
        txtName.text=item.name;
        txtNum.text=num.ToString();
        txtTips.text=item.tips;
    }



}
