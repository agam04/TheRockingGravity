using UnityEngine;

public class EndPoint : MonoBehaviour
{
    [SerializeField] private GameObject endingCanvas;

    private GameObject homeButton;
    private GameObject restartButton;
    private GameObject controlButton;   // Reference to the Control button
    private Analytics analytics;

    void Start()
    {
        // Hide the level clear UI at the beginning
        if (endingCanvas != null)
            endingCanvas.SetActive(false);

        // Find HUD buttons
        homeButton = GameObject.Find("Homebutton");
        restartButton = GameObject.Find("Restartbutton");
        controlButton = GameObject.Find("Control");

        // Make HUD buttons visible during gameplay
        if (homeButton != null) homeButton.SetActive(true);
        if (restartButton != null) restartButton.SetActive(true);
        if (controlButton != null) controlButton.SetActive(true);

        // Find analytics component
        analytics = FindFirstObjectByType<Analytics>();
    }

    void Update()
    {
        // Rotate the endpoint object for a visual effect
        transform.Rotate(Vector3.forward * (Time.deltaTime * 100f));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            // Show the level clear UI
            if (endingCanvas != null)
                endingCanvas.SetActive(true);

            // Hide the HUD buttons (top-right UI)
            if (homeButton != null) homeButton.SetActive(false);
            if (restartButton != null) restartButton.SetActive(false);
            if (controlButton != null) controlButton.SetActive(false);  // Hide Control button when level is cleared

            // Pause the entire game
            Time.timeScale = 0;

            // Send analytics event
            if (analytics != null)
                analytics.Send();
        }
    }
}
