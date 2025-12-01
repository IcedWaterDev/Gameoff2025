using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Building : MonoBehaviour
{
    [SerializeField]
    protected string _buildingName;
    [SerializeField]
    private int _maxHealth = 100;
    private int _health;

    protected virtual void Start()
    {
        _health = _maxHealth;
    }

    public void TakeDamage(int damage)
    {
        _health -= damage;
        if (_health <= 0)
        {
            this.gameObject.SetActive(false);
        }
    }
}
