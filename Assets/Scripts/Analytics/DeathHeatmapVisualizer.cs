using UnityEngine;
using System.Collections;
using UnityEngine.Networking;
using System.Collections.Generic;
using System.Text.RegularExpressions;

public class DeathHeatmapVisualizer : MonoBehaviour
{
    [Header("Heatmap Settings")]
    [SerializeField] private bool showHeatmap = true;
    private string googleSheetsCSVUrl = "https://docs.google.com/spreadsheets/d/e/2PACX-1vQqHpvDFF0Eti0FfMH5Wpo2ysSxr1WEaHYd8CBsLjlelOUYj-yTfo9OQkksqORCv0IqCcbRHOYOtC9-/pub?output=csv";
    [SerializeField] private GameObject deathMarkerPrefab;
    [SerializeField] private Color markerColor = Color.red;
    [SerializeField] [Range(1f, 3f)] private float markerScale = 2f;
    [SerializeField] private bool autoRefreshOnStart = true;
    [SerializeField] private float refreshInterval = 30f;

    private List<DeathData> deathDataList = new List<DeathData>();
    private List<GameObject> spawnedMarkers = new List<GameObject>();
    private int currentLevel;

    [System.Serializable]
    public class DeathData
    {
        public string level; 
        public float posX;
        public float posY;
    }

    void Start()
    {
        currentLevel = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        
        if (showHeatmap && autoRefreshOnStart)
        {
            LoadDeathData();
        }

        if (autoRefreshOnStart && refreshInterval > 0)
        {
            InvokeRepeating(nameof(LoadDeathData), refreshInterval, refreshInterval);
        }
    }

    void OnDestroy()
    {
        CancelInvoke();
    }

    public void LoadDeathData()
    {
        if (!showHeatmap) return;
        
        StartCoroutine(DownloadDeathData());
    }

    private IEnumerator DownloadDeathData()
    {
        Debug.Log("Downloading death heatmap data...");
        
        using (UnityWebRequest www = UnityWebRequest.Get(googleSheetsCSVUrl))
        {
            yield return www.SendWebRequest();

            if (www.result != UnityWebRequest.Result.Success)
            {
                Debug.LogError($"Failed to download death data: {www.error}");
            }
            else
            {
                ParseCSVData(www.downloadHandler.text);
                VisualizeDeathData();
            }
        }
    }

    private void ParseCSVData(string csvData)
    {
        deathDataList.Clear();
        
        string[] lines = csvData.Split('\n');
        
        Debug.Log($"CSV has {lines.Length} lines");
        
        // Skip header row
        for (int i = 1; i < lines.Length; i++)
        {
            if (string.IsNullOrEmpty(lines[i].Trim())) continue;

            string[] fields = ParseCSVLine(lines[i]);
            
            Debug.Log($"Line {i}: {fields.Length} fields - {string.Join(", ", fields)}");
            
            // We need at least 4 fields: Timestamp, Level, PosX, PosY
            if (fields.Length >= 4)
            {
                DeathData data = new DeathData();
                
                // 0: Timestamp (ignore)
                // 1: Level (as string)
                // 2: PosX
                // 3: PosY
                data.level = fields[1].Trim();
                
                if (float.TryParse(fields[2], out data.posX) &&
                    float.TryParse(fields[3], out data.posY))
                {
                    deathDataList.Add(data);
                    Debug.Log($"Added death data: Level={data.level}, PosX={data.posX}, PosY={data.posY}");
                }
                else
                {
                    Debug.LogWarning($"Failed to parse position from line {i}: {lines[i]}");
                }
            }
            else
            {
                Debug.LogWarning($"Line {i} doesn't have enough fields: {lines[i]}");
            }
        }
        
        Debug.Log($"Parsed {deathDataList.Count} death data entries");
    }

    private string[] ParseCSVLine(string line)
    {
        List<string> result = new List<string>();
        
        // More robust CSV parsing that handles quoted fields with commas
        bool inQuotes = false;
        string currentField = "";
        
        foreach (char c in line)
        {
            if (c == '"')
            {
                inQuotes = !inQuotes;
            }
            else if (c == ',' && !inQuotes)
            {
                result.Add(currentField.Trim());
                currentField = "";
            }
            else
            {
                currentField += c;
            }
        }
        
        // Add the last field
        result.Add(currentField.Trim());
        
        return result.ToArray();
    }

    private void VisualizeDeathData()
    {
        // Clear existing markers
        foreach (GameObject marker in spawnedMarkers)
        {
            if (marker != null)
                Destroy(marker);
        }
        spawnedMarkers.Clear();

        // Get current scene info for matching
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        string currentLevelStr = currentLevel.ToString();
        
        Debug.Log($"Looking for deaths in: Level {currentLevel} ('{currentLevelStr}') or Scene '{currentSceneName}'");

        // Spawn markers for current level
        int markersSpawned = 0;
        foreach (DeathData data in deathDataList)
        {
            bool shouldSpawn = false;
            
            // Try to match by build index
            if (data.level == currentLevelStr)
            {
                shouldSpawn = true;
            }
            // Try to match by scene name
            else if (data.level.ToLower() == currentSceneName.ToLower())
            {
                shouldSpawn = true;
            }
            // If level is numeric, try parsing and comparing
            else if (int.TryParse(data.level, out int dataLevel) && dataLevel == currentLevel)
            {
                shouldSpawn = true;
            }

            if (shouldSpawn)
            {
                Vector3 spawnPosition = new Vector3(data.posX, data.posY, 0f);
                SpawnDeathMarker(spawnPosition);
                markersSpawned++;
                Debug.Log($"Spawning marker at: {spawnPosition}");
            }
        }

        Debug.Log($"Spawned {markersSpawned} death markers for level {currentLevel} ('{currentSceneName}')");
    }

    private void SpawnDeathMarker(Vector3 position)
    {
        if (deathMarkerPrefab == null)
        {
            // Create a simple marker if no prefab is assigned
            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.transform.position = position;
            marker.transform.localScale = Vector3.one * markerScale;
            
            // Make sure the marker is visible above other objects
            marker.transform.position = new Vector3(position.x, position.y, -1f);
            
            Renderer renderer = marker.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.material = new Material(Shader.Find("Standard"));
                renderer.material.color = markerColor;
            }
            
            // Remove collider so it doesn't interfere with gameplay
            Collider collider = marker.GetComponent<Collider>();
            if (collider != null)
                Destroy(collider);
            
            spawnedMarkers.Add(marker);
            
            // Name it for easy identification
            marker.name = $"DeathMarker_{position.x:F2}_{position.y:F2}";
        }
        else
        {
            GameObject marker = Instantiate(deathMarkerPrefab, position, Quaternion.identity);
            marker.transform.localScale = Vector3.one * markerScale;
            spawnedMarkers.Add(marker);
        }
    }

    // Editor toggle methods
    public void ToggleHeatmap(bool visible)
    {
        showHeatmap = visible;
        foreach (GameObject marker in spawnedMarkers)
        {
            if (marker != null)
                marker.SetActive(visible);
        }
    }

    public void ClearMarkers()
    {
        foreach (GameObject marker in spawnedMarkers)
        {
            if (marker != null)
                Destroy(marker);
        }
        spawnedMarkers.Clear();
    }

    // For debugging in editor
    [ContextMenu("Reload Heatmap Data")]
    private void DebugReloadData()
    {
        LoadDeathData();
    }

    [ContextMenu("Clear Heatmap")]
    private void DebugClearHeatmap()
    {
        ClearMarkers();
    }

    [ContextMenu("Print Current Scene Info")]
    private void PrintSceneInfo()
    {
        string currentSceneName = UnityEngine.SceneManagement.SceneManager.GetActiveScene().name;
        int currentBuildIndex = UnityEngine.SceneManagement.SceneManager.GetActiveScene().buildIndex;
        Debug.Log($"Current Scene: '{currentSceneName}' (Build Index: {currentBuildIndex})");
    }
}