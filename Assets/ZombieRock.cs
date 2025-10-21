using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ZombieRock : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 2.5f;        // ✅ Increased from 2.0f
    public float maxSpeed = 3.5f;         // ✅ Increased from 2.5f
    public float accelPerStep = 10.0f;    // ✅ Increased from 6.0f

    [Header("Probe")]
    public LayerMask groundMask;
    public float probeRadius = 0.5f;
    public float probeDistance = 2.5f;
    public float stickDist = 0.05f;       // ✅ Increased from 0.02f (less aggressive sticking)
    public float snapK = 25f;             // ✅ Reduced from 40f (weaker spring)
    public float snapD = 5f;              // ✅ Reduced from 8f (less damping)

    [Header("Flying Mode")]
    public bool canFly = true;
    public float flySpeed = 4.0f;         // ✅ Increased from 3.5f
    public float flyAccel = 15.0f;        // ✅ Increased from 12.0f
    public float stuckTimeBeforeFly = 1.0f;  // ✅ Reduced from 1.5f (fly sooner)
    public float minFlyTime = 1.5f;       // ✅ Reduced from 2.0f
    public float maxFlyTime = 4.0f;       // ✅ Reduced from 5.0f
    public float groundDetectDistToLand = 1.2f;  // ✅ Increased from 1.0f
    public float playerDistanceToFly = 6.0f;     // ✅ Reduced from 8.0f (fly more often)

    [Header("Climb")]
    public float climbNeedHeight = 0.2f;
    public float climbMinProj = 0.15f;
    public float climbBoost = 1.8f;       // ✅ Increased from 1.3f (climb faster)

    [Header("Damage")]
    public int damage = 15;
    public float damageCooldown = 0f;
    public LayerMask playerMask = 0;
    public float hitProbeRadius = 0.28f;

    [Header("Debug")]
    public bool showDebugRays = false;

    enum ChaseMode { Ground, Flying }
    ChaseMode currentMode = ChaseMode.Ground;

    Rigidbody2D rb;
    Transform player;
    Vector2 lastN = Vector2.up;
    float lastHitTime = -999f;

    Vector2 lastPosition;
    float stuckTimer = 0f;
    float lastDistToPlayer = float.MaxValue;

    float flyTimer = 0f;
    float flyDuration = 0f;

    static readonly Vector2[] dirs = new Vector2[]
    {
        new Vector2(0,-1), new Vector2(0,1), new Vector2(-1,0), new Vector2(1,0),
        new Vector2(-0.7071f,-0.7071f), new Vector2(0.7071f,-0.7071f),
        new Vector2(-0.7071f,0.7071f), new Vector2(0.7071f,0.7071f)
    };
    readonly Collider2D[] hitBuf = new Collider2D[4];

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;
        
        rb.gravityScale = 0;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        rb.sleepMode = RigidbodySleepMode2D.NeverSleep;
        
        // ✅ Reduce drag so they don't slow down
        rb.linearDamping = 0f;
        rb.angularDamping = 0.1f;
        
        if (playerMask.value == 0) playerMask = LayerMask.GetMask("Player");
        
        Vector2 gravityDir = Physics2D.gravity.sqrMagnitude > 0.001f 
            ? Physics2D.gravity.normalized 
            : Vector2.down;
        lastN = -gravityDir;
        lastPosition = transform.position;
        
        EnsureTriggerForDamage();
    }

    void FixedUpdate()
    {
        Vector2 gravityDir = Physics2D.gravity.sqrMagnitude > 0.001f 
            ? Physics2D.gravity.normalized 
            : Vector2.down;
        Vector2 upDir = -gravityDir;

        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform; else return;
        }

        if (damageCooldown <= 0f)
        {
            int n = Physics2D.OverlapCircleNonAlloc(rb.worldCenterOfMass, hitProbeRadius, hitBuf, playerMask);
            if (n > 0 && TryHitPlayer(hitBuf[0])) return;
        }

        Vector2 origin = rb.worldCenterOfMass;
        Vector2 toP = (Vector2)player.position - (Vector2)transform.position;
        float distToPlayer = toP.magnitude;
        Vector2 toPDir = toP.sqrMagnitude > 0.0001f ? toP.normalized : Vector2.zero;

        // ✅ Better stuck detection - check both position and velocity
        float moved = Vector2.Distance(lastPosition, transform.position);
        float speed = rb.linearVelocity.magnitude;
        bool isStuck = (moved < 0.1f || speed < 0.5f) && distToPlayer > 1.5f;
        
        if (isStuck && currentMode == ChaseMode.Ground)
        {
            stuckTimer += Time.fixedDeltaTime;
        }
        else if (!isStuck)
        {
            stuckTimer = Mathf.Max(0f, stuckTimer - Time.fixedDeltaTime * 2f);  // ✅ Decay stuck timer
        }

        lastPosition = transform.position;
        lastDistToPlayer = distToPlayer;

        if (currentMode == ChaseMode.Ground)
        {
            bool shouldFly = canFly && (stuckTimer > stuckTimeBeforeFly || distToPlayer > playerDistanceToFly);
            
            if (shouldFly)
            {
                EnterFlyingMode();
            }
        }
        else if (currentMode == ChaseMode.Flying)
        {
            flyTimer += Time.fixedDeltaTime;
            
            bool closeToGround = CheckGroundBelow(origin, groundDetectDistToLand, gravityDir);
            bool flyTimeUp = flyTimer > flyDuration;
            bool closeToPlayer = distToPlayer < 2.5f;
            
            if ((closeToGround && flyTimer > minFlyTime) || flyTimeUp || closeToPlayer)
            {
                EnterGroundMode(upDir);
            }
        }

        if (currentMode == ChaseMode.Flying)
        {
            UpdateFlyingMovement(toPDir, distToPlayer);
        }
        else
        {
            UpdateGroundMovement(origin, toP, toPDir, distToPlayer, gravityDir, upDir);
        }

        if (showDebugRays)
        {
            Color modeColor = currentMode == ChaseMode.Flying ? Color.cyan : Color.green;
            Debug.DrawRay(transform.position, Vector3.up * 0.5f, modeColor);
            
            // Show velocity
            Debug.DrawRay(transform.position, rb.linearVelocity * 0.5f, Color.yellow);
        }
    }

    void EnterFlyingMode()
    {
        currentMode = ChaseMode.Flying;
        flyTimer = 0f;
        flyDuration = Random.Range(minFlyTime, maxFlyTime);
        stuckTimer = 0f;
        rb.gravityScale = 0f;
        
        // ✅ Give initial upward boost when entering fly mode
        Vector2 gravityDir = Physics2D.gravity.normalized;
        rb.linearVelocity += -gravityDir * 2f;
        
        if (showDebugRays)
        {
            Debug.Log($"Zombie entering FLYING mode (was stuck: {stuckTimer > 0})");
        }
    }

    void EnterGroundMode(Vector2 upDir)
    {
        currentMode = ChaseMode.Ground;
        flyTimer = 0f;
        lastN = upDir;
        
        if (showDebugRays)
        {
            Debug.Log("Zombie entering GROUND mode");
        }
    }

    bool CheckGroundBelow(Vector2 origin, float checkDist, Vector2 gravityDir)
    {
        RaycastHit2D hit = Physics2D.CircleCast(origin, probeRadius, gravityDir, checkDist, groundMask);
        return hit.collider != null;
    }

    void UpdateFlyingMovement(Vector2 toPDir, float distToPlayer)
    {
        Vector2 targetVel = toPDir * flySpeed;
        Vector2 newVel = Vector2.MoveTowards(rb.linearVelocity, targetVel, flyAccel * Time.fixedDeltaTime);
        rb.linearVelocity = Vector2.ClampMagnitude(newVel, flySpeed);

        if (showDebugRays)
        {
            Debug.DrawRay(transform.position, toPDir * 3f, Color.cyan);
        }
    }

    void UpdateGroundMovement(Vector2 origin, Vector2 toP, Vector2 toPDir, float distToPlayer, Vector2 gravityDir, Vector2 upDir)
    {
        RaycastHit2D best = new RaycastHit2D();
        float bestDist = float.PositiveInfinity;
        
        for (int i = 0; i < dirs.Length; i++)
        {
            var h = Physics2D.CircleCast(origin, probeRadius, dirs[i], probeDistance, groundMask);
            if (h && h.distance < bestDist) 
            { 
                best = h; 
                bestDist = h.distance; 
            }
        }

        if (!best)
        {
            Vector2 toPFlat = (toPDir + gravityDir * 0.6f).normalized;
            best = Physics2D.CircleCast(origin, probeRadius, toPFlat, probeDistance, groundMask);
        }

        if (best)
        {
            Vector2 n = best.normal.normalized;
            
            if (Vector2.Dot(lastN, n) > -0.5f)
            {
                lastN = Vector2.Lerp(lastN, n, 0.5f).normalized;
            }
            else
            {
                lastN = n;
            }
            
            Vector2 t = new Vector2(-lastN.y, lastN.x).normalized;
            float proj = Vector2.Dot(toPDir, t);
            float along = proj * maxSpeed;

            bool isWall = Mathf.Abs(Vector2.Dot(lastN, gravityDir)) < 0.3f;
            float heightDiff = Vector2.Dot((Vector2)player.position - (Vector2)transform.position, upDir);
            bool needClimb = heightDiff > climbNeedHeight;
            
            if (isWall && needClimb && Mathf.Abs(proj) < climbMinProj)
            {
                float upSign = Mathf.Sign(Vector2.Dot(t, upDir));
                along = Mathf.Max(climbBoost * maxSpeed, Mathf.Abs(along)) * (upSign == 0 ? 1f : upSign);
            }

            // ✅ Weaker ground sticking
            float vn = Vector2.Dot(rb.linearVelocity, lastN);
            float err = stickDist - best.distance;
            float normalTerm = Mathf.Clamp(snapK * err - snapD * vn, -3f, 3f);  // ✅ Increased clamp range

            Vector2 vGround = t * along + lastN * normalTerm;
            Vector2 target = Vector2.MoveTowards(rb.linearVelocity, vGround, accelPerStep * Time.fixedDeltaTime);
            
            // ✅ Don't clamp as aggressively
            rb.linearVelocity = Vector2.ClampMagnitude(target, Mathf.Max(maxSpeed * 1.2f, 0.01f));

            if (showDebugRays)
            {
                Debug.DrawRay(transform.position, lastN * 1.5f, Color.green);
                Debug.DrawRay(transform.position, t * along * 0.5f, Color.blue);
            }
        }
        else
        {
            float targetX = toPDir.x * moveSpeed * 0.8f;
            Vector2 fallVel = gravityDir * 4.0f;  // ✅ Increased fall speed
            
            Vector2 targetVel = new Vector2(targetX, 0) + fallVel;
            Vector2 newVel = Vector2.MoveTowards(rb.linearVelocity, targetVel, accelPerStep * Time.fixedDeltaTime);
            rb.linearVelocity = Vector2.ClampMagnitude(newVel, maxSpeed * 1.5f);  // ✅ Allow higher speeds in air
            
            lastN = upDir;
        }
    }

    void OnCollisionEnter2D(Collision2D c) 
    { 
        if (c.collider.CompareTag("Spike"))
        {
            Destroy(gameObject);
            return;
        }
        TryHitPlayer(c.collider); 
    }
    
    void OnCollisionStay2D(Collision2D c)  
    { 
        if (c.collider.CompareTag("Spike"))
        {
            Destroy(gameObject);
            return;
        }
        TryHitPlayer(c.collider); 
    }
    
    void OnTriggerEnter2D(Collider2D o)    
    { 
        if (o.CompareTag("Spike"))
        {
            Destroy(gameObject);
            return;
        }
        TryHitPlayer(o); 
    }
    
    void OnTriggerStay2D(Collider2D o)     
    { 
        if (o.CompareTag("Spike"))
        {
            Destroy(gameObject);
            return;
        }
        TryHitPlayer(o); 
    }

    bool TryHitPlayer(Component hit)
    {
        if (!hit) return false;
        if (Time.time - lastHitTime < damageCooldown) return false;

        PlayerHealth hp = hit.GetComponent<PlayerHealth>();
        if (!hp) hp = hit.GetComponentInParent<PlayerHealth>();
        if (!hp) hp = hit.GetComponentInChildren<PlayerHealth>();
        if (!hp) return false;

        hp.TakeDamage(damage);
        lastHitTime = Time.time;
        Destroy(gameObject);
        return true;
    }

    void EnsureTriggerForDamage()
    {
        float mainRadius = 0.2f;
        var mainCircle = GetComponent<CircleCollider2D>();
        if (mainCircle && !mainCircle.isTrigger) 
            mainRadius = Mathf.Max(mainRadius, mainCircle.radius);

        CircleCollider2D trig = null;
        foreach (var c in GetComponents<Collider2D>())
            if (c is CircleCollider2D cc && cc.isTrigger) 
            { 
                trig = cc; 
                break; 
            }
            
        if (!trig) 
        { 
            trig = gameObject.AddComponent<CircleCollider2D>(); 
            trig.isTrigger = true; 
        }

        float margin = 0.03f;
        trig.radius = Mathf.Max(trig.radius, Mathf.Max(hitProbeRadius, mainRadius + margin));
        trig.offset = Vector2.zero;
    }
}
