using UnityEngine;

/// <summary>
/// Script để sync hiển thị:
/// 1. Inventory-Material ở 2 nơi: Panel Inventory (gốc) và Panel Inventory Kho Hàng
/// 2. Panel_slot_quick (thanh phím tắt) ở 2 nơi: Panel Main (gốc) và Panel Kho xe
/// </summary>
public class InventoryMaterialSync : MonoBehaviour
{
    [Header("Panel References")]
    public GameObject panelInventory; // Panel Inventory (chứa Inventory-Material gốc)
    public GameObject panelKhoHang; // Panel Inventory Kho Hàng
    public GameObject panelMain; // Panel Main (chứa Panel_slot_quick gốc)
    public GameObject panelKhoXe; // Panel Kho xe
    
    [Header("Material Inventory References")]
    public GameObject originalMaterialInventory; // Inventory-Material gốc trong Panel Inventory
    public Transform targetParentInKhoHang; // Vị trí trong Panel Kho Hàng để hiện Inventory-Material
    
    [Header("Quick Slot Panel References")]
    public GameObject originalQuickSlotPanel; // Panel_slot_quick gốc trong Panel Main
    public Transform targetParentInKhoXe; // Vị trí trong Panel Kho xe để hiện Panel_slot_quick
    
    [Header("Sync Settings")]
    public bool autoSyncWhenKhoHangShown = true; // Tự động sync Material khi Panel Kho Hàng hiện
    public bool autoSyncWhenKhoXeShown = true; // Tự động sync Quick Slot khi Panel Kho xe hiện
    public bool hideOriginalWhenInKhoHang = false; // Ẩn gốc khi hiện trong Kho Hàng
    public bool hideOriginalWhenInKhoXe = false; // Ẩn gốc khi hiện trong Kho xe
    public bool startInOriginalPanel = true; // Bắt đầu game ở Panel gốc
    
    [Header("Responsive Settings")]
    [Tooltip("Khoảng cách từ đáy màn hình đến Quick Slot (theo anchor), đơn vị pixel trên canvas")] 
    public float quickSlotBottomOffset = 48f;
    
    private Transform originalMaterialParent; // Parent gốc của Inventory-Material
    private Transform originalQuickSlotParent; // Parent gốc của Panel_slot_quick
    private bool isCurrentlyInKhoHang = false; // Inventory-Material state
    private bool isCurrentlyInKhoXe = false; // Panel_slot_quick state
    private bool hasInitialized = false; // Đảm bảo chỉ init 1 lần
    
    void Start()
    {
        // Lưu parent gốc của Material Inventory
        if (originalMaterialInventory != null)
        {
            originalMaterialParent = originalMaterialInventory.transform.parent;
        }
        
        // Lưu parent gốc của Quick Slot Panel
        if (originalQuickSlotPanel != null)
        {
            originalQuickSlotParent = originalQuickSlotPanel.transform.parent;
        }
        
        // Đảm bảo các UI elements bắt đầu ở Panel gốc
        if (startInOriginalPanel)
        {
            EnsureInventoryInOriginalPanel();
            EnsureQuickSlotInOriginalPanel();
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
            CheckAndSyncMaterialPanels();
        }
        
        if (autoSyncWhenKhoXeShown)
        {
            CheckAndSyncQuickSlotPanels();
        }
    }
    
    void CheckAndSyncMaterialPanels()
    {
        if (!hasInitialized || panelInventory == null || panelKhoHang == null || originalMaterialInventory == null) 
            return;
        
        bool inventoryPanelActive = panelInventory.activeSelf;
        bool khoHangPanelActive = panelKhoHang.activeSelf;
        
        // Logic: Di chuyển Material Inventory theo panel nào đang active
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
            // Cả 2 panel đều active → Ưu tiên Panel Kho Hàng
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
    
    void CheckAndSyncQuickSlotPanels()
    {
        if (!hasInitialized || panelMain == null || panelKhoXe == null || originalQuickSlotPanel == null) 
            return;
        
        bool mainPanelActive = panelMain.activeSelf;
        bool khoXePanelActive = panelKhoXe.activeSelf;
        
        // Logic: Di chuyển Quick Slot Panel theo panel nào đang active
        if (mainPanelActive && !khoXePanelActive)
        {
            // Chỉ Panel Main active → Di chuyển về Panel Main
            if (isCurrentlyInKhoXe)
            {
                ShowQuickSlotInOriginalPanel();
            }
        }
        else if (khoXePanelActive && !mainPanelActive)
        {
            // Chỉ Panel Kho xe active → Di chuyển về Panel Kho xe
            if (!isCurrentlyInKhoXe)
            {
                ShowQuickSlotInKhoXe();
            }
        }
        else if (khoXePanelActive && mainPanelActive)
        {
            // Cả 2 panel đều active → Ưu tiên Panel Kho xe
            if (!isCurrentlyInKhoXe)
            {
                ShowQuickSlotInKhoXe();
            }
        }
        else if (!mainPanelActive && !khoXePanelActive)
        {
            // Cả 2 panel đều inactive → Đưa về Panel gốc
            if (isCurrentlyInKhoXe)
            {
                ShowQuickSlotInOriginalPanel();
            }
        }
    }
    
    public void ShowMaterialInKhoHang()
    {
        if (originalMaterialInventory == null || targetParentInKhoHang == null) return;
        
        // Di chuyển Inventory-Material vào Panel Kho Hàng
        originalMaterialInventory.transform.SetParent(targetParentInKhoHang, false);
        ApplyStretchToParent(originalMaterialInventory);
        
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
        if (originalMaterialInventory == null || originalMaterialParent == null) return;
        
        // Di chuyển Inventory-Material về Panel gốc
        originalMaterialInventory.transform.SetParent(originalMaterialParent, false);
        ApplyStretchToParent(originalMaterialInventory);
        
        // Hiện lại Panel Inventory gốc nếu đã ẩn
        if (hideOriginalWhenInKhoHang && panelInventory != null)
        {
            panelInventory.SetActive(true);
        }
        
        isCurrentlyInKhoHang = false;
        Debug.Log("Material Inventory moved back to original panel");
    }
    
    public void ShowQuickSlotInKhoXe()
    {
        if (originalQuickSlotPanel == null || targetParentInKhoXe == null) return;
        
        // Di chuyển Panel_slot_quick vào Panel Kho xe
        originalQuickSlotPanel.transform.SetParent(targetParentInKhoXe, false);
        ApplyBottomCenter(originalQuickSlotPanel, quickSlotBottomOffset);
        
        // Ẩn Panel Main gốc nếu cần
        if (hideOriginalWhenInKhoXe && panelMain != null)
        {
            panelMain.SetActive(false);
        }
        
        isCurrentlyInKhoXe = true;
        Debug.Log("Quick Slot Panel moved to Kho xe panel");
    }
    
    public void ShowQuickSlotInOriginalPanel()
    {
        if (originalQuickSlotPanel == null || originalQuickSlotParent == null) return;
        
        // Di chuyển Panel_slot_quick về Panel gốc
        originalQuickSlotPanel.transform.SetParent(originalQuickSlotParent, false);
        ApplyBottomCenter(originalQuickSlotPanel, quickSlotBottomOffset);
        
        // Hiện lại Panel Main gốc nếu đã ẩn
        if (hideOriginalWhenInKhoXe && panelMain != null)
        {
            panelMain.SetActive(true);
        }
        
        isCurrentlyInKhoXe = false;
        Debug.Log("Quick Slot Panel moved back to original panel");
    }
    

    
    // Method để đảm bảo inventory ở Panel gốc khi bắt đầu game
    void EnsureInventoryInOriginalPanel()
    {
        if (originalMaterialInventory != null && originalMaterialParent != null)
        {
            originalMaterialInventory.transform.SetParent(originalMaterialParent, false);
            ApplyStretchToParent(originalMaterialInventory);
            isCurrentlyInKhoHang = false;
            Debug.Log("Inventory-Material ensured to start in original panel");
        }
    }
    
    // Method để đảm bảo quick slot ở Panel gốc khi bắt đầu game
    void EnsureQuickSlotInOriginalPanel()
    {
        if (originalQuickSlotPanel != null && originalQuickSlotParent != null)
        {
            originalQuickSlotPanel.transform.SetParent(originalQuickSlotParent, false);
            ApplyBottomCenter(originalQuickSlotPanel, quickSlotBottomOffset);
            isCurrentlyInKhoXe = false;
            Debug.Log("Panel_slot_quick ensured to start in original panel");
        }
    }

    // === Helpers: Anchor-based responsive layout ===
    void ApplyStretchToParent(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchorMin = new Vector2(0f, 0f);
        rt.anchorMax = new Vector2(1f, 1f);
        rt.pivot = new Vector2(0.5f, 0.5f);
        rt.anchoredPosition = Vector2.zero;
        rt.sizeDelta = Vector2.zero;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    void ApplyBottomCenter(GameObject go, float bottomOffset)
    {
        var rt = go.GetComponent<RectTransform>();
        if (rt == null) return;
        rt.anchorMin = new Vector2(0.5f, 0f);
        rt.anchorMax = new Vector2(0.5f, 0f);
        rt.pivot = new Vector2(0.5f, 0f);
        rt.anchoredPosition = new Vector2(0f, bottomOffset);
        // giữ nguyên sizeDelta hiện có để không phá layout nội dung quick slot
    }
    
    // Method để toggle giữa 2 panels cho Material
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
    
    // Method để toggle giữa 2 panels cho Quick Slot
    public void ToggleQuickSlotLocation()
    {
        if (isCurrentlyInKhoXe)
        {
            ShowQuickSlotInOriginalPanel();
        }
        else
        {
            ShowQuickSlotInKhoXe();
        }
    }
    
    // Method để force sync ngay lập tức cho cả 2 systems
    public void ForceSyncAll()
    {
        ForceSyncMaterial();
        ForceSyncQuickSlot();
    }
    
    // Method để force sync Material
    public void ForceSyncMaterial()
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
    
    // Method để force sync Quick Slot
    public void ForceSyncQuickSlot()
    {
        if (panelKhoXe != null && panelKhoXe.activeSelf)
        {
            ShowQuickSlotInKhoXe();
        }
        else
        {
            ShowQuickSlotInOriginalPanel();
        }
    }
    
    // Method public để gọi từ UI buttons - Material
    public void ShowInInventoryPanel()
    {
        ShowMaterialInOriginalPanel();
    }
    
    public void ShowInKhoHangPanel()
    {
        ShowMaterialInKhoHang();
    }
    
    // Method public để gọi từ UI buttons - Quick Slot
    public void ShowInMainPanel()
    {
        ShowQuickSlotInOriginalPanel();
    }
    
    public void ShowInKhoXePanel()
    {
        ShowQuickSlotInKhoXe();
    }
}