using UnityEngine;

public class Gun2D : MonoBehaviour
{
    [Header("Refs")]
    [SerializeField] Transform firePoint;
    [SerializeField] BulletProjectile bulletPrefab;

    [Header("Firing")]
    [SerializeField] bool autoFire = true;
    [SerializeField, Min(0.05f)] float fireInterval = 0.7f;
    [SerializeField] float bulletSpeed = 12f;

    [Header("Collision")]
    [SerializeField] LayerMask bulletHitLayers;

    float _timer;

    void Reset()
    {
        var fp = transform.Find("FirePoint");
        if (fp) firePoint = fp;
    }

    void Update()
    {
        if (!autoFire || !firePoint || !bulletPrefab) return;

        _timer -= Time.deltaTime;
        if (_timer <= 0f)
        {
            FireForward();
            _timer = fireInterval;
        }
    }

    // Shoots in the gun's local +X direction
    public void FireForward()
    {
        if (!firePoint || !bulletPrefab) return;

        var bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.SetHitLayers(bulletHitLayers);
        bullet.Launch(firePoint.right, bulletSpeed);
    }

    // Optional: aim at a world position
    public void FireTowards(Vector2 worldTarget)
    {
        Vector2 dir = (worldTarget - (Vector2)firePoint.position).normalized;
        var bullet = Instantiate(bulletPrefab, firePoint.position, Quaternion.identity);
        bullet.SetHitLayers(bulletHitLayers);
        bullet.Launch(dir, bulletSpeed);
    }
}
