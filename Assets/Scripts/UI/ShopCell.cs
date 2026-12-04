using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//具体的一个商品
public class ShopCell : MonoBehaviour
{
    [SerializeField]private Image imgIcon; //商品图标
    [SerializeField]private Image imgPriceType; //金币或宝石图标

    [SerializeField]private Text  txtNum; //数量
    [SerializeField]private Text txtName; //名字
    [SerializeField]private Text txtPrice; //价格
    [SerializeField]private Text txtTips; //提示内容

    [SerializeField]private Button btnBuy; //购买按钮

    private ShopItem shopItem; //商品信息

    void OnEnable()
    {
        btnBuy.onClick.AddListener(BuyItem);
    }

    void OnDisable()
    {
        btnBuy.onClick.RemoveListener(BuyItem);
    }

    //具体购买的方法
    private void BuyItem()
    {
        switch(shopItem.type)
        {
            case E_PriceType.Money:
                //可以购买
                if(GameDataMgr.Instance.playerInfo.money>=shopItem.price)
                {
                    GameDataMgr.Instance.AddItem(shopItem.item);
                    GameDataMgr.Instance.ChangeMoney(-shopItem.price);
                    UIMgr.Instance.ShowPanel<OneBtnTipPanel>(E_UILayer.System, (panel) =>
                    {
                        panel.SetTips("购买成功");
                    });
                }
                else
                {
                    UIMgr.Instance.ShowPanel<OneBtnTipPanel>(E_UILayer.System, (panel) =>
                    {
                        panel.SetTips("购买失败");
                    });
                }
            break;

            case E_PriceType.Gem:
                //可以购买
                if(GameDataMgr.Instance.playerInfo.gem>=shopItem.price)
                {
                    GameDataMgr.Instance.AddItem(shopItem.item);
                    GameDataMgr.Instance.ChangeGem(-shopItem.price);
                    UIMgr.Instance.ShowPanel<OneBtnTipPanel>(E_UILayer.System, (panel) =>
                    {
                        panel.SetTips("购买成功");
                    });
                }
                else
                {
                    UIMgr.Instance.ShowPanel<OneBtnTipPanel>(E_UILayer.System, (panel) =>
                    {
                        panel.SetTips("购买失败");
                    });
                }
            break;
        }
    }

    //设置具体的单个商品的显示内容
    public void Init(ShopItem shopItem)
    {
        this.shopItem=shopItem;
        int num=shopItem.item.nums;
        Item item=GameDataMgr.Instance.GetItem(shopItem.item.id);

         txtNum.text=num.ToString();
        txtName.text=item.name.ToString();
        txtPrice.text=shopItem.price.ToString();
        txtTips.text=shopItem.tips.ToString();

        if(shopItem.type==E_PriceType.Gem)
        {
            ABMgr.Instance.LoadRes<Sprite>("ui", "Gem", (sprite) =>
            {
                imgPriceType.sprite=sprite;
            });
        }
        else
        {
            ABMgr.Instance.LoadRes<Sprite>("ui", "Money", (sprite) =>
            {
                imgPriceType.sprite=sprite;
            });
        }

        ABMgr.Instance.LoadRes<Sprite>("ui", item.icon, (sprite) =>
        {
            imgIcon.sprite=sprite;
        });
    }
   
}
