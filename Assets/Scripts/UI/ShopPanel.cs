using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//商店面板
public class ShopPanel : BasePanel
{
    private Button btnClose; //关闭按键

    [SerializeField]private Transform contentTrans; //shopCell的父transform

    protected override void Init()
    {
        base.Init();

        btnClose=GetControl<Button>("btnClose");
    }

    protected override void ClickBtn(string btnName)
    {
        switch(btnName)
        {
            case "btnClose":
            UIMgr.Instance.HidePanel<ShopPanel>();
            break;
        }
    }

    //初始化所有商品的信息
    public override void Show()
    {
        foreach(var shopItem in GameDataMgr.Instance.listShopItems)
        {
            ABMgr.Instance.LoadRes<GameObject>("ui", "ShopCell", (obj) =>
            {
                ShopCell shopCell=Instantiate(obj,contentTrans).GetComponent<ShopCell>();
                shopCell.Init(shopItem);
            },true);
        }
    }
}
