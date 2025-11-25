using UnityEngine;

public class EndPoint : MonoBehaviour
{
    [SerializeField] private GameObject endingCanvas;

    private GameObject homeButton;
    private GameObject restartButton;
    private Analytics analytics;

    void Start()
    {
        // Hide the clear page UI at the beginning
        if (endingCanvas != null)
            endingCanvas.SetActive(false);

        // Find the HUD Home and Restart buttons
        homeButton = GameObject.Find("Homebutton");
        restartButton = GameObject.Find("Restartbutton");

        // Make sure HUD buttons are visible during gameplay
        if (homeButton != null) homeButton.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);

        // Find analytics component
        analytics = FindFirstObjectByType<Analytics>();
    }

    void Update()
    {
        // Spin the endpoint for visual effect
        transform.Rotate(Vector3.forward * (Time.deltaTime * 100f));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Show the clear page UI
            if (endingCanvas != null)
                endingCanvas.SetActive(true);

            // Hide the HUD buttons (top-right UI)
            if (homeButton != null) homeButton.SetActive(false);
            if (restartButton != null) restartButton.SetActive(false);

            // Pause the entire game
            Time.timeScale = 0;

            // Send analytics event
            if (analytics != null)
                analytics.Send();
        }
    }
}
