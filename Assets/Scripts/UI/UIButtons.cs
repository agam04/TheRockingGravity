using UnityEngine;
using UnityEngine.SceneManagement;

public class UIButtons : MonoBehaviour
{
    // Called by the Home button (returns to main menu)
    public void GoHome()
    {
        // Reset time scale just in case it was paused
        Time.timeScale = 1f;

        // Load the main menu scene
        SceneManager.LoadScene("MainMenu");
    }

    // Called by the Restart button (reloads the current level)
    public void RestartLevel()
    {
        // Reset time scale so the game is not paused
        Time.timeScale = 1f;

        // Reload the current active scene
        Scene current = SceneManager.GetActiveScene();
        SceneManager.LoadScene(current.name);
    }
}
