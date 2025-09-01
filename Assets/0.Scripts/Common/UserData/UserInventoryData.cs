using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

[Serializable]
public class UserItemData
{
    public long serialNumber; // unique value
    public int itemId;

    public UserItemData(long serialNumber, int itemId)
    {
        this.serialNumber = serialNumber;
        this.itemId = itemId;
    }
}
// wrapper class to porse data to Json using Jsonutillty
[Serializable]
public class UserInventoryItemDataListWrapper
{
    public List<UserItemData> InventoryItemDataList;
}

public class UserItemStats
{
    public int AttackPower;
    public int Defense;
    public UserItemStats(int attackPower, int defense)
    {
        AttackPower = attackPower;
        Defense = defense;
    }
}
public class UserInventoryData : IUserData
{
    private readonly Dictionary<ItemType, UserItemData> _equippedItemsByType = new();

    public UserItemData EquippedWeaponData
    {
        get => GetEquippedItem(ItemType.Weapon);
        set => SetEquippedItem(ItemType.Weapon, value);
    }

    public UserItemData EquippedShieldData
    {
        get => GetEquippedItem(ItemType.Shield);
        set => SetEquippedItem(ItemType.Shield, value);
    }

    public UserItemData EquippedChestArmorData
    {
        get => GetEquippedItem(ItemType.ChestArmor);
        set => SetEquippedItem(ItemType.ChestArmor, value);
    }

    public UserItemData EquippedBootsData
    {
        get => GetEquippedItem(ItemType.Boots);
        set => SetEquippedItem(ItemType.Boots, value);
    }

    public UserItemData EquippedGlovesData
    {
        get => GetEquippedItem(ItemType.Gloves);
        set => SetEquippedItem(ItemType.Gloves, value);
    }

    public UserItemData EquippedAccessoryData
    {
        get => GetEquippedItem(ItemType.Accessory);
        set => SetEquippedItem(ItemType.Accessory, value);
    }

    public List<UserItemData> InventoryItemDataList {get; set;} = new();

    public Dictionary<long, UserItemStats> EquippedItemDic { get; set; } = new();

    private UserItemData GetEquippedItem(ItemType itemType) =>
        _equippedItemsByType.TryGetValue(itemType, out var data) ? data : null;

    private void SetEquippedItem(ItemType itemType, UserItemData data)
    {
        if (data == null)
        {
            _equippedItemsByType.Remove(itemType);
        }
        else
        {
            _equippedItemsByType[itemType] = data;
        }
    }

    public void SetDefaultData()
    {
        //serial number => DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 11001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 11002));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 22001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 22002));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 33001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 33002));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 44001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 44002));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 55001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 55002));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 65001));
        InventoryItemDataList.Add(new UserItemData(long.Parse(DateTime.Now.ToString("yyyyMMddHHmmss") + Random.Range(0, 9999).ToString("D4")), 65002));
        
        EquippedWeaponData = new UserItemData(InventoryItemDataList[0].serialNumber, InventoryItemDataList[0].itemId);
        EquippedShieldData = new UserItemData(InventoryItemDataList[2].serialNumber, InventoryItemDataList[2].itemId);
        
        SetEquippedItemDic();
    }
    
    public bool LoadData()
    {
        bool result = false;
        try
        {
            var weaponJson = PlayerPrefs.GetString("EquippedWeaponData");
            if (!string.IsNullOrEmpty(weaponJson))
            {
                EquippedWeaponData = JsonUtility.FromJson<UserItemData>(weaponJson);
            }
            var shieldJson = PlayerPrefs.GetString("EquippedShieldData");
            if(!string.IsNullOrEmpty(shieldJson))
            {
                EquippedShieldData = JsonUtility.FromJson<UserItemData>(shieldJson);
            }

            var chestArmorJson = PlayerPrefs.GetString("EquippedChestArmorData");
            if (!string.IsNullOrEmpty(chestArmorJson))
            {
                EquippedChestArmorData = JsonUtility.FromJson<UserItemData>(chestArmorJson);
            }

            var bootsJson = PlayerPrefs.GetString("EquippedBootsData");
            if (!string.IsNullOrEmpty(bootsJson))
            {
                EquippedBootsData = JsonUtility.FromJson<UserItemData>(bootsJson);
            }

            var glovesJson = PlayerPrefs.GetString("EquippedGlovesData");
            if (!string.IsNullOrEmpty(glovesJson))
            {
                EquippedGlovesData = JsonUtility.FromJson<UserItemData>(glovesJson);
            }

            var accessoryJson = PlayerPrefs.GetString("EquippedAccessoryData");
            if (!string.IsNullOrEmpty(accessoryJson))
            {
                EquippedAccessoryData = JsonUtility.FromJson<UserItemData>(accessoryJson);
            }
            
            var inventoryDataListJson = PlayerPrefs.GetString("InventoryItemDataList");
            if (!string.IsNullOrEmpty(inventoryDataListJson))
            {
                UserInventoryItemDataListWrapper playerDataListWrapper = JsonUtility.FromJson<UserInventoryItemDataListWrapper>(inventoryDataListJson);
                InventoryItemDataList = playerDataListWrapper.InventoryItemDataList;
                
            }
            result = true;
        }
        catch (Exception e)
        {
            Logger.Log("load failed("+e.Message+")");
        }
        
        SetEquippedItemDic();
        
        return result;
    }

    public bool SaveData()
    {
        bool result = false;
        try
        {
            var weaponJson = JsonUtility.ToJson(EquippedWeaponData);
            PlayerPrefs.SetString("EquippedWeaponData", weaponJson);


            var shieldJson = JsonUtility.ToJson(EquippedShieldData);
            PlayerPrefs.SetString("EquippedShieldData", shieldJson);


            var chestArmorJson = JsonUtility.ToJson(EquippedChestArmorData);
            PlayerPrefs.SetString("EquippedChestArmorData", chestArmorJson);


            var bootsJson = JsonUtility.ToJson(EquippedBootsData);
            PlayerPrefs.SetString("EquippedBootsData", bootsJson);


            var glovesJson = JsonUtility.ToJson(EquippedGlovesData);
            PlayerPrefs.SetString("EquippedGlovesData", glovesJson);


            var accessoryJson = JsonUtility.ToJson(EquippedAccessoryData);
            PlayerPrefs.SetString("EquippedAccessoryData", accessoryJson);


            var playerDataListWrapper = new UserInventoryItemDataListWrapper();
            playerDataListWrapper.InventoryItemDataList = InventoryItemDataList;
            string inventoryDataListJson = JsonUtility.ToJson(playerDataListWrapper);
            PlayerPrefs.SetString("InventoryItemDataList", inventoryDataListJson);
            
            result = true;
        }
        catch (Exception e)
        {
            Logger.Log("save failed("+e.Message+")");
        }
        return result;
    }
    
    private void SetEquippedItemDic()
    {
        EquippedItemDic.Clear();
        foreach (var equipped in _equippedItemsByType.Values)
        {
            if (equipped == null)
            {
                continue;
            }

            var itemData = DataTableManager.instance.GetItemData(equipped.itemId);
            if (itemData != null)
            {
                EquippedItemDic.Add(equipped.serialNumber, new UserItemStats(itemData.AttackPower, itemData.Defense));
            }
        }
    }
    public bool IsEquipped(long serialNumber) => EquippedItemDic.ContainsKey(serialNumber);
    
    public void EquipItem(long serialNumber, int itemId)
    {
        var itemData = DataTableManager.instance.GetItemData(itemId);
        if (itemData == null)
        {
            Logger.LogError($"Item data does not exist. ItemId:{itemId}");
            return;
        }

        var itemType = (ItemType)(itemId / 10000);

        UserItemData current = null;
        foreach (var pair in _equippedItemsByType)
        {
            if (pair.Key == itemType)
            {
                current = pair.Value;
                break;
            }
        }

        if (current != null)
        {
            EquippedItemDic.Remove(current.serialNumber);
        }

        SetEquippedItem(itemType, new UserItemData(serialNumber, itemId));
        EquippedItemDic.Add(serialNumber, new UserItemStats(itemData.AttackPower, itemData.Defense));
    }

    public void UnequipItem(long serialNumber, int itemId)
    {
        var itemType = (ItemType)(itemId / 10000);

        bool hasType = false;
        foreach (var pair in _equippedItemsByType)
        {
            if (pair.Key == itemType)
            {
                hasType = true;
                break;
            }
        }

        if (hasType)
        {
            SetEquippedItem(itemType, null);
        }

        EquippedItemDic.Remove(serialNumber);
    }

    public UserItemStats GetUserTotalItemStats()
    {
        var totalAttackPower = 0;
        var totalDefense = 0;

        foreach (var item in EquippedItemDic)
        {
            totalAttackPower += item.Value.AttackPower;
            totalDefense += item.Value.Defense;
        }

        return new UserItemStats(totalAttackPower, totalDefense);
    }
    
}
