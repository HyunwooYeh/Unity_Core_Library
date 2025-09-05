using System.Threading;
using UnityEngine;
using UnityEngine.Events;
using Cysharp.Threading.Tasks;

public class EventListener<T> : MonoBehaviour
{
    [SerializeField] private EventChannel<T> eventChannel;
    [SerializeField] public UnityEvent<T> unityEvent;

    protected void Start()
    {
        if (eventChannel) eventChannel.Subscribe(this);
        else Debug.LogWarning($"{name} has no EventChannel assigned!");
    }

    protected void OnDestroy()
    {
        if (eventChannel != null) eventChannel.Unsubscribe(this);
    }

    public virtual void Raise(T value) => unityEvent?.Invoke(value);

    public virtual async UniTask RaiseAsync(T value, CancellationToken cancellationToken = default)
    {
        unityEvent?.Invoke(value);
        await UniTask.CompletedTask;
    }
}