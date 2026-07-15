using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BuildMenuUI : MonoBehaviour
{
    public GameObject panelRoot;
    public Transform buttonsRoot;
    public Button[] optionButtons;
    public TMP_Text[] optionTexts;
    public Button closeButton;

    private void Awake()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }
    }

    public void Show(TowerBuildSpot spot, List<BuildOption> options, BuildManager manager)
    {
        EnsureButtons();

        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        for (int i = 0; i < optionButtons.Length; i++)
        {
            Button button = optionButtons[i];

            if (button == null)
            {
                continue;
            }

            BuildOption option = options != null && i < options.Count ? options[i] : null;
            button.onClick.RemoveAllListeners();
            button.gameObject.SetActive(option != null);

            if (option == null)
            {
                SetButtonText(i, string.Empty);
                continue;
            }

            BuildOption capturedOption = option;
            TowerBuildSpot capturedSpot = spot;
            BuildManager capturedManager = manager;

            button.interactable = capturedManager != null
                && capturedSpot != null
                && capturedSpot.CanBuild()
                && capturedManager.CanAfford(capturedOption.cost);

            button.onClick.AddListener(delegate
            {
                capturedManager.TryBuildTower(capturedSpot, capturedOption);
            });

            SetButtonText(i, GetOptionText(option));
        }
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }

    private void EnsureButtons()
    {
        if ((optionButtons == null || optionButtons.Length == 0) && buttonsRoot != null)
        {
            optionButtons = buttonsRoot.GetComponentsInChildren<Button>(true);
        }
    }

    private string GetOptionText(BuildOption option)
    {
        string label = string.IsNullOrEmpty(option.optionName)
            ? option.prefab != null ? option.prefab.name : "Build"
            : option.optionName;

        string costText = option.cost != null ? option.cost.ToReadableString() : "Free";
        return label + "\n" + costText;
    }

    private void SetButtonText(int index, string text)
    {
        TMP_Text label = null;

        if (optionTexts != null && index >= 0 && index < optionTexts.Length)
        {
            label = optionTexts[index];
        }

        if (label == null && optionButtons != null && index >= 0 && index < optionButtons.Length && optionButtons[index] != null)
        {
            label = optionButtons[index].GetComponentInChildren<TMP_Text>(true);
        }

        if (label != null)
        {
            label.text = text;
        }
    }
}
