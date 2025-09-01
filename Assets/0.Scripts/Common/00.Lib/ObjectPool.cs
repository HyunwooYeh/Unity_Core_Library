using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public interface IPoolable
{
    void OnReused();
    void OnReturned();
}
public class ObjectPool<T> where T : MonoBehaviour
{
    private readonly Queue<T> _inactive = new();
    private readonly HashSet<T> _active = new();
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly int _initialSize;
    
    public IReadOnlyCollection<T> Active => _active;
    public IReadOnlyCollection<T> Inactive => _inactive;
    public int ActiveCount => _active.Count;
    public int InactiveCount => _inactive.Count;

    #region Init
    
    public ObjectPool(T prefab, int initialSize, Transform parent)
    {
        _prefab = prefab;
        _initialSize = initialSize;
        _parent = parent;

        Prewarm();
    }
    private void Prewarm()
    {
        for (int i = 0; i < _initialSize; i++)
        {
            var obj = GameObject.Instantiate(_prefab, _parent);
            obj.gameObject.SetActive(false);
            _inactive.Enqueue(obj);
        }
    }

    #endregion

    #region Public Methods

    public T Get()
    {
        T obj = _inactive.Count > 0 ? _inactive.Dequeue() 
            : GameObject.Instantiate(_prefab, _parent);
        _active.Add(obj);
        obj.gameObject.SetActive(true);
        
        if (obj is IPoolable poolable)
            poolable.OnReused();
        
        return obj;
    }
    public bool ReturnToPool(T obj)
    {
        if (!_active.Remove(obj))
            return false;
        if (obj is IPoolable poolable)
            poolable.OnReturned();
        
        obj.gameObject.SetActive(false);
        obj.transform.SetParent(_parent);
        _inactive.Enqueue(obj);
        return true;
    }

    public void ReturnAllActive()
    {
        // copy active
        var act = new List<T>(_active);
        foreach (var obj in act)
            ReturnToPool(obj);
    }

    #endregion
}