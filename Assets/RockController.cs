using UnityEngine;

public class RockController : MonoBehaviour
{
    [SerializeField] private bool isOnSpike = false; 
    [SerializeField] private float minVelocity;
    [SerializeField] private Color normalColor;
    [SerializeField] private Color attackColor;
    
    private Rigidbody2D rb;
    private SpriteRenderer sr;

    private float minVelocitySqr;
    private bool isAttacking = false; 

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
        
        minVelocitySqr = minVelocity * minVelocity;
    }
    
    void Start()
    {
        GravityManager.OnGravityChanged += OnGravityChanged;
        sr.color = normalColor;
    }
    
    void OnDestroy()
    {
        GravityManager.OnGravityChanged -= OnGravityChanged;
    }

    void Update()
    {
        bool shouldBeAttacking = rb.linearVelocity.sqrMagnitude > minVelocitySqr;

        if (isAttacking != shouldBeAttacking)
        {
            isAttacking = shouldBeAttacking;
            sr.color = isAttacking ? attackColor : normalColor;
        }
    }
    
    private void OnGravityChanged(float newGravityScale)
    {
        rb.gravityScale = newGravityScale;
    }
    
    public void OnPlayerPush(Vector2 pushForce)
    {
        if (isOnSpike)
        {
            Debug.Log("Rock is on spike - cannot be pushed!");
            return;
        }
        
        rb.AddForce(pushForce, ForceMode2D.Impulse);
    }
}