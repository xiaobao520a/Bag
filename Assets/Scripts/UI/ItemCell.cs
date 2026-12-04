using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ItemCell : MonoBehaviour
{
   [SerializeField]private Image imgIcon;
   [SerializeField]private Text txtNum;
   [SerializeField]private EventTrigger eventTrigger; //添加事件
   private int nums=0; //数量
   private Item item; //属于的道具类型
   public Item Item=>item;

   //拖拽相关的字段
   private GameObject dragIconObject; //创建出来的拖拽物体
   private RectTransform dragIconRect; //具体的rectTransform 用来设置位置
   private int dragVersion;


    void Awake()
    {
        //添加鼠标进入和鼠标退出事件 来显示tipsPanel
        AddEventTrigger(EventTriggerType.PointerEnter,OnPointerEnter);
        AddEventTrigger(EventTriggerType.PointerExit,OnPointerExit);

        //添加拖拽相关的事件
        AddEventTrigger(EventTriggerType.BeginDrag,OnBeginDrag);
        AddEventTrigger(EventTriggerType.Drag,OnDrag);
        AddEventTrigger(EventTriggerType.EndDrag,OnEndDrag);
    }

    void OnDisable()
    {
        DestroyDragIcon();
    }

    public void Init(Item item,int nums)
    {
        imgIcon.enabled=false;
        this.nums=nums;
        this.item=item;

        ABMgr.Instance.LoadRes<Sprite>("ui", item.icon, (sprite) =>
        {
           if(sprite == null)
            {
                Debug.LogError("图标加载失败：" + item.icon);
                return;
            }

            imgIcon.enabled=true;
           imgIcon.sprite=sprite; 
           txtNum.text=nums.ToString();
        },true);
    }

    //添加相关事件的方法
    private void AddEventTrigger(EventTriggerType type,UnityAction<BaseEventData>callBack)
    {
        EventTrigger.Entry entry=new EventTrigger.Entry();
        entry.eventID=type;
        entry.callback.AddListener(callBack);
        eventTrigger.triggers.Add(entry);
    }

    //鼠标进入的时候 显示提示面板 同时设置面板位置
    private void OnPointerEnter(BaseEventData data)
    {
        PointerEventData eventData = data as PointerEventData;
        UIMgr.Instance.ShowPanel<TipsPanel>(E_UILayer.System, (panel) =>
        {
            panel.Init(item,imgIcon.sprite,nums);
             RectTransform tipsRect =
                   panel.GetComponent<RectTransform>();

                RectTransformUtility.ScreenPointToLocalPointInRectangle(
                    tipsRect.parent as RectTransform,
                    eventData.position,
                    null,
                    out Vector2 localPoint
                );

                tipsRect.anchoredPosition =
                    localPoint + new Vector2(20f, -20f);
        });
    }
    
    private void OnPointerExit(BaseEventData data)
    {
        UIMgr.Instance.HidePanel<TipsPanel>();
    }

    private void OnBeginDrag(BaseEventData data)
    {
        PointerEventData pointerData=data as PointerEventData;
        //如果不是装备就不能拖
        if(item==null||item.type!=E_ItemType.Equip||item.equipType==E_EquipType.None||pointerData==null)
        return;

        int version=++dragVersion;

        //拖动的时候隐藏提示面板
        UIMgr.Instance.HidePanel<TipsPanel>();

        //加载拖拽物体
        ABMgr.Instance.LoadRes<GameObject>("ui", "DragIcon", (obj) =>
        {
            //加载期间可能已经松开鼠标
            if(this==null||version!=dragVersion||obj==null) return;

            //创建拖拽物体
            dragIconObject=Instantiate(obj,UIMgr.Instance.GetFatherLayer(E_UILayer.Top));
            dragIconRect =dragIconObject.GetComponent<RectTransform>();

            dragIconRect.SetAsLastSibling(); //设置成父transform下的最后一个

            DragIcon dragIcon=dragIconObject.GetComponent<DragIcon>();
            dragIcon.Init(imgIcon.sprite);


        },true);

    }

    private void OnDrag(BaseEventData data)
    {
        PointerEventData pointerData=data as PointerEventData;
        if(pointerData==null||dragIconRect==null) return;

        RectTransform parentRect =dragIconRect.parent as RectTransform;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect,
        pointerData.position,null,out Vector2 localPoint);

        dragIconRect.anchoredPosition=localPoint;
    }

    private void OnEndDrag(BaseEventData data)
    {
        DestroyDragIcon();
    }

    private void DestroyDragIcon()
    {
        dragVersion++;

        //删除图标
        if(dragIconObject!=null)
        Destroy(dragIconObject);

        //重置
        dragIconObject=null;
        dragIconRect=null;
    }

}
