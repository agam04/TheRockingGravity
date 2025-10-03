using UnityEngine;

public class SavePoint : MonoBehaviour
{
    [SerializeField] private GameObject checkMarkVisual;
    [SerializeField] private GameObject savePointCanvas;
    [SerializeField] private bool isReverse;

    private void Awake()
    {
        if (isReverse) savePointCanvas.transform.localRotation = new Quaternion(0f, 0f, 180f, 1f);
        savePointCanvas.SetActive(false);
        checkMarkVisual.SetActive(false);
    }
    
    private void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;
        
        savePointCanvas.SetActive(true);
        checkMarkVisual.SetActive(true);
        
        PlayerPrefs.SetFloat("PlayerGravity", isReverse ? -1f : 1f);
        PlayerPrefs.SetFloat("PlayerPosX", other.transform.position.x);
        PlayerPrefs.SetFloat("PlayerPosY", other.transform.position.y);
            
        PlayerPrefs.Save();
            
        Debug.Log("Save Complete!");
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        savePointCanvas.SetActive(false);
        checkMarkVisual.SetActive(false);
    }
}