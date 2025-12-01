using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public class SoundwaveProjectile : MonoBehaviour, IPoolable
{
    [SerializeField]
    private int _soundwaveDamage = 1;
    [SerializeField]
    private float _soundwaveDuration = 1f;
    [SerializeField]
    private float _soundwaveSpeed = 1f;

    //==========Object Pooling==========
    private IObjectPool<SoundwaveProjectile> _pool;
    //==========Object Pooling==========

    private void OnEnable()
    {
        Invoke(nameof(ReturnToPool), _soundwaveDuration);
    }

    private void Update()
    {
        transform.Translate(_soundwaveSpeed * Time.deltaTime * Vector3.right);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<IDamageable>(out var damageable))
        {
            damageable.Damage(_soundwaveDamage);
        }
    }

    //==========Object Pooling==========
    public void SetPool<T>(IObjectPool<T> pool) where T : class
    {
        this._pool = pool as IObjectPool<SoundwaveProjectile>;
    }

    private void ReturnToPool()
    {
        CancelInvoke();
        _pool?.Release(this);
    }
    //==========Object Pooling==========
}
