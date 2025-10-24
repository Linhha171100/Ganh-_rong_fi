// Assets/Object/Inventory/UserInventoryDatabase.cs
using UnityEngine;
using System.Collections.Generic;
using System;

[CreateAssetMenu(fileName = "UserInventoryDatabase", menuName = "Game/DB/UserInventoryDatabase")]
public class UserInventoryDatabase : ScriptableObject
{
    // ScriptableObject quản lý kho đồ và xe đẩy của người chơi
    // - Lưu danh sách item, số lượng, thời gian cập nhật
    // - Lưu danh sách xe đẩy, trạng thái mở khóa, ngày mở khóa, độ bền
    // - Quản lý level, coin, gem của người chơi
    // - Thêm/xóa item, kiểm tra số lượng, kiểm tra đủ item
    // - Mở khóa xe đẩy, kiểm tra xe đã mở, lấy danh sách xe đã mở
    // - Xóa toàn bộ dữ liệu, lưu/tải dữ liệu
    // - Tự động xóa item số lượng <= 0 khi cập nhật
    //
    // Sử dụng cho lưu trữ dữ liệu inventory của user trong game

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

        
        public UserCart(string id, bool unlocked = false)
        {
            cartId = id;
            isUnlocked = unlocked;
            unlockDate = DateTime.Now;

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
    // Thêm item vào kho, nếu đã có thì tăng số lượng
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

        RefreshInventory(); // Xóa item số lượng <= 0
    }

    // Xóa các item có số lượng <= 0 khỏi kho
    public void RefreshInventory()
    {
        userItems.RemoveAll(item => item.quantity <= 0);
    }

    // Xóa item khỏi kho, trả về true nếu xóa thành công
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
    
    // Lấy số lượng item theo id
    public int GetItemQuantity(string itemId)
    {
        var item = userItems.Find(i => i.itemId == itemId);
        return item != null ? item.quantity : 0;
    }
    
    // Kiểm tra có đủ số lượng item không
    public bool HasItem(string itemId, int requiredQuantity = 1)
    {
        return GetItemQuantity(itemId) >= requiredQuantity;
    }
    
    // Cart management methods
    // Mở khóa xe đẩy cho user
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
    
    // Kiểm tra xe đẩy đã mở khóa chưa
    public bool IsCartUnlocked(string cartId)
    {
        var cart = userCarts.Find(c => c.cartId == cartId);
        return cart != null && cart.isUnlocked;
    }
    
    // Lấy danh sách id các xe đẩy đã mở khóa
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
    // Xóa toàn bộ dữ liệu inventory và cart của user
    public void ClearAllData()
    {
        userItems.Clear();
        userCarts.Clear();
        playerLevel = 1;
        totalCoins = 1000;
        totalGems = 100;
    }
    
    // Lưu dữ liệu (chưa implement)
    public void SaveData()
    {
        // Implement save to file/cloud
        Debug.Log("Saving user inventory data...");
    }
    
    // Tải dữ liệu (chưa implement)
    public void LoadData()
    {
        // Implement load from file/cloud
        Debug.Log("Loading user inventory data...");
    }
}
