using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutItemUI : MonoBehaviour
{
    public LootItemType itemType;
    public TMP_Text nameText;
    public TMP_Text activeText;
    public Button commonButton;
    public Button rareButton;
    public Button legendaryButton;
    public Image iconPlaceholder;

    private void Awake()
    {
        if (commonButton != null)
        {
            commonButton.onClick.AddListener(() => SetRarity(LootRarity.Common));
        }

        if (rareButton != null)
        {
            rareButton.onClick.AddListener(() => SetRarity(LootRarity.Rare));
        }

        if (legendaryButton != null)
        {
            legendaryButton.onClick.AddListener(() => SetRarity(LootRarity.Legendary));
        }

        Refresh();
    }

    public void Refresh()
    {
        if (nameText != null)
        {
            nameText.text = LootBoxManager.GetItemDisplayName(itemType);
        }

        LootRarity activeRarity = LootBoxManager.GetActiveRarity(itemType);

        if (activeText != null)
        {
            activeText.text = "Active: " + activeRarity;
        }

        if (commonButton != null)
        {
            commonButton.interactable = true;
        }

        SetButtonState(rareButton, LootRarity.Rare);
        SetButtonState(legendaryButton, LootRarity.Legendary);

        if (iconPlaceholder != null)
        {
            iconPlaceholder.color = GetRarityColor(activeRarity);
        }
    }

    private void SetRarity(LootRarity rarity)
    {
        LootBoxManager.SetActiveRarity(itemType, rarity);
        RefreshParent();
    }

    private void SetButtonState(Button button, LootRarity rarity)
    {
        if (button == null)
        {
            return;
        }

        bool unlocked = LootBoxManager.IsUnlocked(itemType, rarity);
        button.interactable = unlocked;

        TMP_Text label = button.GetComponentInChildren<TMP_Text>();

        if (label != null)
        {
            label.text = unlocked ? rarity.ToString() : rarity + " locked";
        }
    }

    private void RefreshParent()
    {
        LoadoutMenuUI menu = GetComponentInParent<LoadoutMenuUI>();

        if (menu != null)
        {
            menu.Refresh();
        }
        else
        {
            Refresh();
        }
    }

    private Color GetRarityColor(LootRarity rarity)
    {
        if (rarity == LootRarity.Rare)
        {
            return new Color(0.2f, 0.55f, 1f, 1f);
        }

        if (rarity == LootRarity.Legendary)
        {
            return new Color(1f, 0.65f, 0.1f, 1f);
        }

        return new Color(0.75f, 0.75f, 0.75f, 1f);
    }
}
