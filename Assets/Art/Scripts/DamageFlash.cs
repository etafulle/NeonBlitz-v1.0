using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class DamageFlash : MonoBehaviour
{
    [Header("Flash Settings")]
    public Image flashImage;            // Drag the UI Image here
    public Color flashColor = new Color(1, 0, 0, 0.4f); // Red w/ 40% alpha
    public float flashDuration = 0.1f;  // How long the flash stays visible
    public float fadeSpeed = 2f;        // How quickly it fades away

    public void TriggerFlash()
    {
        if (!gameObject.activeInHierarchy)
        {
            Debug.LogWarning("DamageFlash GameObject is not active!");
            return;
        }

        if (flashImage != null)
        {
            StartCoroutine(FlashRoutine());
        }
    }

    private IEnumerator FlashRoutine()
    {
        // Set initial flash color
        flashImage.color = flashColor;

        // Wait for flash duration
        yield return new WaitForSeconds(flashDuration);

        // Gradually fade to transparent
        while (flashImage.color.a > 0f)
        {
            Color currentColor = flashImage.color;
            currentColor.a -= Time.deltaTime * fadeSpeed;
            flashImage.color = currentColor;
            yield return null;
        }

        // Fully transparent at end
        flashImage.color = new Color(flashColor.r, flashColor.g, flashColor.b, 0);
    }
}


