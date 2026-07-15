using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ChestShopItemUI : MonoBehaviour
{
    public ChestType chestType;
    public string displayName;
    public string priceText = "$2.99";
    public TMP_Text nameText;
    public TMP_Text priceTextField;
    public Button buyButton;
    public Image chestIconPlaceholder;

    private void Awake()
    {
        if (buyButton != null)
        {
            buyButton.onClick.AddListener(BuyPrototypeChest);
        }

        Refresh();
    }

    public void Refresh()
    {
        if (nameText != null)
        {
            nameText.text = string.IsNullOrEmpty(displayName) ? LootBoxManager.GetChestDisplayName(chestType) : displayName;
        }

        if (priceTextField != null)
        {
            priceTextField.text = priceText;
        }
    }

    private void BuyPrototypeChest()
    {
        LootBoxManager.AddChest(chestType, 1);
        Debug.Log("Prototype purchase: added chest.");

        ChestShopUI shop = GetComponentInParent<ChestShopUI>();

        if (shop != null)
        {
            shop.Refresh();
        }
    }
}
