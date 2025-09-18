// Assets/Object/Inventory/SimpleInventory.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using Game.Inventory;

public class SimpleInventory : MonoBehaviour
{
    [Header("Database References")]
    public DBAccessory accessoryDB;
    public DBMaterial materialDB;
    public UserInventoryDatabase userInventory;
    
    [Header("UI References")]
    public RectTransform accessoryPanel;   // Panel chứa accessoryGrid
    public RectTransform materialPanel;    // Panel chứa materialGrid
    public RectTransform accessoryGrid;    // Grid cho phụ kiện
    public RectTransform materialGrid;     // Grid cho nguyên liệu
    public GameObject slotPrefab;          // Prefab slot chung
    
    [Header("Tab Buttons")]
    public Button accessoryTabButton;      // Button chuyển sang phụ kiện
    public Button materialTabButton;       // Button chuyển sang nguyên liệu
    
    [Header("Settings")]
    public int accessorySlots = 20;        // Số ô phụ kiện
    public int materialSlots = 30;         // Số ô nguyên liệu
    
    // Singleton
    public static SimpleInventory Instance { get; private set; }
    
    private List<ItemSlot> accessorySlotsList = new List<ItemSlot>();
    private List<ItemSlot> materialSlotsList = new List<ItemSlot>();
    private bool isShowingAccessories = true; // Hiện tại đang hiển thị phụ kiện
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void Start()
    {
        if (userInventory != null)
        {
            userInventory.LoadData();
        }
        SetupTabButtons();
        SetupGrids();
        RefreshInventory();
    }
    
    void SetupTabButtons()
    {
        if (accessoryTabButton != null)
        {
            accessoryTabButton.onClick.AddListener(() => ShowAccessories());
        }
        
        if (materialTabButton != null)
        {
            materialTabButton.onClick.AddListener(() => ShowMaterials());
        }
    }
    
    public void ShowAccessories()
    {
        isShowingAccessories = true;
        UpdatePanelVisibility();
        RefreshInventory();
    }
    
    public void ShowMaterials()
    {
        isShowingAccessories = false;
        UpdatePanelVisibility();
        RefreshInventory();
    }
    
    void UpdatePanelVisibility()
    {
        if (accessoryPanel != null)
        {
            accessoryPanel.gameObject.SetActive(isShowingAccessories);
        }
        
        if (materialPanel != null)
        {
            materialPanel.gameObject.SetActive(!isShowingAccessories);
        }
    }
    
    void SetupGrids()
    {
        // Setup accessory grid
        if (accessoryGrid != null)
        {
            var grid = accessoryGrid.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = accessoryGrid.gameObject.AddComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(80, 80);
                grid.spacing = new Vector2(5, 5);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 5;
            }
            
            // Create accessory slots
            for (int i = 0; i < accessorySlots; i++)
            {
                CreateSlot(accessoryGrid, true);
            }
        }
        
        // Setup material grid
        if (materialGrid != null)
        {
            var grid = materialGrid.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = materialGrid.gameObject.AddComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(80, 80);
                grid.spacing = new Vector2(5, 5);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 5;
            }
            
            // Create material slots
            for (int i = 0; i < materialSlots; i++)
            {
                CreateSlot(materialGrid, false);
            }
        }
    }
    
    void CreateSlot(RectTransform parent, bool isAccessory)
    {
        if (slotPrefab == null) return;
        
        GameObject slotObj = Instantiate(slotPrefab, parent);
        ItemSlot slot = slotObj.GetComponent<ItemSlot>();
        
        if (slot == null)
        {
            slot = slotObj.AddComponent<ItemSlot>();
        }
        
        slot.isAccessorySlot = isAccessory;
        slot.inventory = this;
        
        if (isAccessory)
        {
            accessorySlotsList.Add(slot);
        }
        else
        {
            materialSlotsList.Add(slot);
        }
    }
    
    public void RefreshInventory()
    {
        // Clear all slots first
        ClearAllSlots();
        
        // Load items based on current panel
        if (isShowingAccessories)
        {
            LoadAccessories();
        }
        else
        {
            LoadMaterials();
        }
    }
    
    void ClearAllSlots()
    {
        foreach (var slot in accessorySlotsList)
        {
            slot.ClearSlot();
        }
        
        foreach (var slot in materialSlotsList)
        {
            slot.ClearSlot();
        }
    }
    
    void LoadAccessories()
    {
        if (accessoryDB == null) return;
        
        var accessories = accessoryDB.accessories;
        int slotIndex = 0;
        
        foreach (var accessory in accessories)
        {
            if (slotIndex >= accessorySlotsList.Count) break;
            
            int quantity = GetItemQuantity(accessory.id);
            if (quantity > 0)
            {
                accessorySlotsList[slotIndex].SetupAccessory(accessory, quantity);
                slotIndex++;
            }
        }
    }
    
    void LoadMaterials()
    {
        if (materialDB == null) return;
        
        var materials = materialDB.materials;
        int slotIndex = 0;
        
        foreach (var material in materials)
        {
            if (slotIndex >= materialSlotsList.Count) break;
            
            int quantity = GetItemQuantity(material.id);
            if (quantity > 0)
            {
                materialSlotsList[slotIndex].SetupMaterial(material, quantity);
                slotIndex++;
            }
        }
    }
    
    // Item management
    public bool AddItem(string itemId, int quantity = 1)
    {
        if (userInventory == null) return false;
        
        // Check if it's an accessory
        if (accessoryDB != null)
        {
            var accessory = accessoryDB.GetAccessoryById(itemId);
            if (accessory != null)
            {
                userInventory.AddItem(itemId, quantity);
                Debug.Log($"Added {quantity} x {itemId} (Accessory)");
                RefreshInventory();
                return true;
            }
        }
        
        // Check if it's a material
        if (materialDB != null)
        {
            var material = materialDB.GetMaterialById(itemId);
            if (material != null)
            {
                userInventory.AddItem(itemId, quantity);
                Debug.Log($"Added {quantity} x {itemId} (Material)");
                RefreshInventory();
                return true;
            }
        }
        
        Debug.LogWarning($"Item '{itemId}' not found in any database!");
        return false;
    }
    
    public bool RemoveItem(string itemId, int quantity = 1)
    {
        if (userInventory == null) return false;
        
        bool success = userInventory.RemoveItem(itemId, quantity);
        if (success)
        {
            Debug.Log($"Removed {quantity} x {itemId}");
            RefreshInventory();
        }
        return success;
    }
    
    public int GetItemQuantity(string itemId)
    {
        return userInventory != null ? userInventory.GetItemQuantity(itemId) : 0;
    }
    
    public bool HasItem(string itemId, int requiredQuantity = 1)
    {
        return userInventory != null && userInventory.HasItem(itemId, requiredQuantity);
    }
    
    public void ClearAllUserData()
    {
        if (userInventory != null)
        {
            userInventory.ClearAllData();
            RefreshInventory();
        }
    }
    
    // Save/Load
    public void SaveData()
    {
        if (userInventory != null)
        {
            userInventory.SaveData();
        }
    }
    
    void OnDestroy()
    {
        SaveData();
    }
}



