using UnityEngine;
using System.Collections;

public class HealthPowerUp : MonoBehaviour
{
    public int healAmount = 20;
    public float respawnTime = 15f;

    [Header("Optional Label (World Space Canvas)")]
    [SerializeField] private GameObject labelRoot;

    [Header("Pickup Sound")]
    [SerializeField] private AudioSource pickupAudioSource; // Add AudioSource to this powerup and drag it here
    [SerializeField] private AudioClip pickupClip;          // Drag your pickup sound here

    private SpriteRenderer spriteRenderer;
    private Collider2D col;
    private bool isCoolingDown;

    private void Awake()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        col = GetComponent<Collider2D>();

        if (labelRoot == null)
        {
            Canvas c = GetComponentInChildren<Canvas>(true);
            if (c != null) labelRoot = c.gameObject;
        }

        // Auto-grab AudioSource if not assigned
        if (pickupAudioSource == null)
        {
            pickupAudioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCoolingDown) return;
        if (!other.CompareTag("Player")) return;

        HealthSystem playerHealth = other.GetComponent<HealthSystem>();
        if (playerHealth == null)
        {
            Debug.LogError("HealthPowerUp: No HealthSystem component found on Player!");
            return;
        }

        playerHealth.RestoreHealth(healAmount);

        // Play pickup sound when collected
        if (pickupAudioSource != null && pickupClip != null)
        {
            pickupAudioSource.PlayOneShot(pickupClip);
        }

        StartCoroutine(RespawnPowerUp());
    }

    private IEnumerator RespawnPowerUp()
    {
        isCoolingDown = true;
        SetPowerupVisible(false);

        yield return new WaitForSeconds(respawnTime);

        SetPowerupVisible(true);
        isCoolingDown = false;
    }

    private void SetPowerupVisible(bool visible)
    {
        if (spriteRenderer != null) spriteRenderer.enabled = visible;
        if (col != null) col.enabled = visible;
        if (labelRoot != null) labelRoot.SetActive(visible);
    }
}