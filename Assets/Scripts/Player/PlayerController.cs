using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController : MonoBehaviour
{
    // Event for gravity changes
    public static System.Action<int> OnGravityChanged;
    
    [Header("Movement Settings")]
    public float moveSpeed = 10f;
    public float jumpForce = 7f;
    public int maxJumps = 2;
    
    [Header("Gravity Settings")]
    public float gravityStrength = 9.8f;
    public float rotationDelay = 1.5f;
    public float rotationSpeed = 180f;
    public Color normalGravityColor = Color.white;
    public Color invertedGravityColor = Color.cyan;
    
    [Header("Rock Settings")]
    public GameObject rockPrefab;
    public float rockOffset = 2.0f;
    public float rockScale = 1.2f;
    public Color rockPreviewColor = Color.yellow;
    
    [Header("Enemy Damage Settings - HORIZONTAL ADJACENCY")]
    public float enemyHorizontalDistance = 0.8f; // How close horizontally to take damage
    public float enemyVerticalTolerance = 0.5f; // How close vertically (same level tolerance)
    public float enemyDamage = 25f; // Damage per enemy hit
    public float enemyDamageCooldown = 1f; // Seconds between damage
    
    [Header("Rock Damage Settings - DISABLED")]
    public bool rockDamageEnabled = false; // Rocks are safe for player
    
    [Header("Spike Settings")]
    public float spikeDetectionDistance = 0.3f; // How close to spikes to die
    
    private Rigidbody2D rb;
    private bool isGrounded = false;
    private int gravityDirection = -1;
    private bool isRotating = false;
    private bool isDead = false;
    private float groundCheckDistance = 0.3f;
    private LayerMask groundLayerMask = 1;
    private SpriteRenderer spriteRenderer;
    private Vector3 gravitySwitchPosition;
    
    // Jump tracking
    private int jumpsUsed = 0;
    
    // Enemy damage tracking
    private float lastEnemyDamageTime = 0f;
    private PlayerHealth playerHealth;
    
  void Start()
{
    if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("Transition"))
        return;

    // ✅ FIRST: Get all components BEFORE calling SetSpawnPosition()
    rb = GetComponent<Rigidbody2D>();
    spriteRenderer = GetComponent<SpriteRenderer>();
    playerHealth = GetComponent<PlayerHealth>();
    
    // ✅ SECOND: Clear saved position data
    PlayerPrefs.DeleteKey("PlayerPosX");
    PlayerPrefs.DeleteKey("PlayerPosY");
    PlayerPrefs.DeleteKey("PlayerPosZ");
    PlayerPrefs.DeleteKey("PlayerPosition");
    PlayerPrefs.DeleteKey("LastPlayerPosition");
    PlayerPrefs.Save();
    
    // ✅ THIRD: Set spawn position (now rb exists!)
    SetSpawnPosition();

    // ✅ FOURTH: Setup everything else
    SetupPlayerPhysics();
    
    Physics2D.gravity = new Vector2(0, gravityDirection * gravityStrength);
    UpdatePlayerColor();
    
    isDead = false;
    jumpsUsed = 0;
    lastEnemyDamageTime = 0f;
    
    if (playerHealth == null)
    {
        Debug.LogError("PlayerHealth component not found! Add PlayerHealth script to player.");
    }
    
    Debug.Log($"Player initialized at spawn position: {transform.position} - HORIZONTAL ADJACENCY ENEMY DAMAGE, ROCK DAMAGE DISABLED");
}

    
    void SetupPlayerPhysics()
    {
        if (rb != null)
        {
            rb.gravityScale = 1f;
            rb.linearDamping = 0f;
            rb.angularDamping = 0.05f;
            rb.freezeRotation = true;
            rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        }
    }
    
    void Update()
    {
        // NEW — Disable all gameplay during Transition scenes
        if (UnityEngine.SceneManagement.SceneManager.GetActiveScene().name.Contains("Transition"))
            return;

        if (isDead) return;
        
        CheckGrounded();
        HandleMovement();
        HandleJumping();
        HandleGravitySwitching();
        HandleRockSpawning(); // FIXED: Simple spawning
        ShowRockPreview();
        CheckEnemyHorizontalAdjacency(); // FIXED: Horizontal adjacency detection
        CheckSpikeProximity(); // Spike detection
    }
    
    void HandleMovement()
    {
        float moveInput = Input.GetAxis("Horizontal");
        Vector2 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = new Vector2(moveInput * moveSpeed, currentVelocity.y);
    }
    
    void HandleJumping()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (isGrounded || jumpsUsed < maxJumps)
            {
                float jumpDirection = -gravityDirection;
                rb.linearVelocity = new Vector2(rb.linearVelocity.x, jumpForce * jumpDirection);
                jumpsUsed++;
                Debug.Log($"Jump! Used {jumpsUsed}/{maxJumps} jumps");
            }
        }
    }
    
    void HandleGravitySwitching()
    {
        if (Input.GetKeyDown(KeyCode.G) || 
            Input.GetKeyDown(KeyCode.LeftShift) || 
            Input.GetKeyDown(KeyCode.RightShift) ||
            Input.GetMouseButtonDown(1))
        {
            SwitchGravity();
        }
    }
    
    void HandleRockSpawning()
    {
        if (Input.GetKeyDown(KeyCode.R))
        {
            SpawnRockSimple(); // FIXED: Simple spawning that ALWAYS works
        }
    }
    
    // FIXED: Horizontal adjacency enemy damage detection
    void CheckEnemyHorizontalAdjacency()
    {
        // Only check for damage if cooldown has passed
        if (Time.time - lastEnemyDamageTime < enemyDamageCooldown)
        {
            return; // Still in damage cooldown
        }
        
        // Find all enemies in a reasonable search area (larger than damage area)
        float searchRadius = Mathf.Max(enemyHorizontalDistance, enemyVerticalTolerance) * 2f;
        Collider2D[] nearbyEnemies = Physics2D.OverlapCircleAll(
            transform.position, 
            searchRadius
        );
        
        foreach (Collider2D enemy in nearbyEnemies)
        {
            if (enemy.CompareTag("Enemy"))
            {
                // Check if enemy is horizontally adjacent (same level + close horizontally)
                if (IsEnemyHorizontallyAdjacent(enemy.transform))
                {
                    Vector2 playerPos = transform.position;
                    Vector2 enemyPos = enemy.transform.position;
                    float horizontalDistance = Mathf.Abs(playerPos.x - enemyPos.x);
                    float verticalDistance = Mathf.Abs(playerPos.y - enemyPos.y);
                    
                    Debug.Log($"Player adjacent to {enemy.name}! H-dist: {horizontalDistance:F2}, V-dist: {verticalDistance:F2}");
                    TakeEnemyDamage(enemy.gameObject);
                    return; // Exit after first damage
                }
            }
        }
    }
    
    // NEW: Check if enemy is horizontally adjacent (same level + close)
    bool IsEnemyHorizontallyAdjacent(Transform enemyTransform)
    {
        Vector2 playerPos = transform.position;
        Vector2 enemyPos = enemyTransform.position;
        
        // Calculate horizontal and vertical distances separately
        float horizontalDistance = Mathf.Abs(playerPos.x - enemyPos.x);
        float verticalDistance = Mathf.Abs(playerPos.y - enemyPos.y);
        
        // Enemy must be:
        // 1. Close horizontally (within horizontal damage distance)
        // 2. On roughly the same level (within vertical tolerance)
        bool horizontallyClose = horizontalDistance <= enemyHorizontalDistance;
        bool verticallySameLevel = verticalDistance <= enemyVerticalTolerance;
        
        return horizontallyClose && verticallySameLevel;
    }
    
    void CheckSpikeProximity()
    {
        Collider2D[] nearbySpikes = Physics2D.OverlapCircleAll(
            transform.position, 
            spikeDetectionDistance
        );
        
        foreach (Collider2D spike in nearbySpikes)
        {
            if (spike.CompareTag("Spike"))
            {
                float distanceToSpike = Vector2.Distance(transform.position, spike.transform.position);
                if (distanceToSpike <= spikeDetectionDistance)
                {
                    Debug.Log($"Player too close to {spike.name} spike! Dying...");
                    Die("Too Close to Spikes");
                    return;
                }
            }
        }
    }
    
    // Handle enemy damage properly
    void TakeEnemyDamage(GameObject enemy)
    {
        if (playerHealth != null)
        {
            // Deal damage instead of instant death
            playerHealth.TakeDamage(enemyDamage);
            lastEnemyDamageTime = Time.time; // Set damage cooldown
            
            Debug.Log($"Player took {enemyDamage} damage from {enemy.name}! Health: {playerHealth.currentHealth}/{playerHealth.maxHealth}");
            
            // Visual feedback for taking damage
            StartCoroutine(DamageFlashEffect());
            
            // Check if player died from damage
            if (playerHealth.currentHealth <= 0)
            {
                Debug.Log("Player died from enemy damage!");
                Die("Killed by Enemy");
            }
        }
        else
        {
            // Fallback: instant death if no health system
            Debug.LogWarning("No PlayerHealth component found! Using instant death as fallback.");
            Die("Touched Enemy");
        }
    }
    
    // FIXED: Simple rock spawning that ALWAYS works
    void SpawnRockSimple()
    {
        if (rockPrefab == null)
        {
            Debug.LogError("Rock prefab not assigned!");
            return;
        }
        
        // Simple: spawn rock to the right of player
        Vector3 spawnPosition = transform.position + Vector3.right * rockOffset;
        
        Debug.Log($"Spawning rock at: {spawnPosition}");
        
        // Create rock
        GameObject newRock = Instantiate(rockPrefab, spawnPosition, Quaternion.identity);
        newRock.transform.localScale = Vector3.one * rockScale;
        
        // Ensure proper tag
        newRock.tag = "Rock";
        
        // Add GravityAffectedRock component
        GravityAffectedRock gravityRock = newRock.GetComponent<GravityAffectedRock>();
        if (gravityRock == null)
        {
            gravityRock = newRock.AddComponent<GravityAffectedRock>();
        }
        
        // DISABLE PLAYER DAMAGE
        gravityRock.canDamagePlayer = false; // Make rocks safe for player
        // ADD THIS LINE:
        gravityRock.canDamageEnemy = true; // ← MISSING! Enable enemy damage
        
        // Set up physics
        Rigidbody2D rockRb = newRock.GetComponent<Rigidbody2D>();
        if (rockRb != null)
        {
            rockRb.gravityScale = 1f;
            rockRb.linearDamping = 0.1f;
            rockRb.angularDamping = 0.2f;
            rockRb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
            
            Vector2 initialVelocity = gravityDirection == -1 ? Vector2.down * 1f : Vector2.up * 1f;
            rockRb.linearVelocity = initialVelocity;
        }
        
        // Ensure collision
        Collider2D rockCollider = newRock.GetComponent<Collider2D>();
        if (rockCollider != null)
        {
            rockCollider.isTrigger = false;
        }
        
        // Temporarily ignore player collision
        Collider2D playerCol = GetComponent<Collider2D>();
        Collider2D rockCol = newRock.GetComponent<Collider2D>();
        if (playerCol != null && rockCol != null)
        {
            Physics2D.IgnoreCollision(rockCol, playerCol, true);
            StartCoroutine(ReenableCollisionLater(rockCol, playerCol, 0.25f));
        }
        
        Vector2 awayDirection = (newRock.transform.position - transform.position).normalized;
        rockRb.AddForce(awayDirection * 0.5f, ForceMode2D.Impulse);
        
        StartCoroutine(RockSpawnEffect(newRock));
        Debug.Log("Rock spawned successfully - PLAYER IS IMMUNE TO ROCK DAMAGE!");
    }
    
    void SwitchGravity()
    {
        gravitySwitchPosition = transform.position;
        gravityDirection *= -1;
        Physics2D.gravity = new Vector2(0, gravityDirection * gravityStrength);
        
        Vector2 currentVelocity = rb.linearVelocity;
        rb.linearVelocity = new Vector2(currentVelocity.x, 0f);
        
        OnGravityChanged?.Invoke(gravityDirection);
        UpdatePlayerColor();
        
        if (!isRotating)
        {
            StartCoroutine(DelayedPlayerRotation());
        }
        
        Debug.Log($"Gravity switched! Direction: {gravityDirection}");
    }
    
    IEnumerator DelayedPlayerRotation()
    {
        isRotating = true;
        yield return new WaitForSeconds(rotationDelay);
        
        Quaternion targetRotation = gravityDirection == -1 ? Quaternion.identity : Quaternion.Euler(0, 0, 180);
        Quaternion startRotation = transform.rotation;
        float rotationTime = 0f;
        float totalRotationTime = 180f / rotationSpeed;
        
        while (rotationTime < totalRotationTime)
        {
            rotationTime += Time.deltaTime;
            float progress = rotationTime / totalRotationTime;
            float easedProgress = EaseInOutCubic(progress);
            transform.rotation = Quaternion.Lerp(startRotation, targetRotation, easedProgress);
            yield return null;
        }
        
        transform.rotation = targetRotation;
        isRotating = false;
    }
    
    void UpdatePlayerColor()
    {
        if (spriteRenderer != null)
        {
            spriteRenderer.color = gravityDirection == -1 ? normalGravityColor : invertedGravityColor;
        }
    }
    
    float EaseInOutCubic(float t)
    {
        return t < 0.5f ? 4f * t * t * t : 1f - Mathf.Pow(-2f * t + 2f, 3f) / 2f;
    }
    
    void ShowRockPreview()
    {
        if (rockPrefab == null) return;
        
        Vector3 spawnPos = transform.position + Vector3.right * rockOffset;
        DrawRockPreview(spawnPos, rockPreviewColor);
    }
    
    void DrawRockPreview(Vector3 position, Color color)
    {
        float previewSize = rockScale * 0.8f;
        Debug.DrawRay(position + Vector3.up * previewSize, Vector3.right * previewSize, color);
        Debug.DrawRay(position + Vector3.up * previewSize + Vector3.right * previewSize, Vector3.down * previewSize, color);
        Debug.DrawRay(position + Vector3.down * previewSize, Vector3.left * previewSize, color);
        Debug.DrawRay(position + Vector3.down * previewSize + Vector3.left * previewSize, Vector3.up * previewSize, color);
    }
    
    IEnumerator RockSpawnEffect(GameObject rock)
    {
        if (rock == null) yield break;
        
        Vector3 originalScale = rock.transform.localScale;
        rock.transform.localScale = originalScale * 0.5f;
        
        float animationTime = 0.3f;
        float elapsedTime = 0f;
        
        while (elapsedTime < animationTime)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / animationTime;
            float easedProgress = EaseOutBounce(progress);
            rock.transform.localScale = Vector3.Lerp(originalScale * 0.5f, originalScale, easedProgress);
            yield return null;
        }
        
        rock.transform.localScale = originalScale;
    }
    
    float EaseOutBounce(float t)
    {
        if (t < 1f / 2.75f) return 7.5625f * t * t;
        else if (t < 2f / 2.75f) return 7.5625f * (t -= 1.5f / 2.75f) * t + 0.75f;
        else if (t < 2.5f / 2.75f) return 7.5625f * (t -= 2.25f / 2.75f) * t + 0.9375f;
        else return 7.5625f * (t -= 2.625f / 2.75f) * t + 0.984375f;
    }
    
    IEnumerator ReenableCollisionLater(Collider2D rockCol, Collider2D playerCol, float delay)
    {
        yield return new WaitForSeconds(delay);
        if (rockCol != null && playerCol != null)
        {
            Physics2D.IgnoreCollision(rockCol, playerCol, false);
        }
    }
    
    void CheckGrounded()
    {
        Vector2 rayDirection = gravityDirection == -1 ? Vector2.down : Vector2.up;
        Vector2 rayOrigin = transform.position;
        
        Collider2D playerCollider = GetComponent<Collider2D>();
        if (playerCollider != null)
        {
            float colliderHalfHeight = playerCollider.bounds.size.y / 2f;
            if (gravityDirection == -1)
            {
                rayOrigin.y -= colliderHalfHeight * 0.9f;
            }
            else
            {
                rayOrigin.y += colliderHalfHeight * 0.9f;
            }
        }
        
        RaycastHit2D hit = Physics2D.Raycast(rayOrigin, rayDirection, groundCheckDistance, groundLayerMask);
        bool wasGrounded = isGrounded;
        isGrounded = hit.collider != null && hit.collider.CompareTag("Ground");
        
        if (!wasGrounded && isGrounded)
        {
            jumpsUsed = 0;
            Debug.Log("Landed! Jumps reset");
        }
        
        Debug.DrawRay(rayOrigin, rayDirection * groundCheckDistance, isGrounded ? Color.green : Color.red);
    }
    
    // FIXED: Collision detection - NO enemy collision damage (horizontal adjacency only)
    void OnCollisionEnter2D(Collision2D collision)
    {
        if (isDead) return;
        
        // Ground collision
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
            jumpsUsed = 0;
            Debug.Log("Ground collision detected");
        }
        
        // ROCK COLLISION - COMPLETELY SAFE! (NO DAMAGE)
        if (collision.gameObject.CompareTag("Rock"))
        {
            Debug.Log("Rock touched player - but ROCK DAMAGE IS DISABLED!");
        }
        
        // ENEMY COLLISION - NO DAMAGE (horizontal adjacency handled in CheckEnemyHorizontalAdjacency)
        if (collision.gameObject.CompareTag("Enemy"))
        {
            Debug.Log("Enemy collision - but damage is horizontal adjacency-based!");
        }
    }
    
    void OnCollisionExit2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = false;
            Debug.Log("Left ground");
        }
    }
    
    // FIXED: Trigger detection - NO enemy damage (horizontal adjacency only)
    void OnTriggerEnter2D(Collider2D other)
    {
        if (isDead) return;
        
        // NO ENEMY TRIGGER DAMAGE - horizontal adjacency handled in CheckEnemyHorizontalAdjacency
        if (other.CompareTag("Enemy"))
        {
            Debug.Log("Enemy trigger - but damage is horizontal adjacency-based!");
        }
    }
    
    // Visual damage feedback
    IEnumerator DamageFlashEffect()
    {
        if (spriteRenderer == null) yield break;
        
        Color originalColor = spriteRenderer.color;
        
        // Flash red briefly to indicate damage
        spriteRenderer.color = Color.red;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = Color.white;
        yield return new WaitForSeconds(0.1f);
        spriteRenderer.color = originalColor;
    }
    
    public void Die(string cause = "Unknown")
    {
        if (isDead) return;
        
        isDead = true;
        Debug.Log($"Player died: {cause}");
        
        rb.linearVelocity = Vector2.zero;
        StartCoroutine(DeathEffect());
    }
    
    IEnumerator DeathEffect()
    {
        if (spriteRenderer != null)
        {
            Color originalColor = spriteRenderer.color;
            
            for (int i = 0; i < 8; i++)
            {
                spriteRenderer.color = Color.red;
                yield return new WaitForSeconds(0.1f);
                spriteRenderer.color = Color.white;
                yield return new WaitForSeconds(0.1f);
            }
            
            spriteRenderer.color = Color.red;
        }
        
        yield return new WaitForSeconds(0.5f);
        
        Debug.Log("Restarting level...");
        UnityEngine.SceneManagement.SceneManager.LoadScene(
            UnityEngine.SceneManagement.SceneManager.GetActiveScene().name
        );
    }
    
    // Visual debug in Scene view - shows horizontal adjacency area
    void OnDrawGizmosSelected()
    {
        // Draw horizontal damage area (rectangle instead of circle)
        Gizmos.color = Color.red;
        Vector3 boxSize = new Vector3(enemyHorizontalDistance * 2f, enemyVerticalTolerance * 2f, 0f);
        Gizmos.DrawWireCube(transform.position, boxSize);
        
        // Draw spike detection radius
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, spikeDetectionDistance);
    }

void SetSpawnPosition()
{
    string sceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
    Debug.Log($"SetSpawnPosition called for scene: '{sceneName}'");
    Debug.Log($"Player position BEFORE: {transform.position}");
    
    // Set spawn points for each level
    switch(sceneName.ToLower())
    {
        case "level1":
        case "game":
        case "main":
            transform.position = new Vector3(0, 0, 0);
            Debug.Log("Set position for Level 1/Game/Main");
            break;
        case "level2":
        case "level 2":
            transform.position = new Vector3(-5, 2, 0); // Adjust to your Level 2 start position
            Debug.Log("Set position for Level 2");
            break;
        case "level3":
        case "level 3":
            transform.position = new Vector3(10, -3, 0); // Adjust to your Level 3 start position
            Debug.Log("Set position for Level 3");
            break;
        case "level4":
        case "level 4":
            transform.position = new Vector3(0, 5, 0); // Adjust to your Level 4 start position
            Debug.Log("Set position for Level 4");
            break;
        default:
            // Try to find a spawn point GameObject in the scene
            GameObject spawnPoint = GameObject.FindWithTag("PlayerSpawn");
            if (spawnPoint != null)
            {
                transform.position = spawnPoint.transform.position;
                Debug.Log($"Using PlayerSpawn object at: {transform.position}");
            }
            else
            {
                // Final fallback
                transform.position = Vector3.zero;
                Debug.LogWarning($"No spawn position set for scene: {sceneName}, using (0,0,0)");
            }
            break;
    }
    
    Debug.Log($"Player position AFTER: {transform.position}");
    
    // Reset physics after position change (rb should now exist!)
    if (rb != null)
    {
        rb.linearVelocity = Vector2.zero;
        rb.angularVelocity = 0f;
        Debug.Log("Physics reset successfully");
    }
    else
    {
        Debug.LogError("❌ rb is STILL null! Components not assigned properly!");
    }
}
}