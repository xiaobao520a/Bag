using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//主面板
public class MainPanel:BasePanel
{
    //按键相关
    private Button btnShop; //商城按键
    private Button btnSkill; //技能按键
    private Button btnRole; //角色按键
    private Button btnAddMoney; //加钱按钮
    private Button btnAddGem; //加宝石按钮
    private Button btnAddEnergy; //加能量按钮

    //文本相关
    private Text txtName; //名字文本
    private Text txtLevel; //等级文本
    private Text txtMoney; //钱文本
    private Text txtGem;  //宝石文本
    private Text txtEnergy; //能量文本


    protected override void Init()
    {
        base.Init();

        btnShop=GetControl<Button>("btnShop");
        btnSkill=GetControl<Button>("btnSkill");
        btnRole=GetControl<Button>("btnRole");
        btnAddMoney=GetControl<Button>("btnAddMoney");
        btnAddGem=GetControl<Button>("btnAddGem");
        btnAddEnergy=GetControl<Button>("btnAddEnergy");


        txtName=GetControl<Text>("txtName");
        txtLevel=GetControl<Text>("txtLevel");
        txtMoney=GetControl<Text>("txtMoney");
        txtGem=GetControl<Text>("txtGem");
        txtEnergy=GetControl<Text>("txtEnergy");

    }

    //为各个按键绑定事件
    protected override void ClickBtn(string btnName)
    {
        switch(btnName)
        {
            //商城按键
            case "btnShop":
            UIMgr.Instance.ShowPanel<ShopPanel>(E_UILayer.Top,null,true);
            break;

            //角色/背包按键
            case "btnRole":
            UIMgr.Instance.ShowPanel<BagPanel>(E_UILayer.Top,null,true);
            UIMgr.Instance.ShowPanel<RolePanel>(E_UILayer.Top,null,true);
            break;

            //加钱
            case "btnAddMoney":
            GameDataMgr.Instance.ChangeMoney(1000);
            break;

            //加宝石
            case "btnAddGem":
            GameDataMgr.Instance.ChangeGem(1000);
            break;

            //加能量
            case "btnAddEnergy":
            GameDataMgr.Instance.ChangeEnergy(1000);
            break;
        }
    }

    public override void Show()
    {
        //显示主面板的时候去更新信息
        txtName.text=GameDataMgr.Instance.playerInfo.name;
        txtLevel.text=GameDataMgr.Instance.playerInfo.level.ToString();
        txtMoney.text=GameDataMgr.Instance.playerInfo.money.ToString();
        txtGem.text=GameDataMgr.Instance.playerInfo.gem.ToString();
        txtEnergy.text=GameDataMgr.Instance.playerInfo.energy.ToString();

        //添加对应监听
        EventCenter.Instance.AddListener<int>(E_EventType.MoneyChanged,OnMoneyChanged);
        EventCenter.Instance.AddListener<int>(E_EventType.GemChanged,OnGemChanged);
        EventCenter.Instance.AddListener<int>(E_EventType.EnergyChanged,OnEnergyChanged);
    }

    public override void Hide()
    {
        //退订
        EventCenter.Instance.RemoveListener<int>(E_EventType.MoneyChanged,OnMoneyChanged);
        EventCenter.Instance.RemoveListener<int>(E_EventType.GemChanged,OnGemChanged);
        EventCenter.Instance.RemoveListener<int>(E_EventType.EnergyChanged,OnEnergyChanged);
    }

    private void OnMoneyChanged(int val)=>
        txtMoney.text=val.ToString();

    private void OnGemChanged(int val)=>
        txtGem.text=val.ToString();

    private void OnEnergyChanged(int val)=>
        txtEnergy.text=val.ToString();

    

}
