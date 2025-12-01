using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

public enum ShooterState
{
    Idle,
    Shooting
}

public class TowerShooter : MonoBehaviour
{
    public event Action OnShootingProjectile;

    [SerializeField]
    private SoundwavePoolManager _soundwavePoolManager;
    [SerializeField]
    private int _shootingFrequency = 3;
    private int _amountToShoot = 1;
    private int _amountShooted = 0;

    private Queue<IDamageable> _target;

    private ShooterState _shooterState;

    private AudioSource _audioSource;

    private void Awake()
    {
        _target = new Queue<IDamageable>();
        _shooterState = ShooterState.Idle;

        _audioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IDamageable>(out var damageable))
        {
            _target.Enqueue(damageable);
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IDamageable>(out _))
        {
            _target.Dequeue();
        }
    }

    private void Update()
    {
        if (_target.Count <= 0)
            return;

        if(_shooterState == ShooterState.Idle)
        {
            _shooterState = ShooterState.Shooting;
            StartCoroutine(LaunchProjectile());
        }
    }

    private IEnumerator LaunchProjectile()
    {
        while(_amountShooted < _amountToShoot)
        {
            _amountShooted++;
            _soundwavePoolManager.SpawnProjectile(transform.position, Quaternion.identity);
            PlayAudio();
            yield return new WaitForSeconds(0.2f); 
        }
        _amountShooted -= _amountToShoot;
        OnShootingProjectile?.Invoke();
        yield return new WaitForSeconds(_shootingFrequency);
        if (_target.Count > 0)
        {
            StartCoroutine(LaunchProjectile());
        }
        else
        {
            _shooterState = ShooterState.Idle;
        }
    }

    public void AddAmountToShoot()
    {
        _amountToShoot++;
    }

    private void PlayAudio()
    {
        _audioSource.Play();
    }
}
