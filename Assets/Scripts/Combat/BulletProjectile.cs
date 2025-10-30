using UnityEngine;

public static class GameTags
{
    public const string Player = "Player";
    public const string Wall = "Wall";
    public const string Ground = "Ground";
    public const string Rock = "Rock";
    public const string Shield = "Shield";
}

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class BulletProjectile : MonoBehaviour
{
    [Header("Tuning")]
    [SerializeField] float speed = 12f;
    [SerializeField] float lifeTime = 3f;

    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = false;  // PHYSICAL collision
        Destroy(gameObject, lifeTime);
    }

    // Launch immediately after Instantiate
    public void Launch(Vector2 direction, float speedOverride = -1f)
    {
        if (speedOverride > 0f) speed = speedOverride;
        rb.linearVelocity = direction.normalized * speed;
        transform.right = direction; // purely visual
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        GameObject other = collision.gameObject;

        // --- Player ---
        if (other.CompareTag(GameTags.Player))
        {
            if (other.TryGetComponent<PlayerHealth>(out var hp))
                hp.Die(); // instant death for now
            Destroy(gameObject);
            return;
        }

        // --- Ground / Wall / Rock ---
        if (other.CompareTag(GameTags.Ground) || other.CompareTag(GameTags.Wall) || other.CompareTag(GameTags.Rock))
        {
            Destroy(gameObject);
            return;
        }

        // --- Shield ---
        if (other.CompareTag(GameTags.Shield))
        {
            if (other.TryGetComponent<RockShieldController>(out var shield))
                shield.RegisterProjectileHit();
            Destroy(gameObject);
            return;
        }

        // Everything else (fallback)
        Destroy(gameObject);
    }
}
