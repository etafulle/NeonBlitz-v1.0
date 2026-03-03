using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerShoot : MonoBehaviour
{
    [SerializeField] private GameObject _bulletPrefab;
    [SerializeField] private float _bulletSpeed = 16f;
    [SerializeField] private Transform _gunOffset;

    [Header("Fire Rate")]
    [SerializeField] private float _timeBetweenShots = 0.5f;
    [SerializeField] private float _minTimeBetweenShots = 0.08f;

    private float _lastFireTime;
    private float _baseTimeBetweenShots;

    [Header("Input")]
    [SerializeField] public InputAction LeftClick;

    private GunSystem _gunSystem;

    [Header("Powerup Duration")]
    public float duration = 2f;

    private Coroutine _powerupRoutine;

    private void Awake()
    {
        _gunSystem = GetComponent<GunSystem>();
        _baseTimeBetweenShots = _timeBetweenShots;
    }

    private void OnEnable()
    {
        LeftClick.Enable();
    }

    private void OnDisable()
    {
        LeftClick.Disable();
    }

    private void Update()
    {
        if (!LeftClick.IsPressed()) return;
        if (_gunSystem == null) return;

        if (Time.time - _lastFireTime < _timeBetweenShots) return;

        if (!_gunSystem.CanShoot()) return;

        FireBullet();
        _gunSystem.UseBullet();
        _lastFireTime = Time.time;
    }

    private void FireBullet()
    {
        if (_bulletPrefab == null || _gunOffset == null) return;
        if (Camera.main == null) return;

        Vector3 mousePosition = Camera.main.ScreenToWorldPoint(Input.mousePosition);
        mousePosition.z = 0f;

        Vector2 direction = (mousePosition - _gunOffset.position).normalized;
        if (direction.sqrMagnitude <= 0.0001f) direction = Vector2.right;

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        Quaternion rot = Quaternion.Euler(0f, 0f, angle);

        GameObject bullet = Instantiate(_bulletPrefab, _gunOffset.position, rot);

        // Tell the bullet who fired it (important for your enemy vs player logic)
        Bullet bulletScript = bullet.GetComponent<Bullet>();
        if (bulletScript == null) bulletScript = bullet.GetComponentInChildren<Bullet>();
        if (bulletScript != null)
        {
            bulletScript.shooter = this.gameObject;
            // DO NOT call ApplyColorFromShooter() because your Bullet script doesn't have it anymore.
        }

        Rigidbody2D rb = bullet.GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = direction * _bulletSpeed;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        }
    }

    public void Increase(float shotincrease)
    {
        _timeBetweenShots = Mathf.Max(_minTimeBetweenShots, _timeBetweenShots - shotincrease);
        _lastFireTime = Time.time;

        if (_powerupRoutine != null) StopCoroutine(_powerupRoutine);
        _powerupRoutine = StartCoroutine(Duration());
    }

    private IEnumerator Duration()
    {
        yield return new WaitForSeconds(duration);
        _timeBetweenShots = _baseTimeBetweenShots;
        _powerupRoutine = null;
    }
}