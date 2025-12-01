using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class GenericPool<T> where T : Component
{
    private readonly T _prefab;
    private readonly Transform _parent;
    private readonly IObjectPool<T> _pool;

    public GenericPool(T prefab, int defaultCapacity = 10, int maxSize = 50, Transform parent = null)
    {
        this._prefab = prefab;
        this._parent = parent;

        _pool = new ObjectPool<T>(
            CreatePooledItem,
            OnTakeFromPool,
            OnReturnedToPool,
            OnDestroyPoolObject,
            collectionCheck: false,
            defaultCapacity,
            maxSize
            );
    }

    private T CreatePooledItem()
    {
        T instance = Object.Instantiate(_prefab, _parent);
        if (instance is IPoolable poolable)
            poolable.SetPool(_pool);
        return instance;
    }

    private void OnTakeFromPool(T obj)
    {
        obj.gameObject.SetActive(true);
    }

    private void OnReturnedToPool(T obj)
    {
        obj.gameObject.SetActive(false);
    }

    private void OnDestroyPoolObject(T obj)
    {
        Object.Destroy(obj.gameObject);
    }

    public T Get(Vector3 position, Quaternion rotation)
    {
        T obj = _pool.Get();
        obj.transform.SetPositionAndRotation(position, rotation);
        return obj;
    }

    public void Release(T obj) => _pool.Release(obj);
}
