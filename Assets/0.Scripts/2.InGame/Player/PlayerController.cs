using UnityEngine;
using Cysharp.Threading.Tasks;
using System.Threading;

[RequireComponent(typeof(Rigidbody2D))]
public class PlayerController : MonoBehaviour
{
    [SerializeField] private PlayerStats stats;

    private MovementModule _movement;
    private CombatModule _combat;

    private CancellationTokenSource _cts;
    

    private void Awake()
    {
        //TODO: maxQuery 나중에 카메라 조정 다 하고 const readonly 할거야
        _movement = new MovementModule(transform, stats, GetComponent<Rigidbody2D>(), stats.MaxQueryRange);
        _combat = new CombatModule(transform, stats);
    }

    public async UniTask InitializeAsync()
    {
        _cts = new CancellationTokenSource();
        _combat.StartAsync(_cts.Token).Forget();
        await _movement.StartAsync(_cts.Token);
    }

    private void OnDisable()
    {
        _cts?.Cancel();
        _cts?.Dispose();
    }

    private void FixedUpdate()
    {
        _movement.Tick();
    }
}
