using System;
using UnityEngine;

public class GoldGenerator : MonoBehaviour
{
    public float baseGoldPerSecond = 1f;

    private UserGoodsData _goodsData;
    private UserPlayData _playData;
    private float _buffer;

    private void Start()
    {
        _goodsData = UserDataManager.instance.GetUserData<UserGoodsData>();
        _playData = UserDataManager.instance.GetUserData<UserPlayData>();
        if (_goodsData == null || _playData == null)
        {
            Logger.LogError("User data not found");
            return;
        }

        ApplyOfflineEarnings();
        UIManager.instance.RefreshGoodsUI();
    }

    private void Update()
    {
        if (_goodsData == null)
            return;

        _buffer += baseGoldPerSecond * InGameManager.instance.ProductionMultiplier * Time.deltaTime;
        if (_buffer >= 1f)
        {
            long gain = (long)_buffer;
            _goodsData.Gold += gain;
            _buffer -= gain;
            UIManager.instance.RefreshGoodsUI();
        }
    }

    private void ApplyOfflineEarnings()
    {
        var elapsed = (float)(DateTime.Now - _playData.LastLoginTime).TotalSeconds;
        if (elapsed <= 0f)
            return;

        var offlineGain = baseGoldPerSecond * InGameManager.instance.ProductionMultiplier * elapsed;
        _goodsData.Gold += (long)offlineGain;
        _playData.LastLoginTime = DateTime.Now;
        UserDataManager.instance.SaveUserData();
    }
}
