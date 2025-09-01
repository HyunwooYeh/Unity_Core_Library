using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class UIManager : SingletonBehaviour<UIManager>
{
    public Transform uiCanvasTrs;
    public Transform closeUiTrs;
    public Image fadeImg;

    private BaseUI _frontUI;
    private Dictionary<System.Type, GameObject> _openUIPool = new ();
    private Dictionary<System.Type, GameObject> _closeUIPool = new ();
    
    private GoodsUI _goodsUI;
    protected override void Init()
    {
        base.Init();
        fadeImg.transform.localScale = Vector3.zero;
        _goodsUI = FindObjectOfType<GoodsUI>();
        if (!_goodsUI)
            Logger.LogError("_goodsUI == null");
    }
    private BaseUI GetUI(System.Type uiType, out bool isAlreadyOpen)
    {
        BaseUI ui = null;
        isAlreadyOpen = false;

        if (_openUIPool.TryGetValue(uiType, out var openUI))
        {
            ui = openUI.GetComponent<BaseUI>();
            isAlreadyOpen = true;
        }
        else if (_closeUIPool.TryGetValue(uiType, out var closeUI))
        {
            ui = closeUI.GetComponent<BaseUI>();
            _closeUIPool.Remove(uiType);
        }
        else
        {
            var uiObj = Instantiate(Resources.Load($"UI/{uiType}", typeof(GameObject))) as GameObject;
            ui = uiObj.GetComponent<BaseUI>();
        }

        return ui;
    }

    public void OpenUI<T>(BaseUIData uiData)
    {
        var uiType = typeof(T);
        var ui = GetUI(uiType, out var isAlreadyOpen);
        if (!ui)
        {
            Logger.LogError($"{uiType} not found");
            return;
        }

        if (isAlreadyOpen)
        {
            Logger.LogError($"{uiType} is already open");
        }
        
        var siblingIndex = uiCanvasTrs.childCount -2;
        ui.Init(uiCanvasTrs);
        ui.transform.SetSiblingIndex(siblingIndex);
        ui.gameObject.SetActive(true);
        ui.SetInfo(uiData);
        ui.ShowUI();

        _frontUI = ui;
        _openUIPool[uiType] = ui.gameObject;
    }

    public void CloseUI(BaseUI ui)
    {
        var uiType = ui.GetType();
        
        ui.gameObject.SetActive(false);
        _openUIPool.Remove(uiType);
        _closeUIPool[uiType] = ui.gameObject;
        ui.transform.SetParent(closeUiTrs);
        
        _frontUI = null;
        var lastChild = uiCanvasTrs.GetChild(uiCanvasTrs.childCount - 3);
        if (lastChild)
        {
            _frontUI = lastChild.gameObject.GetComponent<BaseUI>();
        }
    }
    
    public BaseUI GetActiveUI<T>()
    {
        var uiType = typeof(T);
        return _openUIPool.TryGetValue(uiType, out var uiObj) ? uiObj.GetComponent<BaseUI>() : null;
    }

    public void PreloadUI<T>()
    {
        var uiType = typeof(T);
        StartCoroutine(PreloadUIRoutine(uiType));
    }

    private IEnumerator PreloadUIRoutine(System.Type uiType)
    {
        if (_openUIPool.ContainsKey(uiType) || _closeUIPool.ContainsKey(uiType))
            yield break;

        var request = Resources.LoadAsync<GameObject>($"UI/{uiType}");
        yield return request;

        var uiObj = Instantiate(request.asset as GameObject, closeUiTrs);
        uiObj.SetActive(false);
        _closeUIPool[uiType] = uiObj;
    }

    public bool ExistOpenUI() => _frontUI;

    public BaseUI GetCurrentFrontUI() => _frontUI;

    public void CloseCurrentFrontUI() => _frontUI.CloseUI();

    public void CloseAllOpenUI()
    {
        while (_frontUI)
            _frontUI.CloseUI(true);
    }

    public void EnableGoodsUI(bool value)
    {
        _goodsUI.gameObject.SetActive(value);
        if (value)
            _goodsUI.SetValues();
    }

    public void RefreshGoodsUI()
    {
        _goodsUI.SetValues();
    }
    public void Fade(Color color, float startAlpha, float endAlpha, float duration, float startDelay, bool deActiveOnFinish, Action onFinish = null)
    {
        StartCoroutine(FadeCo(color, startAlpha, endAlpha, duration, startDelay, deActiveOnFinish, onFinish));
    }

    private IEnumerator FadeCo(Color color, float startAlpha, float endAlpha, float duration, float startDelay, bool deActiveOnFinish, Action onFinish)
    {
        yield return new WaitForSeconds(startDelay);

        fadeImg.transform.localScale = Vector3.one;
        fadeImg.color = new Color(color.r, color.g, color.b, startAlpha);

        var startTime = Time.realtimeSinceStartup;
        while (Time.realtimeSinceStartup - startTime < duration)
        {
            fadeImg.color = new Color(color.r, color.g, color.b, Mathf.Lerp(startAlpha, endAlpha, (Time.realtimeSinceStartup - startTime) / duration));
            yield return null;
        }

        fadeImg.color = new Color(color.r, color.g, color.b, endAlpha);

        if (deActiveOnFinish)
        {
            fadeImg.transform.localScale = Vector3.zero;
        }

        onFinish?.Invoke();
    }

    public void CancelFade()
    {
        fadeImg.transform.localScale = Vector3.zero;
    }
}