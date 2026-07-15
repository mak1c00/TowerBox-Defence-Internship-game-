using UnityEngine;
using UnityEngine.UI;

public class AudioSettingsUI : MonoBehaviour
{
    public GameObject panelRoot;
    public Slider musicVolumeSlider;
    public Slider sfxVolumeSlider;
    public Button closeButton;

    private bool suppressSliderEvents;

    private void Awake()
    {
        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.minValue = 0f;
            musicVolumeSlider.maxValue = 1f;
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.minValue = 0f;
            sfxVolumeSlider.maxValue = 1f;
            sfxVolumeSlider.onValueChanged.AddListener(SetSfxVolume);
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

        Refresh();
    }

    private void OnEnable()
    {
        Refresh();
    }

    public void Show()
    {
        Refresh();

        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    public void Refresh()
    {
        suppressSliderEvents = true;

        if (musicVolumeSlider != null)
        {
            musicVolumeSlider.value = SoundManager.Instance != null
                ? SoundManager.Instance.musicVolume
                : SoundManager.GetSavedMusicVolume();
        }

        if (sfxVolumeSlider != null)
        {
            sfxVolumeSlider.value = SoundManager.Instance != null
                ? SoundManager.Instance.sfxVolume
                : SoundManager.GetSavedSfxVolume();
        }

        suppressSliderEvents = false;
    }

    private void SetMusicVolume(float value)
    {
        if (suppressSliderEvents)
        {
            return;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetMusicVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(SoundManager.MusicVolumePrefsKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }

    private void SetSfxVolume(float value)
    {
        if (suppressSliderEvents)
        {
            return;
        }

        if (SoundManager.Instance != null)
        {
            SoundManager.Instance.SetSfxVolume(value);
        }
        else
        {
            PlayerPrefs.SetFloat(SoundManager.SfxVolumePrefsKey, Mathf.Clamp01(value));
            PlayerPrefs.Save();
        }
    }
}
