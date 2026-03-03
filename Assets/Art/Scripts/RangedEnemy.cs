using UnityEngine;
using Pathfinding;

public class RangedEnemy : MonoBehaviour
{
    [Header("Movement Settings")]
    [SerializeField] private float _speed = 200f;
    [SerializeField] private float _nextWaypointDistance = 0.5f;
    [SerializeField] private float _stoppingDistance = 25f;

    [Header("Shooting Settings")]
    [SerializeField] private GameObject projectilePrefab;
    [SerializeField] private Transform firePoint;
    [SerializeField] private float fireCooldown = 2f;
    [SerializeField] private float shootRange = 25f;
    private float fireTimer;

    [Header("Contact Damage")]
    [SerializeField] private bool dealContactDamage = false;
    [SerializeField] private int contactDamage = 1;

    private Rigidbody2D _rigidbody;
    private SpriteRenderer _spriteRenderer;
    private HealthSystem _healthSystem;
    private PlayerAwarenessController _playerAwarenessController;

    private Seeker _seeker;
    private Path _path;
    private int _currentWaypoint = 0;

    [SerializeField] private Transform _target;

    private void Awake()
    {
        _rigidbody = GetComponent<Rigidbody2D>();
        _spriteRenderer = GetComponent<SpriteRenderer>();
        _healthSystem = GetComponent<HealthSystem>();
        _playerAwarenessController = GetComponent<PlayerAwarenessController>();
        _seeker = GetComponent<Seeker>();
    }

    private void Start()
    {
        InvokeRepeating(nameof(UpdatePath), 0f, 0.5f);
        fireTimer = fireCooldown;
    }

    private void UpdatePath()
    {
        if (_seeker.IsDone()
            && _playerAwarenessController != null
            && _playerAwarenessController.AwareOfPlayer
            && _target != null)
        {
            _seeker.StartPath(_rigidbody.position, _target.position, OnPathComplete);
        }
    }

    private void OnPathComplete(Path p)
    {
        if (!p.error)
        {
            _path = p;
            _currentWaypoint = 0;
        }
    }

    private void FixedUpdate()
    {
        if (_healthSystem != null && _healthSystem.IsDead()) return;

        if (_playerAwarenessController != null && _playerAwarenessController.AwareOfPlayer && _target != null)
        {
            MoveAndAttack();
        }

        FlipSprite();
    }

    private void MoveAndAttack()
    {
        float distanceToPlayer = Vector2.Distance(_rigidbody.position, _target.position);

        if (distanceToPlayer <= shootRange)
        {
            if (distanceToPlayer <= _stoppingDistance)
            {
                _rigidbody.linearVelocity = Vector2.zero;
            }
            else
            {
                FollowDirectlyTo(_target.position);
            }

            fireTimer -= Time.fixedDeltaTime;
            if (fireTimer <= 0f)
            {
                FireProjectile();
                fireTimer = fireCooldown;
            }

            return;
        }

        if (_path == null) return;
        if (_currentWaypoint >= _path.vectorPath.Count) return;

        Vector2 direction = ((Vector2)_path.vectorPath[_currentWaypoint] - _rigidbody.position).normalized;
        Vector2 move = direction * _speed * Time.fixedDeltaTime;

        _rigidbody.MovePosition(_rigidbody.position + move);

        float dist = Vector2.Distance(_rigidbody.position, _path.vectorPath[_currentWaypoint]);
        if (dist < _nextWaypointDistance)
        {
            _currentWaypoint++;
        }
    }

    private void FollowDirectlyTo(Vector2 targetPosition)
    {
        Vector2 dir = (targetPosition - _rigidbody.position).normalized;
        Vector2 move = dir * _speed * Time.fixedDeltaTime;
        _rigidbody.MovePosition(_rigidbody.position + move);
    }

    private void FireProjectile()
    {
        if (projectilePrefab == null || firePoint == null || _target == null)
        {
            Debug.LogWarning("Projectile prefab, fire point, or target not assigned!");
            return;
        }

        Vector2 directionToPlayer = (_target.position - firePoint.position).normalized;
        float angle = Mathf.Atan2(directionToPlayer.y, directionToPlayer.x) * Mathf.Rad2Deg;
        Quaternion bulletRotation = Quaternion.AngleAxis(angle, Vector3.forward);

        GameObject bulletGO = Instantiate(projectilePrefab, firePoint.position, bulletRotation);

        Bullet bulletScript = bulletGO.GetComponent<Bullet>();
        if (bulletScript == null) bulletScript = bulletGO.GetComponentInChildren<Bullet>();

        // ✅ THE FIX: force this projectile to be treated as an ENEMY bullet forever
        if (bulletScript != null)
        {
            bulletScript.InitializeEnemyBullet(this.gameObject);
        }
        else
        {
            Debug.LogWarning("RangedEnemy fired projectile but no Bullet script was found on prefab.");
        }

        SpriteRenderer sr = bulletGO.GetComponent<SpriteRenderer>();
        if (sr == null) sr = bulletGO.GetComponentInChildren<SpriteRenderer>();

        if (sr != null)
        {
            sr.color = Color.red;
        }
    }

    private void FlipSprite()
    {
        if (_rigidbody.linearVelocity.x > 0.01f) _spriteRenderer.flipX = false;
        else if (_rigidbody.linearVelocity.x < -0.01f) _spriteRenderer.flipX = true;
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (!dealContactDamage) return;

        if (collision.gameObject.CompareTag("Player"))
        {
            HealthSystem playerHealth = collision.gameObject.GetComponent<HealthSystem>();
            if (playerHealth != null)
            {
                playerHealth.TakeDamage(contactDamage);
            }
        }
    }
}