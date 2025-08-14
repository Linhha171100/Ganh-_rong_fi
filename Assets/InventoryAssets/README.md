# Inventory System - Setup Nhanh ⚡

## 🎯 Tổng quan
- 3 tabs: Xe Hàng, Thực Phẩm, Dụng Cụ (1 ScrollView chung)
- 5 quick slots (chỉ xe hàng equip được)
- Drag & drop + Click phải remove + Tab toggle
- JSON auto save

## 📂 Hierarchy Cần Tạo

```
InventoryCanvas
└── InventoryUI (Script: InventoryUI, Active = false)
    ├── InventoryPanel 
    │   ├── TabButtons (Horizontal Layout)
    │   │   ├── XeHangTab (Button)
    │   │   ├── ThucPhamTab (Button)
    │   │   └── DungCuTab (Button)
    │   └── ContentAreas
    │       └── ScrollView → Viewport → Content (Grid Layout)
    ├── QuickSlotsPanel
    │   ├── QuickSlot1 (Script: InventorySlotUI)
    │   ├── QuickSlot2 (Script: InventorySlotUI)
    │   ├── QuickSlot3 (Script: InventorySlotUI)
    │   ├── QuickSlot4 (Script: InventorySlotUI)
    │   └── QuickSlot5 (Script: InventorySlotUI)
    └── CloseBtn (Button)
```

## 🚀 Setup 5 Phút

### 1. Tạo ItemDatabase
- **Chuột phải** Project → Create → Inventory → Item Database
- **Chuột phải** asset → "Create Demo Items" → ✅ Done!

### 2. Tạo Hierarchy (copy structure ở trên)
- **Content**: Add Grid Layout Group (Cell Size 80x80, 4 columns)
- **QuickSlots**: Mỗi slot add InventorySlotUI script

### 3. Tạo ItemSlot Prefab  
- **Panel** + **Image** + **InventorySlotUI** script
- Save as Prefab

### 4. Setup Scripts

#### **InventoryManager** (GameObject riêng):
```csharp
itemDatabase = ItemDatabase.asset
saveToAssetsFolder = true
```

#### **InventoryUI** (trên InventoryUI GameObject):
```csharp
inventoryPanel = InventoryPanel
tabButtons[0] = XeHangTab
tabButtons[1] = ThucPhamTab  
tabButtons[2] = DungCuTab
contentArea = Content (của ScrollView)
quickSlots[0-4] = 5 QuickSlots
closeButton = CloseBtn
itemSlotPrefab = ItemSlot prefab
```

#### **InventorySlotUI** (trên từng QuickSlot):
```csharp
itemIcon = Image component
```

### 5. Test
- **Play** → **Tab** → inventory mở
- **Click tabs** → đổi items
- **Kéo xe hàng** vào quick slots → OK
- **Kéo thực phẩm** → Reject!

## 📝 Scripts Summary

| Script | Đặt ở đâu | Assign gì |
|--------|-----------|-----------|
| **InventoryData.cs** | Anywhere | Không cần assign |
| **ItemDatabase.cs** | ScriptableObject | Create Demo Items |
| **InventoryManager.cs** | GameObject riêng | ItemDatabase asset |
| **InventoryUI.cs** | InventoryUI GameObject | All UI references |
| **InventorySlotUI.cs** | QuickSlots + Prefab | itemIcon |
| **FirstPersonController.cs** | Player | Tự động tìm InventoryUI |

## 🎮 Controls
- **Tab**: Toggle inventory
- **1-5**: Use quick slots
- **Drag xe hàng**: Vào quick slots
- **Click phải quick slot**: Remove

## 🛠️ Troubleshooting
- **Items không spawn**: Check ItemDatabase assigned + Create Demo Items
- **Tab không work**: Check 3 tabButtons assigned đúng thứ tự
- **Drag không work**: Check EventSystem + InventorySlotUI scripts
- **JSON không save**: Check saveToAssetsFolder = true

**Chỉ 6 scripts, 5 phút setup! 🚀**
