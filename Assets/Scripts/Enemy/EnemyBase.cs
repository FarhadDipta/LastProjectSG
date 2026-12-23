using System;
using System.Collections;
using UnityEngine;

[RequireComponent(typeof(Rigidbody2D))]
public class EnemyBase : MonoBehaviour, IDamageable
{
    [Header("Data")]
    [SerializeField] protected EnemyDataSO data;

    [Header("Drops")]
    [SerializeField] protected PickupItem expOrbPrefab;
    [SerializeField] protected PickupItem medkitPrefab;

    public event Action<EnemyBase> OnEnemyDied;
    public static event Action<int> OnScoreAwarded;

    protected Rigidbody2D rb;
    protected SpriteRenderer sr;
    protected Transform playerTransform;
    protected Color baseColor;

    protected int currentHealth;
    protected int maxHealth;
    protected float knockbackMultiplier = 1f;
    protected bool isDead;

    private float knockbackTimer;
    private Coroutine flashRoutine;

    protected bool IsKnockedBack => knockbackTimer > 0f;

    protected virtual void Awake()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.gravityScale = 0f;
        rb.freezeRotation = true;
        sr = GetComponent<SpriteRenderer>();
    }

    protected virtual void Start()
    {
        if (data != null)
        {
            maxHealth = data.maxHealth;
            currentHealth = maxHealth;
            baseColor = data.spriteColor;
        }
        else
        {
            maxHealth = 50;
            currentHealth = 50;
            baseColor = Color.red;
        }

        if (sr != null) sr.color = baseColor;

        GameObject playerObj = GameObject.FindGameObjectWithTag("Player");
        if (playerObj != null) playerTransform = playerObj.transform;
    }

    protected virtual void Update()
    {
        if (knockbackTimer > 0f)
            knockbackTimer -= Time.deltaTime;
    }

    public virtual void TakeDamage(int amount)
    {
        if (isDead) return;

        currentHealth -= amount;

        if (flashRoutine != null) StopCoroutine(flashRoutine);
        flashRoutine = StartCoroutine(HitFlashRoutine());

        ApplyKnockback();

        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void ApplyKnockback()
    {
        if (playerTransform == null || data == null || knockbackMultiplier <= 0f) return;

        Vector2 pushDir = ((Vector2)(transform.position - playerTransform.position)).normalized;
        rb.linearVelocity = pushDir * (data.knockbackForce * knockbackMultiplier);
        knockbackTimer = 0.08f;
    }

    private IEnumerator HitFlashRoutine()
    {
        if (sr != null) sr.color = Color.white;
        yield return new WaitForSeconds(0.08f);
        if (sr != null) sr.color = baseColor;
    }

    protected virtual void Die()
    {
        if (isDead) return;
        isDead = true;

        int score = data != null ? data.scoreValue : 100;
        OnScoreAwarded?.Invoke(score);

        SpawnDrops();
        OnEnemyDied?.Invoke(this);

        Destroy(gameObject);
    }

    private void SpawnDrops()
    {
        if (expOrbPrefab != null)
        {
            Vector3 offset = (Vector3)(UnityEngine.Random.insideUnitCircle * 0.3f);
            PickupItem orb = Instantiate(expOrbPrefab, transform.position + offset, Quaternion.identity);
            if (data != null) orb.SetValue(data.expValue);
        }

        if (medkitPrefab != null && data != null && UnityEngine.Random.value <= data.medkitDropChance)
        {
            Vector3 offset = (Vector3)(UnityEngine.Random.insideUnitCircle * 0.4f);
            Instantiate(medkitPrefab, transform.position + offset, Quaternion.identity);
        }
    }

    protected virtual void OnCollisionStay2D(Collision2D collision)
    {
        if (isDead || data == null) return;
        if (!collision.gameObject.CompareTag("Player")) return;

        if (collision.gameObject.TryGetComponent<IDamageable>(out var target))
        {
            target.TakeDamage(data.contactDamage);
        }
    }
}