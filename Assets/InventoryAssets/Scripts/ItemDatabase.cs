using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "ItemDatabase", menuName = "Inventory/Item Database")]
public class ItemDatabase : ScriptableObject
{
    public List<ItemData> items = new List<ItemData>();
    
    public ItemData GetItemById(int id) => items.Find(x => x.id == id);
    public List<ItemData> GetItemsByType(ItemType type) => items.FindAll(x => x.itemType == type);
    
    [ContextMenu("Create Demo Items")]
    public void CreateDemoItems()
    {
        items.Clear();
        
        // Xe Hàng (có thể equip)
        items.Add(new ItemData { id = 1, itemName = "Xe Đẩy", itemType = ItemType.XeHang, description = "Xe đẩy hàng hóa" });
        items.Add(new ItemData { id = 2, itemName = "Xe Nâng", itemType = ItemType.XeHang, description = "Xe nâng công nghiệp" });
        
        // Thực Phẩm
        items.Add(new ItemData { id = 3, itemName = "Bánh Mì", itemType = ItemType.ThucPham, description = "Bánh mì tươi ngon" });
        items.Add(new ItemData { id = 4, itemName = "Nước Suối", itemType = ItemType.ThucPham, description = "Nước tinh khiết" });
        
        // Dụng Cụ
        items.Add(new ItemData { id = 5, itemName = "Búa", itemType = ItemType.DungCu, description = "Búa sắt chắc chắn" });
        items.Add(new ItemData { id = 6, itemName = "Cưa", itemType = ItemType.DungCu, description = "Cưa gỗ sắc bén" });
        
        Debug.Log("Created 6 demo items!");
    }
}
