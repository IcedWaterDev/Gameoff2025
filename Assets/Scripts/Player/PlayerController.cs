using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    private Rigidbody2D _rb;
    private Animator _animator;
    private SpriteRenderer _spriteRenderer;

    private Vector2 _movement;

    [SerializeField]
    private float _moveSpeed;

    void Start()
    {
        _rb = GetComponent<Rigidbody2D>();
        _animator = GetComponent<Animator>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
    }

    void FixedUpdate()
    {
        _movement.x = Input.GetAxisRaw("Horizontal");
        _animator.SetFloat("moveSpeed", Mathf.Abs(_movement.x));

        if (_movement != Vector2.zero)
        {
            _rb.MovePosition(_rb.position + _moveSpeed * Time.fixedDeltaTime * _movement);

            FlipSpriteX(_movement.x);
        }
    }

    private void FlipSpriteX(float x)
    {
        if(x >= 0)
        {
            _spriteRenderer.flipX = false;
        }
        else
        {
            _spriteRenderer.flipX = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.TryGetComponent<IBuildable>(out var buildable))
        {
            BuildingUpgradeUIManager.Instance.SetCurrentBuilding(buildable);
            BuildingUpgradeUIManager.Instance.ShowBuildingUpgradeUI();
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.TryGetComponent<IBuildable>(out _))
        {
            BuildingUpgradeUIManager.Instance.HideBuildingUpgradeUI();
        }
    }
}
