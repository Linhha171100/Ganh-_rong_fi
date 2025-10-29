using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryCartSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    [Header("Shortcut Settings")]
    public KeyCode shortcutKey = KeyCode.None; // Phím tắt cho slot này
    
    [Header("Preview Settings")]
    public CartPreviewManager previewManager; // Reference đến preview manager
    
    // Sử dụng bằng chuột: double click
    private float lastClickTime = 0f;
    private const float doubleClickThreshold = 0.3f;
    
    // Helper method để kiểm tra slot có cart không
    private bool HasCart()
    {
        InventoryCart cart = GetComponentInChildren<InventoryCart>();
        return cart != null && cart.cartItem != null;
    }
    
    // Helper method để xóa cart khỏi slot
    public void RemoveCart()
    {
        InventoryCart cart = GetComponentInChildren<InventoryCart>();
        if (cart != null)
        {
            DestroyImmediate(cart.gameObject);
            Debug.Log($"Removed cart from slot {gameObject.name}");
        }
    }

    void Update()
    {
        // Sử dụng bằng phím tắt - chỉ khi slot có cart
        if (shortcutKey != KeyCode.None && Input.GetKeyDown(shortcutKey))
        {
            if (HasCart())
            {
                StartCartPreview();
            }
            // Không log warning nếu slot trống - đây là hành vi bình thường
        }
    }

    // Sử dụng bằng chuột: double click
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            float timeSinceLastClick = Time.time - lastClickTime;
            if (timeSinceLastClick <= doubleClickThreshold)
            {
                StartCartPreview();
            }
            lastClickTime = Time.time;
        }
    }

    void StartCartPreview()
    {
        // Kiểm tra slot có chứa cart không
        if (!HasCart())
        {
            Debug.LogWarning("Slot không có cart để sử dụng!");
            return;
        }
        
        InventoryCart cart = GetComponentInChildren<InventoryCart>();
        
        // Kiểm tra xem đã có preview nào đang chạy không
        if (previewManager != null && previewManager.IsInPreviewMode())
        {
            Debug.LogWarning("Đã có preview cart đang chạy! Hủy preview hiện tại trước.");
            previewManager.StopPreview();
        }
        
        // Bắt đầu preview mode
        if (previewManager != null)
        {
            previewManager.StartPreview(cart.cartItem, this); // Truyền reference của slot này
            Debug.Log($"Bắt đầu preview cart: {cart.cartItem.displayName}");
        }
        else
        {
            Debug.LogError("PreviewManager không được gán! Vui lòng gán reference trong Inspector.");
        }
    }
    
    // Method cũ để spawn trực tiếp (có thể dùng cho test)
    void UseCartDirectly()
    {
        // Kiểm tra slot có chứa cart không
        InventoryCart cart = GetComponentInChildren<InventoryCart>();
        if (cart != null && cart.cartItem != null)
        {
            Debug.Log($"Sử dụng cart trực tiếp: {cart.cartItem.displayName}");
            
            // Logic sử dụng cart - spawn prefab vào world
            if (cart.cartItem.prefab != null)
            {
                // Tìm vị trí spawn (có thể là player position + offset)
                Vector3 spawnPos = Camera.main.transform.position + Camera.main.transform.forward * 3f;
                spawnPos.y = 0f; // Đặt trên mặt đất
                
                // Spawn cart prefab
                GameObject spawnedCart = Instantiate(cart.cartItem.prefab, spawnPos, Quaternion.identity);
                Debug.Log($"Đã spawn cart {cart.cartItem.displayName} tại vị trí {spawnPos}");
                
                // Có thể thêm effects, sounds, animations ở đây
            }
            else
            {
                Debug.LogWarning($"Cart {cart.cartItem.displayName} không có prefab để spawn!");
            }
        }
        else
        {
            Debug.LogWarning("Slot không có cart để sử dụng!");
        }
    }

    // Drag and drop
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0)
        {
            InventoryCart inventoryCart = eventData.pointerDrag.GetComponent<InventoryCart>();
            if (inventoryCart != null)
            {
                // Chuyển cart về slot thường
                inventoryCart.transform.SetParent(transform, false);
                inventoryCart.transform.localPosition = Vector3.zero;
                inventoryCart.transform.localScale = Vector3.one;
                inventoryCart.parentAfterDrag = transform;
                
                Debug.Log($"Cart {inventoryCart.cartItem.displayName} đã được thả vào slot");
            }
        }
        else
        {
            Debug.LogWarning("Slot đã có cart, không thể thả thêm!");
        }
    }
}
