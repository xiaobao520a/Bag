using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

//背包的页签状态的枚举
public enum E_BagType
{
    Item, //道具
    Equip, //武器
    Fragment //碎片
}

public class BagPanel : BasePanel
{
    private Button btnClose; //关闭按键

    //Toggle相关
    private Toggle togItem; //商品tog
    private Toggle togEquip; //装备tog
    private Toggle togFragment; //碎片tog

    //CanvasGroup
    private CanvasGroup canvasGroup; //面板的CanvasGroup
    private Vector3 originalScale; //面板原本的Scale

    private E_BagType nowType; //现在背包的页签状态

    [SerializeField] private Transform contentTrans; //itemCell具体道具格子挂载的父对象
    private List<ItemCell>itemList=new List<ItemCell>(); //当前页签的所有道具
    private int bagVersion; //每次切换页签时递增 用来丢弃上一次还没加载完的结果
    private bool bindEquipmentEvent; //是否绑定了装备改变相关事件

    protected override void Init()
    {
        base.Init();

        canvasGroup=this.GetComponent<CanvasGroup>();
        if(canvasGroup==null) 
        canvasGroup=this.AddComponent<CanvasGroup>();

        originalScale=this.transform.localScale;

        btnClose=GetControl<Button>("btnClose");

        togItem=GetControl<Toggle>("togItem");
        togEquip=GetControl<Toggle>("togEquip");
        togFragment=GetControl<Toggle>("togFragment");

        nowType=E_BagType.Item; //默认是处于商品页签

    }

    //清除所有DoTween动画
    private void OnDisable()
    {
        transform.DOKill();
        canvasGroup?.DOKill();
    }

    
    public override void Show()
    {
        //添加装备修改后的监听 因为装备修改了背包的物品也得跟着改
        BindEquipmentEvent();

        //根据当前背包页签 初始化道具内容
        ChangeBag(nowType,true);

        PlayOpenAnimation(); //开启DoTween动画
    }

    public override void Hide()
    {
        UnBindEquipmentEvent();
    }

    private void BindEquipmentEvent()
    {
        if(bindEquipmentEvent) return;

        bindEquipmentEvent=true;
        EventCenter.Instance.AddListener(E_EventType.EquipmentChanged,OnEquipmentChanged);
    }

    private void UnBindEquipmentEvent()
    {
        if(!bindEquipmentEvent) return;

        bindEquipmentEvent=false;
        EventCenter.Instance.RemoveListener(E_EventType.EquipmentChanged,OnEquipmentChanged);
    }

    private void OnEquipmentChanged()
    {
        ChangeBag(nowType,true);
    }

    protected override void ClickBtn(string btnName)
    {
        switch(btnName)
        {
            case "btnClose":
            UIMgr.Instance.HidePanel<BagPanel>();
            break;
        }
    }

    protected override void ToggleValueChanged(string toggleName, bool value)
    {
        //ToggleGroup会让被关闭的旧页签也触发一次回调 这里只处理真正被打开的页签
        if(!value) return;

        switch(toggleName)
        {
            case "togItem":
            ChangeBag(E_BagType.Item);
            break;

            case "togEquip":
            ChangeBag(E_BagType.Equip);
            break;

            case "togFragment":
            ChangeBag(E_BagType.Fragment);
            break;
        }
    }

    //根据当前的背包页签 更新背包的道具 
    private void ChangeBag(E_BagType type,bool forceChange=false)
    {
        //如果不是强制刷新 并且就在当前页签并且list里面有道具 就不更新了 避免刷新
        if(!forceChange&&nowType==type&&itemList.Count>0) return;

        nowType=type;
        int currentVersion=++bagVersion;

        List<ItemInfo>nowItems=null;
        //得到拥有的具体道具列表
        switch(nowType)
        {
            case E_BagType.Item:
            nowItems=GameDataMgr.Instance.playerInfo.items;
            break;

            case E_BagType.Equip:
            nowItems=GameDataMgr.Instance.playerInfo.equips;
            break;

            case E_BagType.Fragment:
            nowItems=GameDataMgr.Instance.playerInfo.fragments;
            break;
        }

        //先删除原来背包的道具 再更新
        for(int i=0;i<itemList.Count;i++)
        {
            Destroy(itemList[i].gameObject);
        }
        itemList.Clear();

        //更新
        foreach(var nowItem in nowItems)
        {
            int itemId=nowItem.id;
            int itemNums=nowItem.nums;

            ABMgr.Instance.LoadRes<GameObject>("ui", "ItemCell", (obj) =>
            {
                //加载期间如果已经切换过页签 这一批结果就作废
                if(currentVersion != bagVersion) return;

                if(obj == null)
                {
                    Debug.LogError("ItemCell 预制体加载失败");
                    return;
                }

                ItemCell itemCell=null;
                Item item=GameDataMgr.Instance.GetItem(itemId);

                if(item == null)
                {
                    Debug.LogError("找不到道具配置,id:" + itemId);
                    return;
                }

                itemCell=Instantiate(obj,contentTrans).GetComponent<ItemCell>();
                itemCell.Init(item,itemNums);
                itemList.Add(itemCell);
            },true);
        }
    }

    private void PlayOpenAnimation()
    {
       //先停止上次可能还没结束的动画
       transform.DOKill();
       canvasGroup.DOKill();

       //重置状态
       canvasGroup.alpha=0;
       canvasGroup.interactable=false;
       canvasGroup.blocksRaycasts=false;

       transform.localScale=originalScale*0.95f;

        //淡入
        canvasGroup.DOFade(1f, 0.25f).SetEase(Ease.OutQuad).OnComplete(() =>
        {
            canvasGroup.interactable = true;
            canvasGroup.blocksRaycasts = true;
        });

        //放大回正常大小
        transform.DOScale(originalScale,0.25f).SetEase(Ease.OutBack);
       
    }
}
