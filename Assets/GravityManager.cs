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