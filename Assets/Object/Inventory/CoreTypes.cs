// Assets/Object/Inventory/CoreTypes.cs
using UnityEngine;
using System;
using System.Collections.Generic;

namespace Game.Inventory
{
    public enum ItemKind
    {
        Accessory,   // Phụ kiện
        Material,    // Nguyên liệu
        Cart         // Xe hàng
    }

    // 6 loại phụ kiện theo yêu cầu
    public enum AccessorySlot
    {
        Hat,         // Mũ
        Shirt,       // Áo  
        Pants,       // Quần
        Shoes,       // Giày
        Accessory,   // Phụ kiện tổng quát (vòng cổ, nhẫn...)
        Weapon,       // Vũ khí/công cụ
        Hair,         // Tóc
        SpecialDocument // Tài liệu đặc biệt
    }

    // 3 kiểu phương tiện kinh doanh chính
    public enum CartKind
    {
        GanhType,        // Kiểu gánh (để bán hàng truyền thống)
        XeChoType,       // Kiểu xe chở (để vận chuyển và bán hàng)
        XeEpNuocType     // Kiểu xe ép nước (để chế biến và bán nước ép)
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
