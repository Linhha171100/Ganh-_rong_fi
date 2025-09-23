// Assets/Object/Inventory/UserInventoryDatabase.cs
using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "UserInventoryDatabase", menuName = "Game/DB/UserInventoryDatabase")]
public class UserInventoryDatabase : ScriptableObject
{
    [System.Serializable]
    public class InventoryItem
    {
        public string itemId;              // ID của item trong ItemDatabase
        public int quantity;               // Số lượng hiện có
        public DateTime lastUpdated;       // Thời gian cập nhật cuối
        
        public InventoryItem(string id, int qty = 0)
        {
            itemId = id;
            quantity = qty;
            lastUpdated = DateTime.Now;
        }
    }
    
    [System.Serializable]
    public class UserCart
    {
        public string cartId;              // ID của cart trong CartDatabase
        public bool isUnlocked;            // Đã mở khóa chưa
        public DateTime unlockDate;        // Ngày mở khóa
        public int currentDurability;      // Độ bền hiện tại
        
        public UserCart(string id, bool unlocked = false)
        {
            cartId = id;
            isUnlocked = unlocked;
            unlockDate = DateTime.Now;
            currentDurability = 100;
        }
    }
    
    [Header("User Inventory Data")]
    public List<InventoryItem> userItems = new List<InventoryItem>();
    public List<UserCart> userCarts = new List<UserCart>();
    
    [Header("User Stats")]
    public int playerLevel = 1;
    public int totalCoins = 1000;
    public int totalGems = 100;

    // Item management methods
    public void AddItem(string itemId, int quantity = 1)
    {
        var existingItem = userItems.Find(item => item.itemId == itemId);
        if (existingItem != null)
        {
            existingItem.quantity += quantity;
            existingItem.lastUpdated = DateTime.Now;
        }
        else
        {
            userItems.Add(new InventoryItem(itemId, quantity));
        }

        RefreshInventory();
    }

    public void RefreshInventory()
    {
        userItems.RemoveAll(item => item.quantity <= 0);
    }

    public bool RemoveItem(string itemId, int quantity = 1)
    {
        var existingItem = userItems.Find(item => item.itemId == itemId);
        if (existingItem != null && existingItem.quantity >= quantity)
        {
            existingItem.quantity -= quantity;
            existingItem.lastUpdated = DateTime.Now;
            
            // Xóa item nếu số lượng = 0
            if (existingItem.quantity <= 0)
            {
                userItems.Remove(existingItem);
            }
            return true;
        }
        return false;
    }
    
    public int GetItemQuantity(string itemId)
    {
        var item = userItems.Find(i => i.itemId == itemId);
        return item != null ? item.quantity : 0;
    }
    
    public bool HasItem(string itemId, int requiredQuantity = 1)
    {
        return GetItemQuantity(itemId) >= requiredQuantity;
    }
    
    // Cart management methods
    public void UnlockCart(string cartId)
    {
        var existingCart = userCarts.Find(cart => cart.cartId == cartId);
        if (existingCart == null)
        {
            userCarts.Add(new UserCart(cartId, true));
        }
        else
        {
            existingCart.isUnlocked = true;
            existingCart.unlockDate = DateTime.Now;
        }
    }
    
    public bool IsCartUnlocked(string cartId)
    {
        var cart = userCarts.Find(c => c.cartId == cartId);
        return cart != null && cart.isUnlocked;
    }
    
    public List<string> GetUnlockedCartIds()
    {
        var unlockedCarts = new List<string>();
        foreach (var cart in userCarts)
        {
            if (cart.isUnlocked)
            {
                unlockedCarts.Add(cart.cartId);
            }
        }
        return unlockedCarts;
    }
    
    // Utility methods
    public void ClearAllData()
    {
        userItems.Clear();
        userCarts.Clear();
        playerLevel = 1;
        totalCoins = 1000;
        totalGems = 100;
    }
    
    public void SaveData()
    {
        // Implement save to file/cloud
        Debug.Log("Saving user inventory data...");
    }
    
    public void LoadData()
    {
        // Implement load from file/cloud
        Debug.Log("Loading user inventory data...");
    }
}
