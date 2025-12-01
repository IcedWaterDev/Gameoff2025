using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnemyPoolManager : MonoBehaviour
{
    [SerializeField]
    private EnemyController _enemyPrefab;
    private GenericPool<EnemyController> _enemyPool;

    private void Awake()
    {
        _enemyPool = new GenericPool<EnemyController>(_enemyPrefab, 10, 50, transform);
    }

    public EnemyController SpawnEnemy(Vector3 position, Quaternion rotation)
    {
        return _enemyPool.Get(position, rotation);
    }
}
