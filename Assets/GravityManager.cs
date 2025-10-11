/*using System;
using UnityEngine;

public class GravityManager : MonoBehaviour
{
    public static GravityManager Instance { get; private set; }
    public static event Action<float> OnGravityChanged;
    public static event Action<bool> OnTopDownModeChanged;
    
    [Header("Gravity Settings")]
    public KeyCode gravityToggleKey = KeyCode.G;
    public KeyCode topDownToggleKey = KeyCode.T;
    public float normalGravityScale = 1f;
    public float reversedGravityScale = -1f;
    
    private bool isGravityReversed = false;
    private bool isTopDownMode = false;
    private bool canToggleGravity = false;
    
    public bool IsGravityReversed => isGravityReversed;
    public bool IsTopDownMode => isTopDownMode;
    
    private void Awake()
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
    
    public void InitializeGravity(float initialGravityScale)
    {
        isGravityReversed = (Mathf.Approximately(initialGravityScale, reversedGravityScale));
        isTopDownMode = false;
        OnGravityChanged?.Invoke(initialGravityScale);
    }
    
    void Update()
    {
        // Check for exiting top-down mode with either T or G
        if (isTopDownMode && (Input.GetKeyDown(topDownToggleKey) || Input.GetKeyDown(gravityToggleKey)))
        {
            ToggleTopDownMode();
        }
        // Normal gravity toggle (only when not in top-down mode)
        else if (Input.GetKeyDown(gravityToggleKey) && canToggleGravity && !isTopDownMode)
        {
            ToggleGravity();
        }
        // Enter top-down mode with T (only when not already in top-down mode)
        else if (Input.GetKeyDown(topDownToggleKey) && !isTopDownMode)
        {
            ToggleTopDownMode();
        }
    }
    
    public void SetCanToggleGravity(bool canToggle)
    {
        canToggleGravity = canToggle;
    }
    
    private void ToggleGravity()
    {
        isGravityReversed = !isGravityReversed;
        float newGravityScale = isGravityReversed ? reversedGravityScale : normalGravityScale;
        
        OnGravityChanged?.Invoke(newGravityScale);
        Debug.Log($"Gravity toggled to: {newGravityScale}");
    }
    
    private void ToggleTopDownMode()
    {
        PlayerMoveController player = FindObjectOfType<PlayerMoveController>();
        if (player != null && player.isInHole)
        {
            Debug.Log("Cannot toggle top-down mode while player is in a hole!");
            return;
        }
        
        isTopDownMode = !isTopDownMode;
        
        if (isTopDownMode)
        {
            // Enter top-down mode - disable gravity for all objects
            Physics2D.gravity = Vector2.zero;
            OnTopDownModeChanged?.Invoke(true);
            Debug.Log("Top-down mode enabled");
        }
        else
        {
            // Exit top-down mode - restore gravity
            Physics2D.gravity = new Vector2(0f, -9.81f);
            // Restore previous gravity state
            float gravityScale = isGravityReversed ? reversedGravityScale : normalGravityScale;
            OnGravityChanged?.Invoke(gravityScale);
            OnTopDownModeChanged?.Invoke(false);
            Debug.Log("Top-down mode disabled");
        }
    }
    
    public void ForceExitTopDownMode()
    {
        if (isTopDownMode)
        {
            isTopDownMode = false;
            Physics2D.gravity = new Vector2(0f, -9.81f);
            float gravityScale = isGravityReversed ? reversedGravityScale : normalGravityScale;
            OnGravityChanged?.Invoke(gravityScale);
            OnTopDownModeChanged?.Invoke(false);
            Debug.Log("Top-down mode force exited (player died)");
        }
    }
}*/


using System;
using UnityEngine;

public class GravityManager : MonoBehaviour
{
    public static GravityManager Instance { get; private set; }
    public static event Action<float> OnGravityChanged;
    
    [Header("Gravity Settings")]
    public KeyCode gravityToggleKey = KeyCode.G;
    public float normalGravityScale = 1f;
    public float reversedGravityScale = -1f;
    
    private bool isGravityReversed = false;
    private bool canToggleGravity = false;
    
    private void Awake()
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
    
    public void InitializeGravity(float initialGravityScale)
    {
        isGravityReversed = (Mathf.Approximately(initialGravityScale, reversedGravityScale));
        OnGravityChanged?.Invoke(initialGravityScale);
    }
    
    void Update()
    {
        if (Input.GetKeyDown(gravityToggleKey) && canToggleGravity)
        {
            ToggleGravity();
        }
    }
    
    // Player가 접지 상태를 알려주는 메서드
    public void SetCanToggleGravity(bool canToggle)
    {
        canToggleGravity = canToggle;
    }
    
    private void ToggleGravity()
    {
        isGravityReversed = !isGravityReversed;
        float newGravityScale = isGravityReversed ? reversedGravityScale : normalGravityScale;
        
        OnGravityChanged?.Invoke(newGravityScale);
        Debug.Log($"Gravity toggled to: {newGravityScale}");
    }
}