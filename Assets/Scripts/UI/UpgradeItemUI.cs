using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradeItemUI : MonoBehaviour
{
    public UpgradeType upgradeType;
    public string displayName;
    public int baseCost = 1;
    public int costPerLevel = 1;
    public TMP_Text nameText;
    public TMP_Text levelText;
    public TMP_Text costText;
    public Button buyButton;
    public Image iconPlaceholder;

    private void Awake()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(Buy);
        }

        Refresh();
    }

    public void Refresh()
    {
        int level = UpgradeSaveManager.GetUpgradeLevel(upgradeType);
        bool isMaxed = UpgradeSaveManager.IsMaxLevel(upgradeType);
        int cost = GetCost(level);

        if (nameText != null)
        {
            nameText.text = string.IsNullOrEmpty(displayName) ? upgradeType.ToString() : displayName;
        }

        if (levelText != null)
        {
            levelText.text = "Level " + level + "/" + UpgradeSaveManager.MaxLevel;
        }

        if (costText != null)
        {
            costText.text = isMaxed ? "MAX" : "Cost: " + cost + " star";
        }

        if (buyButton != null)
        {
            buyButton.interactable = !isMaxed && StarManager.TotalStars >= cost;
        }
    }

    private void Buy()
    {
        int level = UpgradeSaveManager.GetUpgradeLevel(upgradeType);

        if (UpgradeSaveManager.TryBuyUpgrade(upgradeType, GetCost(level)))
        {
            SoundManager.Instance?.PlayUpgrade();

            UpgradeMenuUI menu = GetComponentInParent<UpgradeMenuUI>();

            if (menu != null)
            {
                menu.Refresh();
            }
            else
            {
                Refresh();
            }
        }
    }

    private int GetCost(int currentLevel)
    {
        return Mathf.Max(0, baseCost + currentLevel * costPerLevel);
    }
}
