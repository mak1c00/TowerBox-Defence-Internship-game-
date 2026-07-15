using TMPro;
using UnityEngine;

public class LevelUI : MonoBehaviour
{
    public LevelManager levelManager;
    public ResourceManager resourceManager;
    public WaveManager waveManager;

    public TMP_Text livesText;
    public TMP_Text goldText;
    public TMP_Text woodText;
    public TMP_Text stoneText;
    public TMP_Text waveText;

    private void OnEnable()
    {
        Subscribe();
        UpdateAll();
    }

    private void OnDisable()
    {
        Unsubscribe();
    }

    private void Subscribe()
    {
        if (levelManager != null)
        {
            levelManager.OnLivesChanged += UpdateLives;
        }

        if (resourceManager != null)
        {
            resourceManager.OnResourcesChanged += UpdateResources;
        }

        if (waveManager != null)
        {
            waveManager.OnWaveChanged += UpdateWave;
        }
    }

    private void Unsubscribe()
    {
        if (levelManager != null)
        {
            levelManager.OnLivesChanged -= UpdateLives;
        }

        if (resourceManager != null)
        {
            resourceManager.OnResourcesChanged -= UpdateResources;
        }

        if (waveManager != null)
        {
            waveManager.OnWaveChanged -= UpdateWave;
        }
    }

    private void UpdateAll()
    {
        UpdateLives();
        UpdateResources();
        UpdateWave();
    }

    private void UpdateLives()
    {
        if (livesText != null && levelManager != null)
        {
            livesText.text = "Lives: " + levelManager.CurrentLives;
        }
    }

    private void UpdateResources()
    {
        if (resourceManager == null)
        {
            return;
        }

        if (goldText != null)
        {
            goldText.text = "Gold: " + resourceManager.CurrentGold;
        }

        if (woodText != null)
        {
            woodText.text = "" + resourceManager.CurrentWood;
        }

        if (stoneText != null)
        {
            stoneText.text = "" + resourceManager.CurrentStone;
        }
    }

    private void UpdateWave()
    {
        if (waveText != null && waveManager != null)
        {
            waveText.text = "Wave: " + waveManager.CurrentWaveNumber + "/" + waveManager.TotalWaves;
        }
    }
}
