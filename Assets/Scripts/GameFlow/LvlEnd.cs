using UnityEngine;

public class LevelEnd : MonoBehaviour
{
    [Header("Level End Settings")]
    public string levelName = "Level 1"; // Name of completed level
    public bool showCompletionEffect = true; // Visual effect on completion

    private bool levelCompleted = false;
    private LevelEndUI levelEndUI;
    private SpriteRenderer spriteRenderer;

    void Start()
    {
        // Find the LevelEndUI in the scene
        levelEndUI = FindFirstObjectByType<LevelEndUI>();
        if (levelEndUI == null)
        {
            Debug.LogError("LevelEndUI not found in scene! Please add LevelEndUI prefab.");
        }

        spriteRenderer = GetComponent<SpriteRenderer>();

        // Make sure this GameObject has proper setup
        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning("LevelEnd block needs a Collider2D! Adding BoxCollider2D.");
            gameObject.AddComponent<BoxCollider2D>();
        }

        // Set trigger if not already set
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;

        Debug.Log($"Level End block '{levelName}' initialized and ready!");
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        // Check if player touched the level end block
        if (other.CompareTag("Player") && !levelCompleted)
        {
            CompleteLevel(other.gameObject);
        }
    }

    void CompleteLevel(GameObject player)
    {
        levelCompleted = true;

        Debug.Log($"🎉 LEVEL COMPLETED: {levelName}!");

        // Stop player movement
        Rigidbody2D playerRb = player.GetComponent<Rigidbody2D>();
        if (playerRb != null)
        {
            playerRb.linearVelocity = Vector2.zero;
        }

        // ✅ Disable new movement controller instead of old PlayerController
        PlayerMoveController moveController = player.GetComponent<PlayerMoveController>();
        if (moveController != null)
        {
            moveController.enabled = false; // Disable player input / movement
        }

        // (Optional) also lock gravity toggling if you want:
        if (GravityManager.Instance != null)
        {
            GravityManager.Instance.SetCanToggleGravity(false);
        }

        // Show completion effect
        if (showCompletionEffect)
        {
            StartCoroutine(CompletionEffect());
        }

        // Show level end UI
        if (levelEndUI != null)
        {
            levelEndUI.ShowLevelEndScreen(levelName);
        }
        else
        {
            Debug.LogError("LevelEndUI not found! Cannot show completion screen.");
        }
    }

    System.Collections.IEnumerator CompletionEffect()
    {
        if (spriteRenderer == null) yield break;

        Color originalColor = spriteRenderer.color;

        // Flash green effect for completion
        for (int i = 0; i < 6; i++)
        {
            spriteRenderer.color = Color.green;
            yield return new WaitForSeconds(0.2f);
            spriteRenderer.color = Color.white;
            yield return new WaitForSeconds(0.2f);
        }

        spriteRenderer.color = Color.green; // Stay green
    }
}
