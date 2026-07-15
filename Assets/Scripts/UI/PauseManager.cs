using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class PauseManager : MonoBehaviour
{
    public GameObject pausePanel;
    public Button pauseButton;
    public Button resumeButton;
    public Button restartButton;
    public Button menuButton;
    public Button audioButton;
    public AudioSettingsUI audioSettingsUI;
    public string menuSceneName = "MainMenu";
    public bool isPaused;

    private void Awake()
    {
        WireButtons();
        SetPanelVisible(false);
        isPaused = false;
    }

    private void OnDestroy()
    {
        Time.timeScale = 1f;
    }

    public void Pause()
    {
        isPaused = true;
        Time.timeScale = 0f;
        SetPanelVisible(true);
    }

    public void Resume()
    {
        isPaused = false;
        Time.timeScale = 1f;
        SetPanelVisible(false);
    }

    public void TogglePause()
    {
        if (isPaused)
        {
            Resume();
        }
        else
        {
            Pause();
        }
    }

    public void RestartLevel()
    {
        Time.timeScale = 1f;
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void GoToMenu()
    {
        if (string.IsNullOrEmpty(menuSceneName))
        {
            Debug.LogWarning("PauseManager needs a menu scene name.", this);
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(menuSceneName);
    }

    private void WireButtons()
    {
        if (pauseButton != null)
        {
            pauseButton.onClick.AddListener(TogglePause);
        }

        if (resumeButton != null)
        {
            resumeButton.onClick.AddListener(Resume);
        }

        if (restartButton != null)
        {
            restartButton.onClick.AddListener(RestartLevel);
        }

        if (menuButton != null)
        {
            menuButton.onClick.AddListener(GoToMenu);
        }

        if (audioButton != null)
        {
            audioButton.onClick.AddListener(ShowAudioSettings);
        }
    }

    private void ShowAudioSettings()
    {
        if (audioSettingsUI != null)
        {
            audioSettingsUI.Show();
        }
    }

    private void SetPanelVisible(bool visible)
    {
        if (pausePanel != null)
        {
            pausePanel.SetActive(visible);
        }
    }
}
