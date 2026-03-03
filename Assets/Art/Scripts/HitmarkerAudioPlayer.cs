using UnityEngine;

public class HitmarkerAudioPlayer : MonoBehaviour
{
    public static HitmarkerAudioPlayer Instance;

    [SerializeField] private AudioSource audioSource;
    [SerializeField] private AudioClip hitmarkerClip;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();
    }

    public void PlayHitmarker()
    {
        if (audioSource != null && hitmarkerClip != null)
        {
            audioSource.PlayOneShot(hitmarkerClip);
        }
    }
}
