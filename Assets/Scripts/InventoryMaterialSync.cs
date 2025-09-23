using UnityEngine;

/// <summary>
/// Script để sync hiển thị Inventory-Material ở 2 nơi:
/// 1. Panel Inventory (gốc)
/// 2. Panel Inventory Kho Hàng
/// </summary>
public class InventoryMaterialSync : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject panelInventory; // Panel Inventory (chứa Inventory-Material gốc)
    public GameObject panelKhoHang; // Panel Inventory Kho Hàng
    
    [Header("Material Inventory References")]
    public GameObject originalMaterialInventory; // Inventory-Material gốc trong Panel Inventory
    public Transform targetParentInKhoHang; // Vị trí trong Panel Kho Hàng để hiện Inventory-Material
    
    [Header("Sync Settings")]
    public bool autoSyncWhenKhoHangShown = true; // Tự động sync khi Panel Kho Hàng hiện
    public bool hideOriginalWhenInKhoHang = false; // Ẩn gốc khi hiện trong Kho Hàng
    public bool startInOriginalPanel = true; // Bắt đầu game ở Panel gốc
    
    private Transform originalParent; // Parent gốc của Inventory-Material
    private bool isCurrentlyInKhoHang = false;
    private bool hasInitialized = false; // Đảm bảo chỉ init 1 lần
    
    void Start()
    {
        // Lưu parent gốc
        if (originalMaterialInventory != null)
        {
            originalParent = originalMaterialInventory.transform.parent;
        }
        
        // Đảm bảo Inventory-Material bắt đầu ở Panel gốc
        if (startInOriginalPanel)
        {
            EnsureInventoryInOriginalPanel();
        }
        
        // Setup listeners cho panel state changes
        SetupPanelListeners();
        hasInitialized = true;
    }
    
    void SetupPanelListeners()
    {
        // Có thể monitor panel active state thông qua Update hoặc events
    }
    
    void Update()
    {
        // Check panel states và sync nếu cần
        if (autoSyncWhenKhoHangShown)
        {
            CheckAndSyncPanels();
        }
    }
    
    void CheckAndSyncPanels()
    {
        if (!hasInitialized || panelInventory == null || panelKhoHang == null || originalMaterialInventory == null) 
            return;
        
        bool inventoryPanelActive = panelInventory.activeSelf;
        bool khoHangPanelActive = panelKhoHang.activeSelf;
        
        // Logic mới: Di chuyển theo panel nào đang active
        if (inventoryPanelActive && !khoHangPanelActive)
        {
            // Chỉ Panel Inventory active → Di chuyển về Panel Inventory
            if (isCurrentlyInKhoHang)
            {
                ShowMaterialInOriginalPanel();
            }
        }
        else if (khoHangPanelActive && !inventoryPanelActive)
        {
            // Chỉ Panel Kho Hàng active → Di chuyển về Panel Kho Hàng
            if (!isCurrentlyInKhoHang)
            {
                ShowMaterialInKhoHang();
            }
        }
        else if (khoHangPanelActive && inventoryPanelActive)
        {
            // Cả 2 panel đều active → Ưu tiên Panel Kho Hàng (hoặc giữ nguyên vị trí hiện tại)
            if (!isCurrentlyInKhoHang)
            {
                ShowMaterialInKhoHang();
            }
        }
        else if (!inventoryPanelActive && !khoHangPanelActive)
        {
            // Cả 2 panel đều inactive → Đưa về Panel gốc
            if (isCurrentlyInKhoHang)
            {
                ShowMaterialInOriginalPanel();
            }
        }
    }
    
    public void ShowMaterialInKhoHang()
    {
        if (originalMaterialInventory == null || targetParentInKhoHang == null) return;
        
        // Di chuyển Inventory-Material vào Panel Kho Hàng
        originalMaterialInventory.transform.SetParent(targetParentInKhoHang);
        originalMaterialInventory.transform.localPosition = Vector3.zero;
        originalMaterialInventory.transform.localScale = Vector3.one;
        
        // Ẩn Panel Inventory gốc nếu cần
        if (hideOriginalWhenInKhoHang && panelInventory != null)
        {
            panelInventory.SetActive(false);
        }
        
        isCurrentlyInKhoHang = true;
        Debug.Log("Material Inventory moved to Kho Hàng panel");
    }
    
    public void ShowMaterialInOriginalPanel()
    {
        if (originalMaterialInventory == null || originalParent == null) return;
        
        // Di chuyển Inventory-Material về Panel gốc
        originalMaterialInventory.transform.SetParent(originalParent);
        originalMaterialInventory.transform.localPosition = Vector3.zero;
        originalMaterialInventory.transform.localScale = Vector3.one;
        
        // Hiện lại Panel Inventory gốc nếu đã ẩn
        if (hideOriginalWhenInKhoHang && panelInventory != null)
        {
            panelInventory.SetActive(true);
        }
        
        isCurrentlyInKhoHang = false;
        Debug.Log("Material Inventory moved back to original panel");
    }
    
    // Method để toggle giữa 2 panels
    public void ToggleMaterialLocation()
    {
        if (isCurrentlyInKhoHang)
        {
            ShowMaterialInOriginalPanel();
        }
        else
        {
            ShowMaterialInKhoHang();
        }
    }
    
    // Method để force sync ngay lập tức
    public void ForceSyncNow()
    {
        if (panelKhoHang != null && panelKhoHang.activeSelf)
        {
            ShowMaterialInKhoHang();
        }
        else
        {
            ShowMaterialInOriginalPanel();
        }
    }
    
    // Method để đảm bảo inventory ở Panel gốc khi bắt đầu game
    void EnsureInventoryInOriginalPanel()
    {
        if (originalMaterialInventory != null && originalParent != null)
        {
            originalMaterialInventory.transform.SetParent(originalParent);
            originalMaterialInventory.transform.localPosition = Vector3.zero;
            originalMaterialInventory.transform.localScale = Vector3.one;
            isCurrentlyInKhoHang = false;
            Debug.Log("Inventory-Material ensured to start in original panel");
        }
    }
    
    // Method public để gọi từ UI buttons
    public void ShowInInventoryPanel()
    {
        ShowMaterialInOriginalPanel();
    }
    
    public void ShowInKhoHangPanel()
    {
        ShowMaterialInKhoHang();
    }
}