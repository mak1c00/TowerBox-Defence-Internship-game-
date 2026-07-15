using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EntityInfoPanelUI : MonoBehaviour
{
    public static EntityInfoPanelUI Instance { get; private set; }

    public GameObject panelRoot;
    public TMP_Text titleText;
    public TMP_Text descriptionText;
    public TMP_Text statsText;
    public Image iconImage;

    private void Awake()
    {
        Instance = this;
        Hide();
    }

    public void Show(string title, string description, string stats, Sprite icon = null)
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(true);
        }

        if (titleText != null)
        {
            titleText.text = title;
        }

        if (descriptionText != null)
        {
            descriptionText.text = description;
        }

        if (statsText != null)
        {
            statsText.text = stats;
        }

        if (iconImage != null)
        {
            iconImage.sprite = icon;
            iconImage.enabled = icon != null;
        }
    }

    public void Hide()
    {
        if (panelRoot != null)
        {
            panelRoot.SetActive(false);
        }
    }
}
