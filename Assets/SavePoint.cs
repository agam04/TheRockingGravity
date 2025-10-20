using UnityEngine;
using UnityEngine.SceneManagement;

public class SavePoint : MonoBehaviour
{
    [SerializeField] private GameObject checkMarkVisual;
    [SerializeField] private GameObject savePointCanvas;
    [SerializeField] private bool isReverse;

    void Awake()
    {
        if (isReverse)
            savePointCanvas.transform.localRotation = new Quaternion(0f, 0f, 180f, 1f);

        savePointCanvas.SetActive(false);
        checkMarkVisual.SetActive(false);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!other.CompareTag("Player")) return;

        savePointCanvas.SetActive(true);
        checkMarkVisual.SetActive(true);

        // ✅ 存储位置 + 当前重力方向
        PlayerPrefs.SetInt("HasSavePoint", 1);
        PlayerPrefs.SetString("SaveScene", SceneManager.GetActiveScene().name);
        PlayerPrefs.SetFloat("PlayerPosX", other.transform.position.x);
        PlayerPrefs.SetFloat("PlayerPosY", other.transform.position.y);

        // 保存当前重力方向（正向=1，反向=-1）
        if (GravityManager.Instance != null)
            PlayerPrefs.SetFloat("PlayerGravity", GravityManager.Instance.IsGravityReversed ? -1f : 1f);
        else
            PlayerPrefs.SetFloat("PlayerGravity", 1f);

        PlayerPrefs.Save();

        Debug.Log("💾 Save Complete! Position + Gravity Saved");
    }

    void OnTriggerExit2D(Collider2D other)
    {
        savePointCanvas.SetActive(false);
        checkMarkVisual.SetActive(false);
    }
}
