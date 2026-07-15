using System;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class LevelManager : MonoBehaviour
{
    public int startingLives = 20;
    [SerializeField] private int currentLives;

    public WaveManager waveManager;
    public GameObject winPanel;
    public GameObject losePanel;
    public TMP_Text starsText;
    public string mainMenuSceneName = "MainMenu";
    public string mapSceneName = "Map";
    public string levelId = "Level_01";
    public bool rewardChestOnWin = true;
    public ChestType winChestType = ChestType.Basic;

    public event Action OnLivesChanged;
    public event Action OnLevelEnded;

    private bool levelEnded;
    private bool winRewardsGranted;

    public int CurrentLives
    {
        get { return currentLives; }
    }

    public int StartingLives
    {
        get { return startingLives; }
    }

    public bool IsLevelOver
    {
        get { return levelEnded; }
    }

    private void Awake()
    {
        currentLives = Mathf.Max(0, startingLives);
        winRewardsGranted = false;
        SetPanelActive(winPanel, false);
        SetPanelActive(losePanel, false);
        UpdateStarsText();
    }

    private void Start()
    {
        NotifyLivesChanged();
    }

    public void StartLevel()
    {
        levelEnded = false;
        winRewardsGranted = false;
        currentLives = Mathf.Max(0, startingLives);
        SetPanelActive(winPanel, false);
        SetPanelActive(losePanel, false);
        UpdateStarsText();
        NotifyLivesChanged();

        if (waveManager != null)
        {
            waveManager.StartNextWave();
        }
    }

    public void LoseLife(int amount)
    {
        if (levelEnded || amount <= 0)
        {
            return;
        }

        currentLives = Mathf.Max(0, currentLives - amount);
        NotifyLivesChanged();

        if (currentLives <= 0)
        {
            LoseLevel();
        }
    }

    public void WinLevel()
    {
        if (levelEnded)
        {
            return;
        }

        levelEnded = true;
        GrantWinRewards();
        SetPanelActive(losePanel, false);
        SetPanelActive(winPanel, true);
        UpdateStarsText();
        NotifyLevelEnded();
    }

    public void LoseLevel()
    {
        if (levelEnded)
        {
            return;
        }

        if (currentLives != 0)
        {
            currentLives = 0;
            NotifyLivesChanged();
        }

        levelEnded = true;
        SetPanelActive(winPanel, false);
        SetPanelActive(losePanel, true);
        UpdateStarsText();
        NotifyLevelEnded();
    }

    public void RestartLevel()
    {
        Scene currentScene = SceneManager.GetActiveScene();
        SceneManager.LoadScene(currentScene.name);
    }

    public void GoToMainMenu()
    {
        LoadSceneIfAssigned(mainMenuSceneName);
    }

    public void GoToMap()
    {
        LoadSceneIfAssigned(mapSceneName);
    }

    public int CalculateStars()
    {
        if (currentLives <= 0 || startingLives <= 0)
        {
            return 0;
        }

        float lifePercent = currentLives / (float)startingLives;

        if (lifePercent >= 0.75f)
        {
            return 3;
        }

        if (lifePercent >= 0.35f)
        {
            return 2;
        }

        return 1;
    }

    private void LoadSceneIfAssigned(string sceneName)
    {
        if (string.IsNullOrEmpty(sceneName))
        {
            Debug.LogWarning("Scene name is empty.", this);
            return;
        }

        SceneManager.LoadScene(sceneName);
    }

    private void GrantWinRewards()
    {
        if (winRewardsGranted)
        {
            return;
        }

        winRewardsGranted = true;
        StarManager.AddLevelStars(levelId, CalculateStars());

        if (rewardChestOnWin)
        {
            LootBoxManager.AddChest(winChestType, 1);
        }
    }

    private void UpdateStarsText()
    {
        if (starsText == null)
        {
            return;
        }

        int stars = CalculateStars();
        starsText.text = stars == 1 ? "1 Star" : stars + " Stars";
    }

    private void SetPanelActive(GameObject panel, bool active)
    {
        if (panel != null)
        {
            panel.SetActive(active);
        }
    }

    private void NotifyLivesChanged()
    {
        if (OnLivesChanged != null)
        {
            OnLivesChanged.Invoke();
        }
    }

    private void NotifyLevelEnded()
    {
        if (OnLevelEnded != null)
        {
            OnLevelEnded.Invoke();
        }
    }
}
