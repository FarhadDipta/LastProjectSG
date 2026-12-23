using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D), typeof(Collider2D))]
public class Projectile : MonoBehaviour
{
    [SerializeField] private float lifeTime = 3f;

    private Rigidbody2D rb;
    private BulletPool ownerPool;
    private string targetTag;
    private int damage;
    private bool isReturned;
    private Coroutine lifeRoutine;

    private void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.bodyType = RigidbodyType2D.Kinematic;

        Collider2D col = GetComponent<Collider2D>();
        col.isTrigger = true;
    }

    public void Init(Vector2 direction, float speed, int damageAmount, string hitTag, BulletPool pool)
    {
        ownerPool = pool;
        targetTag = hitTag;
        damage = damageAmount;
        isReturned = false;

        rb.linearVelocity = direction.normalized * speed;

        if (lifeRoutine != null) StopCoroutine(lifeRoutine);
        lifeRoutine = StartCoroutine(AutoReturnCoroutine());
    }

    private IEnumerator AutoReturnCoroutine()
    {
        yield return new WaitForSeconds(lifeTime);
        ReturnToPool();
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (isReturned) return;

        if (other.CompareTag("Wall"))
        {
            ReturnToPool();
            return;
        }

        if (other.CompareTag(targetTag))
        {
            if (other.TryGetComponent<IDamageable>(out var target))
            {
                target.TakeDamage(damage);
            }
            ReturnToPool();
        }
    }

    private void ReturnToPool()
    {
        if (isReturned) return;
        isReturned = true;

        rb.linearVelocity = Vector2.zero;
        if (lifeRoutine != null)
        {
            StopCoroutine(lifeRoutine);
            lifeRoutine = null;
        }

        if (ownerPool != null)
            ownerPool.ReturnBullet(gameObject);
        else
            Destroy(gameObject);
    }
}