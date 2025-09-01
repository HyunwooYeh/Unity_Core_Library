using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public class UserDataManager : SingletonBehaviour<UserDataManager>
{
    // 저장된 유저 데이터 존재 여부
    public bool ExistsSaveData { get; private set; }
    // 모든 유저 데이터 인스턴스를 저장하는 컨테이너
    public List<IUserData> UserDataList { get; private set; } = new();

    protected override void Init()
    {
        base.Init();
        UserDataList.Add(new UserSettingsData());
        UserDataList.Add(new UserGoodsData());
        UserDataList.Add(new UserInventoryData());
        UserDataList.Add(new UserPlayData());
    }

    public void SetDefault_UserData()
    {
        for (int i = 0; i < UserDataList.Count; i++)
        {
            UserDataList[i].SetDefaultData();
        }
    }
    public void LoadUserData()
    {
        ExistsSaveData = PlayerPrefs.GetInt("ExistsSaveData") == 1;
        if (ExistsSaveData)
        {
            for (int i = 0; i < UserDataList.Count; i++)
            {
                UserDataList[i].LoadData();
            }
        }
    }

    public void SaveUserData()
    {
        bool hasSaveError = false;
        for (int i = 0; i < UserDataList.Count; i++)
        {
           bool isSaveSuccess = UserDataList[i].SaveData();
           if (!isSaveSuccess)
               hasSaveError = true;
        }

        if (!hasSaveError)
        {
            ExistsSaveData = true;
            PlayerPrefs.SetInt("ExistsSaveData", 1);
            PlayerPrefs.Save();
        }
    }
    public T GetUserData<T>() where T : class, IUserData => UserDataList.OfType<T>().FirstOrDefault();

    public void UpdateLastLoginTime()
    {
        var playData = GetUserData<UserPlayData>();
        if (playData == null)
            return;

        playData.LastLoginTime = DateTime.Now;
        SaveUserData();
    }

    private void OnApplicationQuit()
    {
        UpdateLastLoginTime();
    }
}

