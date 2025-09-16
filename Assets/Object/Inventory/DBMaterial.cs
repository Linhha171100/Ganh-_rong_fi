// Assets/Object/Inventory/DBMaterial.cs
using UnityEngine;
using System.Collections.Generic;
using Game.Inventory;

[CreateAssetMenu(fileName = "DBMaterial", menuName = "Game/DB/DBMaterial")]
public class DBMaterial : ScriptableObject
{
    [System.Serializable]
    public class MaterialDefinition
    {
        [Header("Basic Info")]
        public string id;                    // Unique ID (e.g., "sugarcane_001")
        public string displayName;           // Tên hiển thị

        [Header("Visual")]
        public GameObject prefab;           // Prefab của nguyên liệu
        public Sprite thumbnail;            // Ảnh thumbnail

        [Header("Material Settings")]
        public int maxStack = 99;           // Số lượng tối đa có thể stack (99 cho nguyên liệu)
        public List<CartKind> compatibleCarts; // Các loại xe có thể sử dụng nguyên liệu này

        [Header("Value Material")]
        public int EXPMaterial;             // EXP của nguyên liệu
        public int priceMaterial;           // Giá gốc của nguyên liệu
        public int ProfitMaterial;          // lợi nhuận

        


    }
    
    [Header("Material Definitions")]
    public List<MaterialDefinition> materials = new List<MaterialDefinition>();
    
    // Helper methods
    public MaterialDefinition GetMaterialById(string id)
    {
        return materials.Find(material => material.id == id);
    }
    
    public List<MaterialDefinition> GetMaterialsForCart(CartKind cartKind)
    {
        return materials.FindAll(material => material.compatibleCarts.Contains(cartKind));
    }
}
