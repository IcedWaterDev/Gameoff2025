using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [SerializeField]
    private TimeManager _timeManager;
    [SerializeField]
    private EnemyPoolManager _enemyPool;

    private int _currentlySpawned;
    private int _enemiesToSpawn = 1;
    private int _maxEnemies = 10;
    private float _enemySpawnRate = 1f;

    [SerializeField]
    private float _minRangeY = 0f;
    [SerializeField]
    private float _maxRangeY = 1f;

    private void Start()
    {
        _timeManager.OnRaidTime += SpawnEnemies;
    }

    private void OnDestroy()
    {
        _timeManager.OnRaidTime -= SpawnEnemies;
    }

    private void SpawnEnemies()
    {
        _currentlySpawned = 0;
        StartCoroutine(SpawnEnemyCo());
    }

    private Vector3 GeneratePosition()
    {
        float randomizeY = Random.Range(_minRangeY, _maxRangeY);
        Vector3 position = new(transform.position.x, randomizeY, transform.position.z);
        return position;
    }

    private IEnumerator SpawnEnemyCo()
    {
        _enemyPool.SpawnEnemy(GeneratePosition(), Quaternion.identity);
        _currentlySpawned++;
        yield return new WaitForSeconds(_enemySpawnRate);
        if (_currentlySpawned < _enemiesToSpawn)
        {
            StartCoroutine(SpawnEnemyCo());
        }
        else
        {
            if (_enemiesToSpawn < _maxEnemies)
            {
                _enemiesToSpawn++;
            }
        }
    }
}
