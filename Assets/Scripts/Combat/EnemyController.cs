using System;
using UnityEngine;
using System.Collections;

public class EnemyController : MonoBehaviour
{
    [Header("Movement Settings")]
    public float moveSpeed = 2f;
    public float movementDistance = 2f;
    public float pauseDuration = 0.5f;

    [Header("Combat Settings")]
    public float playerDamage = 50f;
    public float detectionRange = 1.2f;
    public LayerMask playerLayerMask = 1;

    [Header("Visuals")]
    [SerializeField] private GameObject playerModel;

    [SerializeField] private bool isReverse = false;

    [Header("Rock Damage Settings")]
    public float minRockVelocityToDie = 1.5f;

    private Rigidbody2D rb;
    private SpriteRenderer spriteRenderer;

    private bool isMoving = true;
    private bool movingRight = true;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    private bool isDead = false;

    [SerializeField] private float directionChangeCooldown = 0.1f;
    private bool isChangingDirection = false;
    private float lastDirectionChangeTime = -999f;

    // ✅ 记录初始状态，用来重生
    private Vector3 _initialPosition;
    private Quaternion _initialRotation;
    private bool _initialMovingRight;
    private bool _wasKilled = false;

    void Awake()
    {
        // 玩家重生事件：用来让敌人复活
        PlayerHealth.OnPlayerRespawn += HandlePlayerRespawn;
    }

    void OnDestroy()
    {
        PlayerHealth.OnPlayerRespawn -= HandlePlayerRespawn;
    }

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        spriteRenderer = GetComponent<SpriteRenderer>();

        rb.gravityScale = isReverse ? -1f : 1f;
        rb.freezeRotation = true;

        startPosition = transform.position;
        SetNextTarget();

        // ✅ 存初始状态
        _initialPosition   = transform.position;
        _initialRotation   = playerModel ? playerModel.transform.rotation : Quaternion.identity;
        _initialMovingRight = movingRight;
    }

    void Update()
    {
        if (isDead) return;

        HandleMovement();
    }

    void HandleMovement()
    {
        if (!isMoving) return;

        float step = moveSpeed * Time.deltaTime;
        transform.position = Vector3.MoveTowards(transform.position, targetPosition, step);

        if (!isChangingDirection && Vector3.Distance(transform.position, targetPosition) < 0.05f)
        {
            StartCoroutine(PauseAndChangeDirection());
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        var go = collision.gameObject;
        if (go.CompareTag("Player"))
        {
            PlayerHealth hp = go.GetComponent<PlayerHealth>();
            if (hp)
            {
                hp.Die();
            }
        }
        if (go.CompareTag("Wall") || go.CompareTag("Rock") || go.CompareTag("Spike"))
        {
            if (Time.time - lastDirectionChangeTime < directionChangeCooldown) return;
            if (isChangingDirection) return;

            StartCoroutine(ChangeDirectionImmediate());
        }
    }

    IEnumerator ChangeDirectionImmediate()
    {
        isChangingDirection = true;
        isMoving = false;

        movingRight = !movingRight;
        ApplyFacing();
        SetNextTarget();

        yield return null;

        isMoving = true;
        isChangingDirection = false;
        lastDirectionChangeTime = Time.time;
    }

    IEnumerator PauseAndChangeDirection()
    {
        isChangingDirection = true;
        isMoving = false;

        yield return new WaitForSeconds(pauseDuration);

        movingRight = !movingRight;
        ApplyFacing();
        SetNextTarget();

        isMoving = true;
        isChangingDirection = false;
        lastDirectionChangeTime = Time.time;
    }

    void ApplyFacing()
    {
        Quaternion rot;
        if (isReverse) rot = Quaternion.Euler(0, movingRight ? 180f : 0f, 180f);
        else rot = Quaternion.Euler(0, movingRight ? 0f : 180f, 0f);
        if (playerModel) playerModel.transform.rotation = rot;
    }

    void SetNextTarget()
    {
        targetPosition = startPosition + (movingRight ? Vector3.right : Vector3.left) * movementDistance;
    }


    public void TakeRockDamage(float rockVelocity)
    {
        if (isDead) return;

        if (rockVelocity >= minRockVelocityToDie) Die();
    }

    void Die()
    {
        if (isDead) return;

        isDead = true;
        _wasKilled = true;                 // ✅ 标记这条命已经被杀
        StartCoroutine(DeathEffect());
    }

    IEnumerator DeathEffect()
    {
        isMoving = false;
        rb.linearVelocity = Vector2.zero;

        // 简单的“翻转”效果
        if (playerModel)
            playerModel.transform.rotation = Quaternion.Euler(180f, 180f, 180f);

        yield return new WaitForSeconds(0.1f);

        // ❌ 不再 Destroy(gameObject)
        // ✅ 改成“假死”：隐藏 & 关掉碰撞
        if (playerModel) playerModel.SetActive(false);

        var colliders = GetComponents<Collider2D>();
        foreach (var c in colliders)
            c.enabled = false;
    }

    // ✅ 玩家重生时回调：敌人复活
    void HandlePlayerRespawn()
    {
        if (!_wasKilled) return;   // 这一命没被杀就不要复活

        // 还原位置/朝向/运动状态
        transform.position = _initialPosition;
        if (playerModel)
        {
            playerModel.SetActive(true);
            playerModel.transform.rotation = _initialRotation;
        }

        movingRight = _initialMovingRight;
        startPosition = _initialPosition;
        SetNextTarget();
        ApplyFacing();

        var colliders = GetComponents<Collider2D>();
        foreach (var c in colliders)
            c.enabled = true;

        rb.linearVelocity = Vector2.zero;

        isDead = false;
        isMoving = true;
        _wasKilled = false;
    }

    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, detectionRange);

        Gizmos.color = Color.blue;
        Vector3 center = Application.isPlaying ? startPosition : transform.position;
        Vector3 left = center + Vector3.left * movementDistance;
        Vector3 right = center + Vector3.right * movementDistance;
        Gizmos.DrawLine(left, right);
    }
}
