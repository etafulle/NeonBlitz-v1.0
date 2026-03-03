using UnityEngine;
using TMPro;

public class HealthDisplay : MonoBehaviour
{
    [Header("▶ Assign in the Inspector ◀")]

    [Tooltip("Drag your Player GameObject here (and make sure it has a HealthSystem).")]
    [SerializeField] private GameObject playerGameObject;

    [Tooltip("Drag the TextMeshProUGUI component in your Canvas that you want to use for displaying health.")]
    [SerializeField] private TextMeshProUGUI healthText;

    private HealthSystem healthSystem;

    private void Start()
    {
        // Locate / assign the HealthSystem on your player
        if (playerGameObject != null)
        {
            healthSystem = playerGameObject.GetComponent<HealthSystem>();
            if (healthSystem == null)
            {
                Debug.LogError("[HealthDisplay] The assigned Player GameObject has no HealthSystem component.");
                enabled = false;
                return;
            }
        }
        else
        {
            GameObject found = GameObject.FindWithTag("Player");
            if (found != null)
            {
                healthSystem = found.GetComponent<HealthSystem>();
            }

            if (healthSystem == null)
            {
                Debug.LogError("[HealthDisplay] Unable to locate a HealthSystem. Assign playerGameObject or tag your player 'Player'.");
                enabled = false;
                return;
            }

            playerGameObject = healthSystem.gameObject;
        }

        if (healthText == null)
        {
            Debug.LogError("[HealthDisplay] healthText is not assigned in the Inspector.");
            enabled = false;
            return;
        }

        UpdateHealthText();
    }

    private void Update()
    {
        UpdateHealthText();
    }

    private void UpdateHealthText()
    {
        if (healthSystem == null || healthText == null) return;

        float current = healthSystem.GetCurrentHealth();
        float max = healthSystem.maxHealth;

        if (Mathf.Approximately(max, 0f))
        {
            healthText.text = "HP: 0%";
            return;
        }

        float percent = (current / max) * 100f;
        healthText.text = $"HP: {percent:F0}%";
    }

    // ⭐ NEW METHOD — fixes compile error and forces display to 0 on death
    public void ForceSetZero()
    {
        if (healthText == null) return;
        healthText.text = "HP: 0%";
    }
}