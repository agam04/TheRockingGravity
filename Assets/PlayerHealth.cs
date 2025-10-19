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

    [Header("Respawn")]
    [Tooltip("死亡到重生的延时（秒）。设为 0 可立刻重生。")]
    public float respawnDelay = 0.5f;

    private SpriteRenderer spriteRenderer;
    private Rigidbody2D rb;
    private Collider2D[] cols;

    // ✅ 新增：最近一次存档点
    private Vector3 lastSavePoint;
    private bool isDead;

    public static event Action OnPlayerDeathEvent;
    public event Action OnDeath;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        rb = GetComponent<Rigidbody2D>();
        cols = GetComponents<Collider2D>();

        // 开局先把当前位置当成初始存档点
        lastSavePoint = transform.position;

        if (healthBar != null)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        Debug.Log($"Player health initialized: {currentHealth}/{maxHealth}");
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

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
        if (!isDead) spriteRenderer.color = originalColor;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        Debug.Log("Player died! (no scene reload; respawn at last save point)");
        OnPlayerDeathEvent?.Invoke();
        OnDeath?.Invoke();
        
        // Force exit top-down mode if we're in it
        if (GravityManager.Instance != null)
        {
            GravityManager.Instance.ForceExitTopDownMode();
        }

        // 不再重载场景；只把玩家送回最近一次存档点
        StartCoroutine(RespawnPlayerAtLastSavePoint());
    }

    System.Collections.IEnumerator RespawnPlayerAtLastSavePoint()
    {
        // 隐身 + 关碰撞 + 清零速度
        if (spriteRenderer) spriteRenderer.enabled = false;
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }
        if (cols != null) foreach (var c in cols) c.enabled = false;

        if (respawnDelay > 0f)
            yield return new WaitForSeconds(respawnDelay);

        // 回最近一次 Save Point
        transform.position = lastSavePoint;

        // 回满血
        currentHealth = maxHealth;
        if (healthBar != null) healthBar.value = currentHealth;

        // 重新启用
        if (cols != null) foreach (var c in cols) c.enabled = true;
        if (spriteRenderer) spriteRenderer.enabled = true;

        isDead = false;
        Debug.Log("Player respawned at last save point.");
    }

    // ✅ 新增：记录最近一次 Save Point
    // 方案1：你的 Save Point 物体打上 Tag="SavePoint"（推荐）
    void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("SavePoint") || other.GetComponent<SavePoint>() != null)
        {
            lastSavePoint = other.transform.position;
            Debug.Log($"Save point updated (trigger): {lastSavePoint}");
        }
    }

    // 如果存档点用的是碰撞而不是触发器，也支持
    void OnCollisionEnter2D(Collision2D c)
    {
        if (c.collider.CompareTag("SavePoint") || c.collider.GetComponent<SavePoint>() != null)
        {
            lastSavePoint = c.collider.transform.position;
            Debug.Log($"Save point updated (collision): {lastSavePoint}");
        }
    }
}
