using UnityEngine;
using UnityEditor;

public class ClearPlayerPrefs : Editor
{
    [MenuItem("Tools/Clear PlayerPrefs")]
    public static void ClearData()
    {
        if (!EditorUtility.DisplayDialog("Clear All PlayerPrefs",
                "Are you sure you want to delete all PlayerPrefs data? This action cannot be undone.",
                "Yes, Delete it.", "No")) return;
        PlayerPrefs.DeleteAll();
        Debug.Log("All PlayerPrefs data has been deleted.");
    }
}