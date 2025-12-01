using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface IBuildable
{
    void Build();
    string GetName();
    string GetLevel();
    string GetCost();
}

public class BuildSite : Building, IBuildable
{
    [SerializeField]
    private int _level = 0;
    [SerializeField]
    private int _maxLevel;
    [SerializeField]
    private AnimationClip[] _idleAnimation;
    [SerializeField]
    private AnimationClip[] _shootingAnimation;
    [SerializeField]
    private int[] _costs;
    [SerializeField]
    private TowerShooter _shooter;

    private Animator _animator;

    private void Awake()
    {
        _animator = GetComponent<Animator>();
    }

    protected override void Start()
    {
        base.Start();
        _maxLevel = _idleAnimation.Length - 1;
        _shooter.gameObject.SetActive(false);

        _shooter.OnShootingProjectile += PlayShootingAnimation;

        //_spriteRenderer.sprite = _sprites[_level]; //level 0
    }

    private void OnDestroy()
    {
        _shooter.OnShootingProjectile -= PlayShootingAnimation;
    }

    private void PlayShootingAnimation()
    {
        _animator.PlayInFixedTime(_shootingAnimation[_level - 1].name, 0, _shootingAnimation[_level - 1].length);
    }

    private void UpdateVisual()
    {
        _animator.Play(_idleAnimation[_level].name);
    }

    private void ActivateShooter()
    {
        if (_shooter.isActiveAndEnabled)
        {
            _shooter.AddAmountToShoot();
            return;
        }

        _shooter.gameObject.SetActive(true);
    }

    public void Build()
    {
        if (_level == _maxLevel) return;

        if (GameManager.Instance.Energy >= _costs[_level])
        {
            GameManager.Instance.UpdateEnergy(-_costs[_level]);
            //update energy ui
            _level++;
            UpdateVisual();
            ActivateShooter();
            BuildingUpgradeUIManager.Instance.HideBuildingUpgradeUI();
        }
    }

    public string GetName()
    {
        return _buildingName;
    }

    public string GetLevel()
    {
        if (_level == _maxLevel)
            return "Max";

        return _level.ToString();
    }

    public string GetCost()
    {
        return _costs[_level].ToString();
    }
}
