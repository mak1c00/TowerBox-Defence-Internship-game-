using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class LoadoutMenuUI : MonoBehaviour
{
    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text infoText;
    public Button closeButton;
    public LoadoutItemUI[] items;

    private void Awake()
    {
        if (closeButton != null)
        {
            closeButton.onClick.AddListener(Hide);
        }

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
            titleText.text = "Loadout";
        }

        if (infoText != null)
        {
            infoText.text = "Choose active rarity bonuses.";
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
}
