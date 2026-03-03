using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Header("Input Actions")]
    public InputAction LeftAction;
    public InputAction RightAction;
    public InputAction UpAction;
    public InputAction DownAction;

    private Rigidbody2D rb;
    [SerializeField] private Animator _animator;

    [Header("Movement")]
    [SerializeField] private float _speed = 1f;
    private float _baseSpeed;

    private Vector2 moveInput;

    [Header("Dash Settings")]
    public float dashSpeed = 20f;
    public float dashDuration = 0.2f;
    public float dashCooldown = 1f;

    private bool isDashing = false;
    private float lastDashTime = -Mathf.Infinity;

    private Vector2 lastMoveDirection = Vector2.down;

    [Header("Perfect Dodge")]
    public GameObject pdcollider;
    private PDHitbox dodgeHitbox;

    private bool speedBuffActive = false;
    private Coroutine speedBuffRoutine = null;

    private Vector3 baseScale;

    private void Start()
    {
        rb = GetComponent<Rigidbody2D>();

        if (rb != null)
        {
            rb.freezeRotation = true;
            rb.gravityScale = 0f;
        }

        baseScale = transform.localScale;
        _baseSpeed = _speed;

        QualitySettings.vSyncCount = 0;
        Application.targetFrameRate = 60;

        LeftAction.Enable();
        RightAction.Enable();
        UpAction.Enable();
        DownAction.Enable();
    }

    private void Update()
    {
        // Dash trigger
        if (!isDashing && Time.time >= lastDashTime + dashCooldown)
        {
            if (Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame)
            {
                Dash();

                if (pdcollider != null)
                {
                    CapsuleCollider2D playerCollider = GetComponent<CapsuleCollider2D>();
                    if (playerCollider != null)
                    {
                        Vector2 center = playerCollider.bounds.center;
                        pdcollider.transform.position = center;
                    }

                    dodgeHitbox = pdcollider.GetComponent<PDHitbox>();
                    if (dodgeHitbox != null)
                    {
                        dodgeHitbox.Start();
                    }
                }

                return;
            }
        }

        if (isDashing)
        {
            moveInput = Vector2.zero;
            return;
        }

        float horizontal = 0f;
        float vertical = 0f;

        // ✅ No else-if so inputs update instantly and diagonals work cleanly
        if (LeftAction.IsPressed()) horizontal -= 1f;
        if (RightAction.IsPressed()) horizontal += 1f;

        if (UpAction.IsPressed()) vertical += 1f;
        if (DownAction.IsPressed()) vertical -= 1f;

        moveInput = new Vector2(horizontal, vertical).normalized;

        if (moveInput.sqrMagnitude > 0.0001f)
        {
            lastMoveDirection = moveInput;
            FlipX(moveInput.x);
        }
    }

    private void FixedUpdate()
    {
        if (rb == null) return;
        if (isDashing) return;

        // kill leftover collision push so melee cannot poison movement
        rb.linearVelocity = Vector2.zero;

        Vector2 targetPos = rb.position + (moveInput * _speed * Time.fixedDeltaTime);
        rb.MovePosition(targetPos);

        // ✅ Drive animation from the same timestep that moves the character
        bool moving = moveInput.sqrMagnitude > 0.0001f;
        _animator.SetBool("isRunning", moving);
    }

    private void Dash()
    {
        Vector2 inputDir = moveInput;

        if (inputDir != Vector2.zero)
            lastMoveDirection = inputDir;
        else
            inputDir = lastMoveDirection;

        float maxDistance = dashSpeed * dashDuration;
        RaycastHit2D hit = Physics2D.Raycast(transform.position, inputDir, maxDistance, LayerMask.GetMask("Wall"));

        float dashDistance = hit.collider ? Mathf.Max(0f, hit.distance - 0.1f) : maxDistance;
        Vector3 targetPos = transform.position + (Vector3)(inputDir * dashDistance);

        StartCoroutine(DashCoroutine(targetPos));
        lastDashTime = Time.time;

        // optional: set run true immediately so legs don’t lag on dash start
        _animator.SetBool("isRunning", true);
    }

    private IEnumerator DashCoroutine(Vector3 targetPos)
    {
        isDashing = true;

        if (rb != null) rb.linearVelocity = Vector2.zero;

        float elapsed = 0f;
        Vector3 startPos = transform.position;

        while (elapsed < dashDuration)
        {
            transform.position = Vector3.Lerp(startPos, targetPos, elapsed / dashDuration);
            elapsed += Time.deltaTime;
            yield return null;
        }

        transform.position = targetPos;

        if (rb != null) rb.linearVelocity = Vector2.zero;

        isDashing = false;
    }

    private void FlipX(float x)
    {
        if (Mathf.Abs(x) < 0.001f) return;

        float sign = Mathf.Sign(x);
        transform.localScale = new Vector3(Mathf.Abs(baseScale.x) * sign, baseScale.y, baseScale.z);
    }

    public bool returnInput()
    {
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
    }

    public void ApplySpeedBuff(int speedAmount, float durationSeconds)
    {
        if (!speedBuffActive)
        {
            speedBuffActive = true;
            _speed = _baseSpeed + speedAmount;
        }

        if (speedBuffRoutine != null)
            StopCoroutine(speedBuffRoutine);

        speedBuffRoutine = StartCoroutine(SpeedBuffDuration(durationSeconds));
    }

    private IEnumerator SpeedBuffDuration(float durationSeconds)
    {
        yield return new WaitForSeconds(durationSeconds);

        _speed = _baseSpeed;
        speedBuffActive = false;
        speedBuffRoutine = null;
    }

    public void IncreaseSpeed(int SpeedAmount)
    {
        ApplySpeedBuff(SpeedAmount, 3f);
    }
}