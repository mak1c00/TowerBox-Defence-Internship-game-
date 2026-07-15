using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestOpeningUI : MonoBehaviour
{
    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text resultText;
    public TMP_Text chestCountText;
    public Button openBasicButton;
    public Button openRareButton;
    public Button openLegendaryButton;
    public Button openTowerButton;
    public Button openHeroButton;
    public Button closeButton;
    public Image chestImagePlaceholder;
    public Image rewardIconPlaceholder;

    private Coroutine openRoutine;

    private void Awake()
    {
        WireButtons();
        Refresh();
    }

    public void Show()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        Refresh();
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
        if (titleText != null)
        {
            titleText.text = "Chests";
        }

        if (chestCountText != null)
        {
            chestCountText.text = "Basic: " + LootBoxManager.GetChestCount(ChestType.Basic)
                + "  Rare: " + LootBoxManager.GetChestCount(ChestType.Rare)
                + "  Legendary: " + LootBoxManager.GetChestCount(ChestType.Legendary)
                + "\nTower: " + LootBoxManager.GetChestCount(ChestType.Tower)
                + "  Hero: " + LootBoxManager.GetChestCount(ChestType.Hero);
        }

        SetButtonInteractable(openBasicButton, LootBoxManager.GetChestCount(ChestType.Basic) > 0);
        SetButtonInteractable(openRareButton, LootBoxManager.GetChestCount(ChestType.Rare) > 0);
        SetButtonInteractable(openLegendaryButton, LootBoxManager.GetChestCount(ChestType.Legendary) > 0);
        SetButtonInteractable(openTowerButton, LootBoxManager.GetChestCount(ChestType.Tower) > 0);
        SetButtonInteractable(openHeroButton, LootBoxManager.GetChestCount(ChestType.Hero) > 0);
    }

    public void OpenChest(ChestType type)
    {
        if (openRoutine != null || LootBoxManager.GetChestCount(type) <= 0)
        {
            return;
        }

        LootReward reward = LootBoxManager.OpenChest(type);

        if (reward == null)
        {
            Refresh();
            return;
        }

        openRoutine = StartCoroutine(ShowRewardRoutine(reward));
    }

    private IEnumerator ShowRewardRoutine(LootReward reward)
    {
        if (resultText != null)
        {
            resultText.text = "Opening...";
        }

        if (rewardIconPlaceholder != null)
        {
            rewardIconPlaceholder.enabled = false;
        }

        yield return PulseImage(chestImagePlaceholder);

        if (rewardIconPlaceholder != null)
        {
            rewardIconPlaceholder.enabled = true;
            rewardIconPlaceholder.color = GetRarityColor(reward.rarity);
        }

        if (resultText != null)
        {
            string rarityName = LootBoxManager.GetRarityDisplayName(reward.rarity);
            string itemName = LootBoxManager.GetItemDisplayName(reward.itemType);
            resultText.text = reward.isDuplicate
                ? "Duplicate " + rarityName + " " + itemName + ": +" + reward.duplicateStarsReward + " star"
                : rarityName + " " + itemName + " unlocked!";
        }

        Refresh();
        openRoutine = null;
    }

    private IEnumerator PulseImage(Image image)
    {
        if (image == null)
        {
            yield return new WaitForSeconds(0.25f);
            yield break;
        }

        Transform imageTransform = image.transform;
        Vector3 startScale = imageTransform.localScale;
        Vector3 pulseScale = startScale * 1.15f;
        float duration = 0.25f;
        float elapsed = 0f;

        while (elapsed < duration)
        {
            elapsed += Time.unscaledDeltaTime;
            float t = Mathf.Clamp01(elapsed / duration);
            imageTransform.localScale = Vector3.Lerp(startScale, pulseScale, Mathf.Sin(t * Mathf.PI));
            yield return null;
        }

        imageTransform.localScale = startScale;
    }

    private void WireButtons()
    {
        if (openBasicButton != null)
        {
            openBasicButton.onClick.AddListener(() => OpenChest(ChestType.Basic));
        }

        if (openRareButton != null)
        {
            openRareButton.onClick.AddListener(() => OpenChest(ChestType.Rare));
        }

        if (openLegendaryButton != null)
        {
            openLegendaryButton.onClick.AddListener(() => OpenChest(ChestType.Legendary));
        }

        if (openTowerButton != null)
        {
            openTowerButton.onClick.AddListener(() => OpenChest(ChestType.Tower));
        }

        if (openHeroButton != null)
        {
            openHeroButton.onClick.AddListener(() => OpenChest(ChestType.Hero));
        }

        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }
    }

    private void SetButtonInteractable(Button button, bool interactable)
    {
        if (button != null)
        {
            button.interactable = interactable;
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
