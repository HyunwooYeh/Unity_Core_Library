using System;
using UnityEngine;

public class PlayerManager : SingletonBehaviour<PlayerManager>
{
    public PlayerController Player { get; private set; }

    [SerializeField] private PlayerController playerPrefab;
    
    protected override void Init()
    {
        IsDestroyOnLoad = true;
        base.Init();
        SpawnPlayer();
    }

    private async void SpawnPlayer()
    {
        try
        {
            if (!playerPrefab)
                playerPrefab = Resources.Load<PlayerController>("InGame/Player");
            Player = Instantiate(playerPrefab);
            await Player.InitializeAsync();
            
            //var sprite = Resources.Load<Sprite>("Textures/Legendary");
            //Player.SetSprite(sprite);
        }
        catch (Exception e)
        {
            Logger.LogError(e.Message);
        }
    }
}
