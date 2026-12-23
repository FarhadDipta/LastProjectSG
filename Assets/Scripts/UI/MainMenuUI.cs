using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class MainMenuUI : MonoBehaviour
{
    [Header("Record Display")]
    [SerializeField] private TMP_Text recordText;

    [Header("Volume Sliders (opsional)")]
    [SerializeField] private Slider bgmSlider;
    [SerializeField] private Slider sfxSlider;

    [Header("Scene Name")]
    [SerializeField] private string gameplaySceneName = "GameplayScene";

    private void Start()
    {
        Time.timeScale = 1f;
        RefreshRecord();
        SetupSliders();
    }

    private void RefreshRecord()
    {
        if (recordText == null) return;

        SaveData data = SaveSystem.Load();
        string bestTimeStr = data.bestClearTime > 0f ? FormatTime(data.bestClearTime) : "--:--";
        recordText.text =
            $"HIGH SCORE: {data.highScore:N0}   |   BEST WAVE: {data.bestWave}   |   BEST TIME: {bestTimeStr}";
    }

    private void SetupSliders()
    {
        float bgm = AudioManager.Instance != null
            ? AudioManager.Instance.BGMVolume
            : PlayerPrefs.GetFloat(AudioManager.BGM_VOL_KEY, 0.5f);

        float sfx = AudioManager.Instance != null
            ? AudioManager.Instance.SFXVolume
            : PlayerPrefs.GetFloat(AudioManager.SFX_VOL_KEY, 0.8f);

        if (bgmSlider != null)
        {
            bgmSlider.SetValueWithoutNotify(bgm);
            bgmSlider.onValueChanged.AddListener(OnBGMChanged);
        }

        if (sfxSlider != null)
        {
            sfxSlider.SetValueWithoutNotify(sfx);
            sfxSlider.onValueChanged.AddListener(OnSFXChanged);
        }
    }

    private void OnBGMChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetBGMVolume(value);
        else
        {
            PlayerPrefs.SetFloat(AudioManager.BGM_VOL_KEY, value);
            PlayerPrefs.Save();
        }
    }

    private void OnSFXChanged(float value)
    {
        if (AudioManager.Instance != null)
            AudioManager.Instance.SetSFXVolume(value);
        else
        {
            PlayerPrefs.SetFloat(AudioManager.SFX_VOL_KEY, value);
            PlayerPrefs.Save();
        }
    }

    public void StartGame()
    {
        SceneLoader.Load(gameplaySceneName);
    }

    public void ResetRecord()
    {
        SaveSystem.ResetData();
        RefreshRecord();
    }

    public void QuitGame()
    {
#if UNITY_EDITOR
        Debug.Log("QuitGame dipanggil (di Editor tidak menutup aplikasi).");
#endif
        Application.Quit();
    }

    private string FormatTime(float seconds)
    {
        int mins = Mathf.FloorToInt(seconds / 60f);
        int secs = Mathf.FloorToInt(seconds % 60f);
        return $"{mins:00}:{secs:00}";
    }
}