using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.EventSystems;

// Chức năng kéo thả item qua các InventorySlot trong inventory
public class inventorySlots : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0)
        {
            inventoryItem item = eventData.pointerDrag.GetComponent<inventoryItem>();
            item.parentAfterDrag = transform;
        }
    }
}
