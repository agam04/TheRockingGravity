using System;
using UnityEngine;

public class GravityManager : MonoBehaviour
{
    public static GravityManager Instance { get; private set; }
    public static event Action<float> OnGravityChanged;
    public static event Action<bool> OnTopDownModeChanged;

    [Header("Gravity Settings")]
    public KeyCode gravityToggleKey = KeyCode.G;
    public KeyCode topDownToggleKey  = KeyCode.T;
    public float normalGravityScale   = 1f;
    public float reversedGravityScale = -1f;

    bool isGravityReversed = false;
    bool isTopDownMode     = false;
    bool canToggleGravity  = false;

    // ✅ Cache Analytics reference for performance
    private Analytics analytics;

    public bool IsGravityReversed => isGravityReversed;
    public bool IsTopDownMode     => isTopDownMode;

    void Awake()
    {
        if (!Instance) 
        { 
            Instance = this; 
            DontDestroyOnLoad(gameObject); 
        }
        else           
        { 
            Destroy(gameObject); 
        }
    }

    void Start()
    {
        // ✅ Find Analytics component once at start
        analytics = FindObjectOfType<Analytics>();
        if (analytics == null)
        {
            Debug.LogWarning("Analytics script not found in scene!");
        }
    }

    public void InitializeGravity(float initialGravityScale)
    {
        isGravityReversed = Mathf.Approximately(initialGravityScale, reversedGravityScale);
        isTopDownMode = false;
        OnGravityChanged?.Invoke(initialGravityScale);
    }

    void Update()
    {
        if (isTopDownMode && (Input.GetKeyDown(topDownToggleKey) || Input.GetKeyDown(gravityToggleKey)))
        {
            ToggleTopDownMode();
        }
        else if (Input.GetKeyDown(gravityToggleKey) && canToggleGravity && !isTopDownMode)
        {
            ToggleGravity();
        }
        else if (Input.GetKeyDown(topDownToggleKey) && !isTopDownMode)
        {
            ToggleTopDownMode();
        }
    }

    public void SetCanToggleGravity(bool canToggle) => canToggleGravity = canToggle;

    void ToggleGravity()
    {
        // Don't change gravity in top-down mode
        if (isTopDownMode) return;
        
        isGravityReversed = !isGravityReversed;
        float scale = isGravityReversed ? reversedGravityScale : normalGravityScale;
        OnGravityChanged?.Invoke(scale);
        
        // ✅ Increment analytics counter
        analytics?.IncrementNumSwitches();
        
        Debug.Log($"Gravity toggled to: {scale}");
    }

    void ToggleTopDownMode()
    {
        var player = FindObjectOfType<PlayerMoveController>();
        if (player != null && player.isInHole)
        {
            Debug.Log("Cannot toggle top-down mode while player is in a hole!");
            return;
        }

        isTopDownMode = !isTopDownMode;

        if (isTopDownMode)
        {
            Physics2D.gravity = Vector2.zero;
            OnTopDownModeChanged?.Invoke(true);
            
            // ✅ Increment analytics counter for entering top-down
            analytics?.IncrementNumSwitches();
            
            Debug.Log("Top-down mode enabled");
        }
        else
        {
            Physics2D.gravity = new Vector2(0f, -9.81f);
            float scale = isGravityReversed ? reversedGravityScale : normalGravityScale;
            OnGravityChanged?.Invoke(scale);
            OnTopDownModeChanged?.Invoke(false);
            
            // ✅ Increment analytics counter for exiting top-down
            analytics?.IncrementNumSwitches();
            
            Debug.Log("Top-down mode disabled");
        }
    }

    public void ForceExitTopDownMode()
    {
        if (!isTopDownMode) return;
        
        isTopDownMode = false;
        Physics2D.gravity = new Vector2(0f, -9.81f);
        float scale = isGravityReversed ? reversedGravityScale : normalGravityScale;
        OnGravityChanged?.Invoke(scale);
        OnTopDownModeChanged?.Invoke(false);
        
        // ✅ Don't count forced exits (player died) as intentional switches
        
        Debug.Log("Top-down mode force exited (player died)");
    }

    // ===== Utility API Methods =====

    // Directly set gravity scale (+1 or -1), fires event
    // In top-down mode, only stores the value but doesn't change global gravity
    public void SetGravityScale(float scale)
    {
        isGravityReversed = scale < 0f;
        if (!isTopDownMode)
        {
            OnGravityChanged?.Invoke(isGravityReversed ? reversedGravityScale : normalGravityScale);
        }
    }

    // Legacy compatibility: pass 1 or -1
    public void SetSign(int sign) => SetGravityScale(sign >= 0 ? normalGravityScale : reversedGravityScale);

    // Query current effective gravity scale (returns 0 in top-down mode)
    public float GetGravityScale() => isTopDownMode ? 0f : (isGravityReversed ? reversedGravityScale : normalGravityScale);
}
