// Assets/Object/Inventory/SimpleInventory.cs
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using TMPro;
using System.Collections.Generic;
using Game.Inventory;


// Đặt nút hiển thị UI cho từng InventoryTab trong inventory Charactor
public class SimpleInventory_Cart : MonoBehaviour
{
    [Header("Database References")]
    public DBCart cartDB;                  // Database xe hàng
    public UserInventoryDatabase userInventory;

    [Header("UI References")]
    public RectTransform cartPanel;        // Panel chứa cartGrid
    public RectTransform cartGrid;         // Grid cho xe hàng
    public GameObject slotPrefab;          // Prefab slot chung

    [Header("Tab Buttons")]
    public Button cartTabButton;           // Button chuyển sang xe hàng

    [Header("Settings")]
    public int cartSlots = 10;            // Số ô xe hàng

    // Singleton
    public static SimpleInventory_Cart Instance { get; private set; }

    // Tab management
    public enum InventoryTab
    {
        Carts
    }

    private InventoryTab currentTab = InventoryTab.Carts;
    private List<InventoryItemAccess> cartSlotsList = new List<InventoryItemAccess>();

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
        if (cartTabButton != null)
        {
            cartTabButton.onClick.AddListener(() => ShowCarts());
        }
    }    public void ShowCarts()
    {
        currentTab = InventoryTab.Carts;
        UpdatePanelVisibility();
        RefreshInventory();
    }

    void UpdatePanelVisibility()
    {
        if (cartPanel != null)
        {
            cartPanel.gameObject.SetActive(currentTab == InventoryTab.Carts);
        }
    }    void SetupGrids()
    {
        // Setup cart grid
        if (cartGrid != null)
        {
            var grid = cartGrid.GetComponent<GridLayoutGroup>();
            if (grid == null)
            {
                grid = cartGrid.gameObject.AddComponent<GridLayoutGroup>();
                grid.cellSize = new Vector2(100, 100);
                grid.spacing = new Vector2(10, 10);
                grid.constraint = GridLayoutGroup.Constraint.FixedColumnCount;
                grid.constraintCount = 5; // 5 cột cho cart grid
            }

            // Create cart slots
            for (int i = 0; i < cartSlots; i++)
            {
                CreateSlot(cartGrid, InventoryCategory.Carts);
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
        slot.isAccessorySlot = false; // Cart slots are not accessory slots

        // Add to appropriate list
        switch (category)
        {
            case InventoryCategory.Carts:
                cartSlotsList.Add(slot);
                break;
        }
    }

    public void RefreshInventory()
    {
        // Clear all slots first
        ClearAllSlots();
        
        // Load carts only
        LoadCarts();
    }    void ClearAllSlots()
    {
        foreach (var slot in cartSlotsList)
        {
            slot.ClearSlot();
        }
    }

    void LoadCarts()
    {
        if (cartDB == null || userInventory == null) return;
        
        var carts = cartDB.carts;
        int slotIndex = 0;
        
        foreach (var cart in carts)
        {
            if (slotIndex >= cartSlotsList.Count) break;
            
            // Check if cart is unlocked
            if (userInventory.IsCartUnlocked(cart.id))
            {
                cartSlotsList[slotIndex].SetupCart(cart, 1);
                slotIndex++;
            }
        }
    }    // Cart management
    public bool AddCart(string cartId)
    {
        if (userInventory == null) return false;

        // Check if it's a cart (unlock cart)
        if (cartDB != null)
        {
            var cart = cartDB.GetCartById(cartId);
            if (cart != null)
            {
                userInventory.UnlockCart(cartId);
                Debug.Log($"Unlocked cart: {cartId}");
                RefreshInventory();
                return true;
            }
        }

        Debug.LogWarning($"Cart '{cartId}' not found in database!");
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



