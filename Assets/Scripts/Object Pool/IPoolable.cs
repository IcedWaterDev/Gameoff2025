using UnityEngine.Pool;

public interface IPoolable
{
    void SetPool<T>(IObjectPool<T> pool) where T : class;
}
