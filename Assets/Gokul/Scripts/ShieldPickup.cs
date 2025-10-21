using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [Header("Pickup Behavior")]
    [SerializeField] private RockShieldController shield;
    [SerializeField] AudioClip pickupSfx;

    Collider2D col;
    SpriteRenderer[] visuals;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
        visuals = GetComponentsInChildren<SpriteRenderer>(true);
    }
    void OnEnable()
    {
        PlayerHealth.OnPlayerRespawn += ResetPickup;
    }

    void OnDisable()
    {
        PlayerHealth.OnPlayerRespawn -= ResetPickup;
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!shield) return;

        var root = other.attachedRigidbody ? other.attachedRigidbody.transform.root : other.transform.root;
        if (root != shield.transform.root) return;

        shield.ActivateShield();

        if (pickupSfx)
            AudioSource.PlayClipAtPoint(pickupSfx, transform.position);

        HidePickup();
    }

    void HidePickup()
    {
        if (col) col.enabled = false;
        foreach (var sr in visuals)
            sr.enabled = false;
    }

    void ResetPickup()
    {
        if (col) col.enabled = true;
        foreach (var sr in visuals)
            sr.enabled = true;
    }

}
