using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class MonsterSpawner : SingletonBehaviour<MonsterSpawner>
{
    public int maxMonsters = 20;

    [SerializeField] private Monster monsterPrefab;
    //private ObjectPool<Monster> _monsterPool;
    private readonly List<ObjectPool<Monster>> _monsterPool = new();
    private Transform _player;

    #region Init
    protected override void Init()
    {
        base.Init();
        IsDestroyOnLoad = true;
        _player = PlayerManager.instance.Player.transform;
        //SpawnBatch(batchSize);
        Intialize_Monster();
    }
    //private void Start() =>_player = PlayerManager.instance.Player.transform;
    private void Intialize_Monster()
    {
        if (!monsterPrefab)
            monsterPrefab = Resources.Load<Monster>("InGame/Monster");
        var pool = new ObjectPool<Monster>(monsterPrefab, maxMonsters, transform);
        _monsterPool.Add(pool);
        
    }

    #endregion
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
            Spawn();
        if (Input.GetKeyDown(KeyCode.Q)) 
            ReturnAll();
        
    }

    public int ActiveCount => _monsterPool.Count > 0 ? _monsterPool[0].ActiveCount : 0;

    public void Spawn()
    {
        var m = _monsterPool[0].Get();
        m.transform.position = GetSpawnPosition();
    }

    private void ReturnAll()
    {
        foreach (var pool in _monsterPool)
            pool.ReturnAllActive();
    }
    public void Return(Monster monster)
    {
        foreach (var pool in _monsterPool)
            pool.ReturnToPool(monster);
    }
    private Vector2 GetSpawnPosition()
    {
        var angle = Random.Range(0f, Mathf.PI * 2f);
        var radius = Random.Range(3f, 8f);
        var newPos = _player.position + new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * radius;
        return newPos;
    }

    public bool FirstSpawned() => _monsterPool[0]?.ActiveCount > 0; 
    public Monster TryGetNearest(Vector2 from)
    {
        Monster nearest = null;
        if (!FirstSpawned()) return null;
        var bestSqr = float.PositiveInfinity;
        var bestId = int.MaxValue;
        foreach (var monster in _monsterPool[0].Active)
        {
            if (!monster || !monster.isActiveAndEnabled || monster.IsDead) continue;
            
            var sqr = ((Vector2)monster.transform.position - from).sqrMagnitude;
            if (sqr < bestSqr || (Mathf.Approximately(sqr, bestSqr) && monster.GetInstanceID() < bestId))
            {
                bestSqr = sqr;
                bestId = monster.GetInstanceID();
                nearest = monster;
            }
        }
        return nearest;
    }
    
}

