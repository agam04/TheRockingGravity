using System.Diagnostics;
using UnityEngine;

public class BulletProjectile : MonoBehaviour
{
    [Header("Tuning")]
    [SerializeField] float speed = 12f;
    [SerializeField] float lifeTime = 3f;

    [Header("What can this hit?")]
    [SerializeField] LayerMask hitLayers; // e.g., Player | Ground

    Rigidbody2D _rb;

    void Awake()
    {
        _rb = GetComponent<Rigidbody2D>();
        _rb.gravityScale = 0f;
        _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

        var col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;

        Destroy(gameObject, lifeTime);
    }

    // Call immediately after Instantiate
    public void Launch(Vector2 direction, float speedOverride = -1f)
    {
        if (speedOverride > 0f) speed = speedOverride;
        _rb.linearVelocity = direction.normalized * speed;
        transform.right = direction; // purely visual
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        bool isPlayerTag = other.CompareTag("Player");

        if (isPlayerTag)
        {
            // TODO: damage here if you want, then destroy:
            PlayerHealth hp = other.gameObject.GetComponent<PlayerHealth>();
            if (hp)
            {
                hp.Die();
            }
            return;
        }

        // Only react to selected layers
        if (((1 << other.gameObject.layer) & hitLayers) == 0) return;

        // TODO: Call your damage code here if needed
        // if (other.TryGetComponent<PlayerHealth>(out var hp)) hp.Die(); // or TakeDamage

        Destroy(gameObject);
    }

    public void SetHitLayers(LayerMask mask) => hitLayers = mask;
}
