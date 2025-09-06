using System.Threading;
using Cysharp.Threading.Tasks;
public enum PlayerState
{
    Idle,
    Move,
    Attack,
}
public interface IPlayerState
{
    UniTask EnterAsync(CancellationToken token);
    UniTask ExitAsync();
}