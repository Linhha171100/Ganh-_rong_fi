using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Equipment slot chỉ nhận đúng loại item (AccessoryType)
public class InventorySlotEquipment : MonoBehaviour, IDropHandler
{
    [Header("Equipment Slot Type")]
    public AccessoryType slotType; // Loại slot (Hat, Shirt, ...)

    [Header("UI")]
    public Image equippedImage; // Image hiển thị vật phẩm đã trang bị
    [Tooltip("Image nền/slot để đổi sprite khi trang bị (để trống sẽ dùng equippedImage)")]
    public Image slotImage;
    [Tooltip("Sprite hiển thị khi slot trống (empty state)")]
    public Sprite emptySlotSprite;

    [HideInInspector] public CharacterItems equippedItem;

    public void OnDrop(PointerEventData eventData)
    {
        InventoryItems inventoryItem = eventData.pointerDrag.GetComponent<InventoryItems>();
        if (inventoryItem != null && inventoryItem.characterItem != null)
        {
            // Kiểm tra loại item có phù hợp slot không
            if (inventoryItem.characterItem.AccessoryType == slotType)
            {
                EquipItem(inventoryItem.characterItem);
                // Chuyển item sang đúng slot equipment (Character slot)
                inventoryItem.transform.SetParent(this.transform, false);
                inventoryItem.transform.localPosition = Vector3.zero;
                inventoryItem.transform.localScale = Vector3.one;
            }
            else
            {
                Debug.LogWarning($"Item loại {inventoryItem.characterItem.AccessoryType} không phù hợp slot {slotType}");
            }
        }
    }

    // Trang bị item lên slot
    public void EquipItem(CharacterItems item)
    {
        equippedItem = item;
        // Đổi ảnh slot (ưu tiên slotImage nếu có, nếu không dùng equippedImage)
        Image targetImage = slotImage != null ? slotImage : equippedImage;
        if (targetImage != null)
        {
            targetImage.sprite = item.image;
            targetImage.enabled = true;
        }
        // Cộng bonus khi trang bị
        if (CharacterManager.Instance != null)
            CharacterManager.Instance.ApplyItemBonus(item);
    }

    // Bỏ trang bị (có thể gọi từ UI)
    public void UnequipItem()
    {
        // Trừ bonus khi bỏ trang bị
        if (equippedItem != null && CharacterManager.Instance != null)
            CharacterManager.Instance.RemoveItemBonus(equippedItem);
        equippedItem = null;
        Image targetImage = slotImage != null ? slotImage : equippedImage;
        if (targetImage != null)
        {
            if (emptySlotSprite != null)
            {
                targetImage.sprite = emptySlotSprite;
                targetImage.enabled = true;
            }
            else
            {
                targetImage.sprite = null;
                targetImage.enabled = false;
            }
        }
    }
}
