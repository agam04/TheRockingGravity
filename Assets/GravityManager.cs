using System;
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
    
    // Public property to check if gravity is reversed
    public bool IsGravityReversed => isGravityReversed;
    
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
        if (Input.GetKeyDown(gravityToggleKey) && canToggleGravity && !isTopDownMode)
        {
            ToggleGravity();
        }
        
        if (Input.GetKeyDown(topDownToggleKey))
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
    
    // Public property to check if we're in top-down mode
    public bool IsTopDownMode => isTopDownMode;
}