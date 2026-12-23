using System;
using UnityEngine;

public class PlayerLevel : MonoBehaviour
{
    [SerializeField] private int startingExpToLevel = 100;
    [SerializeField] private float expGrowthFactor = 1.35f;
    [SerializeField] private GameManager gameManager;

    public event Action<int, int, int> OnExpChanged; // (currentExp, neededExp, level)
    public event Action<int> OnLevelUp;

    public int CurrentLevel => currentLevel;
    public bool HasPendingLevelUp => pendingLevelUps > 0;

    private int currentLevel = 1;
    private int currentExp;
    private int expToNextLevel;
    private int pendingLevelUps;

    private PlayerShooting playerShooting;
    private PlayerController playerController;
    private PlayerHealth playerHealth;

    private void Awake()
    {
        expToNextLevel = startingExpToLevel;
        playerShooting = GetComponent<PlayerShooting>();
        playerController = GetComponent<PlayerController>();
        playerHealth = GetComponent<PlayerHealth>();

        if (gameManager == null)
            gameManager = FindFirstObjectByType<GameManager>();
    }

    private void OnEnable()
    {
        PickupItem.OnExpCollected += HandleExpCollected;
    }

    private void OnDisable()
    {
        PickupItem.OnExpCollected -= HandleExpCollected;
    }

    private void Start()
    {
        OnExpChanged?.Invoke(currentExp, expToNextLevel, currentLevel);
    }

    private void HandleExpCollected(int amount)
    {
        if (gameManager != null && gameManager.IsGameEnded) return;

        currentExp += amount;

        while (currentExp >= expToNextLevel)
        {
            currentExp -= expToNextLevel;
            currentLevel++;
            expToNextLevel = Mathf.RoundToInt(expToNextLevel * expGrowthFactor);
            pendingLevelUps++;
        }

        OnExpChanged?.Invoke(currentExp, expToNextLevel, currentLevel);

        bool alreadyUpgrading = gameManager != null && gameManager.CurrentState == GameState.Upgrading;
        if (pendingLevelUps > 0 && !alreadyUpgrading)
        {
            AudioManager.Instance?.PlayLevelUp();
            OnLevelUp?.Invoke(currentLevel);
        }
    }

    public void ConsumePendingLevelUp()
    {
        pendingLevelUps = Mathf.Max(0, pendingLevelUps - 1);
    }

    public void ApplyUpgrade(UpgradeDataSO upgrade)
    {
        if (upgrade == null) return;

        switch (upgrade.upgradeType)
        {
            case UpgradeType.Damage:
                if (playerShooting != null)
                    playerShooting.AddDamage(Mathf.RoundToInt(upgrade.value));
                break;

            case UpgradeType.FireRate:
                if (playerShooting != null)
                    playerShooting.AddFireRate(upgrade.value);
                break;

            case UpgradeType.MoveSpeed:
                if (playerController != null)
                    playerController.AddMoveSpeed(upgrade.value);
                break;

            case UpgradeType.MaxHealthAndHeal:
                if (playerHealth != null)
                    playerHealth.IncreaseMaxHealth(Mathf.RoundToInt(upgrade.value), true);
                break;
        }
    }
}