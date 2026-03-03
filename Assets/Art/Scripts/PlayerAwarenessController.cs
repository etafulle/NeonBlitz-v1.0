
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerAwarenessController : MonoBehaviour
{
    public bool AwareOfPlayer { get; private set; }
    public Vector2 DirectionToPlayer { get; private set; }

    [SerializeField]
    private float _playerAwarenessDistance;

    private Transform _player;
    private HealthSystem _playerHealthSystem;

    private void Awake()
    {
        _player = FindObjectOfType<PlayerMovement>()?.transform;

        if (_player != null)
        {
            _playerHealthSystem = _player.GetComponent<HealthSystem>();
        }
    }

    void Update()
    {
        if (_player == null || (_playerHealthSystem != null && _playerHealthSystem.IsDead()))
        {
            AwareOfPlayer = false;
            return;
        }

        Vector2 enemyToPlayerVector = _player.position - transform.position;
        DirectionToPlayer = enemyToPlayerVector.normalized;

        AwareOfPlayer = enemyToPlayerVector.magnitude <= _playerAwarenessDistance;
    }
}
