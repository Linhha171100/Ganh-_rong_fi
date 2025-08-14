using UnityEngine;
using System.IO;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Instance { get; private set; }
    
    [Header("Database")]
    public ItemDatabase itemDatabase;
    
    [Header("Save Settings")]
    public bool saveToAssetsFolder = true; // For demo/testing
    
    private InventorySaveData saveData;
    private string saveFilePath;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeInventory();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    void InitializeInventory()
    {
        // Set save path
        if (saveToAssetsFolder)
            saveFilePath = Path.Combine(Application.dataPath, "InventoryAssets/Data/inventory.json");
        else
            saveFilePath = Path.Combine(Application.persistentDataPath, "inventory.json");
            
        LoadInventory();
    }
    
    public void AddItem(int itemId)
    {
        var existingSlot = saveData.inventorySlots.Find(s => s.itemId == itemId);
        if (existingSlot != null)
        {
            existingSlot.quantity++;
        }
        else
        {
            saveData.inventorySlots.Add(new InventorySlot { itemId = itemId, quantity = 1 });
        }
        SaveInventory();
    }
    
    public void RemoveItem(int itemId)
    {
        saveData.inventorySlots.RemoveAll(s => s.itemId == itemId);
        SaveInventory();
    }
    
    [ContextMenu("🎮 Add Test Items")]
    public void AddTestItems()
    {
        // Add test items for each category
        AddItem(1); AddItem(2); AddItem(3); // XeHang items
        AddItem(11); AddItem(12); AddItem(13); // ThucPham items  
        AddItem(21); AddItem(22); AddItem(23); // DungCu items
        Debug.Log("✅ Added test items to inventory!");
    }
    
    public ItemData[] GetItemsByType(ItemType type)
    {
        var items = new System.Collections.Generic.List<ItemData>();
        foreach (var slot in saveData.inventorySlots)
        {
            var itemData = itemDatabase.GetItemById(slot.itemId);
            if (itemData != null && itemData.itemType == type)
                items.Add(itemData);
        }
        
        Debug.Log($"🔍 GetItemsByType({type}): Found {items.Count} items in inventory");
        Debug.Log($"📦 Total inventory slots: {saveData.inventorySlots.Count}");
        
        return items.ToArray();
    }
    
    public void EquipToQuickSlot(int itemId, int slotIndex)
    {
        var item = itemDatabase.GetItemById(itemId);
        if (item != null && item.CanBeEquipped && slotIndex >= 0 && slotIndex < 5)
        {
            saveData.quickSlots[slotIndex] = itemId;
            SaveInventory();
        }
    }
    
    public void UnequipQuickSlot(int slotIndex)
    {
        if (slotIndex >= 0 && slotIndex < 5)
        {
            saveData.quickSlots[slotIndex] = 0;
            SaveInventory();
        }
    }
    
    void SaveInventory()
    {
        try
        {
            string json = JsonUtility.ToJson(saveData, true);
            File.WriteAllText(saveFilePath, json);
            Debug.Log("Inventory saved to: " + saveFilePath);
        }
        catch (System.Exception e)
        {
            Debug.LogError("Failed to save inventory: " + e.Message);
        }
    }
    
    void LoadInventory()
    {
        if (File.Exists(saveFilePath))
        {
            try
            {
                string json = File.ReadAllText(saveFilePath);
                saveData = JsonUtility.FromJson<InventorySaveData>(json);
                Debug.Log($"✅ Inventory loaded from: {saveFilePath}");
                Debug.Log($"📦 Loaded {saveData.inventorySlots.Count} items from JSON");
            }
            catch (System.Exception e)
            {
                Debug.LogError("Failed to load inventory: " + e.Message);
                CreateNewSaveData();
            }
        }
        else
        {
            Debug.Log($"📁 No save file found at {saveFilePath}, creating new data");
            CreateNewSaveData();
        }
    }
    
    void CreateNewSaveData()
    {
        saveData = new InventorySaveData();
        
        // Add demo items
        AddItem(1); // Xe Đẩy
        AddItem(2); // Xe Nâng  
        AddItem(3); // Bánh Mì
        EquipToQuickSlot(1, 0); // Equip Xe Đẩy to slot 1
        
        Debug.Log("Created new inventory with demo items");
    }
}
