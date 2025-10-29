using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IDropHandler
{
    // Drag and drop
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0)
        {
            InventoryItems inventoryItem = eventData.pointerDrag.GetComponent<InventoryItems>();
            // Kiểm tra parent cũ (parentAfterDrag) có phải equipment slot không
            InventorySlotEquipment equipmentSlot = null;
            if (inventoryItem.parentAfterDrag != null)
                equipmentSlot = inventoryItem.parentAfterDrag.GetComponent<InventorySlotEquipment>();
            if (equipmentSlot != null)
            {
                equipmentSlot.UnequipItem();
            }
            inventoryItem.parentAfterDrag = transform;
        }
    }
}
