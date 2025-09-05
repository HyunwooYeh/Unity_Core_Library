using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LobbyManager : SingletonBehaviour<LobbyManager>
{
    public LobbyUIController lobbyUIController {get; private set;}
    private bool isLoadingGame;
    protected override void Init()
    {
        IsDestroyOnLoad = true;
        base.Init();
    }

    private void Start()
    {
        lobbyUIController = FindObjectOfType<LobbyUIController>();
        if (!lobbyUIController)
        {
            Logger.Log("LobbyUIController not found");
            return;
        }

        lobbyUIController.Init();
        AudioManager.instance.PlayBGM(BGM.lobby);
    }
    public void StartInGame()
    {
        if(isLoadingGame)
        {
            return;
        }

        isLoadingGame = true;

        UIManager.Instance.Fade(Color.black, 0f, 1f, 0.5f, 0f, false, () =>
        {
            UIManager.Instance.CloseAllOpenUI();
            SceneLoader.Instance.LoadScene(SceneType.InGame);
        });
    }
}
