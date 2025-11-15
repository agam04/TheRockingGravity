using UnityEngine;
using UnityEngine.SceneManagement;

public class MenuController : MonoBehaviour
{
    // The scene to load when the Start button is pressed
    [SerializeField] private string transitionSceneName = "TransitionScene";

    // Called by the Start button
    public void StartGame()
    {
        SceneManager.LoadScene(transitionSceneName);
    }

    // Called by the Quit button (only works in a built player)
    public void QuitGame()
    {
        Application.Quit();

#if UNITY_EDITOR
        // Stop play mode when testing inside the Unity Editor
        UnityEditor.EditorApplication.isPlaying = false;
#endif
    }
}
