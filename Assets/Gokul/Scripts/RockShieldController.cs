using UnityEngine;

public class RockShieldController : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] float activeDuration = 4f;
    [SerializeField] int maxProjectileHits = 3;
    [SerializeField] int maxEnemyHits = 1;
    [SerializeField] float cooldownDuration = 5f;
    [SerializeField] KeyCode activateKey = KeyCode.E;
    [SerializeField] SpriteRenderer[] rockSprites;

    public bool IsActive => isActive;
    public bool IsOnCooldown => onCooldown;
    public float ActiveRemaining01 => isActive && activeDuration > 0f ? Mathf.Clamp01(timer / activeDuration) : 0f;
    public float CooldownRemaining01 => onCooldown && cooldownDuration > 0f ? Mathf.Clamp01(cooldownTimer / cooldownDuration) : 0f;

    PolygonCollider2D poly;
    Rigidbody2D rb;

    bool isActive;
    bool onCooldown;
    float timer;

    float cooldownTimer;
    int projectileHitsLeft;
    int enemyHitsLeft;

    void Awake()
    {
        poly = GetComponent<PolygonCollider2D>();
        rb = GetComponent<Rigidbody2D>();

        rb.bodyType = RigidbodyType2D.Kinematic;
        rb.gravityScale = 0f;
        rb.constraints = RigidbodyConstraints2D.FreezeAll;
        poly.isTrigger = false;

        gameObject.tag = "Shield";
        SetShieldVisible(false);
        poly.enabled = false;
    }

    void Update()
    {
        if (Input.GetKeyDown(activateKey) && !isActive && !onCooldown)
        {
            ActivateShield();
        }

        if (isActive)
        {
            timer -= Time.deltaTime;
            if (timer <= 0f)
                DeactivateShield();
        }

        if (onCooldown)
        {
            cooldownTimer -= Time.deltaTime;
            if (cooldownTimer <= 0f)
            {
                onCooldown = false;
                Debug.Log("Shield ready again!");
            }
        }
    }

    void ActivateShield()
    {
        isActive = true;
        onCooldown = false;
        timer = activeDuration;
        projectileHitsLeft = maxProjectileHits;
        enemyHitsLeft = maxEnemyHits;

        SetShieldVisible(true);
        poly.enabled = true;

        Debug.Log("Shield Activated");
    }

    void DeactivateShield()
    {
        if (!isActive) return;

        isActive = false;
        poly.enabled = false;
        SetShieldVisible(false);

        onCooldown = true;
        cooldownTimer = cooldownDuration;

        Debug.Log("Shield Deactivated - Cooldown started");
    }

    void SetShieldVisible(bool visible)
    {
        foreach (var sr in rockSprites)
        {
            if (sr) sr.enabled = visible;
        }
    }

    public void RegisterProjectileHit()
    {
        if (!isActive) return;

        projectileHitsLeft--;
        Debug.Log($"Shield hit! Remaining durability: {projectileHitsLeft}");

        if (projectileHitsLeft <= 0)
            DeactivateShield();
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        if (!isActive) return;

        if (collision.gameObject.CompareTag("Enemy"))
        {
            enemyHitsLeft--;
            Debug.Log("Shield collided with enemy");
            if (enemyHitsLeft <= 0)
                DeactivateShield();
        }
    }
}
