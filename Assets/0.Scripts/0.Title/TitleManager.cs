using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

public class TitleManager : MonoBehaviour
{
    [SerializeField] private Animation logoAnim;

    [SerializeField] private GameObject title;
    [SerializeField] private Slider loadingSlider;
    [SerializeField] private TextMeshProUGUI loadingProgressTxt;
    
    private AsyncOperation _asyncOperation;
    void Awake()
    {
        logoAnim.gameObject.SetActive(true);
        title.SetActive(false);
    }

    void Start()
    {
        UserDataManager.instance.LoadUserData();
        
        if (!UserDataManager.instance.ExistsSaveData)
        {
            UserDataManager.instance.SetDefault_UserData();
            UserDataManager.instance.SaveUserData();
        }

        GrantOfflineProduction();
        AudioManager.instance.OnLoadUserData();
        UIManager.instance.EnableGoodsUI(false);
        StartCoroutine(LoadLobbyCo());
    }

    private void GrantOfflineProduction()
    {
        var playData = UserDataManager.instance.GetUserData<UserPlayData>();
        var goodsData = UserDataManager.instance.GetUserData<UserGoodsData>();
        if (playData == null || goodsData == null)
            return;

        DateTime now = DateTime.Now;
        TimeSpan diff = now - playData.LastLoginTime;
        long reward = (long)diff.TotalSeconds;
        if (reward > 0)
            goodsData.Gold += reward;

        playData.LastLoginTime = now;
        UserDataManager.instance.SaveUserData();
    }

    private IEnumerator LoadLobbyCo()
    {
        logoAnim.Play();
        yield return new WaitForSeconds(logoAnim.clip.length);
        
        logoAnim.gameObject.SetActive(false);
        title.SetActive(true);

        _asyncOperation = SceneLoader.instance.LoadSceneAsync(SceneType.Lobby);
        if (_asyncOperation == null)
        {
            Logger.Log("Failed to load lobby scene");
            yield break;
        }
        _asyncOperation.allowSceneActivation = false;
        
        loadingSlider.value = 0f;
        loadingProgressTxt.text = $"{loadingSlider.value * 100:F0} %";
        
        while(!_asyncOperation.isDone)
        {
            loadingSlider.value = _asyncOperation.progress;
            loadingProgressTxt.text = $"{loadingSlider.value * 100:F0} %";
            if (_asyncOperation.progress >= .9f)
            {
                _asyncOperation.allowSceneActivation = true;
                yield break;
            }
            yield return null;
        }
    }
}
