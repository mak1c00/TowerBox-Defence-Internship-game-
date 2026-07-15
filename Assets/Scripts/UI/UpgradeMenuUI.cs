using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class UpgradeMenuUI : MonoBehaviour
{
    public TMP_Text starsText;
    public UpgradeItemUI[] items;
    public Button backButton;
    public string backSceneName = "world map";

    private void Awake()
    {
        if (backButton != null)
        {
            backButton.onClick.AddListener(GoBack);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (starsText != null)
        {
            starsText.text = "Stars: " + StarManager.TotalStars;
        }

        if (items == null)
        {
            return;
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] != null)
            {
                items[i].Refresh();
            }
        }
    }

    public void GoBack()
    {
        if (string.IsNullOrEmpty(backSceneName))
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(backSceneName);
    }
}
