using System;
using Gpm.Ui;
using TMPro;
using UnityEngine;

public enum InventorySortType
{
    ItemGrade,
    ItemType
}
public class InventoryUI : BaseUI
{
    public EquippedItemSlot weaponSlot;
    public EquippedItemSlot shieldSlot;
    public EquippedItemSlot chestArmorSlot;
    public EquippedItemSlot bootsSlot;
    public EquippedItemSlot glovesSlot;
    public EquippedItemSlot accessorySlot;
    
    public InfiniteScroll inventoryScrollList;
    public TextMeshProUGUI sortBtnTxt;
    
    public TextMeshProUGUI attackPowerAmountTxt;
    public TextMeshProUGUI defenseAmountTxt;
    
    private InventorySortType _inventorySortType = InventorySortType.ItemGrade;
    public override void SetInfo(BaseUIData data)
    {
        base.SetInfo(data);
        
        SetUserStats();
        SetEquippedItems();
        SetInventory();
        SortInventory();
    }
    private void SetUserStats()
    {
        var userInventoryData = UserDataManager.instance.GetUserData<UserInventoryData>();
        if(userInventoryData == null)
        {
            Logger.LogError("UserInventoryData does not exist.");
            return;
        }

        var userTotalItemStats = userInventoryData.GetUserTotalItemStats();
        attackPowerAmountTxt.text = $"+{userTotalItemStats.AttackPower.ToString("N0")}";
        defenseAmountTxt.text = $"+{userTotalItemStats.Defense.ToString("N0")}";
    }
    private void ApplyEquippedItem(EquippedItemSlot slot, UserItemData data)
    {
        if (data != null)
            slot.SetItem(data);
        else
            slot.ClearItem();
    }

    private void SetEquippedItems()
    {
        var userInventoryData = UserDataManager.instance.GetUserData<UserInventoryData>();
        if(userInventoryData == null)
        {
            Logger.LogError("UserInventoryData does not exist.");
            return;
        }

        var equippedItems = new (EquippedItemSlot slot, UserItemData data)[]
        {
            (weaponSlot, userInventoryData.EquippedWeaponData),
            (shieldSlot, userInventoryData.EquippedShieldData),
            (chestArmorSlot, userInventoryData.EquippedChestArmorData),
            (bootsSlot, userInventoryData.EquippedBootsData),
            (glovesSlot, userInventoryData.EquippedGlovesData),
            (accessorySlot, userInventoryData.EquippedAccessoryData),
        };

        foreach (var (slot, data) in equippedItems)
        {
            ApplyEquippedItem(slot, data);
        }
    }

    private void SetInventory()
    {
        inventoryScrollList.Clear();
        
        var userInventoryData = UserDataManager.instance.GetUserData<UserInventoryData>();
        if (userInventoryData != null)
        {
            foreach (var itemData in userInventoryData.InventoryItemDataList)
            {
                if (userInventoryData.IsEquipped(itemData.serialNumber))
                    continue;
                
                var itemSlotData = new InventoryItemSlotData();
                itemSlotData.SerialNumber = itemData.serialNumber;
                itemSlotData.ItemId = itemData.itemId;
                inventoryScrollList.InsertData(itemSlotData);
            }
        }
    }
    
    private void SortInventory()
    {
        
        switch (_inventorySortType)
        {
            case InventorySortType.ItemGrade:
                sortBtnTxt.text = "GRADE";
                
                inventoryScrollList.SortDataList((a, b) =>
                {
                    var itemA = a.data as InventoryItemSlotData;
                    var itemB = b.data as InventoryItemSlotData;
                    
                    // sort by item grade
                    int compareResult = (itemB.ItemId / 1000 % 10).CompareTo(itemA.ItemId / 1000 % 10);
                    
                    // if same grade, sort by item type and id using numeric comparison
                    if (compareResult == 0)
                    {
                        int itemAType = itemA.ItemId / 10000;
                        int itemBType = itemB.ItemId / 10000;

                        compareResult = itemAType.CompareTo(itemBType);

                        if (compareResult == 0)
                        {
                            compareResult = (itemA.ItemId % 1000).CompareTo(itemB.ItemId % 1000);
                        }
                    }
                    return compareResult;
                });
                break;
            case InventorySortType.ItemType:
                sortBtnTxt.text = "TYPE";
                inventoryScrollList.SortDataList((a, b) =>
                {
                    var itemA = a.data as InventoryItemSlotData;
                    var itemB = b.data as InventoryItemSlotData;
                    
                    int itemAType = itemA.ItemId / 10000;
                    int itemBType = itemB.ItemId / 10000;

                    var compareResult = itemAType.CompareTo(itemBType);

                    if (compareResult == 0)
                    {
                        compareResult = (itemA.ItemId % 1000).CompareTo(itemB.ItemId % 1000);
                    }

                    if (compareResult == 0)
                    {
                        compareResult = (itemB.ItemId / 1000 % 10).CompareTo(itemA.ItemId / 1000 % 10);
                    }
                    return compareResult;
                });
                break;
            default:
               break;
        }
    }

    public void OnClickSortBtn()
    {
        switch (_inventorySortType)
        {
            case InventorySortType.ItemGrade:
                _inventorySortType =  InventorySortType.ItemType;
                break;
            case InventorySortType.ItemType:
                _inventorySortType = InventorySortType.ItemGrade;
                break;
            default:
                break;
        }

        SortInventory();
    }
    public void OnEquipItem(int itemId)
    {
        var userInventoryData = UserDataManager.instance.GetUserData<UserInventoryData>();
        if(userInventoryData == null)
        {
            Logger.LogError("UserInventoryData does not exist.");
            return;
        }

        var itemType = (ItemType)(itemId / 10000);
        switch (itemType)
        {
            case ItemType.Weapon:
                weaponSlot.SetItem(userInventoryData.EquippedWeaponData);
                break;
            case ItemType.Shield:
                shieldSlot.SetItem(userInventoryData.EquippedShieldData);
                break;
            case ItemType.ChestArmor:
                chestArmorSlot.SetItem(userInventoryData.EquippedChestArmorData);
                break;
            case ItemType.Gloves:
                glovesSlot.SetItem(userInventoryData.EquippedGlovesData);
                break;
            case ItemType.Boots:
                bootsSlot.SetItem(userInventoryData.EquippedBootsData);
                break;
            case ItemType.Accessory:
                accessorySlot.SetItem(userInventoryData.EquippedAccessoryData);
                break;
            default:
                break;
        }

        SetUserStats();
        SetInventory();
        SortInventory();
    }
    public void OnUnequipItem(int itemId)
    {
        var itemType = (ItemType)(itemId / 10000);
        switch (itemType)
        {
            case ItemType.Weapon:
                weaponSlot.ClearItem();
                break;
            case ItemType.Shield:
                shieldSlot.ClearItem();
                break;
            case ItemType.ChestArmor:
                chestArmorSlot.ClearItem();
                break;
            case ItemType.Gloves:
                glovesSlot.ClearItem();
                break;
            case ItemType.Boots:
                bootsSlot.ClearItem();
                break;
            case ItemType.Accessory:
                accessorySlot.ClearItem();
                break;
            default:
                break;
        }

        SetUserStats();
        SetInventory();
        SortInventory();
    }
}
