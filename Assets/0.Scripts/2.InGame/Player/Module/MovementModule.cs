using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;


public class MovementModule : StateModular
{
    private readonly Rigidbody2D _rb;
    private readonly float _maxQueryRange;
    private bool _ready;
    public MovementModule(Transform transform, PlayerStats stats,Rigidbody2D rb, float maxQueryRange) 
        : base(transform, stats)
    {
        _rb = rb;
        _maxQueryRange = maxQueryRange;
        _ready = false;
    }
    public async UniTask StartAsync(CancellationToken token)
    {
        await WaitForState(token);
        _ready = true;
    }
    public void Tick()
    {
        if (!_ready) return;
        var target = GetNearestAliveMonster(Transform.position, _maxQueryRange);
        if (!target) return;
        Vector2 targetPosition = target.transform.position; 
        var isAttackRange = Combat.IsInRange(Transform.position, targetPosition);
        if (isAttackRange) return;
        
        var dir = (targetPosition - (Vector2)_rb.transform.position).normalized;
        var delta = Time.fixedDeltaTime * Stats.MoveSpeed;
        _rb.MovePosition(_rb.position + dir * delta);

    }
    
    
}

