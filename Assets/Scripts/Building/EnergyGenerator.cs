using System;
using System.Collections;
using UnityEngine;

public class EnergyGenerator : Building
{
    [SerializeField]
    private int _energyPerSecond = 1;
    private int _currentEnergy;
    private int _maxEnergy = 100;
    private int _energyGenerateInterval = 1;

    protected override void Start()
    {
        base.Start();
        StartCoroutine(GenerateEnergy());
    }

    IEnumerator GenerateEnergy()
    {
        while (true)
        {
            yield return new WaitForSeconds(_energyGenerateInterval);
            _currentEnergy = GameManager.Instance.Energy;
            _currentEnergy += _energyPerSecond;
            _currentEnergy = Mathf.Clamp(_currentEnergy, 0, _maxEnergy);
            GameManager.Instance.SetEnergy(_currentEnergy);
        }
    }
}
