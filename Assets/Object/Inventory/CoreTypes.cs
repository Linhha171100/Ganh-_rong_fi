// Assets/Object/Inventory/CoreTypes.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Game.Inventory
{
    public enum ItemKind
    {
        Accessory,   // Phụ kiện
        Material     // Nguyên liệu

        
    }

    // 6 loại phụ kiện
    public enum AccessorySlot
    {
        Pants,       // Quần
        Shirt,       // Áo
        Shoes,       // Giày
        Hat,         // Mũ
        Hair,        // Tóc
        Wings        // Cánh
    }

    // Loại xe hàng (bạn có thể thêm/bớt)
    public enum CartKind
    {
        Generic,     // Xe hàng chung
        DrinkCart,   // Xe bán nước
        SnackCart,   // Xe bán đồ ăn vặt
        FruitCart,   // Xe bán trái cây
        NoodleCart,  // Xe bán mì
        IceCreamCart,// Xe bán kem
        CoffeeCart   // Xe bán cà phê
    }
    
    // Rarity levels for items
    public enum ItemRarity
    {
        Common = 1,      // Thường
        Uncommon = 2,    // Hiếm
        Rare = 3,        // Rất hiếm
        Epic = 4,        // Huyền thoại
        Legendary = 5    // Thần thoại
    }
    
    // Inventory categories for UI organization
    public enum InventoryCategory
    {
        All,             // Tất cả
        Accessories,     // Phụ kiện
        Materials,       // Nguyên liệu
        Carts,           // Xe hàng
        Consumables      // Vật phẩm tiêu dùng
    }
}
