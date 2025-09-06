using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class StateModular
{
    protected readonly PlayerCombat Combat;
    protected readonly Transform Transform;
    protected readonly PlayerStats Stats;
    protected StateModular( Transform transform, PlayerStats stats)
    {
        Stats = stats;
        Combat = new(Stats);
        Transform = transform;
    }
    protected async UniTask WaitForState(CancellationToken token)
    {
        try
        {
            await UniTask.WaitUntil(() =>
                MonsterSpawner.instance.FirstSpawned(), cancellationToken: token);
        }
        catch (Exception e)
        {
            Logger.LogError(e.Message);
            throw;
        }
    }
    protected Monster GetNearestAliveMonster(Vector2 origin, float maxRange = Mathf.Infinity)
    {
        var target = MonsterSpawner.instance?.TryGetNearest(origin);
        if (!target || target.IsDead) return null;

        if (Vector2.SqrMagnitude((Vector2)target.transform.position - origin) > maxRange * maxRange)
            return null;

        return target;
    }
}