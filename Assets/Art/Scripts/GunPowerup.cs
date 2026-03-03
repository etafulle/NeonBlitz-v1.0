using UnityEngine;
using System.Collections;

public class GunPowerup : MonoBehaviour
{
    [Header("Gun Buff Settings")]
    public float tbsAmount = 0.4f;
    public float respawnTime = 14f;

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

        // Optional: auto grab AudioSource if you forgot to assign it
        if (pickupAudioSource == null)
        {
            pickupAudioSource = GetComponent<AudioSource>();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCoolingDown) return;
        if (!other.CompareTag("Player")) return;

        bool appliedSomething = false;

        PlayerShoot playerShooting = other.GetComponent<PlayerShoot>();
        if (playerShooting != null)
        {
            playerShooting.Increase(tbsAmount);
            appliedSomething = true;
        }

        GunSystem reloadSystem = other.GetComponent<GunSystem>();
        if (reloadSystem != null)
        {
            reloadSystem.Decrease(tbsAmount);
            appliedSomething = true;
        }

        if (!appliedSomething)
        {
            Debug.LogWarning("GunPowerup: Player entered but missing PlayerShoot and GunSystem.");
            return;
        }

        // Play pickup sound once when successfully picked up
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



