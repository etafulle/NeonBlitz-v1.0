using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Bullet : MonoBehaviour
{
    [Header("Damage & Speed")]
    [SerializeField] private int playerBulletDamage = 50;
    [SerializeField] private int enemyBulletDamage = 1;

    // Used ONLY as a fallback if the spawner didnt set velocity
    [SerializeField] private float speed = 16f;

    [Header("Return To Sender")]
    [SerializeField] private bool returnToSender = true;
    [SerializeField] private float homingStrength = 0f;

    [Header("Shooter (optional)")]
    public GameObject shooter;

    [Header("Colors")]
    [SerializeField] private Color playerAndReflectedColor = new Color(0f, 1f, 0.2f);
    [SerializeField] private Color enemyBulletColor = Color.red;

    private Rigidbody2D rb;
    private bool isReflected;

    // Cache allegiance so bullets still behave if shooter dies
    private bool spawnedAsEnemyBullet;
    private Transform shooterTransform;

    // ✅ NEW: prevents the “fallback to player” from ever hijacking enemy bullets
    private bool wasInitializedBySpawner = false;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        // Make fast triggers more reliable
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
    }

    // ✅ NEW: call this from enemy spawners
    public void InitializeEnemyBullet(GameObject shooterObj)
    {
        shooter = shooterObj;
        shooterTransform = shooter != null ? shooter.transform : null;

        spawnedAsEnemyBullet = true;
        wasInitializedBySpawner = true;

        ApplyColor();
    }

    // ✅ OPTIONAL: call this from player spawners if you ever want explicitness
    public void InitializePlayerBullet(GameObject shooterObj)
    {
        shooter = shooterObj;
        shooterTransform = shooter != null ? shooter.transform : null;

        spawnedAsEnemyBullet = false;
        wasInitializedBySpawner = true;

        ApplyColor();
    }

    private void Start()
    {
        // ✅ If spawner already initialized, DO NOT override anything
        if (!wasInitializedBySpawner)
        {
            // If shooter never got assigned, assume PLAYER bullet
            if (shooter == null)
            {
                GameObject foundPlayer = GameObject.FindWithTag("Player");
                if (foundPlayer != null)
                    shooter = foundPlayer;
            }

            if (shooter != null) shooterTransform = shooter.transform;

            // Cache allegiance ONCE (fallback behavior only)
            spawnedAsEnemyBullet = CompareTag("EnemyBullet") || (shooter != null && !shooter.CompareTag("Player"));

            ApplyColor();
        }

        // Only set velocity if spawner didnt already set it
        if (rb != null)
        {
            if (rb.linearVelocity.sqrMagnitude < 0.0001f)
            {
                rb.linearVelocity = (Vector2)transform.right * speed;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isReflected) return;
        if (!returnToSender) return;
        if (homingStrength <= 0f) return;
        if (shooterTransform == null) return;
        if (rb == null) return;

        float currentSpeed = rb.linearVelocity.magnitude;
        Vector2 toShooter = ((Vector2)shooterTransform.position - rb.position).normalized;
        Vector2 desiredVel = toShooter * currentSpeed;

        rb.linearVelocity = Vector2.Lerp(rb.linearVelocity, desiredVel, homingStrength * Time.fixedDeltaTime);
    }

    private bool IsEnemyBullet()
    {
        if (isReflected) return false;
        return spawnedAsEnemyBullet;
    }

    private int GetDamage()
    {
        return IsEnemyBullet() ? enemyBulletDamage : playerBulletDamage;
    }

    private void ApplyColor()
    {
        SpriteRenderer sr = GetComponent<SpriteRenderer>();
        if (sr == null) return;

        sr.color = IsEnemyBullet() ? enemyBulletColor : playerAndReflectedColor;
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Only ignore hitting the shooter BEFORE reflect.
        if (!isReflected && shooter != null && collision.gameObject == shooter) return;

        // Ricochet: player/reflected bullet hits enemy bullet
        if (!IsEnemyBullet() && collision.CompareTag("EnemyBullet"))
        {
            Bullet enemyBullet = collision.GetComponent<Bullet>();
            if (enemyBullet != null)
                enemyBullet.Deflect();

            Destroy(gameObject);
            return;
        }

        HealthSystem hs = collision.GetComponentInParent<HealthSystem>();
        if (hs == null) return;

        // Reflected or player bullet damages enemies
        if (!IsEnemyBullet() && hs.CompareTag("Enemy"))
        {
            hs.TakeDamage(GetDamage());
            Destroy(gameObject);
            return;
        }

        // Enemy bullet damages player
        if (IsEnemyBullet() && hs.CompareTag("Player"))
        {
            hs.TakeDamage(GetDamage());
            Destroy(gameObject);
            return;
        }
    }

    public void Deflect()
    {
        isReflected = true;

        if (rb != null)
        {
            float currentSpeed = rb.linearVelocity.magnitude;

            if (returnToSender && shooterTransform != null)
            {
                Vector2 toShooter = ((Vector2)shooterTransform.position - rb.position).normalized;
                rb.linearVelocity = toShooter * currentSpeed;

                float angle = Mathf.Atan2(toShooter.y, toShooter.x) * Mathf.Rad2Deg;
                transform.rotation = Quaternion.Euler(0f, 0f, angle);
            }
            else
            {
                rb.linearVelocity = -rb.linearVelocity;
            }
        }

        ApplyColor();
    }
}