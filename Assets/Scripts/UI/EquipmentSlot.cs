using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

//装备槽脚本
public class EquipmentSlot : MonoBehaviour
{
    [SerializeField]private Image imgIcon;

    [SerializeField]private E_EquipType equipType;

    private EventTrigger eventTrigger; //添加事件类型

    private int originalId=int.MaxValue; //上一次的id 用来判断这次用不用刷新

    void Awake()
    {
        eventTrigger=GetComponent<EventTrigger>();
        if(eventTrigger==null)
        eventTrigger=this.gameObject.AddComponent<EventTrigger>();

        AddEventTrigger(EventTriggerType.Drop,OnDrop);
    }

    private void AddEventTrigger(EventTriggerType type,UnityAction<BaseEventData>callBack)
    {
        EventTrigger.Entry entry=new EventTrigger.Entry();
        entry.eventID=type;
        entry.callback.AddListener(callBack);
        eventTrigger.triggers.Add(entry);
    }

    //更新图标的方法 根据player中保存的装备id 刷新图标
    public void Refresh()
    {
        int itemId=EquipmentMgr.Instance.GetEquippedItemId(equipType);
        //表示没装备
        if(itemId<=0)
        {
            imgIcon.sprite=null;
            originalId=0;
            return;
        }

        if(originalId==itemId) return; //如果装备一样 不用刷新
        originalId=itemId;

        Item item=GameDataMgr.Instance.GetItem(itemId);
        imgIcon.sprite=null;
        ABMgr.Instance.LoadRes<Sprite>("ui", item.icon, (sprite) =>
        {
            imgIcon.sprite=sprite;
        });
    }

    private void OnDrop(BaseEventData data)
    {
        PointerEventData pointerData=data as PointerEventData;

        //pointerDrag就是开始拖动时 接受beginDrag的ItemCell
        if(pointerData==null||pointerData.pointerDrag==null) return;

        //拿到对应的item信息
        ItemCell itemCell=pointerData.pointerDrag.GetComponent<ItemCell>();
        if(itemCell==null||itemCell.Item==null) return;
        Item item=itemCell.Item;

        //如果装不上去 就return
        if(!EquipmentMgr.Instance.CanEquip(item.id,equipType)) return;

        EquipmentMgr.Instance.Equip(item.id,equipType);
    }


}
