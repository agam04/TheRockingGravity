using UnityEngine;

public class EndPoint : MonoBehaviour
{
    [SerializeField] private GameObject endingCanvas;
    
    
    private GameObject go;
    private Analytics analytics;
    
    void Start()
    {
        go = this.gameObject;
        endingCanvas.SetActive(false);
        analytics = FindObjectOfType<Analytics>();
    }

    // Update is called once per frame
    void Update()
    {
        go.transform.Rotate(Vector3.forward * (Time.deltaTime * 100f));
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            endingCanvas.SetActive(true);
            Time.timeScale = 0;
            analytics.Send();
        }
    }
}
