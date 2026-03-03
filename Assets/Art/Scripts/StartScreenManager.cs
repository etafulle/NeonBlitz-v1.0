using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class StartScreenManager : MonoBehaviour
{
    [Header("Menu UI")]
    public GameObject startScreen;

    [Header("Gameplay Objects To Hide/Show")]
    public GameObject playerControllerRoot;   // drag PlayerController (the parent)
    public GameObject hudCanvas;              // drag HUDCanvas
    public GameObject weaponHudCanvas;        // drag WeaponHUDCanvas

    [Header("Heavy Systems To Disable During Menu (IMPORTANT)")]
    [Tooltip("Drag enemy spawners, parallax, gameplay managers, post processing, etc. Anything heavy that should NOT run while in menu.")]
    [SerializeField] private GameObject[] disableWhileInMenu;

    [Header("Player Components (optional)")]
    public Animator playerAnimator;            // drag Player Animator if you want
    public MonoBehaviour playerMovementScript; // drag PlayerController script (movement)

    [Header("Audio Settings")]
    public AudioSource menuMusic;
    public AudioSource gameMusic;

    [Header("Fade")]
    public Image fadeImage;
    [SerializeField] private float fadeDuration = 2.5f; // slower fade

    private Coroutine fadeRoutine;

    private void Start()
    {
        // Show menu
        if (startScreen != null) startScreen.SetActive(true);

        // Disable heavy gameplay systems while in menu
        SetHeavySystemsEnabled(false);

        // Hide gameplay visuals
        SetGameplayVisible(false);

        // Disable player control
        if (playerMovementScript != null) playerMovementScript.enabled = false;
        if (playerAnimator != null) playerAnimator.enabled = false;

        // Pause game on menu
        Time.timeScale = 0f;

        // Music
        if (menuMusic != null)
        {
            menuMusic.loop = true;
            menuMusic.Play();
        }

        if (gameMusic != null) gameMusic.Stop();

        StartFadeInSafe();
    }

    // CALLED BY THE PLAY BUTTON
    public void StartGame()
    {
        // Hide menu
        if (startScreen != null) startScreen.SetActive(false);

        // Unpause FIRST so gameplay can resume normally
        Time.timeScale = 1f;

        // Re-enable heavy gameplay systems
        SetHeavySystemsEnabled(true);

        // Show gameplay visuals
        SetGameplayVisible(true);

        // Enable player control
        if (playerMovementScript != null) playerMovementScript.enabled = true;

        if (playerAnimator != null)
        {
            playerAnimator.enabled = true;
            playerAnimator.Rebind();
            playerAnimator.Update(0f);
        }

        // Swap music
        if (menuMusic != null) menuMusic.Stop();
        if (gameMusic != null)
        {
            gameMusic.loop = true;
            gameMusic.Play();
        }

        StartFadeInSafe();
    }

    private void SetGameplayVisible(bool visible)
    {
        if (playerControllerRoot != null) playerControllerRoot.SetActive(visible);
        if (hudCanvas != null) hudCanvas.SetActive(visible);
        if (weaponHudCanvas != null) weaponHudCanvas.SetActive(visible);
    }

    private void SetHeavySystemsEnabled(bool enabled)
    {
        if (disableWhileInMenu == null) return;

        for (int i = 0; i < disableWhileInMenu.Length; i++)
        {
            var go = disableWhileInMenu[i];
            if (go != null) go.SetActive(enabled);
        }
    }

    private void StartFadeInSafe()
    {
        if (fadeImage == null) return;

        fadeImage.gameObject.SetActive(true);
        fadeImage.color = new Color(0, 0, 0, 1);

        if (fadeRoutine != null) StopCoroutine(fadeRoutine);
        fadeRoutine = StartCoroutine(FadeIn());
    }

    private IEnumerator FadeIn()
    {
        float elapsed = 0f;

        while (elapsed < fadeDuration)
        {
            elapsed += Time.unscaledDeltaTime;
            float alpha = Mathf.Lerp(1f, 0f, elapsed / fadeDuration);
            fadeImage.color = new Color(0, 0, 0, alpha);
            yield return null;
        }

        fadeImage.gameObject.SetActive(false);
    }

    private void OnDisable()
    {
        // Safety: don’t leave timescale stuck if object gets disabled unexpectedly
        Time.timeScale = 1f;

        // Safety: ensure heavy systems come back if this object gets turned off
        SetHeavySystemsEnabled(true);
    }
}