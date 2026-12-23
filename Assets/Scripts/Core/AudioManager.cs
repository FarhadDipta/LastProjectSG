using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources (kosong = dibuat otomatis)")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Clips (opsional, isi sesuai file di Assets/Audio)")]
    [SerializeField] private AudioClip bgmGameplay;
    [SerializeField] private AudioClip sfxShoot;
    [SerializeField] private AudioClip sfxEnemyHit;
    [SerializeField] private AudioClip sfxEnemyDie;
    [SerializeField] private AudioClip sfxPlayerHit;
    [SerializeField] private AudioClip sfxDash;
    [SerializeField] private AudioClip sfxPickup;
    [SerializeField] private AudioClip sfxLevelUp;
    [SerializeField] private AudioClip sfxWin;
    [SerializeField] private AudioClip sfxLose;

    public const string BGM_VOL_KEY = "BGMVolume";
    public const string SFX_VOL_KEY = "SFXVolume";

    public float BGMVolume { get; private set; }
    public float SFXVolume { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (bgmSource == null)
        {
            bgmSource = gameObject.AddComponent<AudioSource>();
            bgmSource.loop = true;
            bgmSource.playOnAwake = false;
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
            sfxSource.loop = false;
            sfxSource.playOnAwake = false;
        }

        BGMVolume = PlayerPrefs.GetFloat(BGM_VOL_KEY, 0.5f);
        SFXVolume = PlayerPrefs.GetFloat(SFX_VOL_KEY, 0.8f);
        bgmSource.volume = BGMVolume;
        sfxSource.volume = SFXVolume;

        PickupItem.OnExpCollected += HandleExpPickup;
        EnemyBase.OnScoreAwarded += HandleEnemyDie;
    }

    private void Start()
    {
        if (bgmGameplay != null && !bgmSource.isPlaying)
        {
            bgmSource.clip = bgmGameplay;
            bgmSource.Play();
        }
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            PickupItem.OnExpCollected -= HandleExpPickup;
            EnemyBase.OnScoreAwarded -= HandleEnemyDie;
            Instance = null;
        }
    }

    public void SetBGMVolume(float value)
    {
        BGMVolume = Mathf.Clamp01(value);
        if (bgmSource != null) bgmSource.volume = BGMVolume;
        PlayerPrefs.SetFloat(BGM_VOL_KEY, BGMVolume);
        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float value)
    {
        SFXVolume = Mathf.Clamp01(value);
        if (sfxSource != null) sfxSource.volume = SFXVolume;
        PlayerPrefs.SetFloat(SFX_VOL_KEY, SFXVolume);
        PlayerPrefs.Save();
    }

    public void PlaySFX(AudioClip clip)
    {
        if (clip != null && sfxSource != null)
            sfxSource.PlayOneShot(clip, SFXVolume);
    }

    public void PlayShoot() => PlaySFX(sfxShoot);
    public void PlayEnemyHit() => PlaySFX(sfxEnemyHit);
    public void PlayEnemyDie() => PlaySFX(sfxEnemyDie);
    public void PlayPlayerHit() => PlaySFX(sfxPlayerHit);
    public void PlayDash() => PlaySFX(sfxDash);
    public void PlayPickup() => PlaySFX(sfxPickup);
    public void PlayLevelUp() => PlaySFX(sfxLevelUp);
    public void PlayWin() => PlaySFX(sfxWin);
    public void PlayLose() => PlaySFX(sfxLose);

    private void HandleExpPickup(int _) => PlayPickup();
    private void HandleEnemyDie(int _) => PlayEnemyDie();
}