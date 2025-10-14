using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelEndUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelEndPanel; // Main panel containing all UI elements
    public Text levelCompletedText; // "Level X Completed!" text
    public Button restartButton; // Restart game button
    public Button nextLevelButton; // Next level button (disabled for now)
    public Text comingSoonText; // "More levels coming soon!" text
    
    [Header("UI Settings")]
    public string completedMessage = "Level Completed!";
    public string comingSoonMessage = "More levels coming soon!";
    public string restartButtonText = "Restart Game";
    public string nextLevelButtonText = "Next Level";
    
    void Start()
    {
        // Hide the level end panel at start
        if (levelEndPanel != null)
        {
            levelEndPanel.SetActive(false);
        }
        
        // Setup button listeners
        SetupButtons();
        
        Debug.Log("LevelEndUI initialized and ready!");
    }
    
    void SetupButtons()
    {
        // Setup restart button
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
            
            // Set button text
            Text buttonText = restartButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = restartButtonText;
            }
        }
        
        // Setup next level button (disabled for now)
        if (nextLevelButton != null)
        {
            nextLevelButton.interactable = false; // Disable for now
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(NextLevel);
            
            // Set button text
            Text buttonText = nextLevelButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = nextLevelButtonText;
            }
        }
    }
    
    public void ShowLevelEndScreen(string levelName)
    {
        Debug.Log($"Showing level end screen for: {levelName}");
        
        // Show the panel
        if (levelEndPanel != null)
        {
            levelEndPanel.SetActive(true);
        }
        
        // Update level completed text
        if (levelCompletedText != null)
        {
            levelCompletedText.text = $"{levelName} {completedMessage}";
        }
        
        // Update coming soon text
        if (comingSoonText != null)
        {
            comingSoonText.text = comingSoonMessage;
        }
        
        // Pause the game (optional)
        Time.timeScale = 0f; // Pause game time
        
        // Play completion sound effect (optional)
        // AudioSource.PlayClipAtPoint(completionSound, Camera.main.transform.position);
        
        Debug.Log("Level end screen displayed!");
    }
    
    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Resume time before scene change
        Time.timeScale = 1f;
        
        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void NextLevel()
    {
        Debug.Log("Next level requested - but more levels coming soon!");
        
        // For now, just show a message (you can implement level loading later)
        if (comingSoonText != null)
        {
            comingSoonText.text = "Next level loading... Just kidding! More levels coming soon! 😄";
        }
        
        // Future: Load next scene
        // SceneManager.LoadScene("Level2");
    }
    
    void Update()
    {
        // Allow ESC to close level end screen (optional)
        if (levelEndPanel != null && levelEndPanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                RestartGame();
            }
        }
    }
}

/*using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;

public class LevelEndUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject levelEndPanel; // Main panel containing all UI elements
    public Text levelCompletedText; // "Level X Completed!" text
    public Button restartButton; // Restart game button
    public Button nextLevelButton; // Next level button (disabled for now)
    public Text comingSoonText; // "More levels coming soon!" text
    
    [Header("UI Settings")]
    public string completedMessage = "Level Completed!";
    public string comingSoonMessage = "More levels coming soon!";
    public string restartButtonText = "Restart Game";
    public string nextLevelButtonText = "Next Level";
    
    void Start()
    {
        // Hide the level end panel at start
        if (levelEndPanel != null)
        {
            levelEndPanel.SetActive(false);
        }
        
        // Setup button listeners
        SetupButtons();
        
        Debug.Log("LevelEndUI initialized and ready!");
    }
    
    void SetupButtons()
    {
        // Setup restart button
        if (restartButton != null)
        {
            restartButton.onClick.RemoveAllListeners();
            restartButton.onClick.AddListener(RestartGame);
            
            // Set button text
            Text buttonText = restartButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = restartButtonText;
            }
        }
        
        // Setup next level button (disabled for now)
        if (nextLevelButton != null)
        {
            nextLevelButton.interactable = false; // Disable for now
            nextLevelButton.onClick.RemoveAllListeners();
            nextLevelButton.onClick.AddListener(NextLevel);
            
            // Set button text
            Text buttonText = nextLevelButton.GetComponentInChildren<Text>();
            if (buttonText != null)
            {
                buttonText.text = nextLevelButtonText;
            }
        }
    }
    
    public void ShowLevelEndScreen(string levelName)
    {
        Debug.Log($"Showing level end screen for: {levelName}");
        
        // Show the panel
        if (levelEndPanel != null)
        {
            levelEndPanel.SetActive(true);
        }
        
        // Update level completed text
        if (levelCompletedText != null)
        {
            levelCompletedText.text = $"{levelName} {completedMessage}";
        }
        
        // Update coming soon text
        if (comingSoonText != null)
        {
            comingSoonText.text = comingSoonMessage;
        }
        
        // Pause the game (optional)
        Time.timeScale = 0f; // Pause game time
        
        // Play completion sound effect (optional)
        // AudioSource.PlayClipAtPoint(completionSound, Camera.main.transform.position);
        
        Debug.Log("Level end screen displayed!");
    }
    
    public void RestartGame()
    {
        Debug.Log("Restarting game...");
        
        // Resume time before scene change
        Time.timeScale = 1f;
        
        // Reload current scene
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    
    public void NextLevel()
    {
        Debug.Log("Next level requested - but more levels coming soon!");
        
        // For now, just show a message (you can implement level loading later)
        if (comingSoonText != null)
        {
            comingSoonText.text = "Next level loading... Just kidding! More levels coming soon! 😄";
        }
        
        // Future: Load next scene
        // SceneManager.LoadScene("Level2");
    }
    
    void Update()
    {
        // Allow ESC to close level end screen (optional)
        if (levelEndPanel != null && levelEndPanel.activeInHierarchy)
        {
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                RestartGame();
            }
        }
    }
} */
