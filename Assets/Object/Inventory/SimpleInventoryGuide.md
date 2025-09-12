# 🎮 Simple Inventory System - Siêu đơn giản

## 📁 Chỉ còn 5 files chính!

### 🗄️ **Database Scripts (3 files):**
1. **DBAccessory.cs** - Quản lý phụ kiện (hat, shirt, pants, etc.)
2. **DBMaterial.cs** - Quản lý nguyên liệu (sugarcane, sugar, etc.)
3. **UserInventoryDatabase.cs** - Lưu dữ liệu user

### 🎮 **Main Scripts (2 files):**
4. **SimpleInventory.cs** - Tất cả trong 1 file (Manager + Panel + Slot + Drag&Drop)
5. **CoreTypes.cs** - Enums và types

### 🎯 **Demo Script:**
6. **SimpleInventoryDemo.cs** - Script test với buttons

---

## 🚀 Setup siêu nhanh

### 1. Tạo Databases:
```
1. Right-click → Create → Game/DB/DBAccessory
2. Right-click → Create → Game/DB/DBMaterial
3. Right-click → Create → Game/DB/UserInventoryDatabase
```

### 2. Setup DBAccessory:
```
Trong DBAccessory Inspector:
- Thêm AccessoryDefinition mới
- Điền: id, displayName, prefab, thumbnail
- Chọn accessorySlot (Hat, Shirt, Pants, Shoes, Hair, Wings)
- maxStack = 10 (mặc định)
```

### 3. Setup DBMaterial:
```
Trong DBMaterial Inspector:
- Thêm MaterialDefinition mới
- Điền: id, displayName, prefab, thumbnail
- Chọn compatibleCarts (các loại xe có thể dùng)
- maxStack = 99 (mặc định)
```

### 4. Setup UI:
```
1. Tạo UI Canvas
2. Tạo 2 Panel chính:
   - AccessoryPanel (RectTransform) - Chứa accessoryGrid
   - MaterialPanel (RectTransform) - Chứa materialGrid
3. Tạo 2 Grid con trong mỗi panel:
   - accessoryGrid (RectTransform) trong AccessoryPanel
   - materialGrid (RectTransform) trong MaterialPanel
4. Tạo 2 Tab Buttons:
   - accessoryTabButton (Button) - "Phụ kiện"
   - materialTabButton (Button) - "Nguyên liệu"
5. Add Component SimpleInventory
6. Assign: accessoryDB, materialDB, userInventory, accessoryPanel, materialPanel, accessoryGrid, materialGrid, slotPrefab, accessoryTabButton, materialTabButton
7. Tạo slotPrefab (UI Image 80x80) với:
   - Image (itemIcon)
   - TextMeshPro (quantityText)
```

### 5. Setup Demo:
```
1. Tạo buttons: Add Accessory, Add Material, Clear All, Refresh
2. Add Component SimpleInventoryDemo
3. Set test item IDs
```

---

## ✨ Tính năng

- **2 Database riêng biệt**: DBAccessory + DBMaterial
- **2 Panel riêng biệt**: Phụ kiện (stack 10) + Nguyên liệu (stack 99)
- **Drag & Drop**: Kéo thả items giữa các slots
- **UI đơn giản**: Chỉ thumbnail + số lượng
- **Tất cả trong 1 file**: SimpleInventory.cs chứa tất cả logic

---

## 🔧 Sử dụng

```csharp
// Thêm item (tự động detect loại)
SimpleInventory.Instance.AddItem("hat_001", 1);      // Accessory
SimpleInventory.Instance.AddItem("sugarcane_001", 5); // Material

// Kiểm tra item
bool hasItem = SimpleInventory.Instance.HasItem("hat_001");

// Làm mới UI
SimpleInventory.Instance.RefreshInventory();
```

---

## 📝 Ví dụ tạo items

### Phụ kiện - Mũ vàng:
```
DBAccessory:
- id: "hat_gold_001"
- displayName: "Mũ vàng"
- prefab: [Prefab của mũ vàng]
- thumbnail: [Sprite mũ vàng]
- accessorySlot: Hat
- maxStack: 10
```

### Nguyên liệu - Mía:
```
DBMaterial:
- id: "sugarcane_001"
- displayName: "Mía"
- prefab: [Prefab của mía]
- thumbnail: [Sprite mía]
- compatibleCarts: [DrinkCart, SnackCart]
- maxStack: 99
```

---

## 🎯 Kết quả

- **Chỉ 5 files chính** thay vì 8+ files
- **2 database riêng biệt** - dễ quản lý hơn
- **1 file chính** chứa tất cả logic
- **Setup siêu nhanh** - chỉ cần assign references
- **Drag & drop** hoạt động mượt mà

**Hệ thống inventory siêu đơn giản và dễ quản lý!** ✨
