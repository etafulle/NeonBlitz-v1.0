using UnityEngine;
using System.Collections;

public class SpeedPowerup : MonoBehaviour
{
    public int speedAmount = 1;
    public float respawnTime = 15f;

    [Header("Buff Duration (seconds)")]
    public float buffDuration = 3f;

    [Header("Optional Label (World Space Canvas)")]
    [SerializeField] private GameObject labelRoot;

    [Header("Pickup Sound")]
    [SerializeField] private AudioSource pickupAudioSource;
    [SerializeField] private AudioClip pickupClip;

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

        if (pickupAudioSource == null)
            pickupAudioSource = GetComponent<AudioSource>();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isCoolingDown) return;
        if (!other.CompareTag("Player")) return;

        PlayerController player = other.GetComponent<PlayerController>();
        if (player == null)
        {
            Debug.LogError("SpeedPowerup: No PlayerController found on Player!");
            return;
        }

        // ✅ Apply once, refresh timer if picked up again
        player.ApplySpeedBuff(speedAmount, buffDuration);

        if (pickupAudioSource != null && pickupClip != null)
            pickupAudioSource.PlayOneShot(pickupClip);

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