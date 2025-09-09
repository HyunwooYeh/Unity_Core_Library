using UnityEngine;
using UnityEngine.Events;

[RequireComponent(typeof(Rigidbody2D))]
public class Monster : MonoBehaviour, IPoolable
{
    [Header("Events")] 
    [HideInInspector] public UnityEvent<float> onDamaged;
    [HideInInspector] public UnityEvent onDeath;
    
    [SerializeField] private MonsterDefinition definition;
    [SerializeField] private int level = 1;
    private Rigidbody2D _rigidbody;
    private bool _death;
    private float _hp;
    private float _maxHp;
    private float _moveSpeed;
    private PlayerController _player;
    public float CurrentHp => _hp;
    public bool IsDead => _death;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _rigidbody.gravityScale = 0;
        _rigidbody.interpolation = RigidbodyInterpolation2D.Interpolate;
    }
    public void TakeDamage(float damage)
    {
        if (IsDead) return;
        
        _hp =  Mathf.Max(0, _hp - damage);
        onDamaged?.Invoke(_hp);
    }
    private void KillCheck(float hp)
    {
        if (!_death && hp <= 0)
            Kill();
    }

    private void Kill()
    {
        _death = true;
        onDeath?.Invoke();
        MonsterSpawner.instance.Return(this);
    }

    private void FixedUpdate()
    {
        if (!_player) return;
        Vector2 dir = (_player.transform.position - transform.position).normalized;
        Vector2 v = dir * _moveSpeed;
        
        _rigidbody.MovePosition(_rigidbody.position + v * Time.fixedDeltaTime);
    }

    void ResetDef()
    {
        if (definition)
        {
            _maxHp = definition.GetMaxHp(level);
            _hp = _maxHp;
            _death = false;
            _moveSpeed = definition.moveSpeed;
            onDamaged?.RemoveListener(KillCheck);
            onDamaged?.AddListener(KillCheck);
        }
        else 
            Logger.LogError("no definition");
    }
    public void OnReused()
    {
        ResetDef();
        if (!_player)
            _player = PlayerManager.instance.Player;
    }

    public void OnReturned()
    {
        ResetDef();
        onDamaged?.RemoveListener(KillCheck);
    }
}

