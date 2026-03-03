using System.Collections;
using UnityEngine;
using TMPro;

public class GunSystem : MonoBehaviour
{
    [Header("Ammo Settings")]
    [SerializeField] private bool useAmmoSystem = true;
    [SerializeField] private int maxAmmo = 10;
    [SerializeField] private float reloadTime = 1.5f;

    [Header("Auto Reload")]
    [SerializeField] private bool autoReloadWhenEmpty = true;

    [Header("UI")]
    [SerializeField] private TextMeshProUGUI ammoText;
    [SerializeField] private TextMeshProUGUI reloadPromptText;

    [Header("Audio")]
    [SerializeField] private AudioSource gunAudioSource;
    [SerializeField] private AudioClip shootSound;
    [SerializeField] private AudioClip reloadSound;

    [Header("Powerup Settings")]
    [SerializeField] private float powerupDuration = 3f;      // used by Decrease()
    [SerializeField] private float infiniteAmmoTimer = 5f;    // used by infiniteAmmo()
    [SerializeField] private int increasedAmmo = 100;         // used by infiniteAmmo()

    private int currentAmmo;
    private bool isReloading;

    private Coroutine reloadTimeRoutine;
    private Coroutine infiniteAmmoRoutine;

    private void Start()
    {
        currentAmmo = maxAmmo;
        UpdateAmmoUI();
        ShowReloadPrompt(false);
    }

    private void Update()
    {
        if (!useAmmoSystem) return;
        if (isReloading) return;

        // Manual reload
        if (Input.GetKeyDown(KeyCode.R) && CanReload())
        {
            StartCoroutine(Reload());
            return;
        }

        // Prompt only when empty
        ShowReloadPrompt(currentAmmo <= 0);

        // Auto reload when empty
        if (currentAmmo <= 0 && autoReloadWhenEmpty)
        {
            StartCoroutine(Reload());
        }
    }

    public bool CanShoot()
    {
        if (!useAmmoSystem) return !isReloading;

        if (isReloading) return false;
        return currentAmmo > 0;
    }

    public void UseBullet()
    {
        if (!useAmmoSystem)
        {
            PlayShootSound();
            return;
        }

        if (isReloading) return;
        if (currentAmmo <= 0) return;

        currentAmmo--;
        UpdateAmmoUI();
        PlayShootSound();

        // If we hit 0, start reload immediately (auto behavior)
        if (currentAmmo <= 0 && autoReloadWhenEmpty && CanReload())
        {
            StartCoroutine(Reload());
        }
    }

    private bool CanReload()
    {
        return !isReloading && currentAmmo < maxAmmo;
    }

    private IEnumerator Reload()
    {
        if (!useAmmoSystem) yield break;
        if (isReloading) yield break;

        isReloading = true;
        ShowReloadPrompt(false);
        PlayReloadSound();

        yield return new WaitForSeconds(reloadTime);

        currentAmmo = maxAmmo;
        isReloading = false;

        UpdateAmmoUI();
    }

    private void UpdateAmmoUI()
    {
        if (ammoText != null)
        {
            if (!useAmmoSystem)
                ammoText.text = "∞";
            else
                ammoText.text = currentAmmo + " / " + maxAmmo;
        }
    }

    private void ShowReloadPrompt(bool show)
    {
        if (reloadPromptText == null) return;
        reloadPromptText.gameObject.SetActive(show);
        if (show) reloadPromptText.text = "NO AMMO  (R)";
    }

    private void PlayShootSound()
    {
        if (gunAudioSource != null && shootSound != null)
            gunAudioSource.PlayOneShot(shootSound);
    }

    private void PlayReloadSound()
    {
        if (gunAudioSource != null && reloadSound != null)
            gunAudioSource.PlayOneShot(reloadSound);
    }

    // Optional helpers
    public int GetCurrentAmmo() => currentAmmo;
    public int GetMaxAmmo() => maxAmmo;
    public bool IsReloading() => isReloading;

    public void ForceNormalAmmo()
    {
        useAmmoSystem = true;
        currentAmmo = maxAmmo;
        isReloading = false;
        UpdateAmmoUI();
        ShowReloadPrompt(false);
    }

    // =========================================================
    // COMPATIBILITY: These fix your two console errors
    // =========================================================

    // GunPowerup.cs expects this name
    public void Decrease(float reloadtimeDecrease)
    {
        if (!useAmmoSystem) return;

        // Reduce reloadTime temporarily, then restore
        float oldReload = reloadTime;
        reloadTime = Mathf.Max(0.05f, reloadTime - reloadtimeDecrease);

        if (reloadTimeRoutine != null) StopCoroutine(reloadTimeRoutine);
        reloadTimeRoutine = StartCoroutine(RestoreReloadTimeAfter(oldReload, powerupDuration));
    }

    private IEnumerator RestoreReloadTimeAfter(float oldReload, float seconds)
    {
        yield return new WaitForSeconds(seconds);
        reloadTime = oldReload;
        reloadTimeRoutine = null;
    }

    // PDHitbox.cs expects this name (even though it’s a weird place to call it)
    public void infiniteAmmo()
    {
        if (!useAmmoSystem) return;

        if (infiniteAmmoRoutine != null) StopCoroutine(infiniteAmmoRoutine);
        infiniteAmmoRoutine = StartCoroutine(InfiniteAmmoRoutine());
    }

    private IEnumerator InfiniteAmmoRoutine()
    {
        int oldMax = maxAmmo;
        int oldCurrent = currentAmmo;

        maxAmmo = increasedAmmo;
        currentAmmo = increasedAmmo;
        UpdateAmmoUI();

        yield return new WaitForSeconds(infiniteAmmoTimer);

        maxAmmo = oldMax;
        currentAmmo = Mathf.Clamp(oldCurrent, 0, maxAmmo);
        UpdateAmmoUI();

        infiniteAmmoRoutine = null;
    }
}