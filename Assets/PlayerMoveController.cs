using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpHeight = 3.2f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [Range(0f, 1f)] [SerializeField] private float lowJumpCut = 0.5f;
    [Min(1)] [SerializeField] private int maxJumps = 2;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckRadius = 0.28f;
    private readonly Collider2D[] groundHits = new Collider2D[8];
    private ContactFilter2D groundCheckFilter;

    
    [SerializeField] private bool includeTriggerAsGround = false;

    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private Transform rockSpawnPoint;
    [SerializeField] private float placeOffset = 0.6f;
    [SerializeField] private bool showRuntimeDebug = true;
    [SerializeField] private bool drawProbeDebug = true;
    [SerializeField] private bool enableKeyHighlights = true;
    [SerializeField] private Color defaultPressColor = new Color(1f, 0.92f, 0.25f, 1f);
    [SerializeField] private float defaultPressScale = 1.08f;
    [SerializeField, Min(0f)] private float releaseLerpSpeed = 20f;
    [SerializeField] private List<KeyUI> keyUIMap = new List<KeyUI>();

    [SerializeField] private RockShieldController shield;   // drag RockShield child here
    [SerializeField] private UnityEngine.UI.Image eCooldownFill; // drag E-button CooldownFill here
    [SerializeField] private UnityEngine.UI.Button eButton;

    private Rigidbody2D rb;
    private float inputX;
    private float lastJumpPressedTime = -999f;
    private bool isGrounded;
    private int jumpsUsed = 0;
    [SerializeField] private float flip = 180f;
    [SerializeField] private Transform groundCheckPoint;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!sprite) sprite = GetComponentInChildren<SpriteRenderer>();
        InitKeyUIOriginals();
        
        groundCheckFilter = new ContactFilter2D();
        groundCheckFilter.SetLayerMask(groundMask);
        groundCheckFilter.useTriggers = includeTriggerAsGround;
    }

    private void LoadSavePoint()
    {
        //PlayerPrefs.DeleteAll(); // If want delete save point info, use.

        if (!PlayerPrefs.HasKey("PlayerPosX")) return;
        var savedG = PlayerPrefs.GetFloat("PlayerGravity");
        var savedX = PlayerPrefs.GetFloat("PlayerPosX");
        var savedY = PlayerPrefs.GetFloat("PlayerPosY");

        transform.position = new Vector2(savedX, savedY);
        
        if (GravityManager.Instance)
        {
            GravityManager.Instance.InitializeGravity(savedG);
        }
            
        Debug.Log("Start!");
    }

    private void Start()
    {
        GravityManager.OnGravityChanged += OnGravityChanged;
        LoadSavePoint();
    }

    private void OnDestroy()
    {
        GravityManager.OnGravityChanged -= OnGravityChanged;
    }

    private void Update()
    {
        ReadInput();
        HandleFacing();
        HandleRockPlace();
        if (enableKeyHighlights)
            HandleKeyUIHighlights();
    }

    private void FixedUpdate()
    {
        if (GravityManager.Instance)
        {
            GravityManager.Instance.SetCanToggleGravity(isGrounded);
        }
        ApplyHorizontalMovement();
        TryConsumeJump();
        ApplyVariableJumpCut();
    }

    private void ReadInput()
    {
        float left = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? -1f : 0f;
        float right = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f;
        inputX = left + right;

        if (Input.GetKeyDown(KeyCode.Space))
            lastJumpPressedTime = Time.time;
    }

    private void ApplyHorizontalMovement()
    {
        Vector2 v = rb.linearVelocity;
        v.x = inputX * moveSpeed;
        rb.linearVelocity = v;
    }

    private void HandleFacing()
    {
        if (!sprite) return;
        if (inputX < 0f) playerModel.transform.rotation = Quaternion.Euler(0f, flip, 0f);
        else if (inputX > 0f) playerModel.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
    }

    private Vector2 GetFootPosition()
    {
        if (groundCheckPoint) return groundCheckPoint.position;
        
        Debug.LogWarning("GroundCheckPoint가 할당되지 않았습니다!");
        return transform.position;
    }
    
    private bool IsGroundedImmediately()
    {
        var footPos = GetFootPosition();
        var count = Physics2D.OverlapCircle(footPos, groundCheckRadius, groundCheckFilter, groundHits);

        for (var i = 0; i < count; i++)
        {
            var c = groundHits[i];
            if (c.attachedRigidbody == rb) continue;
        
            return true;
        }
        return false;
    }

    public void SetGrounded(bool grounded)
    {
        if (!isGrounded && grounded)
        {
            jumpsUsed = 0;
        }
        isGrounded = grounded;
    }

    private void TryConsumeJump()
    {
        bool withinBuffer = (Time.time - lastJumpPressedTime) <= jumpBufferTime;
        if (!withinBuffer) return;

        bool canGroundJump = (isGrounded || IsGroundedImmediately()) && jumpsUsed == 0;
        bool canAirJump = !isGrounded && jumpsUsed < maxJumps;

        if (canGroundJump || canAirJump)
        {
            DoJump();
            lastJumpPressedTime = -999f;
        }
    }
    
    private void DoJump()
    {
        jumpsUsed++;
        float worldG = Physics2D.gravity.y * rb.gravityScale;
        float gMag = Mathf.Abs(worldG);
        float v = Mathf.Sqrt(2f * gMag * Mathf.Max(0.01f, jumpHeight));
        float jumpVelY = (worldG < 0) ? v : -v;

        Vector2 vel = rb.linearVelocity;
        vel.y = jumpVelY;
        rb.linearVelocity = vel;
    }

    private void ApplyVariableJumpCut()
    {
        if (!Input.GetKeyUp(KeyCode.Space)) return;

        float worldG = Physics2D.gravity.y * rb.gravityScale;
        bool movingAgainstGravity = (worldG < 0 && rb.linearVelocity.y > 0f) || (worldG > 0 && rb.linearVelocity.y < 0f);
        if (movingAgainstGravity)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * (1f - Mathf.Clamp01(lowJumpCut)));
        }
    }
    
    private void OnGravityChanged(float newGravityScale)
    {
        if (this == null || rb == null) return;
        rb.gravityScale = newGravityScale;
        if (sprite)
        {
            Vector3 sc = transform.localScale;
            sc.y = Mathf.Abs(sc.y) * (rb.gravityScale < 0f ? -1f : 1f);
            transform.localScale = sc;
        }
    }

    private void HandleRockPlace()
    {
        if (!rockPrefab) return;
        if(Time.timeScale == 0) return;
        if (!Input.GetKeyDown(KeyCode.R)) return;
        
        Vector3 forward = (sprite && sprite.flipX) ? Vector3.left : Vector3.right;
        Vector3 spawnPos = rockSpawnPoint ? rockSpawnPoint.position : (transform.position + forward * placeOffset);
        GameObject rock = Instantiate(rockPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D rrb = rock.GetComponent<Rigidbody2D>();
        if (rrb)
        {
            rrb.linearVelocity = Vector2.zero;
            rrb.gravityScale = rb.gravityScale;
        }
    }

    private void InitKeyUIOriginals()
    {
        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null) continue;
            if (!e.initialized)
            {
                e.originalColor = e.graphic.color;
                e.originalScale = e.graphic.rectTransform.localScale;
                e.activePresses = 0;
                e.initialized = true;
            }
        }
    }

    private void HandleKeyUIHighlights()
    {
        // Track pressed keys
        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null || e.keys == null) continue;
            if (!e.initialized)
            {
                e.originalColor = e.graphic.color;
                e.originalScale = e.graphic.rectTransform.localScale;
                e.activePresses = 0;
                e.initialized = true;
            }

            bool isE = false;
            foreach (var k in e.keys)
            {
                if (k == KeyCode.E) { isE = true; break; }
            }

            // Skip shield highlight if not ready
            if (isE && shield && (shield.IsActive || shield.IsOnCooldown))
            {
                e.activePresses = 0;
                continue;
            }

            foreach (KeyCode kc in e.keys)
            {
                if (Input.GetKeyDown(kc)) e.activePresses++;
                if (Input.GetKeyUp(kc)) e.activePresses = Mathf.Max(0, e.activePresses - 1);
            }
        }

        // Apply visuals
        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null) continue;

            bool pressed = e.activePresses > 0;
            Color targetColor =
                pressed
                    ? ((e.pressColor.a > 0f) ? e.pressColor : defaultPressColor)
                    : e.originalColor;

            float scaleMul =
                pressed
                    ? ((e.pressScale > 0f) ? e.pressScale : defaultPressScale)
                    : 1f;

            Vector3 targetScale = e.originalScale * scaleMul;

            if (pressed)
            {
                e.graphic.color = targetColor;
                e.graphic.rectTransform.localScale = targetScale;
            }
            else
            {
                e.graphic.color = Color.Lerp(
                    e.graphic.color,
                    targetColor,
                    Time.unscaledDeltaTime * releaseLerpSpeed
                );
                e.graphic.rectTransform.localScale = Vector3.Lerp(
                    e.graphic.rectTransform.localScale,
                    targetScale,
                    Time.unscaledDeltaTime * releaseLerpSpeed
                );
            }
        }

        if (shield && eCooldownFill)
        {
            float fill = 0f;
            if (shield.IsActive)
                fill = shield.ActiveRemaining01;
            else if (shield.IsOnCooldown)
                fill = shield.CooldownRemaining01;

            eCooldownFill.fillAmount = fill;
            eCooldownFill.enabled = fill > 0.001f;
            eCooldownFill.raycastTarget = false;
        }

        // Optionally disable the E button
        if (eButton && shield)
            eButton.interactable = (!shield.IsActive && !shield.IsOnCooldown);
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint == null) return;

        Vector2 foot = GetFootPosition();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, foot);
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(foot, groundCheckRadius);
    }

    private void OnGUI()
    {
        if (!showRuntimeDebug) return;
        GUILayout.BeginVertical("box");
        GUILayout.Label($"Grounded: {isGrounded}");
        GUILayout.Label($"Jumps: {jumpsUsed}/{maxJumps}");
        GUILayout.Label($"Velocity: {rb.linearVelocity}");
        GUILayout.Label($"GravityScale: {rb.gravityScale} | WorldG: {(Physics2D.gravity.y * rb.gravityScale):F2}");
        GUILayout.EndVertical();
    }
}

/*using System;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMoveController : MonoBehaviour
{
    [SerializeField] private float moveSpeed = 8f;
    [SerializeField] private float jumpHeight = 3.2f;
    [SerializeField] private float jumpBufferTime = 0.12f;
    [Range(0f, 1f)] [SerializeField] private float lowJumpCut = 0.5f;
    [Min(1)] [SerializeField] private int maxJumps = 2;
    [SerializeField] private LayerMask groundMask;
    [SerializeField] private float groundCheckRadius = 0.28f;
    private readonly Collider2D[] groundHits = new Collider2D[8];
    private ContactFilter2D groundCheckFilter;

    
    [SerializeField] private bool includeTriggerAsGround = false;

    [SerializeField] private SpriteRenderer sprite;
    [SerializeField] private GameObject playerModel;
    [SerializeField] private GameObject topDownModel;
    [SerializeField] private GameObject rockPrefab;
    [SerializeField] private Transform rockSpawnPoint;
    [SerializeField] private float placeOffset = 0.6f;
    [SerializeField] private bool showRuntimeDebug = true;
    [SerializeField] private bool drawProbeDebug = true;
    [SerializeField] private bool enableKeyHighlights = true;
    [SerializeField] private Color defaultPressColor = new Color(1f, 0.92f, 0.25f, 1f);
    [SerializeField] private float defaultPressScale = 1.08f;
    [SerializeField, Min(0f)] private float releaseLerpSpeed = 20f;
    [SerializeField] private List<KeyUI> keyUIMap = new List<KeyUI>();

    private Rigidbody2D rb;
    private float inputX;
    private float inputY;
    private float lastJumpPressedTime = -999f;
    private bool isGrounded;
    private int jumpsUsed = 0;
    [SerializeField] private float flip = 180f;
    [SerializeField] private Transform groundCheckPoint;

    private bool isInTopDownMode = false;
    private PlayerHealth playerHealth;
    
    // Track if player is inside a hole
    public bool isInHole = false;
    private int holeTriggerCount = 0;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        if (!sprite) sprite = GetComponentInChildren<SpriteRenderer>();
        
        // Try to get PlayerHealth component
        playerHealth = GetComponent<PlayerHealth>();
        if (playerHealth == null)
        {
            // If no PlayerHealth component, try to find it in parent or children
            playerHealth = GetComponentInParent<PlayerHealth>();
            if (playerHealth == null) playerHealth = GetComponentInChildren<PlayerHealth>();
        }
        
        InitKeyUIOriginals();
        
        groundCheckFilter = new ContactFilter2D();
        groundCheckFilter.SetLayerMask(groundMask);
        groundCheckFilter.useTriggers = includeTriggerAsGround;

		topDownModel.SetActive(false);
    }

    private void LoadSavePoint()
    {
        if (!PlayerPrefs.HasKey("PlayerPosX")) return;
        var savedG = PlayerPrefs.GetFloat("PlayerGravity");
        var savedX = PlayerPrefs.GetFloat("PlayerPosX");
        var savedY = PlayerPrefs.GetFloat("PlayerPosY");

        transform.position = new Vector2(savedX, savedY);
        
        if (GravityManager.Instance)
        {
            GravityManager.Instance.InitializeGravity(savedG);
        }
            
        Debug.Log("Start!");
    }

    private void Start()
    {
        GravityManager.OnGravityChanged += OnGravityChanged;
        GravityManager.OnTopDownModeChanged += OnTopDownModeChanged;
    
        // Subscribe to the static death event from PlayerHealth
        PlayerHealth.OnPlayerDeathEvent += OnPlayerDeath;
    
        LoadSavePoint();
    }

    private void OnDestroy()
    {
        GravityManager.OnGravityChanged -= OnGravityChanged;
        GravityManager.OnTopDownModeChanged -= OnTopDownModeChanged;
    
        // Unsubscribe from death event
        PlayerHealth.OnPlayerDeathEvent -= OnPlayerDeath;
    }

    private void OnPlayerDeath()
    {
        // Force exit top-down mode when player dies
        if (GravityManager.Instance && GravityManager.Instance.IsTopDownMode)
        {
            GravityManager.Instance.ForceExitTopDownMode();
        }
    
        // Reset player state
        isInTopDownMode = false;
        jumpsUsed = 0;
        isInHole = false;
        holeTriggerCount = 0;
    
        // Ensure gravity is properly set
        if (rb != null)
        {
            rb.gravityScale = GravityManager.Instance.IsGravityReversed ? 
                GravityManager.Instance.reversedGravityScale : 
                GravityManager.Instance.normalGravityScale;
        }
    }

    private void OnTopDownModeChanged(bool topDownEnabled)
    {
        // Prevent switching to top-down mode if player is in a hole
        if (topDownEnabled && isInHole)
        {
            Debug.Log("Cannot switch to top-down mode while inside a hole!");
            return;
        }
        
		playerModel.SetActive(!topDownEnabled);
		topDownModel.SetActive(topDownEnabled);
        isInTopDownMode = topDownEnabled;
        
        if (topDownEnabled)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, 0f);
            rb.gravityScale = 0f;
        }
        else
        {
            if (GravityManager.Instance)
            {
                float gravityScale = GravityManager.Instance.IsGravityReversed ? 
                    GravityManager.Instance.reversedGravityScale : 
                    GravityManager.Instance.normalGravityScale;
                rb.gravityScale = gravityScale;
            }
        }
    }

    private void Update()
    {
        ReadInput();
        HandleFacing();
        HandleRockPlace();
        if (enableKeyHighlights)
            HandleKeyUIHighlights();
    }

    private void FixedUpdate()
    {
        if (GravityManager.Instance && !isInTopDownMode)
        {
            GravityManager.Instance.SetCanToggleGravity(isGrounded);
        }
        
        if (isInTopDownMode)
        {
            ApplyTopDownMovement();
        }
        else
        {
            ApplyHorizontalMovement();
            TryConsumeJump();
            ApplyVariableJumpCut();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Hole"))
        {
            holeTriggerCount++;
            isInHole = true;
            
            if (isInTopDownMode)
            {
                DieFromFallingInHole();
            }
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Hole"))
        {
            holeTriggerCount--;
            
            // Only set isInHole to false when completely out of all hole triggers
            if (holeTriggerCount <= 0)
            {
                holeTriggerCount = 0;
                isInHole = false;
                Debug.Log("Player exited hole");
            }
        }
    }

    // Handle death when falling in a hole in top-down mode
    private void DieFromFallingInHole()
    {
        Debug.Log("Player fell in a hole in top-down mode! Dying...");
        
        if (playerHealth != null)
        {
            playerHealth.Die();
        }
        else
        {
            // Fallback if no PlayerHealth component
            UnityEngine.SceneManagement.SceneManager.LoadScene(
                UnityEngine.SceneManagement.SceneManager.GetActiveScene().name);
        }
    }

    private void ReadInput()
    {
        float left = (Input.GetKey(KeyCode.A) || Input.GetKey(KeyCode.LeftArrow)) ? -1f : 0f;
        float right = (Input.GetKey(KeyCode.D) || Input.GetKey(KeyCode.RightArrow)) ? 1f : 0f;
        inputX = left + right;

        float up = (Input.GetKey(KeyCode.W) || Input.GetKey(KeyCode.UpArrow)) ? 1f : 0f;
        float down = (Input.GetKey(KeyCode.S) || Input.GetKey(KeyCode.DownArrow)) ? -1f : 0f;
        inputY = up + down;

        if (Input.GetKeyDown(KeyCode.Space) && !isInTopDownMode)
            lastJumpPressedTime = Time.time;
    }

    private void ApplyHorizontalMovement()
    {
        Vector2 v = rb.linearVelocity;
        v.x = inputX * moveSpeed;
        rb.linearVelocity = v;
    }

    private void ApplyTopDownMovement()
    {
        Vector2 movement = new Vector2(inputX, inputY).normalized * moveSpeed;
        rb.linearVelocity = movement;
    }

    private void HandleFacing()
    {
        if (!sprite) return;
    
        if (inputX < 0f) transform.rotation = Quaternion.Euler(0f, flip, 0f);
        else if (inputX > 0f) transform.rotation = Quaternion.Euler(0f, 0f, 0f);
		if (isInTopDownMode) {
			if (inputY < 0f) transform.rotation = Quaternion.Euler(0f, 0f,-flip/2);
        	else if (inputY > 0f) transform.rotation = Quaternion.Euler(0f, 0f, flip/2);
		}
    }

    private Vector2 GetFootPosition()
    {
        if (groundCheckPoint) return groundCheckPoint.position;
        
        Debug.LogWarning("GroundCheckPoint가 할당되지 않았습니다!");
        return transform.position;
    }
    
    private bool IsGroundedImmediately()
    {
        if (isInTopDownMode) return false;
        
        var footPos = GetFootPosition();
        var count = Physics2D.OverlapCircle(footPos, groundCheckRadius, groundCheckFilter, groundHits);

        for (var i = 0; i < count; i++)
        {
            var c = groundHits[i];
            if (c.attachedRigidbody == rb) continue;
        
            return true;
        }
        return false;
    }

    public void SetGrounded(bool grounded)
    {
        if (!isGrounded && grounded)
        {
            jumpsUsed = 0;
        }
        isGrounded = grounded;
    }

    private void TryConsumeJump()
    {
        if (isInTopDownMode) return;
        
        bool withinBuffer = (Time.time - lastJumpPressedTime) <= jumpBufferTime;
        if (!withinBuffer) return;

        bool canGroundJump = (isGrounded || IsGroundedImmediately()) && jumpsUsed == 0;
        bool canAirJump = !isGrounded && jumpsUsed < maxJumps;

        if (canGroundJump || canAirJump)
        {
            DoJump();
            lastJumpPressedTime = -999f;
        }
    }
    
    private void DoJump()
    {
        jumpsUsed++;
        float worldG = Physics2D.gravity.y * rb.gravityScale;
        float gMag = Mathf.Abs(worldG);
        float v = Mathf.Sqrt(2f * gMag * Mathf.Max(0.01f, jumpHeight));
        float jumpVelY = (worldG < 0) ? v : -v;

        Vector2 vel = rb.linearVelocity;
        vel.y = jumpVelY;
        rb.linearVelocity = vel;
    }

    private void ApplyVariableJumpCut()
    {
        if (isInTopDownMode) return;
        
        if (!Input.GetKeyUp(KeyCode.Space)) return;

        float worldG = Physics2D.gravity.y * rb.gravityScale;
        bool movingAgainstGravity = (worldG < 0 && rb.linearVelocity.y > 0f) || (worldG > 0 && rb.linearVelocity.y < 0f);
        if (movingAgainstGravity)
        {
            rb.linearVelocity = new Vector2(rb.linearVelocity.x, rb.linearVelocity.y * (1f - Mathf.Clamp01(lowJumpCut)));
        }
    }
    
    private void OnGravityChanged(float newGravityScale)
    {
        if (this == null || rb == null || isInTopDownMode) return;
        
        rb.gravityScale = newGravityScale;
        if (sprite)
        {
            Vector3 sc = transform.localScale;
            sc.y = Mathf.Abs(sc.y) * (rb.gravityScale < 0f ? -1f : 1f);
            transform.localScale = sc;
        }
    }

    private void HandleRockPlace()
    {
        if (!rockPrefab) return;
        if(Time.timeScale == 0) return;
        if (!Input.GetKeyDown(KeyCode.R)) return;
        
        Vector3 forward = (sprite && sprite.flipX) ? Vector3.left : Vector3.right;
        Vector3 spawnPos = rockSpawnPoint ? rockSpawnPoint.position : (transform.position + forward * placeOffset);
        GameObject rock = Instantiate(rockPrefab, spawnPos, Quaternion.identity);

        Rigidbody2D rrb = rock.GetComponent<Rigidbody2D>();
        if (rrb)
        {
            rrb.linearVelocity = Vector2.zero;
            rrb.gravityScale = isInTopDownMode ? 0f : rb.gravityScale;
        }
    }

    private void InitKeyUIOriginals()
    {
        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null) continue;
            if (!e.initialized)
            {
                e.originalColor = e.graphic.color;
                e.originalScale = e.graphic.rectTransform.localScale;
                e.activePresses = 0;
                e.initialized = true;
            }
        }
    }

    private void HandleKeyUIHighlights()
    {
        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null || e.keys == null) continue;
            if (!e.initialized)
            {
                e.originalColor = e.graphic.color;
                e.originalScale = e.graphic.rectTransform.localScale;
                e.activePresses = 0;
                e.initialized = true;
            }
            foreach (KeyCode kc in e.keys)
            {
                if (Input.GetKeyDown(kc)) e.activePresses++;
                if (Input.GetKeyUp(kc)) e.activePresses = Mathf.Max(0, e.activePresses - 1);
            }
        }

        foreach (var e in keyUIMap)
        {
            if (e == null || e.graphic == null) continue;

            bool pressed = e.activePresses > 0;
            Color targetColor = pressed ? ((e.pressColor.a > 0f) ? e.pressColor : defaultPressColor) : e.originalColor;
            float scaleMul = pressed ? ((e.pressScale > 0f) ? e.pressScale : defaultPressScale) : 1f;
            Vector3 targetScale = e.originalScale * scaleMul;

            if (pressed)
            {
                e.graphic.color = targetColor;
                e.graphic.rectTransform.localScale = targetScale;
            }
            else
            {
                e.graphic.color = Color.Lerp(e.graphic.color, targetColor, Time.unscaledDeltaTime * releaseLerpSpeed);
                e.graphic.rectTransform.localScale = Vector3.Lerp(e.graphic.rectTransform.localScale, targetScale, Time.unscaledDeltaTime * releaseLerpSpeed);
            }
        }
    }

    private void OnDrawGizmosSelected()
    {
        if (groundCheckPoint == null || isInTopDownMode) return;

        Vector2 foot = GetFootPosition();
        Gizmos.color = Color.yellow;
        Gizmos.DrawLine(transform.position, foot);
        Gizmos.color = new Color(1f, 0.5f, 0f, 0.4f);
        Gizmos.DrawWireSphere(foot, groundCheckRadius);
    }

    private void OnGUI()
    {
        if (!showRuntimeDebug) return;
        GUILayout.BeginVertical("box");
        GUILayout.Label($"Grounded: {isGrounded}");
        GUILayout.Label($"Jumps: {jumpsUsed}/{maxJumps}");
        GUILayout.Label($"Velocity: {rb.linearVelocity}");
        GUILayout.Label($"GravityScale: {rb.gravityScale} | WorldG: {(Physics2D.gravity.y * rb.gravityScale):F2}");
        GUILayout.Label($"Top-Down Mode: {isInTopDownMode}");
        GUILayout.Label($"In Hole: {isInHole} (Triggers: {holeTriggerCount})");
        GUILayout.EndVertical();
    }
}*/