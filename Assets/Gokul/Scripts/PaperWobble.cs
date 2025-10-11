using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class PaperWobble : MonoBehaviour
{
    [Header("Flutter")]
    [SerializeField] float lateralAmplitude = 1.2f;   // sideways wiggle force
    [SerializeField] float flutterHz = 6f;            // wiggle frequency
    [SerializeField] float tumbleTorque = 0.07f;      // small torque (N�m)

    Rigidbody2D rb;
    float phase;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        phase = Random.value * 10f;                   // desync bullets a bit
        rb.gravityScale = 0f;                         // keep same as your bullets
        rb.angularDamping = 0.5f;
    }

    void FixedUpdate()
    {
        var v = rb.linearVelocity;
        if (v.sqrMagnitude < 0.001f) return;

        // side-to-side flutter (perpendicular to velocity)
        Vector2 perp = new(-v.y, v.x);
        perp.Normalize();

        float s = Mathf.Sin((Time.time + phase) * flutterHz);
        rb.AddForce(perp * (lateralAmplitude * s), ForceMode2D.Force);

        // gentle tumble
        rb.AddTorque(tumbleTorque * s, ForceMode2D.Force);
    }
}
