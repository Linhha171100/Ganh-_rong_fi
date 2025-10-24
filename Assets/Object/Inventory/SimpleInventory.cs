// Assets/Object/Inventory/SimpleInventory.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using Game.Inventory;


// Đặt nút hiển thị UI cho từng InventoryTab trong inventory Charactor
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

    // Tab management
    public enum InventoryTab
    {
        Accessories,
        Materials
    }

    private InventoryTab currentTab = InventoryTab.Accessories;
    private List<InventoryItemAccess> accessorySlotsList = new List<InventoryItemAccess>();
    private List<InventoryItemAccess> materialSlotsList = new List<InventoryItemAccess>();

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
    }    public void ShowAccessories()
    {
        currentTab = InventoryTab.Accessories;
        UpdatePanelVisibility();
        RefreshInventory();
    }

    public void ShowMaterials()
    {
        currentTab = InventoryTab.Materials;
        UpdatePanelVisibility();
        RefreshInventory();
    }

    void UpdatePanelVisibility()
    {
        if (accessoryPanel != null)
        {
            accessoryPanel.gameObject.SetActive(currentTab == InventoryTab.Accessories);
        }
        
        if (materialPanel != null)
        {
            materialPanel.gameObject.SetActive(currentTab == InventoryTab.Materials);
        }
    }    void SetupGrids()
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
                CreateSlot(accessoryGrid, InventoryCategory.Accessories);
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
                CreateSlot(materialGrid, InventoryCategory.Materials);
            }
        }
        

    }
    int index = 0;
    void CreateSlot(RectTransform parent, InventoryCategory category)
    {
        if (slotPrefab == null) return;

        GameObject slotObj = Instantiate(slotPrefab, parent);
        slotObj.name = "InventorySlot" + (index++);
        InventoryItemAccess slot = slotObj.GetComponent<InventoryItemAccess>();

        if (slot == null)
        {
            slot = slotObj.AddComponent<InventoryItemAccess>();
        }

        // Set slot properties based on category
        slot.isAccessorySlot = (category == InventoryCategory.Accessories);
        slot.inventory = this;

        // Add to appropriate list
        switch (category)
        {
            case InventoryCategory.Accessories:
                accessorySlotsList.Add(slot);
                break;
            case InventoryCategory.Materials:
                materialSlotsList.Add(slot);
                break;
        }
    }

    public void RefreshInventory()
    {
        // Clear all slots first
        ClearAllSlots();
        
        // Load items based on current tab
        switch (currentTab)
        {
            case InventoryTab.Accessories:
                LoadAccessories();
                break;
            case InventoryTab.Materials:
                LoadMaterials();
                break;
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
            for (int i = 0; i < quantity; i++)
            {
                // Tìm slot trống
                for (int j = 0; j < accessorySlotsList.Count; j++)
                {
                    if (!accessorySlotsList[j].HasItem)
                    {
                        accessorySlotsList[j].SetupAccessory(accessory, 1);
                        break;
                    }
                }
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
            for (int i = 0; i < quantity; i++)
            {
                for (int j = 0; j < materialSlotsList.Count; j++)
                {
                    if (!materialSlotsList[j].HasItem)
                    {
                        materialSlotsList[j].SetupMaterial(material, 1);
                        break;
                    }
                }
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



