using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // Called when the Start button is pressed
    public void StartGame()
    {
        // Load the level selection scene
        SceneManager.LoadScene("LevelSelect");
    }

    // Called when the Quit button is pressed (works only in a built game)
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        // Stop play mode inside the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
