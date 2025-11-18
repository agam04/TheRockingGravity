using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TransitionManager : MonoBehaviour
{
    [Tooltip("How long the transition animation lasts (seconds)")]
    public float transitionTime = 2f;

    private string nextSceneName;

    private void Start()
    {
        // Read the next level name saved by LevelSelectManager
        // Default MUST match your real scene name: "Lvl1Beta"
        nextSceneName = PlayerPrefs.GetString("NextLevel", "Lvl1Beta");

        // Start playing the transition animation, then load the level
        StartCoroutine(PlayTransitionAndLoad());
    }

    private IEnumerator PlayTransitionAndLoad()
    {
        // TODO: If you have an animation, trigger it here
        // Example:
        // animator.SetTrigger("Start");

        // Wait for the duration of your transition animation
        yield return new WaitForSeconds(transitionTime);

        // Load the target level
        SceneManager.LoadScene(nextSceneName);
    }
}
