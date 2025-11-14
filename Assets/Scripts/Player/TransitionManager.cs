using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class TransitionManager : MonoBehaviour
{
    public float transitionTime = 12f;     // How long before auto transition (if Start() calls it)
    public string nextSceneName = "Lvl1Beta";  // Next scene to load

    void Start()
    {
        // If you want auto transition when scene begins, keep this line.
        // If not needed, you can delete this.
        StartCoroutine(AutoLoadScene());
    }

    // ============================
    // 1️⃣ Auto transition (Start())
    // ============================
    IEnumerator AutoLoadScene()
    {
        yield return new WaitForSeconds(transitionTime);
        SceneManager.LoadScene(nextSceneName);
    }

    // ============================
    // 2️⃣ Button calls this instead
    // ============================
    public void LoadNextScene()
    {
        StartCoroutine(ButtonLoadScene());
    }

    IEnumerator ButtonLoadScene()
    {
        yield return new WaitForSeconds(transitionTime);
        SceneManager.LoadScene(nextSceneName);
    }
}
