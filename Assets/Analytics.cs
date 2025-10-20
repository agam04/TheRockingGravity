using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System;
using UnityEngine.SceneManagement;

public class Analytics : MonoBehaviour
{
    [SerializeField] private string URL;

    private long _sessionID;
    private bool _isPlaytest;
    private int _level;
    private int _numRocks;
    private int _numGravitySwitches;
    private int _numDeaths;
    private float _time;

    
    private void Awake()
    {
        _sessionID = DateTime.Now.Ticks;
        _time = 0f;
        _isPlaytest = !Application.isEditor;
        _level = 0;
        _numRocks = 0;
        _numGravitySwitches = 0;
        _numDeaths = 0;
        DontDestroyOnLoad(this.gameObject);
        SceneManager.sceneLoaded += OnSceneLoaded;
    }
    
    void OnDisable()
    {
        // Unsubscribe to prevent memory leaks
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }
    
    // Called when a new scene is loaded
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        StartLevel(scene.buildIndex);
    }

    public void StartLevel(int newSceneBuildIndex)
    {
        if (newSceneBuildIndex != _level) { 
            _time = 0f;
            _level = newSceneBuildIndex;
            _numRocks = 0;
            _numGravitySwitches = 0;
            _numDeaths = 0;
        }
    }

    public void SetPlaytest(bool isPlaytest)
    {
        _isPlaytest = isPlaytest;
    }

    public void IncrementNumRocks()
    {
        _numRocks++;
    }
    
    public void IncrementNumSwitches()
    {
        _numGravitySwitches++;
    }
    
    public void IncrementNumDeaths()
    {
        _numDeaths++;
    }
    
    private void Update()
    {
        _time += Time.deltaTime;
    }
    
    public void Send()
    {
        Debug.Log("Send called!");
        StartCoroutine(Post(_sessionID.ToString(), _isPlaytest.ToString(), _level.ToString(), _numRocks.ToString(), 
            _numGravitySwitches.ToString(), _numDeaths.ToString(), _time.ToString()));
        //reset
        _time = 0f;
        _level = newSceneBuildIndex;
        _numRocks = 0;
        _numGravitySwitches = 0;
        _numDeaths = 0;
    }
    
    private IEnumerator Post(string sessionID, string isPlaytest, string level, string numRocks, string numGravitySwitches, string numDeaths, string time)
    {
        // Create the form and enter responses
        WWWForm form = new WWWForm();
        form.AddField("entry.2139574542", sessionID);
        form.AddField("entry.1311129141", isPlaytest);
        form.AddField("entry.320802698", level);
        form.AddField("entry.2127744000", numRocks);
        form.AddField("entry.593678746", numGravitySwitches);
        form.AddField("entry.1681831286", numDeaths);
        form.AddField("entry.1702459245", time);

        // Send responses and verify result
        using (UnityWebRequest www = UnityWebRequest.Post(URL, form))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.Log(www.error);
            }
            else
            {
                Debug.Log("Form upload complete!");
            }
        }
    }
}
