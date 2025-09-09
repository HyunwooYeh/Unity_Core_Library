using System.Collections.Generic;
using UnityEngine;

public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    private class UpgradeState
    {
        public int Level { get; private set; }
        public int Cost { get; private set; }
        public float Effect { get; private set; }
        public UpgradeData Data { get; }

        public UpgradeState(UpgradeData data)
        {
            Data = data;
            Level = 0;
            Cost = Data.BaseCost;
            Effect = 0f;
        }

        public void LevelUp()
        {
            Level++;
            Cost = Data.BaseCost * (Level + 1);
            Effect = Data.ProductionIncrease * Level;
        }
    }

    private readonly Dictionary<int, UpgradeState> _upgrades = new();

    protected override void Init()
    {
        base.Init();
        foreach (var pair in DataTableManager.instance.GetAllUpgradeData())
        {
            _upgrades[pair.Key] = new UpgradeState(pair.Value);
        }
    }

    public bool TryUpgrade(int upgradeId)
    {
        if (!_upgrades.TryGetValue(upgradeId, out var state))
            return false;

        var userGoods = UserDataManager.instance.GetUserData<UserGoodsData>();
        if (userGoods.Gold < state.Cost)
            return false;

        userGoods.Gold -= state.Cost;
        var prevEffect = state.Effect;
        state.LevelUp();
        var diff = state.Effect - prevEffect;
        InGameManager.instance.AddProductionBonus(diff);
        return true;
    }
}
