using UnityEngine;

public class PlayerShooting : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private BulletPool bulletPool;
    [SerializeField] private Transform firePoint;

    [Header("Weapon Stats")]
    [SerializeField] private float bulletSpeed = 14f;
    [SerializeField] private float fireRate = 5f;
    [SerializeField] private int damage = 25;

    private Camera mainCam;
    private float nextFireTime;

    private void Awake()
    {
        mainCam = Camera.main;
    }

    private void Update()
    {
        if (Time.timeScale == 0f) return;

        RotateTowardsMouse();

        if (Input.GetMouseButton(0) && Time.time >= nextFireTime)
        {
            Shoot();
            nextFireTime = Time.time + (1f / fireRate);
        }
    }

    private void RotateTowardsMouse()
    {
        if (mainCam == null) return;

        Vector3 mouseWorld = mainCam.ScreenToWorldPoint(Input.mousePosition);
        Vector2 direction = (Vector2)(mouseWorld - transform.position);

        float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
        transform.rotation = Quaternion.Euler(0f, 0f, angle);
    }

    private void Shoot()
    {
        if (bulletPool == null || firePoint == null) return;

        Projectile bullet = bulletPool.GetBullet(firePoint.position, firePoint.rotation);
        bullet.Init(firePoint.right, bulletSpeed, damage, "Enemy", bulletPool);
    }

    public void AddDamage(int amount) => damage += amount;
    public void AddFireRate(float amount) => fireRate += amount;
}