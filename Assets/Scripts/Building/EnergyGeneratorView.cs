using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EnergyGeneratorView : MonoBehaviour
{
    private SpriteRenderer _spriteRenderer;
    [SerializeField]
    private int _lowEnergyIndicator;
    [SerializeField]
    private int _mediumEnergyIndicator;
    [SerializeField]
    private int _highEnergyIndicator;

    [SerializeField]
    private Sprite[] _visual;

    private void Awake()
    {
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    private void Start()
    {
        GameManager.Instance.OnEnergyUpdated += UpdateVisual;
    }

    private void OnDestroy()
    {
        GameManager.Instance.OnEnergyUpdated -= UpdateVisual;
    }

    private void Update()
    {
        
    }

    private void UpdateVisual()
    {
        if (GameManager.Instance.Energy <= _lowEnergyIndicator)
        {
            ChangeVisual(0);
        }
        else if (GameManager.Instance.Energy <= _mediumEnergyIndicator)
        {
            ChangeVisual(1);
        }
        else if (GameManager.Instance.Energy <= _highEnergyIndicator)
        {
            ChangeVisual(2);
        }
        else
        {
            ChangeVisual(3);
        }
    }

    private void ChangeVisual(int index)
    {
        _spriteRenderer.sprite = _visual[index];
    }
}
