using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventorySlotUI : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler, IPointerClickHandler
{
    [Header("UI Components")]
    public Image itemIcon;  // CHỈ cần Image component để hiển thị item
    
    private ItemData currentItem;
    private bool isQuickSlot = false;
    private int quickSlotIndex = -1;
    private int inventorySlotIndex = -1; // For inventory slots
    private Canvas canvas;
    private CanvasGroup canvasGroup;
    
    void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }
    
    public void InitAsQuickSlot(int slotIndex)
    {
        isQuickSlot = true;
        quickSlotIndex = slotIndex;
        
        // Load equipped item if any
        var manager = InventoryManager.Instance;
        if (manager != null)
        {
            // Load from saveData.quickSlots[slotIndex]
            // This would require accessing saveData - simplified for now
        }
    }
    
    public void InitAsInventorySlot(int slotIndex)
    {
        isQuickSlot = false;
        inventorySlotIndex = slotIndex;
        
        // Bắt đầu với slot trống
        SetItem(null);
    }
    
    public void SetItem(ItemData item)
    {
        currentItem = item;
        
        if (item != null)
        {
            if (itemIcon != null)
            {
                itemIcon.sprite = item.itemIcon;  // Lấy sprite từ ScriptableObject
                itemIcon.enabled = true;
                itemIcon.color = Color.white;     // Đảm bảo hiển thị rõ
            }
            Debug.Log($"🎨 Set item: {item.itemName} → Sprite: {item.itemIcon?.name}");
        }
        else
        {
            if (itemIcon != null)
            {
                itemIcon.sprite = null;
                itemIcon.enabled = false;
            }
        }
    }
    
    public bool HasItem() => currentItem != null;
    
    public string GetItemName() => currentItem?.itemName ?? "Empty";
    
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null) return; // Cho phép cả inventory và quick slots drag
        
        canvasGroup.alpha = 0.6f;
        canvasGroup.blocksRaycasts = false;
        
        Debug.Log($"🖱️ Started dragging: {currentItem.itemName}");
    }
    
    public void OnDrag(PointerEventData eventData)
    {
        if (currentItem == null) return; // Cho phép cả inventory và quick slots drag
        
        transform.position = eventData.position;
    }
    
    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentItem == null) return;
        
        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
        
        // Reset position if not dropped on valid target
        transform.localPosition = Vector3.zero;
    }
    
    public void OnDrop(PointerEventData eventData)
    {
        if (!isQuickSlot) return;
        
        var draggedSlot = eventData.pointerDrag?.GetComponent<InventorySlotUI>();
        if (draggedSlot?.currentItem == null) return;
        
        // Check if item can be equipped
        if (!draggedSlot.currentItem.CanBeEquipped)
        {
            Debug.Log("This item cannot be equipped!");
            return;
        }
        
        // Equip item to quick slot
        SetItem(draggedSlot.currentItem);
        InventoryManager.Instance?.EquipToQuickSlot(currentItem.id, quickSlotIndex);
        
        Debug.Log($"Equipped {currentItem.itemName} to quick slot {quickSlotIndex + 1}");
    }
    
    public void OnPointerClick(PointerEventData eventData)
    {
        if (isQuickSlot && currentItem != null)
        {
            // Remove from quick slot
            InventoryManager.Instance?.UnequipQuickSlot(quickSlotIndex);
            SetItem(null);
            Debug.Log($"Unequipped item from quick slot {quickSlotIndex + 1}");
        }
    }
}
