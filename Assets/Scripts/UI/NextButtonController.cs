using UnityEngine;
using UnityEngine.SceneManagement;

public class NextButtonController : MonoBehaviour
{
    public string nextSceneName = "Lvl2Beta";

    public void LoadNextLevel()
    {
        Time.timeScale = 1f;   
        SceneManager.LoadScene(nextSceneName);
    }
}
