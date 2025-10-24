using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using Game.Inventory;

/// <summary>
/// Class quản lý từng slot trong inventory UI
/// Xử lý hiển thị item, drag & drop giữa các slot
/// </summary>
public class InventoryItemAccess : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler, IDropHandler
{
    // Property kiểm tra slot có item hay không
    public bool HasItem => currentItem != null;
    [Header("UI References")]
    public Image itemIcon;              // Icon hiển thị hình ảnh item
    public TextMeshProUGUI quantityText; // Text hiển thị số lượng item

    [Header("Settings")]
    public bool isAccessorySlot = false; // Xác định slot này dành cho accessory hay material

    public bool isCartSlot = false;      // Xác định slot này dành cho cart hay không
    public SimpleInventory inventory;    // Reference đến inventory manager

    // Dữ liệu item hiện tại trong slot
    private object currentItem;          // Item hiện tại (có thể là AccessoryDefinition hoặc MaterialDefinition)
    private int currentQuantity;         // Số lượng item hiện tại
    private Transform originalParent;    // Parent gốc (không sử dụng)
    private Canvas canvas;               // Canvas chứa UI để xử lý drag
    private GraphicRaycaster raycaster;  // Raycaster để detect drop target
    private Transform parentAfterDrag;   // Parent của icon sau khi drag

    /// <summary>
    /// Khởi tạo canvas và raycaster để xử lý drag & drop
    /// </summary>
    void Awake()
    {
        canvas = GetComponentInParent<Canvas>();
        raycaster = canvas.GetComponent<GraphicRaycaster>();
    }

    /// <summary>
    /// Setup accessory cho slot này
    /// Gán dữ liệu accessory và cập nhật UI
    /// </summary>
    /// <param name="accessory">Accessory data từ DBAccessory</param>
    /// <param name="quantity">Số lượng accessory</param>
    public void SetupAccessory(DBAccessory.AccessoryDefinition accessory, int quantity)
    {
        // Nếu slot đã có item thì tìm slot trống khác để add
        if (currentItem != null)
        {
            if (inventory != null)
            {
                foreach (var slot in inventory.GetComponentsInChildren<InventoryItemAccess>())
                {
                    if (slot != this && slot.currentItem == null && slot.isAccessorySlot)
                    {
                        slot.SetupAccessory(accessory, quantity);
                        return;
                    }
                }
            }
            // Nếu không có slot trống thì không làm gì
            return;
        }
        currentItem = accessory;
        currentQuantity = 1; // Luôn là 1
        UpdateUI();
    }

    /// <summary>
    /// Setup material cho slot này
    /// Gán dữ liệu material và cập nhật UI
    /// </summary>
    /// <param name="material">Material data từ DBMaterial</param>
    /// <param name="quantity">Số lượng material</param>
    public void SetupMaterial(DBMaterial.MaterialDefinition material, int quantity)
    {
        if (currentItem != null)
        {
            if (inventory != null)
            {
                foreach (var slot in inventory.GetComponentsInChildren<InventoryItemAccess>())
                {
                    if (slot != this && slot.currentItem == null && !slot.isAccessorySlot && !slot.isCartSlot)
                    {
                        slot.SetupMaterial(material, quantity);
                        return;
                    }
                }
            }
            return;
        }
        currentItem = material;
        currentQuantity = 1;
        UpdateUI();
    }

    /// <summary>
    /// Setup cart cho slot này
    /// Gán dữ liệu cart và cập nhật UI
    /// </summary>
    /// <param name="cart">Cart data từ DBCart</param>
    /// <param name="quantity">Số lượng cart (thường là 1)</param>
    public void SetupCart(DBCart.CartDefinition cart, int quantity)
    {
        if (currentItem != null)
        {
            if (inventory != null)
            {
                foreach (var slot in inventory.GetComponentsInChildren<InventoryItemAccess>())
                {
                    if (slot != this && slot.currentItem == null && slot.isCartSlot)
                    {
                        slot.SetupCart(cart, quantity);
                        return;
                    }
                }
            }
            return;
        }
        currentItem = cart;
        currentQuantity = 1;
        UpdateUI();
    }

    /// <summary>
    /// Cập nhật giao diện UI của slot
    /// Hiển thị icon và số lượng dựa trên currentItem
    /// </summary>
    void UpdateUI()
    {
        // Nếu không có item, ẩn tất cả UI elements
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

        // Lấy thumbnail dựa trên loại item
        Sprite thumbnail = null;
        if (currentItem is DBAccessory.AccessoryDefinition accessory)
        {
            thumbnail = accessory.thumbnail;
        }
        else if (currentItem is DBMaterial.MaterialDefinition material)
        {
            thumbnail = material.thumbnail;
        }
        else if (currentItem is DBCart.CartDefinition cart)
        {
            thumbnail = cart.thumbnail;
        }

        // Cập nhật icon
        if (itemIcon != null && thumbnail != null)
        {
            itemIcon.sprite = thumbnail;
            itemIcon.gameObject.SetActive(true);
        }

        // Không hiển thị số lượng nếu chỉ có 1 item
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

    // ========== DRAG & DROP FUNCTIONALITY ==========
    
    /// <summary>
    /// Bắt đầu thao tác kéo item
    /// Chuyển icon lên Canvas để có thể di chuyển tự do
    /// </summary>
    /// <param name="eventData">Dữ liệu sự kiện pointer</param>
    public void OnBeginDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;

        // Lưu parent hiện tại để trả về sau
        parentAfterDrag = itemIcon.transform.parent;
        Debug.Log("[Drag] Parent Begin drag: " + parentAfterDrag.name);
        
        // Chuyển icon lên Canvas để có thể di chuyển không bị giới hạn bởi slot
        itemIcon.transform.SetParent(canvas.transform);
        itemIcon.transform.SetAsLastSibling();
        
        // Tắt raycast để không cản trở việc detect drop target
        itemIcon.raycastTarget = false;
    }

    /// <summary>
    /// Xử lý khi đang kéo item
    /// Di chuyển icon theo vị trí chuột
    /// </summary>
    /// <param name="eventData">Dữ liệu sự kiện pointer</param>
    public void OnDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;
        // Cập nhật vị trí icon theo chuột
        itemIcon.transform.position = eventData.position;
    }

    /// <summary>
    /// Kết thúc thao tác kéo item
    /// Xử lý việc thả item vào slot mới hoặc trả về slot cũ
    /// </summary>
    /// <param name="eventData">Dữ liệu sự kiện pointer</param>
    public void OnEndDrag(PointerEventData eventData)
    {
        if (currentItem == null || itemIcon == null) return;

        // Bật lại raycast cho icon
        itemIcon.raycastTarget = true;

        // Sử dụng Raycast để tìm slot đích
        var results = new List<RaycastResult>();
        raycaster.Raycast(eventData, results);

        InventoryItemAccess targetSlot = null;
        foreach (var result in results)
        {
            targetSlot = result.gameObject.GetComponent<InventoryItemAccess>();
            // Tìm slot khác (không phải chính slot này)
            if (targetSlot != null && targetSlot != this)
                break;
        }

        // Nếu tìm thấy slot đích hợp lệ và slot đó trống
        if (targetSlot != null && targetSlot.currentItem == null && CanDropOnSlot(targetSlot))
        {
            // Chuyển dữ liệu sang slot mới dựa trên loại item
            if (currentItem is DBAccessory.AccessoryDefinition accessory)
            {
                targetSlot.SetupAccessory(accessory, currentQuantity);
            }
            else if (currentItem is DBMaterial.MaterialDefinition material)
            {
                targetSlot.SetupMaterial(material, currentQuantity);
            }
            else if (currentItem is DBCart.CartDefinition cart)
            {
                targetSlot.SetupCart(cart, currentQuantity);
            }
            
            // Xóa dữ liệu khỏi slot cũ
            ClearSlot();
        }

        // Luôn trả icon về parent ban đầu (slot gốc)
        itemIcon.transform.SetParent(parentAfterDrag);
        Debug.Log("[Drag] Returning to parent: " + parentAfterDrag.name);
        itemIcon.transform.localPosition = Vector3.zero;
        itemIcon.transform.SetAsFirstSibling();
    }

    /// <summary>
    /// Xử lý khi có item được thả vào slot này
    /// Hiện tại không sử dụng, logic nằm trong OnEndDrag
    /// </summary>
    /// <param name="eventData">Dữ liệu sự kiện pointer</param>
    public void OnDrop(PointerEventData eventData) 
    {
        // Không xử lý gì, toàn bộ logic đã nằm trong OnEndDrag
    }

    // ========== HELPER METHODS ==========

    /// <summary>
    /// Kiểm tra xem có thể thả item vào slot đích hay không
    /// Kiểm tra loại item (accessory/material) có phù hợp với loại slot
    /// </summary>
    /// <param name="targetSlot">Slot đích muốn thả item vào</param>
    /// <returns>True nếu có thể thả, false nếu không thể</returns>
    bool CanDropOnSlot(InventoryItemAccess targetSlot)
    {
        if (targetSlot == null || currentItem == null) return false;

        // Kiểm tra loại item có khớp với loại slot không
        bool isCurrentAccessory = currentItem is DBAccessory.AccessoryDefinition;
        if (isAccessorySlot && !isCurrentAccessory) return false;  // Slot accessory chỉ nhận accessory
        if (!isAccessorySlot && isCurrentAccessory) return false;  // Slot material chỉ nhận material
        

        return true;
    }

    /// <summary>
    /// Hoán đổi item giữa 2 slot (hiện tại không sử dụng)
    /// Logic này dành cho trường hợp muốn swap item thay vì chỉ move
    /// </summary>
    /// <param name="targetSlot">Slot muốn hoán đổi</param>
    void SwapItems(InventoryItemAccess targetSlot)
    {
        var targetItem = targetSlot.currentItem;
        var targetQuantity = targetSlot.currentQuantity;

        // Hoán đổi dựa trên loại item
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

    /// <summary>
    /// Xóa item khỏi slot này
    /// Reset tất cả dữ liệu và cập nhật UI
    /// </summary>
    public void ClearSlot()
    {
        currentItem = null;
        currentQuantity = 0;
        UpdateUI();  // Cập nhật UI để ẩn icon và quantity
    }
}