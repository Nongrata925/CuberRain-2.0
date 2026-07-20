using System;
using UnityEngine;
using UnityEngine.Pool;

public abstract class GenericSpawner<T> : MonoBehaviour where T : MonoBehaviour
{
    [SerializeField] private T _prefab;
    [SerializeField] private int _poolCapacity = 5;
    [SerializeField] private int _poolMaxSize = 10;
    
    public event Action Created;
    public event Action Spawned;
    public event Action Activated;
    public event Action Deactivated;
    
    private ObjectPool<T> _pool;

    private void Awake()
    {
        _pool = new ObjectPool<T>(
            createFunc: CreateObject,
            actionOnGet: ActionBeforeActivate,
            actionOnRelease: ActionBeforeDeactivate,
            actionOnDestroy: (obj) => Destroy(obj),
            collectionCheck: true,
            defaultCapacity: _poolCapacity,
            maxSize: _poolMaxSize);
    }
    
    protected abstract void ActivateObject(T obj);
    
    protected abstract void DeactivateObject(T obj);

    protected virtual void SpawnObject()
    {
        _pool.Get();
        Spawned?.Invoke();
    }

    private void ActionBeforeActivate(T obj)
    {
        ActivateObject(obj);
        Activated?.Invoke();
    }

    private void ActionBeforeDeactivate(T obj)
    {
        DeactivateObject(obj);
        Deactivated?.Invoke();
    }

    protected virtual void ReleaseObject(T obj)
    {
        _pool.Release(obj);
    }

    private T CreateObject()
    {
        T spawnObject = Instantiate(_prefab);
        
        Created?.Invoke();
        
        return spawnObject;
    }
}