using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SoundwavePoolManager : MonoBehaviour
{
    [SerializeField]
    private SoundwaveProjectile _soundwavePrefab;
    private GenericPool<SoundwaveProjectile> _soundwavePool;

    private void Awake()
    {
        _soundwavePool = new GenericPool<SoundwaveProjectile>(_soundwavePrefab, 5, 10, transform);
    }

    public SoundwaveProjectile SpawnProjectile(Vector3 position, Quaternion rotation)
    {
        return _soundwavePool.Get(position, rotation);
    }
}
