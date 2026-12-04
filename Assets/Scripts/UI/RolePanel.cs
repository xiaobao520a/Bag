using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

//角色面板 主要是六个装备槽
public class RolePanel : BasePanel
{
    //六个装备槽
    [SerializeField]private EquipmentSlot equipmentHead;
    [SerializeField]private EquipmentSlot equipmentNeck;
    [SerializeField]private EquipmentSlot equipmentWeapon;
    [SerializeField]private EquipmentSlot equipmentClothes;
    [SerializeField]private EquipmentSlot equipmentTrousers;
    [SerializeField]private EquipmentSlot equipmentShoes;

    //一个关闭按钮
    private Button btnClose;

    private bool addEvent=false;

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
            UIMgr.Instance.HidePanel<RolePanel>();
            break;
        }
    }
    public override void Show()
    {
        if(!addEvent)
        {
            EventCenter.Instance.AddListener(E_EventType.EquipmentChanged,OnEquipmentChanged);
            addEvent=true;
        }

        RefreshAll();
    }

    public override void Hide()
    {
        if(addEvent)
        {
            EventCenter.Instance.RemoveListener(E_EventType.EquipmentChanged,OnEquipmentChanged);
            addEvent=false;
        }
    }

    private void OnDestroy()
{
    if (addEvent)
    {
        EventCenter.Instance.RemoveListener(
            E_EventType.EquipmentChanged,
            OnEquipmentChanged
        );

        addEvent = false;
    }
}

    private void RefreshAll()
    {
        equipmentHead.Refresh();
        equipmentNeck.Refresh();
        equipmentWeapon.Refresh();
        equipmentClothes.Refresh();
        equipmentTrousers.Refresh();
        equipmentShoes.Refresh();
    }

    private void OnEquipmentChanged()
    {
        RefreshAll();
    }


}
