using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EquipmentMgr : Singleton_WithoutMono<EquipmentMgr>
{
    private EquipmentMgr(){}

    // 查询指定槽当前装备的道具 id
    public int GetEquippedItemId(E_EquipType slot)
    {
        Player player = GameDataMgr.Instance.playerInfo;

        switch (slot)
        {
            case E_EquipType.Head:
                return player.equippedHeadId;

            case E_EquipType.Neck:
                return player.equippedNeckId;

            case E_EquipType.Weapon:
                return player.equippedWeaponId;

            case E_EquipType.Clothes:
                return player.equippedClothesId;

            case E_EquipType.Trousers:
                return player.equippedTrousersId;

            case E_EquipType.Shoes:
                return player.equippedShoesId;

            default:
                return 0;
        }
    }

    // 修改指定槽当前装备的道具 id
    private void SetEquippedItemId(E_EquipType slot, int itemId)
    {
        Player player = GameDataMgr.Instance.playerInfo;

        switch (slot)
        {
            case E_EquipType.Head:
                player.equippedHeadId = itemId;
                break;

            case E_EquipType.Neck:
                player.equippedNeckId = itemId;
                break;

            case E_EquipType.Weapon:
                player.equippedWeaponId = itemId;
                break;

            case E_EquipType.Clothes:
                player.equippedClothesId = itemId;
                break;

            case E_EquipType.Trousers:
                player.equippedTrousersId = itemId;
                break;

            case E_EquipType.Shoes:
                player.equippedShoesId = itemId;
                break;
        }
    }

    //能否装备
    public bool CanEquip(int itemId,E_EquipType targetSlot)
    {
        Item item = GameDataMgr.Instance.GetItem(itemId);

        //返回false 不能装备的各种情况
        if (targetSlot == E_EquipType.None||item==null||item.type != E_ItemType.Equip
        ||item.equipType != targetSlot)
        return false;
    
        int count = GetItemCount(itemId,GameDataMgr.Instance.playerInfo.equips);

        if (count <= 0)
            return false;

        return true;
}

    private int GetItemCount(int itemId,List<ItemInfo> list)
{
    for (int i = 0; i < list.Count; i++)
    {
        if (list[i].id == itemId)
            return list[i].nums;
    }

    return 0;
}
    
    //装备到指定槽 旧装备自动放回背包
    public bool Equip(int itemId,E_EquipType targetSlot)
    {
        //先判断能不能装备
        if(!CanEquip(itemId,targetSlot)) return false;

        Player player=GameDataMgr.Instance.playerInfo;

        //拿到当前目标装备槽 装备的id
        int oldId=GetEquippedItemId(targetSlot);

        //从背包中移除一件新装备
        RemoveOne(player.equips,itemId); 

        //如果旧装备槽有装备 放回背包
        if(oldId>0)
        AddToEquips(player.equips,oldId,1);

        //记录新装备的id
        SetEquippedItemId(targetSlot,itemId);

        //背包装备修改完成后 保存
        GameDataMgr.Instance.SavePlayerInfo();

        //通知对应面板
        EventCenter.Instance.Broadcast(E_EventType.EquipmentChanged);

        return true;
    }

    //卸下装备
    public bool UnEquip(E_EquipType targetSlot)
    {
        int itemId=GetEquippedItemId(targetSlot);

        //如果没有装备
        if(itemId<=0)
        return false;

        Player player=GameDataMgr.Instance.playerInfo;

        //清空槽位
        SetEquippedItemId(targetSlot,0);

        //放回背包
        AddToEquips(player.equips,itemId,1);

        GameDataMgr.Instance.SavePlayerInfo();

        EventCenter.Instance.Broadcast(E_EventType.EquipmentChanged);

        return true;
    }

    private void RemoveOne(List<ItemInfo> list, int itemId)
    {
        for(int i=0;i<list.Count;i++)
        {
            if(list[i].id==itemId)
            {
                --list[i].nums;
                if(list[i].nums<=0)
                list.RemoveAt(i);

                break;
            }
        }
    }

    private void AddToEquips(List<ItemInfo>list,int itemId,int amount)
    {
        for (int i = 0; i < list.Count; i++)
        {
            if (list[i].id == itemId)
            {
                list[i].nums += amount;
                return;
            }
        }

        list.Add(new ItemInfo{id=itemId,nums=amount});
    }


}
