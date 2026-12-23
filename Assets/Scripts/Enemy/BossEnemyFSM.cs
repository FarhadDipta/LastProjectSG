using System;
using UnityEngine;

public enum BossState
{
    Chase,
    Telegraph,
    Charge,
    Cooldown
}

public class BossEnemyFSM : EnemyBase
{
    [Header("FSM Timers & Charge")]
    [SerializeField] private float chaseDuration = 2.5f;
    [SerializeField] private float telegraphDuration = 0.8f;
    [SerializeField] private float chargeDuration = 0.45f;
    [SerializeField] private float cooldownDuration = 1.0f;
    [SerializeField] private float chargeSpeed = 13f;

    public static event Action<int, int> OnBossHealthChanged;

    private BossState currentState = BossState.Chase;
    private float stateTimer;
    private Vector2 chargeDir;

    protected override void Awake()
    {
        base.Awake();
        knockbackMultiplier = 0.1f; // Boss berat, minim knockback
    }

    protected override void Start()
    {
        base.Start();
        EnterState(BossState.Chase);
        OnBossHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public override void TakeDamage(int amount)
    {
        base.TakeDamage(amount);
        OnBossHealthChanged?.Invoke(Mathf.Max(0, currentHealth), maxHealth);
    }

    protected override void Update()
    {
        base.Update();
        if (isDead || Time.timeScale == 0f) return;

        stateTimer -= Time.deltaTime;

        switch (currentState)
        {
            case BossState.Chase:
                if (stateTimer <= 0f) EnterState(BossState.Telegraph);
                break;

            case BossState.Telegraph:
                // Berkedip merah-oranye sebagai sinyal akan menerjang
                if (sr != null)
                {
                    float blink = Mathf.PingPong(Time.time * 12f, 1f);
                    sr.color = Color.Lerp(baseColor, Color.red, blink);
                }
                if (stateTimer <= 0f) EnterState(BossState.Charge);
                break;

            case BossState.Charge:
                if (stateTimer <= 0f) EnterState(BossState.Cooldown);
                break;

            case BossState.Cooldown:
                if (stateTimer <= 0f) EnterState(BossState.Chase);
                break;
        }
    }

    private void FixedUpdate()
    {
        if (isDead || IsKnockedBack) return;

        switch (currentState)
        {
            case BossState.Chase:
                if (playerTransform != null && data != null)
                {
                    Vector2 dir = ((Vector2)(playerTransform.position - transform.position)).normalized;
                    rb.linearVelocity = dir * data.moveSpeed;
                }
                break;

            case BossState.Telegraph:
            case BossState.Cooldown:
                rb.linearVelocity = Vector2.zero;
                break;

            case BossState.Charge:
                rb.linearVelocity = chargeDir * chargeSpeed;
                break;
        }
    }

    private void EnterState(BossState nextState)
    {
        currentState = nextState;

        switch (nextState)
        {
            case BossState.Chase:
                stateTimer = chaseDuration;
                if (sr != null) sr.color = baseColor;
                break;

            case BossState.Telegraph:
                stateTimer = telegraphDuration;
                rb.linearVelocity = Vector2.zero;
                if (playerTransform != null)
                    chargeDir = ((Vector2)(playerTransform.position - transform.position)).normalized;
                else
                    chargeDir = Vector2.left;
                break;

            case BossState.Charge:
                stateTimer = chargeDuration;
                if (sr != null) sr.color = Color.yellow;
                break;

            case BossState.Cooldown:
                stateTimer = cooldownDuration;
                rb.linearVelocity = Vector2.zero;
                if (sr != null) sr.color = baseColor;
                break;
        }
    }

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (currentState == BossState.Charge && collision.gameObject.CompareTag("Wall"))
        {
            EnterState(BossState.Cooldown);
        }
    }

    protected override void Die()
    {
        OnBossHealthChanged?.Invoke(0, maxHealth);
        base.Die();
    }
}