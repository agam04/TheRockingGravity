using UnityEngine;
using UnityEngine.SceneManagement;

namespace DefaultNamespace
{
    public class QuitButton : MonoBehaviour
    {
        public void OnQuitButtonPressed()
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            
            Time.timeScale = 1;
            SceneManager.LoadScene(0);
        }
    }
}
