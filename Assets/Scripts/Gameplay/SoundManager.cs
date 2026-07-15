using UnityEngine;

public class SoundManager : MonoBehaviour
{
    public const string MusicVolumePrefsKey = "MusicVolume";
    public const string SfxVolumePrefsKey = "SfxVolume";

    public static SoundManager Instance { get; private set; }

    public AudioSource sfxSource;
    public AudioSource musicSource;
    public bool dontDestroyOnLoad;

    public AudioClip heroHitClip;
    public AudioClip enemyHitClip;
    public AudioClip towerBuildClip;
    public AudioClip towerShootClip;
    public AudioClip backgroundMusicClip;
    public AudioClip meteorClip;
    public AudioClip summonHelpersClip;
    public AudioClip upgradeClip;

    [Range(0f, 1f)] public float musicVolume = 1f;
    [Range(0f, 1f)] public float sfxVolume = 1f;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            if (Instance.gameObject.scene == gameObject.scene)
            {
                Destroy(gameObject);
                return;
            }

            Destroy(Instance.gameObject);
        }

        Instance = this;

        if (dontDestroyOnLoad)
        {
            DontDestroyOnLoad(gameObject);
        }

        EnsureSources();
        LoadSavedVolumes();
        ApplyVolumes();
    }

    private void Start()
    {
        PlayMusic();
    }

    private void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }

    public void SetMusicVolume(float volume)
    {
        musicVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(MusicVolumePrefsKey, musicVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public void SetSfxVolume(float volume)
    {
        sfxVolume = Mathf.Clamp01(volume);
        PlayerPrefs.SetFloat(SfxVolumePrefsKey, sfxVolume);
        PlayerPrefs.Save();
        ApplyVolumes();
    }

    public static float GetSavedMusicVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(MusicVolumePrefsKey, 1f));
    }

    public static float GetSavedSfxVolume()
    {
        return Mathf.Clamp01(PlayerPrefs.GetFloat(SfxVolumePrefsKey, 1f));
    }

    public void PlayHeroHit()
    {
        PlaySfx(heroHitClip);
    }

    public void PlayEnemyHit()
    {
        PlaySfx(enemyHitClip);
    }

    public void PlayTowerBuild()
    {
        PlaySfx(towerBuildClip);
    }

    public void PlayTowerShoot()
    {
        PlaySfx(towerShootClip);
    }

    public void PlayMeteor()
    {
        PlaySfx(meteorClip);
    }

    public void PlaySummonHelpers()
    {
        PlaySfx(summonHelpersClip);
    }

    public void PlayUpgrade()
    {
        PlaySfx(upgradeClip);
    }

    public void PlayMusic()
    {
        EnsureSources();

        if (musicSource == null || backgroundMusicClip == null)
        {
            return;
        }

        if (musicSource.clip == backgroundMusicClip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.clip = backgroundMusicClip;
        musicSource.loop = true;
        musicSource.volume = musicVolume;
        musicSource.Play();
    }

    private void PlaySfx(AudioClip clip)
    {
        EnsureSources();

        if (sfxSource != null && clip != null)
        {
            sfxSource.PlayOneShot(clip);
        }
    }

    private void EnsureSources()
    {
        if (sfxSource == null)
        {
            sfxSource = GetComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        sfxSource.playOnAwake = false;

        if (musicSource == null)
        {
            AudioSource[] sources = GetComponents<AudioSource>();

            if (sources.Length > 1)
            {
                musicSource = sources[1];
            }
            else
            {
                musicSource = gameObject.AddComponent<AudioSource>();
            }
        }

        musicSource.playOnAwake = false;
        musicSource.loop = true;
    }

    private void LoadSavedVolumes()
    {
        musicVolume = GetSavedMusicVolume();
        sfxVolume = GetSavedSfxVolume();
    }

    private void ApplyVolumes()
    {
        EnsureSources();

        if (musicSource != null)
        {
            musicSource.volume = musicVolume;
        }

        if (sfxSource != null)
        {
            sfxSource.volume = sfxVolume;
        }
    }
}
