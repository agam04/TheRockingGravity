using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class ZombieRock : MonoBehaviour
{
    [Header("Homing")]
    public float moveSpeed = 3.5f;
    public float maxSpeed = 4f;
    public float acceleration = 14f;
    public float spinSpeed = 360f;

    [Header("Ground")]
    public LayerMask groundMask;
    public float probeRadius = 0.475f;
    public float probeDistance = 0.9f;
    public float groundStickDistance = 0.02f;
    public float snapStrength = 60f;
    public float alignTorque = 12f;

    [Header("Damage")]
    public int damage = 15;
    public float damageCooldown = 0.4f;

    [Header("Force Limits")]
    public float maxNormalTerm = 2.0f;        // 限制吸附推力
    public float maxDeltaSpeedPerStep = 4.0f; // 限制每帧速度增量
    public float crowdSlowdown = 0.5f;        // 拥挤降速

    [Header("Unstick / Guidance")]
    [Tooltip("当切向投影很小时，注入引导速度")]
    public float guideStrength = 1.4f;
    public float guideProjThreshold = 0.15f;
    public float guideNormalDot = 0.35f;

    // ★ 新增：切向助推，专为“纯竖墙”绕角
    public float tangentBoost = 1.0f;

    // ★ 新增：角点脱离参数
    public float detachTime = 0.25f;          // 脱离持续时间
    public float detachProjTiny = 0.08f;      // 认为“几乎无切向需求”的更小阈值
    public float stuckSpeedEps = 0.05f;       // 视为几乎不动的速度
    public int   stuckFramesToDetach = 6;     // 连续多少帧“几乎不动”触发脱离
    private float detachTimer = 0f;
    private int   stuckCounter = 0;

    private Rigidbody2D rb;
    private Transform player;
    private float lastHitTime = -999f;
    private Vector2 lastNormal = Vector2.up;
    private bool touchingNonGround = false;

    private static readonly Vector2[] dirs = new Vector2[]
    {
        new Vector2(0, -1), new Vector2(0, 1), new Vector2(-1, 0), new Vector2(1, 0),
        new Vector2(-0.7071f, -0.7071f), new Vector2(0.7071f, -0.7071f),
        new Vector2(-0.7071f, 0.7071f),  new Vector2(0.7071f, 0.7071f)
    };

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        var p = GameObject.FindGameObjectWithTag("Player");
        if (p) player = p.transform;

        rb.gravityScale = 0f;
        rb.interpolation = RigidbodyInterpolation2D.Interpolate;

        EnsureTriggerForDamage();
    }

    void FixedUpdate()
    {
        if (!player)
        {
            var p = GameObject.FindGameObjectWithTag("Player");
            if (p) player = p.transform; else return;
        }

        if (detachTimer > 0f) detachTimer -= Time.fixedDeltaTime; // ★

        Vector2 origin = rb.worldCenterOfMass;

        RaycastHit2D best = new RaycastHit2D();
        float bestDist = float.PositiveInfinity;

        // 多方向地面/墙体探测
        for (int i = 0; i < dirs.Length; i++)
        {
            var h = Physics2D.CircleCast(origin, probeRadius, dirs[i], probeDistance, groundMask);
            if (h && h.distance < bestDist) { best = h; bestDist = h.distance; }
        }

        // 兜底：朝向玩家方向探测
        if (!best)
        {
            Vector2 toP = ((Vector2)player.position - (Vector2)transform.position).normalized;
            best = Physics2D.CircleCast(origin, probeRadius, toP, probeDistance, groundMask);
        }

        Vector2 toPlayer = (Vector2)player.position - (Vector2)transform.position;
        Vector2 toPDir = toPlayer.sqrMagnitude > 0.0001f ? toPlayer.normalized : Vector2.zero;

        // —— 脱离判定：贴角 & 切向几乎为零 & 玩家在法线外侧，或连续卡住 —— ★
        bool requestDetach = false;

        if (best)
        {
            Vector2 n = best.normal.normalized;
            Vector2 t = new Vector2(-n.y, n.x).normalized;
            float proj = Vector2.Dot(toPDir, t);
            float dotAgainstN = Vector2.Dot(toPDir, -n);

            bool huggingCorner   = best.distance < groundStickDistance * 0.6f;
            bool tangentialTiny  = Mathf.Abs(proj) < detachProjTiny;
            bool playerOutside   = dotAgainstN > 0.45f;   // 稍微严一点，避免误判

            if (huggingCorner && tangentialTiny && playerOutside)
                requestDetach = true;

            // 速度很小的持续卡住也触发
            if (rb.linearVelocity.sqrMagnitude < stuckSpeedEps * stuckSpeedEps) stuckCounter++;
            else stuckCounter = 0;
            if (stuckCounter >= stuckFramesToDetach) { requestDetach = true; stuckCounter = 0; }

            if (requestDetach) detachTimer = Mathf.Max(detachTimer, detachTime);

            // 已处于脱离期：直接走空中逻辑
            if (detachTimer > 0f)
            {
                Vector2 desiredVel_air = toPDir * moveSpeed;
                Vector2 nextVel_air = Vector2.MoveTowards(rb.linearVelocity, desiredVel_air, maxDeltaSpeedPerStep);
                rb.linearVelocity = Vector2.ClampMagnitude(nextVel_air, Mathf.Max(maxSpeed, 0.01f));
                transform.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
                touchingNonGround = false;
                return;
            }
        }

        if (best)
        {
            // 平滑法线
            Vector2 n = best.normal.normalized;
            lastNormal = Vector2.Lerp(lastNormal, n, 0.6f).normalized;

            // 切线方向
            Vector2 t = new Vector2(-lastNormal.y, lastNormal.x).normalized;

            // 与非地面接触时放慢
            float slow = touchingNonGround ? crowdSlowdown : 1f;

            // 切向目标速度
            float proj = Vector2.Dot(toPDir, t); // [-1,1]
            float desiredV = proj * maxSpeed;
            float vt = Vector2.Dot(rb.linearVelocity, t);
            float targetV = Mathf.MoveTowards(vt, desiredV, (acceleration * slow) * Time.fixedDeltaTime);

            // 法向 PD 吸附（限幅）
            float vn = Vector2.Dot(rb.linearVelocity, lastNormal);
            float k = snapStrength * slow;
            const float c = 8f;
            float err = groundStickDistance - best.distance;
            float normalTerm = Mathf.Clamp(k * err - c * vn, -maxNormalTerm, maxNormalTerm);

            Vector2 desiredVel = t * targetV + lastNormal * normalTerm;

            // ★ 在“切向小 & 玩家在外侧”时，既注入朝玩家引导，也给一点切向助推，帮它绕过纯竖墙
            if (Mathf.Abs(proj) < guideProjThreshold && Vector2.Dot(toPDir, -lastNormal) > guideNormalDot)
            {
                desiredVel += toPDir * guideStrength;

                float signAlongT = Mathf.Sign(Vector2.Dot(toPDir, t));
                desiredVel += t * (tangentBoost * signAlongT);
            }

            // 轻微解穿透
            float minClear = groundStickDistance * 0.5f;
            if (best.distance < minClear)
                rb.position += lastNormal * (minClear - best.distance);

            // 限加速 + 限速
            Vector2 nextVel = Vector2.MoveTowards(rb.linearVelocity, desiredVel, maxDeltaSpeedPerStep);
            rb.linearVelocity = Vector2.ClampMagnitude(nextVel, Mathf.Max(maxSpeed, 0.01f));

            // 视觉旋转
            if (alignTorque > 0f)
            {
                float dirSign = Mathf.Sign(targetV == 0 ? proj : targetV);
                rb.AddTorque(-dirSign * alignTorque, ForceMode2D.Force);
            }
            transform.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
        }
        else
        {
            // 空中：朝玩家
            Vector2 desiredVel = toPDir * moveSpeed;
            Vector2 nextVel = Vector2.MoveTowards(rb.linearVelocity, desiredVel, maxDeltaSpeedPerStep);
            rb.linearVelocity = Vector2.ClampMagnitude(nextVel, Mathf.Max(maxSpeed, 0.01f));
            transform.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
        }

        // 重置拥挤标记
        touchingNonGround = false;
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (TryHitPlayer(c.collider)) return;
        if (c.collider.CompareTag("Spike") || c.collider.CompareTag("Enemy"))
            Destroy(gameObject);

        if (!IsGround(c.collider.gameObject.layer)) touchingNonGround = true;
    }

    void OnCollisionStay2D(Collision2D c)
    {
        if (!IsGround(c.collider.gameObject.layer)) touchingNonGround = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (TryHitPlayer(other)) return;
        if (other.CompareTag("Spike") || other.CompareTag("Enemy"))
            Destroy(gameObject);
    }

    void OnTriggerStay2D(Collider2D other)
    {
        TryHitPlayer(other);
    }

    bool TryHitPlayer(Component hit)
    {
        if (!hit.CompareTag("Player")) return false;
        if (Time.time - lastHitTime < damageCooldown) return false;

        if (hit.TryGetComponent<PlayerHealth>(out var hp))
            hp.TakeDamage(damage);

        lastHitTime = Time.time;
        Destroy(gameObject);
        return true;
    }

    void EnsureTriggerForDamage()
    {
        float mainRadius = 0.3f;
        var mainCircle = GetComponent<CircleCollider2D>();
        if (mainCircle && !mainCircle.isTrigger) mainRadius = mainCircle.radius;

        CircleCollider2D trig = null;
        foreach (var col in GetComponents<Collider2D>())
            if (col is CircleCollider2D cc && cc.isTrigger) { trig = cc; break; }
        if (!trig) { trig = gameObject.AddComponent<CircleCollider2D>(); trig.isTrigger = true; }

        float margin = 0.05f;
        trig.radius = Mathf.Max(trig.radius, mainRadius + margin);
        trig.offset = Vector2.zero;
    }

    bool IsGround(int layer) => ((groundMask.value & (1 << layer)) != 0);
}
