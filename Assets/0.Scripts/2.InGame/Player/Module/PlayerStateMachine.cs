using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

public class PlayerStateMachine : MonoBehaviour
{
    private IPlayerState _currentState;
    private CancellationTokenSource _stateCts;

    public async UniTask ChangeStateAsync(IPlayerState newState, CancellationToken ext)
    {
        if (_currentState != null)
        {
            _stateCts?.Cancel();
            await _currentState.ExitAsync();
        }
        _stateCts?.Dispose();
        
        _stateCts = CancellationTokenSource.CreateLinkedTokenSource(ext);
        _currentState = newState;
        if (_currentState != null)
            await _currentState.EnterAsync(_stateCts.Token);
    }
    
    public CancellationToken CurrentStateToken => _stateCts?.Token ?? CancellationToken.None;
}