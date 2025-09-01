using System;
using System.Collections.Generic;
using UnityEngine;

public class DataTableManager : SingletonBehaviour<DataTableManager>
{
    private const string DATA_PATH = "DataTable";


    protected override void Init()
    {
        base.Init();
        LoadChapterDataTable();
        LoadItemDataTable();
        LoadUpgradeDataTable();
    }
    
    #region CHAPTER_DATA
    private const string CHAPTER_DATA_TABLE = "ChapterDataTable";
    private Dictionary<int, ChapterData> chapterDataTable = new();
    private void LoadChapterDataTable()
    {
        var parsedDataTable = CSVReader.Read($"{DATA_PATH}/{CHAPTER_DATA_TABLE}");
        
        foreach (var data in parsedDataTable)
        {
            var chapterData = new ChapterData
            {
                ChapterNo = Convert.ToInt32(data["chapter_no"]),
                ChapterName = data["chapter_name"].ToString(),
                TotalStage = Convert.ToInt32(data["total_stages"]),
                ChapterRewardGem = Convert.ToInt32(data["chapter_reward_gem"]),
                ChapterRewardGold = Convert.ToInt32(data["chapter_reward_gold"])
            };
            chapterDataTable.Add(chapterData.ChapterNo, chapterData);
        }
        
    }
    public ChapterData GetChapterData(int chapterNo)
    {
        return chapterDataTable.TryGetValue(chapterNo, out var chapterData) ? chapterData : null;
    }
    #endregion
    #region ITEM_DATA
    private const string ITEM_DATA_TABLE = "ItemDataTable";
    private Dictionary<int, ItemData> itemDataTable = new();

    private void LoadItemDataTable()
    {
        var parsedDataTable = CSVReader.Read($"{DATA_PATH}/{ITEM_DATA_TABLE}");

        foreach (var data in parsedDataTable)
        {
            var itemData = new ItemData
            {
                ItemId = Convert.ToInt32(data["item_id"]),
                ItemName = data["item_name"].ToString(),
                AttackPower = Convert.ToInt32(data["attack_power"]),
                Defense = Convert.ToInt32(data["defense"]),
            };
            itemDataTable.Add(itemData.ItemId, itemData);
        }
    }

    public ItemData GetItemData(int itemId)
    {
        return itemDataTable.TryGetValue(itemId, out var itemData) ? itemData : null;
    }

    #endregion

    #region UPGRADE_DATA
    private const string UPGRADE_DATA_TABLE = "UpgradeDataTable";
    private Dictionary<int, UpgradeData> upgradeDataTable = new();

    private void LoadUpgradeDataTable()
    {
        var parsedDataTable = CSVReader.Read($"{DATA_PATH}/{UPGRADE_DATA_TABLE}");

        foreach (var data in parsedDataTable)
        {
            var upgradeData = new UpgradeData
            {
                UpgradeId = Convert.ToInt32(data["upgrade_id"]),
                BaseCost = Convert.ToInt32(data["base_cost"]),
                ProductionIncrease = Convert.ToSingle(data["production_increase"]),
            };
            upgradeDataTable.Add(upgradeData.UpgradeId, upgradeData);
        }
    }

    public UpgradeData GetUpgradeData(int upgradeId)
    {
        return upgradeDataTable.TryGetValue(upgradeId, out var upgradeData) ? upgradeData : null;
    }

    public Dictionary<int, UpgradeData> GetAllUpgradeData() => upgradeDataTable;

    #endregion
}


public class ChapterData
{
    public int ChapterNo;
    public string ChapterName;
    public int TotalStage;
    public int ChapterRewardGem;
    public int ChapterRewardGold;
}

public enum ItemType
{
    Weapon = 1,
    Shield,
    ChestArmor,
    Gloves,
    Boots,
    Accessory
}
public enum ItemGrade
{
    Common = 1,
    Uncommon,
    Rare,
    Epic,
    Legendary,
}
public class ItemData
{
    public int ItemId;
    public string ItemName;
    public int AttackPower;
    public int Defense;
}

public class UpgradeData
{
    public int UpgradeId;
    public int BaseCost;
    public float ProductionIncrease;
}
