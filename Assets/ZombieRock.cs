using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ZombieRock : MonoBehaviour
{
    [Header("Homing")]
    public float moveSpeed = 6f;
    public float maxSpeed = 8f;
    public float acceleration = 20f;
    public float spinSpeed = 360f;

    [Header("Damage")]
    public int damage = 15;

    Rigidbody2D rb;
    Transform player;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;

        // Make sure we can still collide (keep your existing Collider2D).
        // If your layers block collision with Player, add a small trigger:
        EnsureTriggerForDamage();
    }

    void FixedUpdate()
    {
        if (!player || !rb) return;

        Vector2 dir = ((Vector2)player.position - rb.position).normalized;

        // Accelerate toward the player
        rb.AddForce(dir * acceleration, ForceMode2D.Force);

        // Clamp velocity
        if (rb.linearVelocity.sqrMagnitude > maxSpeed * maxSpeed)
            rb.linearVelocity = rb.linearVelocity.normalized * maxSpeed;

        // Nudge base speed (helps if acceleration is low)
        rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, dir * moveSpeed, acceleration * Time.fixedDeltaTime);

        // Spin (purely visual feel)
        transform.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
    }

    // Deal damage on collision (if using solid collider)
    void OnCollisionEnter2D(Collision2D c)
    {
        if (TryHitPlayer(c.collider)) return;

        // Kill zombie if it hits hazard/enemy
        if (c.collider.CompareTag("Spike") || c.collider.CompareTag("Enemy"))
            Destroy(gameObject);
    }

    // Deal damage via trigger too (in case you add a trigger child)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (TryHitPlayer(other)) return;

        if (other.CompareTag("Spike") || other.CompareTag("Enemy"))
            Destroy(gameObject);
    }

    bool TryHitPlayer(Component hit)
    {
        if (!hit.CompareTag("Player")) return false;

        if (hit.TryGetComponent<PlayerHealth>(out var hp))
            hp.TakeDamage(damage);

        Destroy(gameObject);
        return true;
    }

    // Optional: ensure a small trigger exists to guarantee damage
    void EnsureTriggerForDamage()
    {
        // If there is no trigger collider, add a tiny one to register overlaps with the Player
        bool hasTrigger = false;
        foreach (var col in GetComponents<Collider2D>())
            if (col.isTrigger) { hasTrigger = true; break; }

        if (!hasTrigger)
        {
            var trig = gameObject.AddComponent<CircleCollider2D>();
            trig.isTrigger = true;
            trig.radius = 0.15f;
        }
    }
}
