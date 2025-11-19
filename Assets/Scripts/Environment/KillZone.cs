using UnityEngine;
using UnityEngine.SceneManagement; // only if you reload scene

public class KillZone : MonoBehaviour
{
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            // OPTION A: call your own death / respawn method
            // other.GetComponent<PlayerHealth>().Die();

            // OPTION B: simple – reload current scene
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
