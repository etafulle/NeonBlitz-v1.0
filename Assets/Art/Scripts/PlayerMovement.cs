
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField]
    private float _speed;

    private Rigidbody2D _rigidbody;
    private Vector2 _movementInput;
    private HealthSystem _healthSystem;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _healthSystem = GetComponent<HealthSystem>(); // Attach health system
    }

    private void FixedUpdate()
    {
        if (_healthSystem != null && _healthSystem.IsDead()) return; // Stop movement if dead

        _rigidbody.linearVelocity = _movementInput * _speed; // Fixed: Use velocity instead of linearVelocity
    }

    private void OnMove(InputValue inputValue)
    {
        _movementInput = inputValue.Get<Vector2>();
    }
}
