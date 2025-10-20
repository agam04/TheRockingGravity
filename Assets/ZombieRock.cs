using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ZombieRock : MonoBehaviour
{
    [Header("Move")]
    public float moveSpeed = 3.5f;
    public float maxSpeed = 4.0f;
    public float accelPerStep = 6.0f;
    public float maxDeltaSpeedPerStep = 4.0f;

    [Header("Probe")]
    public LayerMask groundMask;
    public float probeRadius = 0.5f;
    public float probeDistance = 1.1f;
    public float stickDist = 0.02f;
    public float snapK = 40f;
    public float snapD = 8f;

    [Header("Climb")]
    public float climbNeedHeight = 0.2f;
    public float climbMinProj = 0.15f;
    public float climbBoost = 1.3f;

    [Header("Air")]
    public float fallBias = 0.6f;
    public float airFallSpeed = 3.0f;
    public float airAccel = 10.0f;

    [Header("Damage")]
    public int damage = 15;
    public float damageCooldown = 0f;     // 设为0 = 立即命中
    public LayerMask playerMask = 0;
    public float hitProbeRadius = 0.28f;

    Rigidbody2D rb;
    Transform player;
    Vector2 lastN = Vector2.up;
    float lastHitTime = -999f;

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
        if (playerMask.value == 0) playerMask = LayerMask.GetMask("Player");
        EnsureTriggerForDamage();
    }

    void FixedUpdate()
    {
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
        Vector2 toPDir = toP.sqrMagnitude > 0.0001f ? toP.normalized : Vector2.zero;

        RaycastHit2D best = new RaycastHit2D();
        float bestDist = float.PositiveInfinity;
        for (int i = 0; i < dirs.Length; i++)
        {
            var h = Physics2D.CircleCast(origin, probeRadius, dirs[i], probeDistance, groundMask);
            if (h && h.distance < bestDist) { best = h; bestDist = h.distance; }
        }
        if (!best)
        {
            Vector2 toPFlat = new Vector2(toPDir.x, -fallBias).normalized;
            best = Physics2D.CircleCast(origin, probeRadius, toPFlat, probeDistance, groundMask);
        }

        if (best && best.normal.y > 0.6f && player.position.y > transform.position.y + climbNeedHeight)
        {
            float sideDist = Mathf.Max(0.6f * probeRadius, 0.18f);
            float sideRad  = probeRadius * 0.9f;
            var hL = Physics2D.CircleCast(origin, sideRad, Vector2.left,  sideDist, groundMask);
            var hR = Physics2D.CircleCast(origin, sideRad, Vector2.right, sideDist, groundMask);
            if (hL && (!hR || hL.distance < hR.distance)) best = hL;
            else if (hR) best = hR;
        }

        if (best)
        {
            Vector2 n = best.normal.normalized;
            lastN = Vector2.Lerp(lastN, n, 0.5f).normalized;
            Vector2 t = new Vector2(-lastN.y, lastN.x).normalized;

            float proj = Vector2.Dot(toPDir, t);
            float along = proj * maxSpeed;

            bool onWall = Mathf.Abs(Vector2.Dot(lastN, Vector2.right)) > 0.6f;
            bool needClimb = player.position.y > transform.position.y + climbNeedHeight;
            if (onWall && needClimb && Mathf.Abs(proj) < climbMinProj)
            {
                float upSign = Mathf.Sign(Vector2.Dot(t, Vector2.up));
                along = Mathf.Max(climbBoost, Mathf.Abs(along)) * (upSign == 0 ? 1f : upSign);
            }

            float vn = Vector2.Dot(rb.linearVelocity, lastN);
            float err = stickDist - best.distance;
            float normalTerm = Mathf.Clamp(snapK * err - snapD * vn, -2f, 2f);

            Vector2 vGround = t * along + lastN * normalTerm;

            Vector2 target = Vector2.MoveTowards(rb.linearVelocity, vGround, accelPerStep * Time.fixedDeltaTime);
            rb.linearVelocity = Vector2.ClampMagnitude(target, Mathf.Max(maxSpeed, 0.01f));
        }
        else
        {
            float targetX = toPDir.x * moveSpeed * 0.8f;
            float targetY = -airFallSpeed;
            float newVX = Mathf.MoveTowards(rb.linearVelocity.x, targetX, accelPerStep * Time.fixedDeltaTime);
            float newVY = Mathf.MoveTowards(rb.linearVelocity.y, targetY, airAccel * Time.fixedDeltaTime);
            rb.linearVelocity = new Vector2(newVX, Mathf.Clamp(newVY, -maxSpeed, maxSpeed));
            lastN = Vector2.up;
        }
    }

    void OnCollisionEnter2D(Collision2D c) { TryHitPlayer(c.collider); }
    void OnCollisionStay2D(Collision2D c)  { TryHitPlayer(c.collider); }
    void OnTriggerEnter2D(Collider2D o)    { TryHitPlayer(o); }
    void OnTriggerStay2D(Collider2D o)     { TryHitPlayer(o); }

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
        if (mainCircle && !mainCircle.isTrigger) mainRadius = Mathf.Max(mainRadius, mainCircle.radius);

        CircleCollider2D trig = null;
        foreach (var c in GetComponents<Collider2D>())
            if (c is CircleCollider2D cc && cc.isTrigger) { trig = cc; break; }
        if (!trig) { trig = gameObject.AddComponent<CircleCollider2D>(); trig.isTrigger = true; }

        float margin = 0.03f;
        trig.radius = Mathf.Max(trig.radius, Mathf.Max(hitProbeRadius, mainRadius + margin));
        trig.offset = Vector2.zero;
    }
}
