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

    private Rigidbody2D rb;
    private Transform player;
    private float lastHitTime = -999f;
    private Vector2 lastNormal = Vector2.up;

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

        Vector2 origin = rb.worldCenterOfMass;

        RaycastHit2D best = new RaycastHit2D();
        float bestDist = float.PositiveInfinity;

        // 多方向地面探测
        for (int i = 0; i < dirs.Length; i++)
        {
            var h = Physics2D.CircleCast(origin, probeRadius, dirs[i], probeDistance, groundMask);
            if (h && h.distance < bestDist)
            {
                best = h;
                bestDist = h.distance;
            }
        }

        // 兜底：朝向玩家方向探测
        if (!best)
        {
            Vector2 toP = ((Vector2)player.position - (Vector2)transform.position).normalized;
            best = Physics2D.CircleCast(origin, probeRadius, toP, probeDistance, groundMask);
        }

        if (best)
        {
            // 平滑法线
            Vector2 n = best.normal.normalized;
            lastNormal = Vector2.Lerp(lastNormal, n, 0.6f).normalized;

            // 切线方向
            Vector2 t = new Vector2(-lastNormal.y, lastNormal.x).normalized;

            // 根据玩家在切线方向的投影决定目标切向速度
            Vector2 toPlayer = (Vector2)player.position - (Vector2)transform.position;
            float proj = Vector2.Dot(toPlayer.normalized, t);        // [-1, 1]
            float desiredV = proj * maxSpeed;                        // 目标切向速度
            float vt = Vector2.Dot(rb.linearVelocity, t);            // 当前切向速度
            float targetV = Mathf.MoveTowards(vt, desiredV, acceleration * Time.fixedDeltaTime);

            // 法向 PD 吸附（稳贴墙/坡）
            float vn = Vector2.Dot(rb.linearVelocity, lastNormal);
            float k = snapStrength;
            const float c = 8f;
            float err = groundStickDistance - best.distance;

            Vector2 newVel = t * targetV + lastNormal * (k * err - c * vn);

            // 轻微解穿透
            float minClear = groundStickDistance * 0.5f;
            if (best.distance < minClear)
                rb.position += lastNormal * (minClear - best.distance);

            rb.linearVelocity = newVel;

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
            // 空中 / 未贴地：直接朝玩家
            Vector2 toP = ((Vector2)player.position - (Vector2)transform.position).normalized;
            rb.linearVelocity = Vector2.MoveTowards(rb.linearVelocity, toP * moveSpeed, acceleration * Time.fixedDeltaTime);
            transform.Rotate(0f, 0f, spinSpeed * Time.fixedDeltaTime);
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (TryHitPlayer(c.collider)) return;

        if (c.collider.CompareTag("Spike") || c.collider.CompareTag("Enemy"))
            Destroy(gameObject);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (TryHitPlayer(other)) return;

        if (other.CompareTag("Spike") || other.CompareTag("Enemy"))
            Destroy(gameObject);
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
        bool hasTrigger = false;
        foreach (var col in GetComponents<Collider2D>())
        {
            if (col.isTrigger) { hasTrigger = true; break; }
        }

        if (!hasTrigger)
        {
            var trig = gameObject.AddComponent<CircleCollider2D>();
            trig.isTrigger = true;
            trig.radius = 0.15f;
        }
    }
}

