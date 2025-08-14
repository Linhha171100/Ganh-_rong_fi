using System.Collections.Generic;
using UnityEngine;

// Gộp tất cả data structures vào 1 file
public enum ItemType
{
    XeHang,     // Có thể equip
    ThucPham,   // Không equip
    DungCu      // Không equip
}

[System.Serializable]
public class ItemData
{
    public int id;
    public string itemName;
    public Sprite itemIcon;
    public ItemType itemType;
    public string description;
    
    // Auto-calculate canBeEquipped từ itemType
    public bool CanBeEquipped => itemType == ItemType.XeHang;
}

[System.Serializable]
public class InventorySlot
{
    public int itemId;
    public int quantity = 1; // Simplified - always 1
}

[System.Serializable]
public class InventorySaveData
{
    public List<InventorySlot> inventorySlots = new List<InventorySlot>();
    public int[] quickSlots = new int[5]; // Quick slot item IDs
}
