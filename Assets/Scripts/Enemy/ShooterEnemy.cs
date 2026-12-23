using UnityEngine;

public class ShooterEnemy : EnemyBase
{
    [Header("Shooter Settings")]
    [SerializeField] private float minPreferredDistance = 4.5f;
    [SerializeField] private float maxPreferredDistance = 7f;
    [SerializeField] private float fireCooldown = 2f;
    [SerializeField] private float bulletSpeed = 6.5f;
    [SerializeField] private int bulletDamage = 10;

    private BulletPool enemyBulletPool;
    private float nextShootTime;

    public void SetBulletPool(BulletPool pool)
    {
        enemyBulletPool = pool;
    }

    protected override void Start()
    {
        base.Start();
        nextShootTime = Time.time + Random.Range(0.8f, fireCooldown);
    }

    protected override void Update()
    {
        base.Update();
        if (isDead || playerTransform == null || Time.timeScale == 0f) return;

        if (Time.time >= nextShootTime)
        {
            ShootAtPlayer();
            nextShootTime = Time.time + fireCooldown;
        }
    }

    private void FixedUpdate()
    {
        if (isDead || IsKnockedBack || playerTransform == null || data == null) return;

        Vector2 toPlayer = (Vector2)(playerTransform.position - transform.position);
        float dist = toPlayer.magnitude;
        Vector2 dir = toPlayer.normalized;

        if (dist > maxPreferredDistance)
            rb.linearVelocity = dir * data.moveSpeed;
        else if (dist < minPreferredDistance)
            rb.linearVelocity = -dir * data.moveSpeed;
        else
            rb.linearVelocity = Vector2.zero;
    }

    private void ShootAtPlayer()
    {
        if (enemyBulletPool == null || playerTransform == null) return;

        Vector2 dir = ((Vector2)(playerTransform.position - transform.position)).normalized;
        float angle = Mathf.Atan2(dir.y, dir.x) * Mathf.Rad2Deg;

        Projectile bullet = enemyBulletPool.GetBullet(transform.position, Quaternion.Euler(0f, 0f, angle));
        bullet.Init(dir, bulletSpeed, bulletDamage, "Player", enemyBulletPool);
    }
}