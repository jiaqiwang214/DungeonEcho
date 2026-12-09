using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance
    {
        get;
        private set;
    }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource bgmSource;
    [SerializeField] private AudioSource sfxSource;

    [Header("Background Music")]
    [SerializeField] private AudioClip dungeonBGM;

    [Header("Sound Effects")]
    [SerializeField] private AudioClip shoot;
    [SerializeField] private AudioClip enemyHit;
    [SerializeField] private AudioClip enemyDeath;
    [SerializeField] private AudioClip playerHit;
    [SerializeField] private AudioClip coin;
    [SerializeField] private AudioClip levelUp;
    [SerializeField] private AudioClip bossSpawn;
    [SerializeField] private AudioClip gameOver;
    [SerializeField] private AudioClip buttonClick;

    [Header("Volume Settings")]
    [Range(0f, 1f)]
    [SerializeField] private float musicVolume = 0.3f;

    [Range(0f, 1f)]
    [SerializeField] private float sfxVolume = 0.7f;

    public float MusicVolume => musicVolume;
    public float SFXVolume => sfxVolume;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        musicVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat("MusicVolume", musicVolume)
        );

        sfxVolume = Mathf.Clamp01(
            PlayerPrefs.GetFloat("SFXVolume", sfxVolume)
        );

        if (bgmSource != null)
            bgmSource.volume = musicVolume;

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;
    }

    private void Start()
    {
        PlayBGM();
    }

    private void OnDestroy()
    {
        if (Instance == this)
            Instance = null;
    }

    public void PlayBGM()
    {
        if (bgmSource == null || dungeonBGM == null)
            return;

        bgmSource.clip = dungeonBGM;
        bgmSource.loop = true;

        if (!bgmSource.isPlaying)
            bgmSource.Play();
    }

    public void StopBGM()
    {
        if (bgmSource != null)
            bgmSource.Stop();
    }

    private void PlaySFX(
        AudioClip clip,
        float volumeScale = 1f)
    {
        if (clip == null || sfxSource == null)
            return;

        sfxSource.PlayOneShot(
            clip, volumeScale
        );
    }

    public void PlayShoot()
    {
        PlaySFX(shoot, 0.5f);
    }

    public void PlayEnemyHit()
    {
        PlaySFX(enemyHit, 0.6f);
    }

    public void PlayEnemyDeath()
    {
        PlaySFX(enemyDeath);
    }

    public void PlayPlayerHit()
    {
        PlaySFX(playerHit);
    }

    public void PlayCoin()
    {
        PlaySFX(coin);
    }

    public void PlayLevelUp()
    {
        PlaySFX(levelUp);
    }

    public void PlayBossSpawn()
    {
        PlaySFX(bossSpawn);
    }

    public void PlayGameOver()
    {
        PlaySFX(gameOver);
    }

    public void PlayButtonClick()
    {
        PlaySFX(buttonClick, 0.6f);
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);

        if (bgmSource != null)
            bgmSource.volume = musicVolume;

        PlayerPrefs.SetFloat(
            "MusicVolume", musicVolume
        );

        PlayerPrefs.Save();
    }

    public void SetSFXVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);

        if (sfxSource != null)
            sfxSource.volume = sfxVolume;

        PlayerPrefs.SetFloat(
            "SFXVolume", sfxVolume
        );

        PlayerPrefs.Save();
    }
}
