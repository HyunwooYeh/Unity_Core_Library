using System;
using UnityEngine;

public class UserSettingsData : IUserData
{
    public bool Sound { get; set; }
    
    public void SetDefaultData() => Sound = true;

    public bool LoadData()
    {
        bool result = false;

        try
        {
            Sound = PlayerPrefs.GetInt("Sound") == 1;
            result = true;
        }
        catch (Exception e)
        {
            Logger.Log($"Load Failed{e.Message}");
        }
        
        return result;
    }

    public bool SaveData()
    {
        bool result = false;

        try
        {
            PlayerPrefs.SetInt("Sound", Sound ? 1 : 0);
            PlayerPrefs.Save();
            
            result = true;
        }
        catch (Exception e)
        {
            Logger.Log($"Save Failed{e.Message}");
        }
        return result;
    }
}