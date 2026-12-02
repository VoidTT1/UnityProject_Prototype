using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ShopUI : MonoBehaviour
{
    [SerializeField] private Shop shop;

    [SerializeField] private Image icon;
    [SerializeField] private TMP_Text amount;

    public void Refresh()
    {
        var slot = shop.SellSlot;

        if (slot.IsEmpty)
        {
            icon.enabled = false;
            amount.text = "";
        }
        else
        {
            icon.enabled = true;
            icon.sprite = slot.item.icon;
            amount.text = slot.count.ToString();
        }
    }
}