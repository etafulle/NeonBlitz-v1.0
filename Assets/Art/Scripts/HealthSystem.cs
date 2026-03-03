using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class HealthSystem : MonoBehaviour
{
    [Header("Health")]
    public int maxHealth = 3;
    private int currentHealth;

    [Header("Optional UI")]
    public Image healthBar;

    [Header("Damage Protection")]
    [Tooltip("How long the player is immune after taking damage (prevents losing multiple hearts instantly).")]
    [SerializeField] private float invincibleTime = 0.6f;

    private bool isInvincible;
    private DamageFlash damageFlash;
    private bool isDying;

    private void Start()
    {
        if (maxHealth < 1) maxHealth = 1;

        currentHealth = maxHealth;
        UpdateHealthBar();

        if (CompareTag("Player"))
        {
            damageFlash = FindFirstObjectByType<DamageFlash>(FindObjectsInactive.Include);
        }
    }

    public void TakeDamage(int damage)
    {
        if (isDying) return;
        if (damage <= 0) return;

        // Player: prevent multi-hit in the same contact/frame
        if (CompareTag("Player") && isInvincible) return;

        currentHealth -= damage;
        if (currentHealth < 0) currentHealth = 0;

        UpdateHealthBar();

        if (CompareTag("Player"))
        {
            if (damageFlash != null)
            {
                damageFlash.TriggerFlash();
            }

            StartCoroutine(InvincibilityRoutine());
        }
        else
        {
            // Enemy hitmarker sound (global)
            if (HitmarkerAudioPlayer.Instance != null)
            {
                HitmarkerAudioPlayer.Instance.PlayHitmarker();
            }
        }

        if (currentHealth <= 0)
        {
            if (CompareTag("Player"))
            {
                isDying = true;
                StartCoroutine(PlayerDeathRoutine());
            }
            else
            {
                DieEnemy();
            }
        }
    }

    private IEnumerator InvincibilityRoutine()
    {
        isInvincible = true;
        yield return new WaitForSeconds(invincibleTime);
        isInvincible = false;
    }

    private IEnumerator PlayerDeathRoutine()
    {
        currentHealth = 0;
        UpdateHealthBar();

        Canvas.ForceUpdateCanvases();
        yield return null;

        GameTimer gameTimer = FindFirstObjectByType<GameTimer>(FindObjectsInactive.Include);
        if (gameTimer != null)
        {
            gameTimer.StopTimer();
        }

        DeathScreenManager deathScreenManager = FindFirstObjectByType<DeathScreenManager>(FindObjectsInactive.Include);
        if (deathScreenManager != null)
        {
            deathScreenManager.ShowDeathScreen();
        }

        gameObject.SetActive(false);
    }

    private void DieEnemy()
    {
        EnemyDropPowerup dropper = GetComponent<EnemyDropPowerup>();
        if (dropper != null)
        {
            dropper.DropPowerup();
        }

        Destroy(gameObject);
    }

    private void UpdateHealthBar()
    {
        if (healthBar != null)
        {
            float ratio = (maxHealth <= 0) ? 0f : (float)currentHealth / maxHealth;
            healthBar.fillAmount = ratio;
        }
    }

    public void RestoreHealth(int healthAmount)
    {
        if (isDying) return;
        if (healthAmount <= 0) return;

        currentHealth += healthAmount;
        if (currentHealth > maxHealth)
        {
            currentHealth = maxHealth;
        }

        UpdateHealthBar();
    }

    // Medkit can call this to add exactly 1 heart
    public void RestoreOneHeart()
    {
        RestoreHealth(1);
    }

    public bool IsDead()
    {
        return currentHealth <= 0;
    }

    public int GetCurrentHealth()
    {
        return currentHealth;
    }

    public int GetMaxHealth()
    {
        return maxHealth;
    }

    public void SetHealth(int health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
        UpdateHealthBar();
    }

    public void SetMaxHealth(int health)
    {
        maxHealth = Mathf.Max(1, health);
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);
        UpdateHealthBar();
    }
}