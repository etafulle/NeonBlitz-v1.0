using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Pathfinding;

public class EnemyMovement : MonoBehaviour
{
    [SerializeField] private float _speed = 200f;
    [SerializeField] private float _nextWaypointDistance = 0.5f;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private HealthSystem _healthSystem;
    private PlayerAwarenessController _playerAwarenessController;

    private Seeker _seeker;
    private Path _path;
    private int _currentWaypoint = 0;

    [SerializeField] private Transform _target;

    void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _healthSystem = GetComponent<HealthSystem>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
        _seeker = GetComponent<Seeker>();
    }

    void Start()
    {
        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
    }

    void UpdatePath()
    {
        if (_seeker.IsDone() &&
            _playerAwarenessController != null &&
            _playerAwarenessController.AwareOfPlayer &&
            _target != null)
        {
            _seeker.StartPath(_rigidbody.position, _target.position, OnPathComplete);
        }
    }

    void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            _path = p;
            _currentWaypoint = 0;
        }
    }

    void FixedUpdate()
    {
        if (_healthSystem != null && _healthSystem.IsDead()) return;

        if (_playerAwarenessController != null &&
            _playerAwarenessController.AwareOfPlayer)
        {
            MoveAlongPath();
        }

        FlipSprite();
    }

    private void MoveAlongPath()
    {
        if (_path == null) return;

        if (_currentWaypoint >= _path.vectorPath.Count) return;

        Vector2 direction = ((Vector2)_path.vectorPath[_currentWaypoint] - _rigidbody.position).normalized;
        Vector2 movement = direction * _speed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(_rigidbody.position + movement);

        float distance = Vector2.Distance(_rigidbody.position, _path.vectorPath[_currentWaypoint]);
        if (distance < _nextWaypointDistance)
        {
            _currentWaypoint++;
        }
    }

    private void FlipSprite()
    {
        if (_rigidbody.linearVelocity.x > 0)
            _spriteRenderer.flipX = false;
        else if (_rigidbody.linearVelocity.x < 0)
            _spriteRenderer.flipX = true;
    }

    // ✅ CLEAN DAMAGE SYSTEM (1 heart only)
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Boundary"))
        {
            _rigidbody.linearVelocity = -_rigidbody.linearVelocity;
        }
        else if (collision.gameObject.CompareTag("Player"))
        {
            HealthSystem playerHealth = collision.gameObject.GetComponent<HealthSystem>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(1); // 🔥 ONE HEART ONLY
                Debug.Log("Player took 1 damage from enemy collision.");
            }
        }
    }
}