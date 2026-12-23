using TMPro;
using UnityEngine;

public class ResultUI : MonoBehaviour
{
    [SerializeField] private TMP_Text titleText;
    [SerializeField] private TMP_Text statsText;
    [SerializeField] private TMP_Text recordText;

    [Header("Scene Names")]
    [SerializeField] private string gameplaySceneName = "GameplayScene";
    [SerializeField] private string mainMenuSceneName = "MainMenuScene";

    private void Start()
    {
        Time.timeScale = 1f;

        bool isWin = GameManager.LastRunWon;
        if (titleText != null)
        {
            titleText.text = isWin ? "VICTORY!" : "GAME OVER";
            titleText.color = isWin
                ? new Color(0.29f, 0.87f, 0.5f)
                : new Color(0.94f, 0.27f, 0.27f);
        }

        if (statsText != null)
        {
            string badge = GameManager.LastRunIsNewHighScore ? "\n<color=#FACC15>★ REKOR SKOR BARU! ★</color>" : "";
            statsText.text =
                $"Score: {GameManager.LastRunScore:N0}\n" +
                $"Wave: {GameManager.LastRunWave} / {GameManager.LastRunTotalWaves}\n" +
                $"Time: {FormatTime(GameManager.LastRunTime)}" +
                badge;
        }

        if (recordText != null)
        {
            SaveData data = SaveSystem.Load();
            string bestTimeStr = data.bestClearTime > 0f ? FormatTime(data.bestClearTime) : "--:--";
            recordText.text =
                $"High Score: {data.highScore:N0}   |   Best Wave: {data.bestWave}   |   Best Time: {bestTimeStr}";
        }
    }

    public void PlayAgain()
    {
        SceneLoader.Load(gameplaySceneName);
    }

    public void BackToMenu()
    {
        SceneLoader.Load(mainMenuSceneName);
    }

    private string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{mins:00}:{secs:00}";
    }
}