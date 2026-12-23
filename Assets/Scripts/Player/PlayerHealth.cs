using System;
using System.Collections;
using UnityEngine;

public class PlayerHealth : MonoBehaviour, IDamageable
{
    [SerializeField] private int maxHealth = 100;
    [SerializeField] private float invulnerableDuration = 0.75f;

    public int CurrentHealth => currentHealth;
    public int MaxHealth => maxHealth;

    public event Action<int, int> OnHealthChanged;
    public event Action OnPlayerDied;

    private int currentHealth;
    private bool isInvulnerable;
    private bool isDead;

    private PlayerController playerController;
    private SpriteRenderer sr;
    private Color baseColor;

    private void Awake()
    {
        currentHealth = maxHealth;
        playerController = GetComponent<PlayerController>();
        sr = GetComponent<SpriteRenderer>();
        if (sr != null) baseColor = sr.color;
    }

    private void Start()
    {
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void TakeDamage(int amount)
    {
        if (isDead || isInvulnerable) return;
        if (playerController != null && playerController.IsDashing) return;

        currentHealth = Mathf.Max(0, currentHealth - amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);

        if (currentHealth <= 0)
        {
            isDead = true;
            Debug.Log("PLAYER MATI - GAME OVER");
            OnPlayerDied?.Invoke();
            gameObject.SetActive(false);
            return;
        }

        StartCoroutine(InvulnerabilityRoutine());
    }

    public void Heal(int amount)
    {
        if (isDead) return;
        currentHealth = Mathf.Min(maxHealth, currentHealth + amount);
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    public void IncreaseMaxHealth(int amount, bool healAdded = true)
    {
        maxHealth += amount;
        if (healAdded) currentHealth += amount;
        OnHealthChanged?.Invoke(currentHealth, maxHealth);
    }

    private IEnumerator InvulnerabilityRoutine()
    {
        isInvulnerable = true;
        float elapsed = 0f;
        float blinkInterval = 0.1f;

        while (elapsed < invulnerableDuration)
        {
            if (sr != null)
                sr.color = new Color(baseColor.r, baseColor.g, baseColor.b, 0.35f);
            yield return new WaitForSeconds(blinkInterval);

            if (sr != null)
                sr.color = baseColor;
            yield return new WaitForSeconds(blinkInterval);

            elapsed += blinkInterval * 2f;
        }

        if (sr != null) sr.color = baseColor;
        isInvulnerable = false;
    }
}