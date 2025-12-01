using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public interface IDamageable
{
    void Damage(int damage);
}

public enum EnemyState
{
    Walking,
    Attacking
}

public class EnemyController : MonoBehaviour, IDamageable, IPoolable
{
    [SerializeField]
    private float _moveSpeed = 3f;
    [SerializeField]
    private int _attackCooldown = 1;
    [SerializeField]
    private int _attackDamage = 1;
    private Rigidbody2D _rb;

    private EnemyState _enemyState;

    [SerializeField]
    private int _maxHealth = 10;
    private int _currentHealth;

    [SerializeField]
    private float _damageTiming = 0.5f;
    private Animator _animator;

    private AudioSource _audioSource;

    //==========Object Pooling==========
    private IObjectPool<EnemyController> _pool;
    //==========Object Pooling==========

    private void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _audioSource = GetComponent<AudioSource>();

        _enemyState = EnemyState.Walking;
    }

    private void OnEnable()
    {
        _currentHealth = _maxHealth;
    }

    private void FixedUpdate()
    {
        MoveEnemy();
    }

    private void MoveEnemy()
    {
        if (_enemyState == EnemyState.Walking)
        {
            _rb.MovePosition(_rb.position + _moveSpeed * Time.fixedDeltaTime * Vector2.left);
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Building>(out var damageableObject))
        {
            _enemyState = EnemyState.Attacking;
            StartCoroutine(AttackCooldownCo(damageableObject));
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<Building>(out var damageableObject))
        {
            _enemyState = EnemyState.Walking;
        }
    }

    IEnumerator AttackCooldownCo(Building damageableObject)
    {
        _animator.SetTrigger("Attack");
        yield return new WaitForSeconds(_damageTiming);
        damageableObject.TakeDamage(_attackDamage);
        yield return new WaitForSeconds(_attackCooldown);
        if (_enemyState == EnemyState.Attacking)
        {
            StartCoroutine(AttackCooldownCo(damageableObject));
        }
    }

    public void Damage(int damage)
    {
        _animator.SetTrigger("Hurt");
        _currentHealth -= damage;

        if (_currentHealth <= 0)
        {
            StartCoroutine(DeathCo());
        }
    }

    IEnumerator DeathCo()
    {
        _animator.SetTrigger("Death");
        yield return new WaitForSeconds(0.9f);
        ReturnToPool();
    }

    //==========Object Pooling==========
    public void SetPool<T>(IObjectPool<T> pool) where T : class
    {
        this._pool = pool as IObjectPool<EnemyController>;
    }

    private void ReturnToPool()
    {
        CancelInvoke();
        _pool?.Release(this);
    }
    //==========Object Pooling==========

    private void PlayAudio()
    {
        _audioSource.Play();
    }
}
