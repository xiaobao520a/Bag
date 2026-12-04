using System.Collections.Generic;
using UnityEngine;
using Newtonsoft.Json;
using Newtonsoft.Json.Converters;
using System.IO;
//道具的类型 分三种
public enum E_ItemType
{
    Normal, //普通
    Equip, //装备
    Fragment //碎片
}

//价格类型的枚举 金币 宝石
public enum E_PriceType
{
    Money,
    Gem
}

//装备类型的枚举 有六种装备类型
public enum E_EquipType
{
    None, //用于普通道具和碎片 表示不能装备
    Head,
    Neck,
    Weapon,
    Clothes,
    Trousers,
    Shoes,
}

//道具/武器/碎片等的基础信息
[System.Serializable]
public class Item
{
    public int id; 
    public string name; //名字
    public string icon; //图标引用的资源名
    public E_ItemType type; //道具类型
    public E_EquipType equipType; //如果是装备的话 对应的装备类型 不是武器就是none
    public int price; //价格
    public string tips; //描述
}

[System.Serializable]
//玩家拥有的道具信息 id能找到这个道具 再加个数量
public class ItemInfo
{
    public int id;
    public int nums;
}

//商品的数据结构
[System.Serializable]
public class ShopItem
{
    public int id;
    public ItemInfo item; //道具id和数量 通过id可以得到具体的道具
    public E_PriceType type; //价格类型 金币 宝石
    public int price; //具体价格
    public string tips; //商品的描述
    
}


[System.Serializable]
//玩家的基础信息
public class Player
{
    public string name; //名字
    public int level; //等级
    public int money; //钱
    public int gem; //宝石 钻石
    public int energy; //能量

    public List<ItemInfo>items; //Player拥有的道具
    public List<ItemInfo>equips; //Player拥有的武器
    public List<ItemInfo>fragments; //Player拥有的碎片

    //装备相关 就六件装备 六件装备对应的道具id
    public int equippedHeadId;
    public int equippedNeckId;
    public int equippedWeaponId;
    public int equippedClothesId;
    public int equippedTrousersId;
    public int equippedShoesId;

    public Player()
    {
        name = "小包";
        level = 1;
        money = 9999;
        gem = 0;
        energy = 99;
        items=new List<ItemInfo>();
        equips=new List<ItemInfo>();
        fragments=new List<ItemInfo>();
    }

    public static Player CreateDefaultPlayer()
{
    Player player = new Player();

    player.items.Add(new ItemInfo { id = 3, nums = 99 });
    player.items.Add(new ItemInfo { id = 4, nums = 30 });

    player.equips.Add(new ItemInfo { id = 1, nums = 1 });
    player.equips.Add(new ItemInfo { id = 2, nums = 2 });

    player.fragments.Add(new ItemInfo { id = 5, nums = 10 });
    player.fragments.Add(new ItemInfo { id = 6, nums = 80 });

    return player;
}
    
}


//跟游戏数据相关的管理器
public class GameDataMgr : Singleton_WithoutMono<GameDataMgr>
{
    private GameDataMgr()=>Init();
    
    //创建一个统一的 JSON 转换规则，规定枚举在 JSON 中必须写成字符串，不能写成数字。也就是c#里的枚举类型对应序列化成string
     private static readonly JsonSerializerSettings JsonSettings =
        new JsonSerializerSettings
        {
            Converters =
            {
                new StringEnumConverter
                {
                    AllowIntegerValues = false
                }
            }
        };
        
    //道具表 用来查找道具
    private Dictionary<int,Item>itemDic=new Dictionary<int, Item>();

    public List<ShopItem>listShopItems=new List<ShopItem>(); //商品列表

    public Player playerInfo; //角色的信息
    private string playerInfoUrl=Application.persistentDataPath+"/PlayerInfo.json"; //角色信息存档的位置


    private void Init()
    {
        //读取道具配置 当然目前只适合PC读 如果是Android读取用UnityWebRequest
        string path=Application.streamingAssetsPath+"/ItemConfig.json";
        string json=File.ReadAllText(path);
        itemDic=JsonConvert.DeserializeObject<Dictionary<int,Item>>(json,JsonSettings);

        //读取角色存档 配置
        if(File.Exists(playerInfoUrl))
        {
            string playerJson=File.ReadAllText(playerInfoUrl);
            playerInfo=JsonConvert.DeserializeObject<Player>(playerJson);
        }
        else
        {
            playerInfo=Player.CreateDefaultPlayer();
            SavePlayerInfo();
        }

        //读取商品列表
         string path1=Application.streamingAssetsPath+"/ShopConfig.json";
        string json1=File.ReadAllText(path1);
        listShopItems=JsonConvert.DeserializeObject<List<ShopItem>>(json1,JsonSettings);

    }

    //得到具体道具信息的方法
    public Item GetItem(int id)
    {
        if(itemDic.ContainsKey(id)) return itemDic[id];

        return null;
    }

    //购买商品后添加道具的方法
    public void AddItem(ItemInfo info)
    {
        Item item=GetItem(info.id);
        bool isBreak=false;
        switch(item.type)
        {
            case E_ItemType.Normal:
                foreach(var val in playerInfo.items)
                {
                    if(val.id==info.id)
                    {
                        val.nums+=info.nums;
                        isBreak=true;
                        break;
                    }
                }
                if(isBreak) break;

                playerInfo.items.Add(new ItemInfo
                {
                    id = info.id,
                    nums = info.nums
                });
            break;

            case E_ItemType.Equip:
                foreach(var val in playerInfo.equips)
                {
                    if(val.id==info.id)
                    {
                        val.nums+=info.nums;
                        isBreak=true;
                        break;
                    }
                }
                if(isBreak) break;

                 playerInfo.equips.Add(new ItemInfo
                {
                    id = info.id,
                    nums = info.nums
                });
            break;

            case E_ItemType.Fragment:
                foreach(var val in playerInfo.fragments)
                {
                    if(val.id==info.id)
                    {
                        val.nums+=info.nums;
                        isBreak=true;
                        break;
                    }
                }
                if(isBreak) break;

                 playerInfo.fragments.Add(new ItemInfo
                {
                    id = info.id,
                    nums = info.nums
                });
            break;
        }
    }

    //保存角色数据
    public void SavePlayerInfo()
    {
        string json=JsonConvert.SerializeObject(playerInfo);
        File.WriteAllText(playerInfoUrl,json);
    }

    public void ChangeMoney(int val)
    {
        playerInfo.money+=val;
        SavePlayerInfo();

        EventCenter.Instance.Broadcast<int>(E_EventType.MoneyChanged,playerInfo.money);
    }
    
    public void ChangeGem(int val)
    {
        playerInfo.gem+=val;
        SavePlayerInfo();

        EventCenter.Instance.Broadcast<int>(E_EventType.GemChanged,playerInfo.gem);
    }
    public void ChangeEnergy(int val)
    {
        playerInfo.energy+=val;
        SavePlayerInfo();

        EventCenter.Instance.Broadcast<int>(E_EventType.EnergyChanged,playerInfo.energy);
    }


}




