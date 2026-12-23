using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    [Header("Gameplay References (kosong = dicari otomatis)")]
    [SerializeField] private PlayerHealth playerHealth;
    [SerializeField] private PlayerLevel playerLevel;
    [SerializeField] private GameManager gameManager;

    [Header("Player Bars")]
    [SerializeField] private Slider hpSlider;
    [SerializeField] private TMP_Text hpText;
    [SerializeField] private Slider expSlider;
    [SerializeField] private TMP_Text expText;
    [SerializeField] private TMP_Text levelText;

    [Header("Top Info")]
    [SerializeField] private TMP_Text waveText;
    [SerializeField] private TMP_Text enemyCountText;
    [SerializeField] private TMP_Text timerText;
    [SerializeField] private TMP_Text scoreText;

    [Header("Boss Bar")]
    [SerializeField] private GameObject bossBarPanel;
    [SerializeField] private Slider bossHpSlider;
    [SerializeField] private TMP_Text bossHpText;

    [Header("Panels")]
    [SerializeField] private GameObject pausePanel;
    [SerializeField] private GameObject tempEndPanel;
    [SerializeField] private TMP_Text endTitleText;
    [SerializeField] private TMP_Text endStatsText;

    private void Awake()
    {
        if (playerHealth == null) playerHealth = FindFirstObjectByType<PlayerHealth>();
        if (playerLevel == null) playerLevel = FindFirstObjectByType<PlayerLevel>();
        if (gameManager == null) gameManager = FindFirstObjectByType<GameManager>();

        if (bossBarPanel != null) bossBarPanel.SetActive(false);
        if (pausePanel != null) pausePanel.SetActive(false);
        if (tempEndPanel != null) tempEndPanel.SetActive(false);
    }

    private void OnEnable()
    {
        if (playerHealth != null) playerHealth.OnHealthChanged += HandleHealthChanged;
        if (playerLevel != null) playerLevel.OnExpChanged += HandleExpChanged;

        if (gameManager != null)
        {
            gameManager.OnScoreChanged += HandleScoreChanged;
            gameManager.OnTimerChanged += HandleTimerChanged;
            gameManager.OnPauseChanged += HandlePauseChanged;
            gameManager.OnGameEnded += HandleGameEnded;
        }

        WaveManager.OnWaveChanged += HandleWaveChanged;
        WaveManager.OnEnemyCountChanged += HandleEnemyCountChanged;
        BossEnemyFSM.OnBossHealthChanged += HandleBossHealthChanged;
    }

    private void OnDisable()
    {
        if (playerHealth != null) playerHealth.OnHealthChanged -= HandleHealthChanged;
        if (playerLevel != null) playerLevel.OnExpChanged -= HandleExpChanged;

        if (gameManager != null)
        {
            gameManager.OnScoreChanged -= HandleScoreChanged;
            gameManager.OnTimerChanged -= HandleTimerChanged;
            gameManager.OnPauseChanged -= HandlePauseChanged;
            gameManager.OnGameEnded -= HandleGameEnded;
        }

        WaveManager.OnWaveChanged -= HandleWaveChanged;
        WaveManager.OnEnemyCountChanged -= HandleEnemyCountChanged;
        BossEnemyFSM.OnBossHealthChanged -= HandleBossHealthChanged;
    }

    private void HandleHealthChanged(int current, int max)
    {
        if (hpSlider != null)
        {
            hpSlider.maxValue = max;
            hpSlider.value = current;
        }
        if (hpText != null) hpText.text = $"HP: {current} / {max}";
    }

    private void HandleExpChanged(int current, int needed, int level)
    {
        if (expSlider != null)
        {
            expSlider.maxValue = needed;
            expSlider.value = current;
        }
        if (expText != null) expText.text = $"{current} / {needed} EXP";
        if (levelText != null) levelText.text = $"LVL {level}";
    }

    private void HandleWaveChanged(int wave, int total)
    {
        if (waveText != null) waveText.text = $"WAVE {wave} / {total}";
    }

    private void HandleEnemyCountChanged(int count)
    {
        if (enemyCountText != null) enemyCountText.text = $"ENEMIES: {count}";
    }

    private void HandleTimerChanged(float seconds)
    {
        if (timerText != null) timerText.text = $"TIME: {FormatTime(seconds)}";
    }

    private void HandleScoreChanged(int score)
    {
        if (scoreText != null) scoreText.text = $"SCORE: {score:N0}";
    }

    private void HandleBossHealthChanged(int current, int max)
    {
        if (bossBarPanel == null) return;

        bool show = current > 0;
        bossBarPanel.SetActive(show);

        if (show)
        {
            if (bossHpSlider != null)
            {
                bossHpSlider.maxValue = max;
                bossHpSlider.value = current;
            }
            if (bossHpText != null)
                bossHpText.text = $"MINI-BOSS: {current} / {max}";
        }
    }

    private void HandlePauseChanged(bool isPaused)
    {
        if (pausePanel != null) pausePanel.SetActive(isPaused);
    }

    private void HandleGameEnded(bool isWin)
    {
        if (tempEndPanel == null) return;
        if (pausePanel != null) pausePanel.SetActive(false);

        tempEndPanel.SetActive(true);

        if (endTitleText != null)
        {
            endTitleText.text = isWin ? "VICTORY!" : "GAME OVER";
            endTitleText.color = isWin ? new Color(0.29f, 0.87f, 0.5f) : new Color(0.94f, 0.27f, 0.27f);
        }

        if (endStatsText != null)
        {
            endStatsText.text =
                $"Score: {GameManager.LastRunScore:N0}\n" +
                $"Wave: {GameManager.LastRunWave} / {GameManager.LastRunTotalWaves}\n" +
                $"Time: {FormatTime(GameManager.LastRunTime)}";
        }
    }

    private string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{mins:00}:{secs:00}";
    }
}