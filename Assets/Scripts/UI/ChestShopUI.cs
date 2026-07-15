using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestShopUI : MonoBehaviour
{
    public GameObject panelRoot;
    public TMP_Text titleText;
    public Button closeButton;
    public ChestShopItemUI[] shopItems;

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
            titleText.text = "Chest Shop";
        }

        if (shopItems == null)
        {
            return;
        }

        for (int i = 0; i < shopItems.Length; i++)
        {
            if (shopItems[i] != null)
            {
                shopItems[i].Refresh();
            }
        }
    }
}
