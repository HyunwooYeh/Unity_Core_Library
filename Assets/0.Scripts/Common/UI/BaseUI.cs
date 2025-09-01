using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BaseUIData
{
    public Action OnShow;
    public Action OnClose;
}
public class BaseUI : MonoBehaviour
{
    public Animation uiOpenAnim;
    
    private Action _onShow;
    private Action _onClose;

    public virtual void Init(Transform anchor)
    {
        _onShow = null;
        _onClose = null;
        
        transform.SetParent(anchor);

        var rectTransform = GetComponent<RectTransform>();
        rectTransform.localPosition = Vector3.zero;
        rectTransform.localScale = Vector3.one;
        rectTransform.offsetMin = Vector2.zero;
        rectTransform.offsetMax = Vector2.zero;
    }

    public virtual void SetInfo(BaseUIData data)
    {
        _onShow = data.OnShow;
        _onClose = data.OnClose;
    }

    public virtual void ShowUI()
    {
        if (uiOpenAnim)
            uiOpenAnim.Play();
        _onShow?.Invoke();
        _onShow = null;
    }

    public virtual void CloseUI(bool isCloseAll = false)
    {
        if (!isCloseAll)
        {
            _onClose?.Invoke();
        }
        _onClose = null;

        UIManager.instance.CloseUI(this);
    }

    public virtual void OnClickCloseButton()
    {
        AudioManager.instance.PlaySFX(SFX.ui_button_click);
        CloseUI();
    }
}
