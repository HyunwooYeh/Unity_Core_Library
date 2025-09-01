using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public enum ConfirmType
{
    OK,
    OK_Cancel,
}

public class ConfirmUIData : BaseUIData
{
    public ConfirmType ConfirmType;
    public string TitleTxt;
    public string DescTxt;
    public string OkBtnTxt;
    public Action OnClickOkBtn;
    public string CancelBtnTxt;
    public Action OnClickCancelBtn;
    
}
public class ConfirmUI : BaseUI
{
    public TextMeshProUGUI  titleTxt;
    public TextMeshProUGUI descTxt;
    public Button okBtn;
    public Button cancelBtn;
    public TextMeshProUGUI okBtnTxt;
    public TextMeshProUGUI cancelBtnTxt;

    ConfirmUIData _confirmUIData;
    Action _onClickOkBtn;
    Action _onClickCancelBtn;

    public override void SetInfo(BaseUIData uiData)
    {
        base.SetInfo(uiData);
        _confirmUIData = uiData as ConfirmUIData;
        
        titleTxt.text = _confirmUIData.TitleTxt;
        descTxt.text = _confirmUIData.DescTxt;
        okBtnTxt.text =  _confirmUIData.OkBtnTxt;
        _onClickOkBtn =  _confirmUIData.OnClickOkBtn;
        cancelBtnTxt.text =  _confirmUIData.CancelBtnTxt;
        _onClickCancelBtn =  _confirmUIData.OnClickCancelBtn;
        
        okBtn.gameObject.SetActive(true);
        cancelBtn.gameObject.SetActive(_confirmUIData.ConfirmType == ConfirmType.OK_Cancel);
    }
    
    public void OnClickOKBtn()
    {
        _onClickOkBtn?.Invoke();
        _onClickOkBtn = null;
        CloseUI();
    }

    public void OnClickCancelBtn()
    {
        _onClickCancelBtn?.Invoke();
        _onClickCancelBtn = null;
        CloseUI();
    }
}
