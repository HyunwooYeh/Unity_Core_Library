using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "InGame/MonsterDefinition")]
public class MonsterDefinition  : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string monsterId = "goblin_basic"; // CSV/스폰러 연동 시 키로 사용
    public string Id => monsterId;

    [Header("Base Stats")]
    public int baseHp = 3;
    public int hpPerLevel = 1;
    public int baseDamage = 1;
    public int damagePerLevel = 0;
    public float moveSpeed = 1.5f;

    // 선형 성장. 나중에 필요하면 커브로 바꿔도 됨.
    public int GetMaxHp(int level)
    {
        int L = Mathf.Max(1, level);
        int hp = baseHp + hpPerLevel * (L - 1);
        return Mathf.Max(1, hp);
    }

    public int GetDamage(int level)
    {
        int L = Mathf.Max(1, level);
        int dmg = baseDamage + damagePerLevel * (L - 1);
        return Mathf.Max(0, dmg);
    }
}