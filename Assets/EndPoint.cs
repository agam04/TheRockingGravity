using UnityEngine;

public class EndPoint : MonoBehaviour
{
    [Header("Level End Settings")]
    [SerializeField] private string levelName = "Level 1";
    [SerializeField] private bool showRotationEffect = true;
    [SerializeField] private float rotationSpeed = 100f;
    
    [Header("Backup UI (Optional)")]
    [SerializeField] private GameObject endingCanvas; // Fallback if LevelEndUI not found
    
    private LevelEndUI levelEndUI;
    private bool levelCompleted = false;
    
    void Start()
    {
        // Find the LevelEndUI component in the scene
        levelEndUI = FindObjectOfType<LevelEndUI>();
        
        if (levelEndUI == null)
        {
            Debug.LogWarning("⚠️ LevelEndUI not found in scene! Using fallback canvas method.");
            if (endingCanvas != null)
            {
                endingCanvas.SetActive(false);
            }
        }
        else
        {
            Debug.Log("✅ LevelEndUI found and connected!");
        }
        
        // Ensure this GameObject has proper setup
        if (GetComponent<Collider2D>() == null)
        {
            Debug.LogWarning("EndPoint needs a Collider2D! Adding BoxCollider2D.");
            gameObject.AddComponent<BoxCollider2D>();
        }
        
        // Set trigger if not already set
        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
        
        Debug.Log($"EndPoint '{levelName}' initialized and ready!");
    }

    void Update()
    {
        // Rotate the endpoint object for visual effect
        if (showRotationEffect && !levelCompleted)
        {
            transform.Rotate(Vector3.forward * (Time.deltaTime * rotationSpeed));
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Debug what touched the endpoint
        Debug.Log($"Something touched EndPoint: {collision.name} with tag: {collision.tag}");
        
        // Check if player touched the endpoint
        if (collision.CompareTag("Player") && !levelCompleted)
        {
            CompleteLevel(collision.gameObject);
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
        
        // Disable player controls
        PlayerController playerController = player.GetComponent<PlayerController>();
        if (playerController != null)
        {
            playerController.enabled = false;
        }
        
        // Stop rotation effect
        if (showRotationEffect)
        {
            showRotationEffect = false;
        }
        
        // Show level completion UI
        if (levelEndUI != null)
        {
            // Use proper LevelEndUI system
            levelEndUI.ShowLevelEndScreen(levelName);
            Debug.Log("✅ Level end screen displayed via LevelEndUI!");
        }
        else if (endingCanvas != null)
        {
            // Fallback to direct canvas activation
            endingCanvas.SetActive(true);
            Time.timeScale = 0f;
            Debug.Log("✅ Level end screen displayed via fallback canvas!");
        }
        else
        {
            Debug.LogError("❌ No UI system available! Cannot show completion screen.");
        }
    }
    
    // Optional: Allow manual level completion for testing
    [ContextMenu("Complete Level (Test)")]
    void TestCompleteLevel()
    {
        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player != null)
        {
            CompleteLevel(player);
        }
        else
        {
            Debug.LogError("No player found for test completion!");
        }
    }
}
