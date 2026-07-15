using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class WorldMapMetaUI : MonoBehaviour
{
    public Button upgradesButton;
    public Button chestsButton;
    public Button loadoutButton;
    public Button shopButton;
    public ChestOpeningUI chestOpeningUI;
    public LoadoutMenuUI loadoutMenuUI;
    public ChestShopUI chestShopUI;
    public string upgradeSceneName = "UpgradeScene";

    private void Awake()
    {
        if (upgradesButton != null)
        {
            upgradesButton.onClick.AddListener(OpenUpgrades);
        }

        if (chestsButton != null)
        {
            chestsButton.onClick.AddListener(OpenChests);
        }

        if (loadoutButton != null)
        {
            loadoutButton.onClick.AddListener(OpenLoadout);
        }

        if (shopButton != null)
        {
            shopButton.onClick.AddListener(OpenShop);
        }
    }

    public void OpenUpgrades()
    {
        if (string.IsNullOrEmpty(upgradeSceneName))
        {
            return;
        }

        Time.timeScale = 1f;
        SceneManager.LoadScene(upgradeSceneName);
    }

    public void OpenChests()
    {
        if (chestOpeningUI != null)
        {
            chestOpeningUI.Show();
        }
    }

    public void OpenLoadout()
    {
        if (loadoutMenuUI != null)
        {
            loadoutMenuUI.Show();
        }
    }

    public void OpenShop()
    {
        if (chestShopUI != null)
        {
            chestShopUI.Show();
        }
    }
}
