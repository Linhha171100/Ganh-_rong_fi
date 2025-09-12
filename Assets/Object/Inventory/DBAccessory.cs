// Assets/Object/Inventory/DBAccessory.cs
using UnityEngine;
using System.Collections.Generic;
using Game.Inventory;

// Data phụ kiện (quần, áo, tóc, mũ, v.v.)
[CreateAssetMenu(fileName = "DBAccessory", menuName = "Game/DB/DBAccessory")]
public class DBAccessory : ScriptableObject
{
    [System.Serializable]
    public class AccessoryDefinition
    {
        [Header("Basic Info")]
        public string id;                    // Unique ID (e.g., "hat_001")
        public string displayName;           // Tên hiển thị
        
        [Header("Visual")]
        public GameObject prefab;           // Prefab của phụ kiện
        public Sprite thumbnail;            // Ảnh thumbnail
        
        [Header("Accessory Settings")]
        public AccessorySlot accessorySlot; // Vị trí phụ kiện (quần, áo, tóc, etc.)
        public int maxStack = 10;           // Số lượng tối đa có thể stack (10 cho phụ kiện)
    }
    
    [Header("Accessory Definitions")]
    public List<AccessoryDefinition> accessories = new List<AccessoryDefinition>();
    
    // Helper methods
    public AccessoryDefinition GetAccessoryById(string id)
    {
        return accessories.Find(accessory => accessory.id == id);
    }
    
    public List<AccessoryDefinition> GetAccessoriesBySlot(AccessorySlot slot)
    {
        return accessories.FindAll(accessory => accessory.accessorySlot == slot);
    }
}
