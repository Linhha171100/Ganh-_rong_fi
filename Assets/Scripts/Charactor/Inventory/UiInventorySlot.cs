using UnityEngine;
using UnityEngine.UI;

public class UIInventorySlot : MonoBehaviour
{
    [Header("UI Elements")]
    public Image icon;
    public Text quantityText;

    public void SetSlot(Item item, int quantity)
    {
        if (item != null)
        {
            icon.sprite = item.image;
            icon.enabled = true;

            quantityText.text = item.stackable ? quantity.ToString() : "";
        }
        else
        {
            icon.sprite = null;
            icon.enabled = false;
            quantityText.text = "";
        }
    }
}
