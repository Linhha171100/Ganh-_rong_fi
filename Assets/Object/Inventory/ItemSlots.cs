using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using Game.Inventory;

// ItemSlot class - Drag & Drop
public class ItemSlot : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    [Header("UI References")]
    public Image itemIcon;
    public TextMeshProUGUI quantityText;

    [Header("Settings")]
    public bool isAccessorySlot = false;
    public SimpleInventory inventory;

    private object currentItem; // Can be DBAccessory.AccessoryDefinition or DBMaterial.MaterialDefinition
    private int currentQuantity;
    private Transform originalParent;
    private Canvas canvas;
    private GraphicRaycaster raycaster;
    private Transform parentAfterDrag;

    void Awake()
    {
    canvas = GetComponentInParent<Canvas>();
    raycaster = canvas.GetComponent<GraphicRaycaster>();
    }

    public void SetupAccessory(DBAccessory.AccessoryDefinition accessory, int quantity)
    {
        currentItem = accessory;
        currentQuantity = quantity;
        UpdateUI();
    }

    public void SetupMaterial(DBMaterial.MaterialDefinition material, int quantity)
    {
        currentItem = material;
        currentQuantity = quantity;
        UpdateUI();
    }

    void UpdateUI()
    {
        if (currentItem == null)
        {
            if (itemIcon != null)
            {
                itemIcon.sprite = null;
                itemIcon.gameObject.SetActive(false);
            }
            if (quantityText != null)
            {
                quantityText.gameObject.SetActive(false);
            }
            return;
        }

        Sprite thumbnail = null;
        if (currentItem is DBAccessory.AccessoryDefinition accessory)
        {
            thumbnail = accessory.thumbnail;
        }
        else if (currentItem is DBMaterial.MaterialDefinition material)
        {
            thumbnail = material.thumbnail;
        }

        if (itemIcon != null && thumbnail != null)
        {
            itemIcon.sprite = thumbnail;
            itemIcon.gameObject.SetActive(true);
        }

        if (quantityText != null)
        {
            if (currentQuantity > 1)
            {
                quantityText.text = currentQuantity.ToString();
                quantityText.gameObject.SetActive(true);
            }
            else
            {
                quantityText.gameObject.SetActive(false);
            }
        }
    }

    // Drag & Drop
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;
        
        // Chỉ tắt raycast, không thay đổi parent
        itemIcon.raycastTarget = false;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;
        // Di chuyển icon theo chuột
        itemIcon.transform.position = eventData.position;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;

        // Bật lại raycast
        itemIcon.raycastTarget = true;
        
        // Trả icon về vị trí ban đầu trong slot
        itemIcon.transform.localPosition = Vector3.zero;

        // Tìm slot đích
        var results = new List<RaycastResult>();
        raycaster.Raycast(eventData, results);

        ItemSlot targetSlot = null;
        foreach (var result in results)
        {
            targetSlot = result.gameObject.GetComponent<ItemSlot>();
            if (targetSlot != null && targetSlot != this)
                break;
        }

        // Chỉ chuyển dữ liệu nếu thả vào slot khác và slot đó trống
        if (targetSlot != null && targetSlot.currentItem == null && CanDropOnSlot(targetSlot))
        {
            // Chuyển dữ liệu sang slot mới
            if (currentItem is DBAccessory.AccessoryDefinition accessory)
            {
                targetSlot.SetupAccessory(accessory, currentQuantity);
            }
            else if (currentItem is DBMaterial.MaterialDefinition material)
            {
                targetSlot.SetupMaterial(material, currentQuantity);
            }
            
            // Clear slot cũ
            ClearSlot();
        }
        // Nếu không thả vào slot hợp lệ, giữ nguyên - không cần làm gì thêm
    }

    public void OnDrop(PointerEventData eventData) {
        
    }
    // OnDrop không cần xử lý gì, logic đã nằm trong OnEndDrag

    bool CanDropOnSlot(ItemSlot targetSlot)
    {
        if (targetSlot == null || currentItem == null) return false;

        // Check if item type matches slot type
        bool isCurrentAccessory = currentItem is DBAccessory.AccessoryDefinition;
        if (isAccessorySlot && !isCurrentAccessory) return false;
        if (!isAccessorySlot && isCurrentAccessory) return false;

        return true;
    }

    void SwapItems(ItemSlot targetSlot)
    {
        var targetItem = targetSlot.currentItem;
        var targetQuantity = targetSlot.currentQuantity;

        // Swap based on item type
        if (currentItem is DBAccessory.AccessoryDefinition currentAccessory)
        {
            if (targetItem is DBAccessory.AccessoryDefinition targetAccessory)
            {
                targetSlot.SetupAccessory(targetAccessory, targetQuantity);
                SetupAccessory(currentAccessory, currentQuantity);
            }
        }
        else if (currentItem is DBMaterial.MaterialDefinition currentMaterial)
        {
            if (targetItem is DBMaterial.MaterialDefinition targetMaterial)
            {
                targetSlot.SetupMaterial(targetMaterial, targetQuantity);
                SetupMaterial(currentMaterial, currentQuantity);
            }
        }
    }

    public void ClearSlot()
    {
        currentItem = null;
        currentQuantity = 0;
        UpdateUI();
    }
}