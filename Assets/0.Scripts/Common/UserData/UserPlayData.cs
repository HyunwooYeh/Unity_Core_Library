using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UserPlayData : IUserData
{
    public int MaxClearedChapter { get; set; }
    // not saved to PlayerPrefs
    public int SelectedChapter { get; set; } = 1;
    // not saved to PlayerPrefs
    public long Gold { get; set; }
    public DateTime LastLoginTime { get; set; }

    public void SetDefaultData()
    {
        MaxClearedChapter = 2;
        SelectedChapter = 1;
        Gold = 0;
        LastLoginTime = DateTime.Now;
    }

    public bool LoadData()
    {
        bool result = false;
        try
        {
            MaxClearedChapter = PlayerPrefs.GetInt("MaxCleardChapter");
            SelectedChapter = MaxClearedChapter + 1;

            string lastLoginStr = PlayerPrefs.GetString("LastLoginTime", string.Empty);
            if (string.IsNullOrEmpty(lastLoginStr))
                LastLoginTime = DateTime.Now;
            else
                LastLoginTime = DateTime.FromBinary(Convert.ToInt64(lastLoginStr));

            result = true;
        }
        catch (Exception e)
        {
            Logger.Log($"Load failed. (" + e.Message + ")");
        }
        return result;
    }

    public bool SaveData()
    {
        bool result = false;
        try
        {
            PlayerPrefs.SetInt("MaxCleardChapter", MaxClearedChapter);
            PlayerPrefs.SetString("LastLoginTime", LastLoginTime.ToBinary().ToString());
            PlayerPrefs.Save();
            result = true;
        }
        catch (Exception e)
        {
            Logger.Log($"Save failed. (" + e.Message + ")");
        }
        return result;
    }
}
