using UnityEngine;

public class Gun2D : MonoBehaviour
{
    [Header("References")]
    [SerializeField] Transform firePoint;
    [SerializeField] BulletProjectile bulletPrefab;

    [Header("Firing Settings")]
    [SerializeField] bool autoFire = true;
    [SerializeField, Min(0.05f)] float fireInterval = 0.7f;
    [SerializeField] float bulletSpeed = 12f;

    float _timer;

    void Reset()
    {
        // Auto-detect FirePoint child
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

    /// <summary>
    /// Fires a bullet in the gun's local +X direction.
    /// </summary>
    public void FireForward()
    {
        if (!firePoint || !bulletPrefab) return;

        Vector3 spawnPos = firePoint.position + firePoint.right * 0.3f;
        var bullet = Instantiate(bulletPrefab, spawnPos, Quaternion.identity);

        // Ignore all colliders on the shooter
        Collider2D[] shooterCols = GetComponentsInChildren<Collider2D>();
        Collider2D bulletCol = bullet.GetComponent<Collider2D>();
        if (bulletCol)
        {
            foreach (var col in shooterCols)
                Physics2D.IgnoreCollision(bulletCol, col, true);
        }

        bullet.Launch(firePoint.right, bulletSpeed);

    }
}
