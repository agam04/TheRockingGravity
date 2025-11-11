using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System;

public class PlayerHealth : MonoBehaviour
{
    public static event Action OnPlayerRespawn;

    [Header("Health Settings")]
    public float maxHealth = 100f;
    public float currentHealth;

    [Header("UI")]
    public Slider healthBar;

    [Header("Death Behavior")]
    public bool reloadSceneOnDeath = false;
    public float reloadDelaySeconds = 0.0f;
    public bool logDeath = true;

    [Header("Respawn (when not reloading)")]
    public bool useSavePoint = true;
    public Transform fallbackSpawn;
    public float invulnerableSeconds = 0.6f;

    public static event Action OnPlayerDeathEvent;
    public event Action OnDeath;

    SpriteRenderer spriteRenderer;
    Analytics analytics;
    bool isDead = false;
    Coroutine flashCo;

    Vector3 initialSpawn;
    Color originalColor;

    const float kSnapCastDist = 2.5f;
    const float kSkin = 0.005f;

    void Start()
    {
        currentHealth = maxHealth;
        spriteRenderer = GetComponent<SpriteRenderer>();
        originalColor = spriteRenderer ? spriteRenderer.color : Color.white;
        initialSpawn = transform.position;

        if (healthBar)
        {
            healthBar.maxValue = maxHealth;
            healthBar.value = currentHealth;
        }

        if (logDeath)
            Debug.Log($"Player health initialized: {currentHealth}/{maxHealth}");

        analytics = FindFirstObjectByType<Analytics>();
    }

    public void TakeDamage(float damage)
    {
        if (isDead) return;

        currentHealth = Mathf.Clamp(currentHealth - damage, 0, maxHealth);
        if (healthBar) healthBar.value = currentHealth;

        if (logDeath)
            Debug.Log($"Player took {damage} damage! Health: {currentHealth}/{maxHealth}");

        if (flashCo != null) StopCoroutine(flashCo);
        flashCo = StartCoroutine(DamageFlash());

        if (currentHealth <= 0f) Die();
    }

    System.Collections.IEnumerator DamageFlash()
    {
        if (!spriteRenderer) yield break;
        var orig = spriteRenderer.color;
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.2f);
        if (!isDead) spriteRenderer.color = orig;
    }

    public void Die()
    {
        if (isDead) return;
        isDead = true;

        if (logDeath) Debug.Log("Player died");
        OnPlayerDeathEvent?.Invoke();
        OnDeath?.Invoke();

        if (analytics != null) 
        {
            analytics.IncrementNumDeaths();
            // Record death position for heatmap
            analytics.RecordDeathPosition(transform.position);
        }

        if (reloadSceneOnDeath)
        {
            if (reloadDelaySeconds <= 0f)
                SceneManager.LoadScene(SceneManager.GetActiveScene().name);
            else
                StartCoroutine(ReloadAfterDelay());
        }
        else
        {
            StartCoroutine(RespawnHere());
        }
    }

    System.Collections.IEnumerator ReloadAfterDelay()
    {
        yield return new WaitForSeconds(reloadDelaySeconds);
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    System.Collections.IEnumerator RespawnHere()
    {
        if (reloadDelaySeconds > 0f) yield return new WaitForSeconds(reloadDelaySeconds);

        var rb = GetComponent<Rigidbody2D>();
        if (rb) { rb.linearVelocity = Vector2.zero; rb.angularVelocity = 0f; }

        Vector3 target = initialSpawn;
        if (fallbackSpawn) target = fallbackSpawn.position;

        if (useSavePoint)
        {
            bool hasKeys = PlayerPrefs.HasKey("PlayerPosX") && PlayerPrefs.HasKey("PlayerPosY");
            bool hasFlag = PlayerPrefs.GetInt("HasSavePoint", 0) == 1;
            if (hasKeys || hasFlag)
            {
                float x = PlayerPrefs.GetFloat("PlayerPosX", target.x);
                float y = PlayerPrefs.GetFloat("PlayerPosY", target.y);
                target = new Vector3(x, y, target.z);
            }
        }

        target = SnapToGround(target);
        transform.position = target;
        Physics2D.SyncTransforms();

        currentHealth = maxHealth;
        if (healthBar) healthBar.value = currentHealth;
        if (spriteRenderer) spriteRenderer.color = originalColor;

        if (invulnerableSeconds > 0f)
        {
            var colls = GetComponents<Collider2D>();
            foreach (var c in colls) c.enabled = false;
            yield return new WaitForSeconds(invulnerableSeconds);
            foreach (var c in colls) c.enabled = true;
        }

        isDead = false;
        OnPlayerRespawn?.Invoke();
    }

    Vector3 SnapToGround(Vector3 pos)
    {
        var col = GetComponent<Collider2D>();
        if (!col) return pos;

        // 不再访问 PlayerMoveController 的私有字段；直接用层名拿掩码
        LayerMask groundMask = LayerMask.GetMask("Ground", "Rock");
        if (groundMask.value == 0) groundMask = ~0; // 兜底：所有非触发碰撞体

        Bounds b = col.bounds;
        b.center = new Vector3(pos.x, pos.y, b.center.z);

        var hit = Physics2D.BoxCast(b.center, b.size, 0f, Vector2.down, kSnapCastDist, groundMask);
        if (hit)
        {
            float halfH = b.extents.y;
            pos.y = hit.point.y + halfH + kSkin;
        }
        else
        {
            pos.y -= 0.05f;
        }
        return pos;
    }
}

