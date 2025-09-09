using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;

public class InGameManager : SingletonBehaviour<InGameManager>
{
    public InGameUIController inGameUIController;
    public float ProductionMultiplier { get; private set; } = 1f;

    protected override void Init()
    {
        base.Init();
        IsDestroyOnLoad = true;

        #region sex

        if (UIManager.Instance)
            UIManager.Instance.Fade(Color.black, 1f, 0f, 0.5f, 0f, true);
        
        #endregion

    }

    private void Start()
    {
        inGameUIController = FindObjectOfType<InGameUIController>();
        if (!inGameUIController)
        {
            Logger.LogError("InGameUIController not found");
            return;
        }
        inGameUIController.Init();
        
        if (UIManager.Instance)
            UIManager.instance.EnableGoodsUI(true);

        var playerManagerGo = new GameObject("PlayerManager");
        playerManagerGo.AddComponent<PlayerManager>();
        
        var spawnerGo = new GameObject("MonsterSpawner");
        spawnerGo.AddComponent<MonsterSpawner>();

        //var goldGenGo = new GameObject("GoldGenerator");
        //goldGenGo.AddComponent<GoldGenerator>();
    }

    public void AddProductionBonus(float amount)
    {
        ProductionMultiplier += amount;
    }
}
