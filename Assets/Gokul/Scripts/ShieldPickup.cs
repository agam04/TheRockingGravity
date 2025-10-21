using UnityEngine;

public class ShieldPickup : MonoBehaviour
{
    [Header("Pickup Behavior")]
    [SerializeField] private RockShieldController shield;
    [SerializeField] bool destroyOnPickup = true;
    [SerializeField] AudioClip pickupSfx;

    Collider2D col;
    SpriteRenderer[] visuals;

    void Awake()
    {
        col = GetComponent<Collider2D>();
        if (col) col.isTrigger = true;
        visuals = GetComponentsInChildren<SpriteRenderer>(true);
    }

    void OnTriggerEnter2D(Collider2D other)
    {
        if (!shield) return;

        var root = other.attachedRigidbody ? other.attachedRigidbody.transform.root : other.transform.root;
        if (root != shield.transform.root) return;
        shield.ActivateShield();

        // Remove the pickup
        if (destroyOnPickup)
        {
            Destroy(gameObject);
        }
        else
        {
            if (col) col.enabled = false;
            else gameObject.SetActive(false);
        }
    }

}
