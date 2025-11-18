using UnityEngine;

public class RockShieldController : MonoBehaviour
{
    [Header("Shield Settings")]
    [SerializeField] int maxProjectileHits = 3;
    [SerializeField] int maxEnemyHits = 1;
    [SerializeField] SpriteRenderer[] rockSprites;

    public bool IsActive => isActive;

    PolygonCollider2D poly;
    Rigidbody2D rb;

    bool isActive;
    float timer;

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

    public void ActivateShield()
    {
        if (isActive)
            return;

        isActive = true;
        projectileHitsLeft = maxProjectileHits;
        enemyHitsLeft = maxEnemyHits;

        SetShieldVisible(true);
        poly.enabled = true;

        Debug.Log("Shield Activated");
    }

    public void DeactivateShield()
    {
        if (!isActive) return;

        isActive = false;
        poly.enabled = false;
        SetShieldVisible(false);

        Debug.Log("Shield Deactivated");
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
