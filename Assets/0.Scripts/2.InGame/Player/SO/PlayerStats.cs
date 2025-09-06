using UnityEngine;

[CreateAssetMenu(menuName = "Stats/Player Stats", fileName = "PlayerStats")]
public class PlayerStats : ScriptableObject
{
    [Header("Movement")]
    [SerializeField] private float moveSpeed;

    [Header("Combat")] 
    [SerializeField] private float attackDamage;
    [SerializeField] private float attackRange;
    [SerializeField] private float maxQueryRange;
    [SerializeField] private float attacksPerSecond;
    public float MoveSpeed => moveSpeed;
    public float AttackRange => attackRange;
    public float MaxQueryRange => maxQueryRange;
    public float AttacksPerSecond => attacksPerSecond;
    public float AttackDamage => attackDamage;
}