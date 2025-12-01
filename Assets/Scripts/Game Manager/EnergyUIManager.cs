using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class EnergyUIManager : MonoBehaviour
{
    [SerializeField]
    private TextMeshProUGUI _energyText;
    
    private void Start()
    {
        GameManager.Instance.OnEnergyUpdated += UpdateEnergyText;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnEnergyUpdated -= UpdateEnergyText;
    }

    private void UpdateEnergyText()
    {
        _energyText.text = GameManager.Instance.Energy.ToString();
    }
}
