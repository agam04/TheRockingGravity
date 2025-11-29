using UnityEngine;

public class ShowTutorial : MonoBehaviour
{
    public GameObject tutorialPanel;

    public void OpenTutorial()
    {
        tutorialPanel.SetActive(true);
        Time.timeScale = 0f;  // pause the game
    }

    public void CloseTutorial()
    {
        tutorialPanel.SetActive(false);
        Time.timeScale = 1f;  // start the game
    }
}
