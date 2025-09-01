using TMPro;
using UnityEngine;

public class SettingsUI : BaseUI
{
     public TextMeshProUGUI gameVersionTxt;
     
     public GameObject soundOnToggle;
     public GameObject soundOffToggle;
     
     private const string PRIVACY_POLICY = "https://www.google.com";

     public override void SetInfo(BaseUIData data)
     {
          base.SetInfo(data);
          SetGameVersion();
          
          var userSettingsData = UserDataManager.instance.GetUserData<UserSettingsData>();
          if (userSettingsData != null)
          {
               SetSoundSetting(userSettingsData.Sound);
          }
     }

     private void SetGameVersion() => gameVersionTxt.text = $"Version:{Application.version}";
     private void SetSoundSetting(bool sound)
     {
          soundOnToggle.SetActive(sound);
          soundOffToggle.SetActive(!sound);
     }

     private void SetSound(bool enable)
     {
          var userSettingsData = UserDataManager.instance.GetUserData<UserSettingsData>();
          if (userSettingsData != null)
          {
               userSettingsData.Sound = !enable;
               UserDataManager.instance.SaveUserData();
               AudioManager.instance.SetMute(enable);
               SetSoundSetting(!enable);
          }
     }
     public void OnClickSoundOnToggle()
     {
          AudioManager.instance.PlaySFX(SFX.ui_button_click);
          SetSound(true);
     }

     public void OnClickSoundOffToggle()
     {
          AudioManager.instance.PlaySFX(SFX.ui_button_click);
          SetSound(false);
     }

     public void OnClickPrivacyPolicyURL()
     {
          AudioManager.instance.PlaySFX(SFX.ui_button_click);
          
          Application.OpenURL(PRIVACY_POLICY);
     }
}
