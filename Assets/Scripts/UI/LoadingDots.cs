using UnityEngine;
using TMPro;

public class LoadingDots : MonoBehaviour
{
    public TMP_Text loadingText;
    public float speed = 0.5f;

    private int dotCount = 0;
    private float timer = 0f;

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= speed)
        {
            timer = 0f;
            dotCount = (dotCount + 1) % 4;  // 0,1,2,3
            loadingText.text = "Loading" + new string('.', dotCount);
        }
    }
}
