using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(menuName = "Events/Channel/EventChannel")]
public abstract class EventChannel<T> : ScriptableObject
{
    private readonly HashSet<EventListener<T>> _observers = new();

    public virtual void Invoke(T value)
    {
        var copy = new List<EventListener<T>>(_observers);
        foreach (var observer in copy)
        {
            try
            {
                observer.Raise(value);
            }
            catch (Exception e)
            {
                Logger.LogError(e.Message);
            }
        }
    }

    public virtual async UniTask InvokeAsync(T value, CancellationToken token = default)
    {
        var copy = new List<EventListener<T>>(_observers);
        foreach (var observer in copy)
        {
            if (token.IsCancellationRequested) return;
            try
            {
                await observer.RaiseAsync(value,token);
            }
            catch (OperationCanceledException) {}
            catch (Exception e)
            {
                Logger.LogError(e.Message);
            }
        }
    }
    public void Subscribe(EventListener<T> observer) => _observers.Add(observer);
    public void Unsubscribe(EventListener<T> observer) => _observers.Remove(observer);
    private void Reset() => _observers.Clear();
}

public readonly struct Empty {}
public class EventChannel : EventChannel<Empty>{}