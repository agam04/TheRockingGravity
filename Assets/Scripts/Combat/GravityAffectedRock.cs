using UnityEngine;
using System.Collections;

public class GravityAffectedRock : MonoBehaviour
{
    [Header("Gravity Settings")]
    public float gravitySwitchVelocityReduction = 0.3f;
    public bool followGravityImmediately = true;

    [Header("Impact Damage Settings")]
    public float minImpactVelocity = 2f; // Minimum velocity to cause damage
    public float playerDamage = 50f;     // Damage to player (50% health) - COMMENTED OUT FOR NOW
    public bool canDamagePlayer = false; // DISABLED - player is immune to rocks
    public bool canDamageEnemy = true;   // Keep enemy damage active

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;
    private bool isInitialized = false;
    private Vector3 spawnPosition;
    private bool hasDealtDamage = false; // Prevent multiple damage from same impact

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();
        if (rb == null)
        {
            Debug.LogError("GravityAffectedRock requires a Rigidbody2D component!");
            return;
        }

        isInitialized = true;
        spawnPosition = transform.position;

        // Configure physics for better behavior
        rb.gravityScale = 1f;
        rb.linearDamping = 0.1f;
        rb.angularDamping = 0.2f;
        rb.mass = 1f;

        // ✅ Subscribe to GravityManager gravity changes (float scale)
        GravityManager.OnGravityChanged += OnGravityChanged;

        Debug.Log($"Rock {gameObject.name} spawned - PLAYER DAMAGE DISABLED, enemy damage active!");
    }

    void OnDestroy()
    {
        // ✅ Unsubscribe from GravityManager event
        GravityManager.OnGravityChanged -= OnGravityChanged;
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        Debug.Log("뭐지?????");
        if (!isInitialized || hasDealtDamage) return;
        Debug.Log("뭐여긴통과하나지?????");

        // Check if rock has enough velocity to cause damage
        float impactVelocity = rb.linearVelocity.magnitude;

        if (impactVelocity < minImpactVelocity)
        {
            Debug.Log($"Rock impact too weak ({impactVelocity:F1}) - no damage dealt");
            return;
        }

        // Check what we hit
        GameObject hitObject = collision.gameObject;

        // PLAYER DAMAGE DISABLED - Just log interaction
        if (hitObject.CompareTag("Player"))
        {
            Debug.Log($"Rock hit player with velocity {impactVelocity:F1} - but PLAYER DAMAGE IS DISABLED!");
        }

        // ENEMY DAMAGE - KEEP THIS ACTIVE
        if (canDamageEnemy && hitObject.CompareTag("Enemy"))
        {
            Debug.Log("여기냐?1");
            EnemyController enemy = hitObject.GetComponent<EnemyController>();
            if (enemy)
            {
                enemy.TakeRockDamage(impactVelocity);
                Debug.Log($"Rock hit enemy with impact velocity {impactVelocity:F1}!");

                hasDealtDamage = true;
                StartCoroutine(ImpactEffect(Color.yellow));
            }
        }

        // Reset damage flag after a short delay (allow rock to cause damage again if it bounces)
        if (hasDealtDamage)
        {
            StartCoroutine(ResetDamageFlag());
        }
    }

    IEnumerator ResetDamageFlag()
    {
        yield return new WaitForSeconds(0.5f); // Half second cooldown
        hasDealtDamage = false;
    }

    IEnumerator ImpactEffect(Color effectColor)
    {
        if (spriteRenderer == null) yield break;

        Color originalColor = spriteRenderer.color;

        // Flash effect for impact
        spriteRenderer.color = effectColor;
        yield return new WaitForSeconds(0.2f);
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    // ✅ Updated to match GravityManager.OnGravityChanged(float)
    void OnGravityChanged(float newGravityScale)
    {
        if (!isInitialized || rb == null) return;

        Vector2 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = currentVelocity * gravitySwitchVelocityReduction;

        StartCoroutine(GravityChangeEffect());
        Debug.Log($"Rock adjusted for gravity change - velocity: {rb.linearVelocity}, scale: {newGravityScale}");
    }

    IEnumerator GravityChangeEffect()
    {
        if (spriteRenderer == null) yield break;

        Color originalColor = spriteRenderer.color;
        spriteRenderer.color = Color.cyan;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }

    public void ResetToSpawnPosition()
    {
        if (rb != null)
        {
            rb.linearVelocity = Vector2.zero;
            transform.position = spawnPosition;
            hasDealtDamage = false;
        }
    }
}
