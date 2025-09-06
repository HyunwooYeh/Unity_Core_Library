using System.Threading;
using UnityEngine;
using Cysharp.Threading.Tasks;

public class CombatModule : StateModular
{
    public CombatModule(Transform transform, PlayerStats stats)
        : base(transform, stats) {}

    public async UniTask StartAsync(CancellationToken token)
    {
        await WaitForState(token);
        while (!token.IsCancellationRequested)
        {
            var target = GetNearestAliveMonster(Transform.position,Combat.AttackRange);
            if (target && !target.IsDead && Combat.CanAttack())
            {
                target.TakeDamage(Combat.AttackDamage);
                Combat.ApplyAttackCooldown();
            }
            Combat.TickCooldown(Time.deltaTime);
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }
    }
}