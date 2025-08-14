using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryUI : MonoBehaviour
{
    [Header("UI References - Assign theo Hierarchy")]
    public GameObject inventoryPanel;               // InventoryPanel GameObject
    public Button[] tabButtons = new Button[3];    // XeHangTab, ThucPhamTab, DungCuTab
    public Transform contentArea;                   // Content của ScrollView (CHỈ 1 ScrollView)
    public InventorySlotUI[] quickSlots = new InventorySlotUI[5]; // 5 QuickSlots
    public Button closeButton;                     // CloseBtn
    public GameObject itemSlotPrefab;              // ItemSlot prefab (chỉ có Image)
    
    [Header("Inventory Settings")]
    public int maxSlotsPerTab = 20;               // Số ô cố định mỗi tab
    
    private ItemType currentTab = ItemType.XeHang;
    public bool isInventoryOpen { get; private set; }
    private InventorySlotUI[] inventorySlots;     // Cache slots cố định
    
    void Start()
    {
        // Tạo slots cố định một lần duy nhất
        CreateFixedSlots();
        
        // Setup tab buttons onClick
        if (tabButtons[0] != null) tabButtons[0].onClick.AddListener(() => ShowTab(ItemType.XeHang));
        if (tabButtons[1] != null) tabButtons[1].onClick.AddListener(() => ShowTab(ItemType.ThucPham));
        if (tabButtons[2] != null) tabButtons[2].onClick.AddListener(() => ShowTab(ItemType.DungCu));
        
        // Setup close button
        if (closeButton != null)
            closeButton.onClick.AddListener(CloseInventory);
            
        // Setup quick slots với index
        for (int i = 0; i < quickSlots.Length; i++)
        {
            if (quickSlots[i] != null)
                quickSlots[i].InitAsQuickSlot(i);
        }
        
        // Bắt đầu với XeHang tab
        ShowTab(ItemType.XeHang);
        CloseInventory();
    }
    
    void CreateFixedSlots()
    {
        if (contentArea == null || itemSlotPrefab == null) 
        {
            Debug.LogError("❌ ContentArea hoặc ItemSlotPrefab chưa assign!");
            return;
        }
        
        // Xóa slots cũ nếu có
        foreach (Transform child in contentArea)
            Destroy(child.gameObject);
            
        // Tạo slots cố định
        inventorySlots = new InventorySlotUI[maxSlotsPerTab];
        for (int i = 0; i < maxSlotsPerTab; i++)
        {
            var slotGO = Instantiate(itemSlotPrefab, contentArea);
            slotGO.name = $"InventorySlot_{i}"; // Đặt tên để debug
            
            inventorySlots[i] = slotGO.GetComponent<InventorySlotUI>();
            if (inventorySlots[i] != null)
            {
                inventorySlots[i].InitAsInventorySlot(i); // Set slot index
            }
            else
            {
                Debug.LogError($"❌ ItemSlotPrefab thiếu InventorySlotUI component!");
            }
        }
        
        Debug.Log($"✅ Created {maxSlotsPerTab} fixed inventory slots");
        Debug.Log($"📐 ContentArea RectTransform: {contentArea.GetComponent<RectTransform>()?.sizeDelta}");
    }
    
    void Update()
    {
        // Tab key toggle
        if (Input.GetKeyDown(KeyCode.Tab))
            ToggleInventory();
            
        // Quick slot hotkeys
        for (int i = 0; i < 5; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
                UseQuickSlot(i);
        }
    }
    
    public void ToggleInventory()
    {
        if (isInventoryOpen) CloseInventory();
        else OpenInventory();
    }
    
    public void OpenInventory()
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("❌ inventoryPanel is NULL! Chưa assign trong Inspector!");
            return;
        }
        
        Debug.Log($"🔄 Setting inventoryPanel active: {inventoryPanel.name}");
        inventoryPanel.SetActive(true);
        isInventoryOpen = true;
        RefreshCurrentTab();
        Debug.Log("✅ Inventory opened");
    }
    
    public void CloseInventory()
    {
        if (inventoryPanel == null)
        {
            Debug.LogError("❌ inventoryPanel is NULL! Chưa assign trong Inspector!");
            return;
        }
        
        inventoryPanel.SetActive(false);
        isInventoryOpen = false;
        Debug.Log("❌ Inventory closed");
    }
    
    public void ShowTab(ItemType tabType)
    {
        currentTab = tabType;
        
        // Update tab button colors
        UpdateTabColors(tabType);
        
        // Refresh nội dung nếu inventory đang mở
        if (isInventoryOpen)
            RefreshCurrentTab();
            
        Debug.Log($"Switched to {tabType} tab");
    }
    
    void UpdateTabColors(ItemType activeTab)
    {
        for (int i = 0; i < tabButtons.Length; i++)
        {
            if (tabButtons[i] != null)
            {
                var colors = tabButtons[i].colors;
                colors.normalColor = (i == (int)activeTab) ? Color.white : Color.gray;
                tabButtons[i].colors = colors;
            }
        }
    }
    
    void RefreshCurrentTab()
    {
        if (contentArea == null || inventorySlots == null) return;
        
        // Clear tất cả slots về trống
        for (int i = 0; i < inventorySlots.Length; i++)
        {
            if (inventorySlots[i] != null)
                inventorySlots[i].SetItem(null);
        }
        
        // Fill slots với items của tab hiện tại
        var manager = InventoryManager.Instance;
        if (manager != null)
        {
            var itemsOfType = manager.GetItemsByType(currentTab);
            int slotIndex = 0;
            
            foreach (var item in itemsOfType)
            {
                if (slotIndex < inventorySlots.Length && inventorySlots[slotIndex] != null)
                {
                    inventorySlots[slotIndex].SetItem(item);
                    slotIndex++;
                }
            }
            
            Debug.Log($"Refreshed {currentTab} tab with {itemsOfType.Length} items in {maxSlotsPerTab} slots");
        }
    }
    
    void UseQuickSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < quickSlots.Length && quickSlots[slotIndex] != null)
        {
            if (quickSlots[slotIndex].HasItem())
            {
                Debug.Log($"Used quick slot {slotIndex + 1}: {quickSlots[slotIndex].GetItemName()}");
                // Thêm logic sử dụng item ở đây
            }
            else
            {
                Debug.Log($"Quick slot {slotIndex + 1} is empty");
            }
        }
    }
}
