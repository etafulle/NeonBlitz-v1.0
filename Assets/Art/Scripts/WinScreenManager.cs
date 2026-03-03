using System.Collections;
using System.Reflection;
using UnityEngine;
using UnityEngine.SceneManagement;

public class WinScreenManager : MonoBehaviour
{
    public GameObject winScreenUI;

    [Header("Victory FX")]
    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip victoryClip;
    [SerializeField] private float slowMoScale = 0.25f;
    [SerializeField] private float slowMoDurationRealtime = 0.6f;

    [Header("Endless Mode")]
    [SerializeField] private HealthSystem playerHealth;
    [SerializeField] private GameTimer gameTimer;

    [Header("Disable Player Controls On Win")]
    [SerializeField] private MonoBehaviour[] playerControlScripts;
    [SerializeField] private Animator playerAnimator;
    [SerializeField] private Rigidbody2D playerRb;
    [SerializeField] private bool freezePlayerVelocity = true;

    [Header("Camera")]
    [SerializeField] private Camera mainCamera;
    [SerializeField] private MonoBehaviour cameraController; // your CameraController script

    [Header("Fix UI Jiggle (Camera Displacement)")]
    [SerializeField] private bool disableCameraDisplacementInEndless = true;
    [SerializeField] private float endlessDisplacementValue = 0f; // set to 0 to kill mouse offset

    private bool hasShown;
    private bool endlessActive;

    private float originalFixedDeltaTime;
    private object cachedOriginalDisplacement;
    private bool cachedDisplacementValid;

    private void Awake()
    {
        originalFixedDeltaTime = Time.fixedDeltaTime;

        if (mainCamera == null)
            mainCamera = Camera.main;

        if (winScreenUI != null) winScreenUI.SetActive(false);
        else Debug.LogError("WinScreenUI is not assigned in WinScreenManager!");

        // Cache original displacement once at startup
        CacheCameraDisplacementValue();
    }

    public void ShowWinScreen()
    {
        if (endlessActive) return;
        if (hasShown) return;

        hasShown = true;
        StartCoroutine(WinRoutine());
    }

    private IEnumerator WinRoutine()
    {
        Time.timeScale = slowMoScale;
        Time.fixedDeltaTime = originalFixedDeltaTime * Time.timeScale;

        if (audioSource != null && victoryClip != null)
            audioSource.PlayOneShot(victoryClip);

        yield return new WaitForSecondsRealtime(slowMoDurationRealtime);

        SetPlayerControlEnabled(false);

        // Optional: freeze camera movement while win screen is up
        if (cameraController != null)
            cameraController.enabled = false;

        if (winScreenUI != null) winScreenUI.SetActive(true);

        Time.timeScale = 0f;
        Time.fixedDeltaTime = originalFixedDeltaTime;
    }

    private void SetPlayerControlEnabled(bool enabled)
    {
        if (playerControlScripts != null)
        {
            foreach (var script in playerControlScripts)
                if (script != null) script.enabled = enabled;
        }

        if (playerAnimator != null)
            playerAnimator.enabled = enabled;

        if (!enabled && freezePlayerVelocity && playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
            playerRb.angularVelocity = 0f;
        }
    }

    public void PlayAgain()
    {
        Time.timeScale = 1f;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        RestoreCameraDisplacementIfNeeded();

        SetPlayerControlEnabled(true);
        if (cameraController != null) cameraController.enabled = true;

        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void StartEndless()
    {
        endlessActive = true;
        hasShown = false;

        if (winScreenUI != null) winScreenUI.SetActive(false);

        Time.timeScale = 1f;
        Time.fixedDeltaTime = originalFixedDeltaTime;

        // Re-enable gameplay scripts
        SetPlayerControlEnabled(true);
        if (cameraController != null) cameraController.enabled = true;

        // Key fix: kill camera mouse displacement in endless to stop world space UI wobble
        if (disableCameraDisplacementInEndless)
            SetCameraDisplacementValue(endlessDisplacementValue);

        // Reset HP
        if (playerHealth != null)
            playerHealth.SetHealth(playerHealth.maxHealth);

        // Switch timer
        if (gameTimer != null)
            gameTimer.BeginEndlessMode();
    }

    // ----------------------------
    // Camera displacement helpers
    // ----------------------------

    private void CacheCameraDisplacementValue()
    {
        cachedDisplacementValid = false;
        cachedOriginalDisplacement = null;

        if (cameraController == null) return;

        if (TryGetFloatMember(cameraController, out float value))
        {
            cachedOriginalDisplacement = value;
            cachedDisplacementValid = true;
        }
    }

    private void RestoreCameraDisplacementIfNeeded()
    {
        if (!disableCameraDisplacementInEndless) return;
        if (!cachedDisplacementValid) return;
        if (cameraController == null) return;

        if (cachedOriginalDisplacement is float f)
            TrySetFloatMember(cameraController, f);
    }

    private void SetCameraDisplacementValue(float newValue)
    {
        if (cameraController == null) return;

        // Make sure we have the original cached
        if (!cachedDisplacementValid)
            CacheCameraDisplacementValue();

        TrySetFloatMember(cameraController, newValue);
    }

    // Tries common names like "displacementMultiplier" etc via reflection
    private bool TryGetFloatMember(object target, out float value)
    {
        value = 0f;
        if (target == null) return false;

        var t = target.GetType();

        string[] names =
        {
            "displacementMultiplier",
            "DisplacementMultiplier",
            "mouseDisplacement",
            "MouseDisplacement",
            "cursorDisplacement",
            "CursorDisplacement"
        };

        foreach (var n in names)
        {
            var f = t.GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null && f.FieldType == typeof(float))
            {
                value = (float)f.GetValue(target);
                return true;
            }

            var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (p != null && p.PropertyType == typeof(float) && p.CanRead)
            {
                value = (float)p.GetValue(target);
                return true;
            }
        }

        return false;
    }

    private bool TrySetFloatMember(object target, float newValue)
    {
        if (target == null) return false;

        var t = target.GetType();

        string[] names =
        {
            "displacementMultiplier",
            "DisplacementMultiplier",
            "mouseDisplacement",
            "MouseDisplacement",
            "cursorDisplacement",
            "CursorDisplacement"
        };

        foreach (var n in names)
        {
            var f = t.GetField(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (f != null && f.FieldType == typeof(float))
            {
                f.SetValue(target, newValue);
                return true;
            }

            var p = t.GetProperty(n, BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);
            if (p != null && p.PropertyType == typeof(float) && p.CanWrite)
            {
                p.SetValue(target, newValue);
                return true;
            }
        }

        return false;
    }
}