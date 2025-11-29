using UnityEngine;

public class ClearPrefsOnPageLoad : MonoBehaviour
{
#if UNITY_WEBGL && !UNITY_EDITOR
    private static bool s_clearedThisSession = false;
#endif
    void Awake()
    {
#if UNITY_WEBGL && !UNITY_EDITOR
        if (!s_clearedThisSession)
        {
            PlayerPrefs.DeleteAll();
            PlayerPrefs.Save();
            s_clearedThisSession = true; 
        }
#endif
    }
}
