using UnityEngine;
using System.Collections;

/// Put this on the Rock prefab
[RequireComponent(typeof(Rigidbody2D))]
[DisallowMultipleComponent]
public class RockArmsZombie : MonoBehaviour
{
    [Header("Arming")]
    [Tooltip("After this delay, if the rock hasn't neutralized a hazard, it becomes a zombie.")]
    public float armingDelay = 1.0f;

    [Tooltip("Tags that count as neutralizing hits (prevents zombie).")]
    public string[] neutralizingTags = { "Spike", "Enemy" };

    [Header("Zombie Setup")]
    public int zombieDamage = 15;
    public float zombieSpeed = 6f;
    public float zombieMaxSpeed = 8f;
    public float zombieAcceleration = 20f;
    public float zombieSpinSpeed = 360f;
    public Color zombieTint = new Color(0.6f, 1f, 0.6f, 1f); // pale green

    bool neutralized;
    bool becameZombie;
    SpriteRenderer sr;
    Rigidbody2D rb;

    void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        sr = GetComponent<SpriteRenderer>();
    }

    void OnEnable()
    {
        // arm each time the rock is spawned
        StartCoroutine(ArmTimer());
    }

    IEnumerator ArmTimer()
    {
        yield return new WaitForSeconds(armingDelay);
        if (!neutralized && !becameZombie)
        {
            BecomeZombie();
        }
    }

    void OnCollisionEnter2D(Collision2D c)
    {
        if (TagIsNeutralizing(c.collider.tag))
            neutralized = true;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (TagIsNeutralizing(other.tag))
            neutralized = true;
    }

    bool TagIsNeutralizing(string tagStr)
    {
        for (int i = 0; i < neutralizingTags.Length; i++)
            if (tagStr == neutralizingTags[i]) return true;
        return false;
    }

    void BecomeZombie()
    {
        becameZombie = true;

        // Visual: tint it so players notice the state change
        if (sr) sr.color = zombieTint;

        // Flighty homing feels better with no gravity
        if (rb) rb.gravityScale = 0f;

        // Add the behaviour once; configure it
        if (!TryGetComponent<ZombieRock>(out var z))
            z = gameObject.AddComponent<ZombieRock>();

        z.damage = zombieDamage;
        z.moveSpeed = zombieSpeed;
        z.maxSpeed = zombieMaxSpeed;
        z.acceleration = zombieAcceleration;
        z.spinSpeed = zombieSpinSpeed;
    }
}
