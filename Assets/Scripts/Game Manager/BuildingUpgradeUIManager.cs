using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class BuildingUpgradeUIManager : MonoBehaviour
{
    public static BuildingUpgradeUIManager Instance { get; private set; }

    private IBuildable _currentBuilding;

    [SerializeField]
    private TextMeshProUGUI _buildingNameText;
    [SerializeField]
    private TextMeshProUGUI _buildingLevelText;
    [SerializeField]
    private TextMeshProUGUI _buildingCostText;
    [SerializeField]
    private Button _upgradeButton;
    [SerializeField]
    private GameObject _upgradePanel;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // persists between scenes
    }

    public void SetCurrentBuilding(IBuildable currentBuilding)
    {
        _currentBuilding = currentBuilding;
    }

    public void ShowBuildingUpgradeUI()
    {
        _buildingNameText.text = _currentBuilding.GetName();
        _buildingLevelText.text = $"Level {_currentBuilding.GetLevel()}";
        _buildingCostText.text = $"Cost: {_currentBuilding.GetCost()}";

        _upgradePanel.SetActive(true);
        _upgradeButton.onClick.AddListener(_currentBuilding.Build);
    }

    public void HideBuildingUpgradeUI()
    {
        _upgradeButton.onClick.RemoveAllListeners();
        
        if(_upgradePanel != null)
            _upgradePanel.SetActive(false);
    }
}
