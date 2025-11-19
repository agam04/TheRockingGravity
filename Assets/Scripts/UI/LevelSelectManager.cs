using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelSelectManager : MonoBehaviour
{
    // Called when the "Level 1" button is pressed
    public void LoadLevel1()
    {
        // Must match the actual scene name:  Lvl1Beta
        PlayerPrefs.SetString("NextLevel", "Lvl1Beta");

        // Load the transition scene
        SceneManager.LoadScene("TransitionScene");
    }

    // Called when the "Level 2" button is pressed
    public void LoadLevel2()
    {
        // Must match the actual scene name:  Lvl2Beta
        PlayerPrefs.SetString("NextLevel", "Lvl2Beta");

        // Load the transition scene
        SceneManager.LoadScene("TransitionScene");
    }
    
    public void LoadLevel3()
    {
        // Must match the actual scene name: 
        PlayerPrefs.SetString("NextLevel", "TopDownLvl");

        // Load the transition scene
        SceneManager.LoadScene("TransitionScene");
    }
}
