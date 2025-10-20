using UnityEngine;
using UnityEngine.UI;
using System;

public class PlayerHealth : MonoBehaviour
{
    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthBar; // Drag your HealthBar slider here

    private SpriteRenderer spriteRenderer;
    
    public static event Action OnPlayerDeathEvent;
    public event Action OnDeath;
    
    private Analytics analytics;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        Debug.Log($"Player health initialized: {currentHealth}/{maxHealth}");
        
        analytics = FindFirstObjectByType<Analytics>();
    }

    public void TakeDamage(float damage)
    {
        currentHealth -= damage;
        currentHealth = Mathf.Clamp(currentHealth, 0, maxHealth);

        if (healthBar != null)
        {
            healthBar.value = currentHealth;
        }

        Debug.Log($"Player took {damage} damage! Health: {currentHealth}/{maxHealth}");

        StartCoroutine(DamageFlash());

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    System.Collections.IEnumerator DamageFlash()
    {
        if (spriteRenderer == null) yield break;
        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = originalColor;
    }

    public void Die()
    {
        Debug.Log("Player died! Restarting level...");
        OnPlayerDeathEvent?.Invoke();
        OnDeath?.Invoke();
        
        analytics.IncrementNumDeaths();
        
        // Force exit top-down mode if we're in it
        if (GravityManager.Instance != null)
        {
            GravityManager.Instance.ForceExitTopDownMode();
        }
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
}
