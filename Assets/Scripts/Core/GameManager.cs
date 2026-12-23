using System;
using UnityEngine;
using UnityEngine.SceneManagement;

public enum GameState
{
    Playing,
    Paused,
    Upgrading,
    Won,
    Lost
}

public class GameManager : MonoBehaviour
{
    [SerializeField] private PlayerHealth playerHealth;

    // Data hasil sesi terakhir (dipakai ResultScene & SaveSystem di Tahap 4)
    public static bool LastRunWon { get; private set; }
    public static int LastRunScore { get; private set; }
    public static int LastRunWave { get; private set; }
    public static int LastRunTotalWaves { get; private set; }
    public static float LastRunTime { get; private set; }
    public static bool LastRunIsNewHighScore { get; private set; }
    [SerializeField] private bool goToResultScene = true;

    public event Action<int> OnScoreChanged;
    public event Action<float> OnTimerChanged;
    public event Action<bool> OnPauseChanged;
    public event Action<bool> OnGameEnded;

    public GameState CurrentState => currentState;
    public bool IsGameEnded => currentState == GameState.Won || currentState == GameState.Lost;
    public int CurrentScore => currentScore;
    public float ElapsedTime => elapsedTime;
    public int CurrentWave => currentWave;
    public int TotalWaves => totalWaves;

    private GameState currentState = GameState.Playing;
    private int currentScore;
    private float elapsedTime;
    private int currentWave = 1;
    private int totalWaves = 3;

    private void Awake()
    {
        // Penting: reset timeScale agar game tidak macet saat Restart dari Pause/Game Over
        Time.timeScale = 1f;
        if (playerHealth == null)
            playerHealth = FindFirstObjectByType<PlayerHealth>();
    }

    private void OnEnable()
    {
        EnemyBase.OnScoreAwarded += HandleScoreAwarded;
        WaveManager.OnWaveChanged += HandleWaveChanged;
        WaveManager.OnAllWavesCleared += HandleAllWavesCleared;

        if (playerHealth != null)
            playerHealth.OnPlayerDied += HandlePlayerDied;
    }

    private void OnDisable()
    {
        EnemyBase.OnScoreAwarded -= HandleScoreAwarded;
        WaveManager.OnWaveChanged -= HandleWaveChanged;
        WaveManager.OnAllWavesCleared -= HandleAllWavesCleared;

        if (playerHealth != null)
            playerHealth.OnPlayerDied -= HandlePlayerDied;
    }

    private void Start()
    {
        OnScoreChanged?.Invoke(currentScore);
        OnTimerChanged?.Invoke(elapsedTime);
    }

    private void Update()
    {
        if (currentState == GameState.Playing)
        {
            elapsedTime += Time.deltaTime;
            OnTimerChanged?.Invoke(elapsedTime);
        }

        if (Input.GetKeyDown(KeyCode.Escape) || Input.GetKeyDown(KeyCode.P))
        {
            if (currentState == GameState.Playing || currentState == GameState.Paused)
                TogglePause();
        }
    }

    public void TogglePause()
    {
        if (currentState == GameState.Playing)
        {
            currentState = GameState.Paused;
            Time.timeScale = 0f;
            OnPauseChanged?.Invoke(true);
        }
        else if (currentState == GameState.Paused)
        {
            ResumeGame();
        }
    }

    public void ResumeGame()
    {
        if (currentState != GameState.Paused) return;
        currentState = GameState.Playing;
        Time.timeScale = 1f;
        OnPauseChanged?.Invoke(false);
    }

    public void SetUpgrading(bool active)
    {
        if (IsGameEnded) return;

        if (active)
        {
            currentState = GameState.Upgrading;
            Time.timeScale = 0f;
        }
        else
        {
            currentState = GameState.Playing;
            Time.timeScale = 1f;
        }
    }

    public void RestartScene()
    {
        SceneLoader.Load(SceneManager.GetActiveScene().name);
    }

    public void ReturnToMainMenu()
    {
        SceneLoader.Load("MainMenuScene");
    }

    private void HandleScoreAwarded(int amount)
    {
        if (IsGameEnded) return;
        currentScore += amount;
        OnScoreChanged?.Invoke(currentScore);
    }

    private void HandleWaveChanged(int wave, int total)
    {
        currentWave = wave;
        totalWaves = total;
    }

    private void HandleAllWavesCleared() => EndGame(true);
    private void HandlePlayerDied() => EndGame(false);

    private void EndGame(bool isWin)
    {
        if (IsGameEnded) return;

        currentState = isWin ? GameState.Won : GameState.Lost;
        Time.timeScale = 0f;

        LastRunWon = isWin;
        LastRunScore = currentScore;
        LastRunWave = currentWave;
        LastRunTotalWaves = totalWaves;
        LastRunTime = elapsedTime;

        LastRunIsNewHighScore = SaveSystem.RecordRun(isWin, currentScore, currentWave, elapsedTime);

        if (isWin) AudioManager.Instance?.PlayWin();
        else AudioManager.Instance?.PlayLose();

        if (goToResultScene && Application.CanStreamedLevelBeLoaded("ResultScene"))
        {
            SceneLoader.Load("ResultScene");
        }
        else
        {
            OnGameEnded?.Invoke(isWin);
        }
    }
}