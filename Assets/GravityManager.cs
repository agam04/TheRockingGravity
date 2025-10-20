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

    public bool IsGravityReversed => isGravityReversed;
    public bool IsTopDownMode     => isTopDownMode;

    void Awake()
    {
        if (!Instance) { Instance = this; DontDestroyOnLoad(gameObject); }
        else           { Destroy(gameObject); }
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
        if (isTopDownMode) return; // 顶视模式下不改重力
        isGravityReversed = !isGravityReversed;
        float scale = isGravityReversed ? reversedGravityScale : normalGravityScale;
        OnGravityChanged?.Invoke(scale);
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
            Debug.Log("Top-down mode enabled");
        }
        else
        {
            Physics2D.gravity = new Vector2(0f, -9.81f);
            float scale = isGravityReversed ? reversedGravityScale : normalGravityScale;
            OnGravityChanged?.Invoke(scale);
            OnTopDownModeChanged?.Invoke(false);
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
        Debug.Log("Top-down mode force exited (player died)");
    }

    // ===== 新增的实用 API =====

    // 直接设置重力比例（+1 或 -1），会发事件；顶视模式下仅记忆，不改全局重力
    public void SetGravityScale(float scale)
    {
        isGravityReversed = scale < 0f;
        if (!isTopDownMode)
        {
            OnGravityChanged?.Invoke(isGravityReversed ? reversedGravityScale : normalGravityScale);
        }
    }

    // 兼容旧代码：传 1 或 -1
    public void SetSign(int sign) => SetGravityScale(sign >= 0 ? normalGravityScale : reversedGravityScale);

    // 查询当前应生效的重力比例（顶视模式返回 0）
    public float GetGravityScale() => isTopDownMode ? 0f : (isGravityReversed ? reversedGravityScale : normalGravityScale);
}
