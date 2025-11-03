using UnityEngine;

public class HintZoneUI : MonoBehaviour
{
    [Header("Assign the Hint Object with the box collider")]
    public GameObject hintToToggle;

    void Awake()
    {
        if (hintToToggle)
            hintToToggle.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (hintToToggle)
            hintToToggle.SetActive(true);
    }

    void OnTriggerExit2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        if (hintToToggle)
            hintToToggle.SetActive(false);
    }

}
