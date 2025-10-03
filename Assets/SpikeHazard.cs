using UnityEngine;
using System.Collections;

public class SpikeHazard : MonoBehaviour
{
    [Header("Spike Settings")]
    public SpikeType spikeType = SpikeType.StandardSpikes; // FIXED: Changed from Standard to StandardSpikes
    public float spikeHeight = 1f; // Height of the spike for jump calculations
    public bool canBeJumpedOver = true; // Whether player can jump over this spike
    
    [Header("Visual Settings")]
    public Color normalColor = Color.red;
    public Color warningColor = Color.orange;
    public bool hasWarningEffect = true;
    public float warningDistance = 2f; // Distance to start warning effect
    
    [Header("Death Settings")]
    public bool instantKill = true;
    public string deathMessage = "Impaled by spikes!";
    
    [Header("Audio (Optional)")]
    public AudioClip spikeHitSound;
    
    private SpriteRenderer spriteRenderer;
    private AudioSource audioSource;
    private bool hasKilledPlayer = false; // Prevent multiple kills
    private Transform playerTransform;
    
    public enum SpikeType
    {
        JumpableSpikes,   // Short spikes - can be jumped over
        StandardSpikes,   // Medium spikes - need rocks or high jump
        LongSpikes,      // Tall spikes - must use rocks
        ShortSpikes      // Very short spikes - easy to jump
    }
    
    void Start()
    {
        spriteRenderer = GetComponent<SpriteRenderer>();
        audioSource = GetComponent<AudioSource>();
        
        // Find player in scene
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            playerTransform = player.transform;
        }
        
        // Set spike properties based on type
        ConfigureSpikeByType();
        
        // Set initial color
        if (spriteRenderer != null)
        {
            spriteRenderer.color = normalColor;
        }
        
        Debug.Log($"{spikeType} spike initialized - Height: {spikeHeight}, Can be jumped: {canBeJumpedOver}");
    }
    
    void Update()
    {
        // Warning effect when player is nearby
        if (hasWarningEffect && playerTransform != null)
        {
            CheckPlayerProximity();
        }
    }
    
    void ConfigureSpikeByType()
    {
        switch (spikeType)
        {
            case SpikeType.JumpableSpikes:
                spikeHeight = 0.8f;
                canBeJumpedOver = true;
                break;
                
            case SpikeType.ShortSpikes:
                spikeHeight = 0.5f;
                canBeJumpedOver = true;
                break;
                
            case SpikeType.StandardSpikes:
                spikeHeight = 1.2f;
                canBeJumpedOver = true; // Possible with good timing
                break;
                
            case SpikeType.LongSpikes:
                spikeHeight = 2.0f;
                canBeJumpedOver = false; // Too tall to jump over
                break;
        }
    }
    
    void CheckPlayerProximity()
    {
        if (playerTransform == null) return;
        
        float distance = Vector3.Distance(transform.position, playerTransform.position);
        
        if (distance <= warningDistance)
        {
            // Player is close - show warning color
            if (spriteRenderer != null)
            {
                float warningIntensity = 1f - (distance / warningDistance);
                spriteRenderer.color = Color.Lerp(normalColor, warningColor, warningIntensity);
            }
        }
        else
        {
            // Player is far - normal color
            if (spriteRenderer != null)
            {
                spriteRenderer.color = normalColor;
            }
        }
    }
    
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (hasKilledPlayer) return; // Prevent multiple death triggers
        
        if (collision.gameObject.CompareTag("Player"))
        {
            Debug.Log($"Player touched {spikeType}! {deathMessage}");
            KillPlayer(collision.gameObject);
        }
    }
    
    void OnTriggerEnter2D(Collider2D other)
    {
        if (hasKilledPlayer) return; // Prevent multiple death triggers
        
        if (other.CompareTag("Player"))
        {
            Debug.Log($"Player triggered {spikeType}! {deathMessage}");
            KillPlayer(other.gameObject);
        }
    }
    
    void KillPlayer(GameObject player)
    {
        if (hasKilledPlayer) return;
        
        hasKilledPlayer = true;
        
        // Play sound effect if available
        if (spikeHitSound != null && audioSource != null)
        {
            audioSource.PlayOneShot(spikeHitSound);
        }
        
        // Visual effect - flash red
        StartCoroutine(SpikeKillEffect());
        
        // Call player's death method
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            // Call the Die method that should exist in PlayerController
            StartCoroutine(CallPlayerDeath(playerController));
        }
        else
        {
            // Fallback - restart scene directly
            StartCoroutine(RestartLevelAfterDelay());
        }
    }
    
    // NEW: Call player death with proper method
    IEnumerator CallPlayerDeath(PlayerController playerController)
    {
        // Stop player movement
        Rigidbody2D playerRb = playerController.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }
        
        // Wait a moment for spike effect
        yield return new WaitForSeconds(0.5f);
        
        // Restart scene
        Debug.Log("Spike killed player - restarting level...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    IEnumerator SpikeKillEffect()
    {
        if (spriteRenderer == null) yield break;
        
        Color originalColor = spriteRenderer.color;
        
        // Flash bright red
        for (int i = 0; i < 5; i++)
        {
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.1f);
            spriteRenderer.color = Color.red;
            yield return new WaitForSeconds(0.1f);
        }
        
        // Return to original color
        spriteRenderer.color = originalColor;
    }
    
    IEnumerator RestartLevelAfterDelay()
    {
        yield return new WaitForSeconds(1f); // Wait 1 second
        
        Debug.Log("Restarting level due to spike death...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    // Check if player can jump over this spike
    public bool CanPlayerJumpOver(float playerJumpHeight)
    {
        return canBeJumpedOver && playerJumpHeight > spikeHeight;
    }
    
    // Visual debug information
    void OnDrawGizmosSelected()
    {
        // Draw spike height
        Gizmos.color = Color.red;
        Vector3 topPoint = transform.position + Vector3.up * spikeHeight;
        Gizmos.DrawLine(transform.position, topPoint);
        Gizmos.DrawWireCube(topPoint, Vector3.one * 0.2f);
        
        // Draw warning range
        if (hasWarningEffect)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawWireSphere(transform.position, warningDistance);
        }
        
        // Draw jumpability indicator
        Gizmos.color = canBeJumpedOver ? Color.green : Color.red;
        Gizmos.DrawWireCube(transform.position + Vector3.up * (spikeHeight + 0.5f), Vector3.one * 0.3f);
    }
}
