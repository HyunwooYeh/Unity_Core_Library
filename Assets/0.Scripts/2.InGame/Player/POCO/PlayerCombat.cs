using UnityEngine;

public class PlayerCombat
{
    private readonly float _attacksPerSecond;
    
    public float AttackDamage { get; }
    public float AttackRange { get; }
    public float MaxQueryRange { get; }
    private float _cooldown;

    public PlayerCombat(PlayerStats playerStats)
    {
        AttackRange = playerStats.AttackRange;
        _attacksPerSecond = playerStats.AttacksPerSecond;
        AttackDamage = playerStats.AttackDamage;
    }
    
    public bool CanAttack() => _cooldown <= 0f;
    public void TickCooldown(float deltaTime) => _cooldown -= deltaTime;
    public void ApplyAttackCooldown()  => _cooldown = _attacksPerSecond;
    public bool IsInRange(Vector2 selfPos, Vector2 targetPos) => GetSqrDistanceToTarget(selfPos, targetPos) <= (AttackRange * AttackRange);
    private float GetSqrDistanceToTarget(Vector2 selfPos, Vector2 targetPos) => (targetPos - selfPos).sqrMagnitude;
}