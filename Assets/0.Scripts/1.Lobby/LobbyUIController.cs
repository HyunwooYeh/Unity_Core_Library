using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class LobbyUIController : MonoBehaviour
{
    public TextMeshProUGUI currChapterNameTxt;
    public RawImage currChapterBg;
    
    public void Init()
    {
        UIManager.instance.EnableGoodsUI(true);
        SetCurrChapter();
    }

    public void SetCurrChapter()
    {
        var userPlayData = UserDataManager.instance.GetUserData<UserPlayData>();
        if(userPlayData == null)
        {
            Logger.LogError("UserPlayData does not exist.");
            return;
        }

        var currChapterData = DataTableManager.instance.GetChapterData(userPlayData.SelectedChapter);
        if(currChapterData == null)
        {
            Logger.LogError("CurrChapterData does not exist.");
            return;
        }

        currChapterNameTxt.text = currChapterData.ChapterName;
        var bgTexture = Resources.Load($"ChapterBG/Background_{userPlayData.SelectedChapter:D3}") as Texture2D;
        if(bgTexture)
            currChapterBg.texture = bgTexture;
    }

    private void Update()
    {
        HandleInput();
    }

    private void HandleInput()
    {
        if (Input.GetKeyUp(KeyCode.Escape))
        {
            AudioManager.instance.PlaySFX(SFX.ui_button_click);

            var frontUI = UIManager.instance.GetCurrentFrontUI();
            if (frontUI)
                frontUI.CloseUI();
            else
            {
                var uiData = new ConfirmUIData();
                uiData.ConfirmType = ConfirmType.OK_Cancel;
                uiData.TitleTxt = "Quit";
                uiData.DescTxt = "Do you want to quit?";
                uiData.OkBtnTxt = "Quit";
                uiData.CancelBtnTxt = "Cancel";
                uiData.OnClickOkBtn = () =>
                {
                    Application.Quit();
                };
                
                UIManager.instance.OpenUI<ConfirmUI>(uiData);

            }
        }
    }

    public void OnClickSettingsBtn()
    {
        var uiData = new BaseUIData();
        UIManager.instance.OpenUI<SettingsUI>(uiData);
    }

    public void OnClickProfileBtn()
    {
        var uiData = new BaseUIData();
        UIManager.instance.OpenUI<InventoryUI>(uiData);
    }
    public void OnClickCurrChapter()
    {
        var uiData = new BaseUIData();
        UIManager.instance.OpenUI<ChapterListUI>(uiData);
    }
    public void OnClickStartBtn()
    {
        AudioManager.instance.PlaySFX(SFX.ui_button_click);
        AudioManager.instance.StopBGM();
        LobbyManager.instance.StartInGame();
    }
}
