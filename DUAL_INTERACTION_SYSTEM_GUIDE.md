# 🎮 Dual Interaction System - NPC & Ganh Rong

## 🎯 Tính năng mới:
- **2 loại tương tác độc lập:**
  - **NPCs** (Tag bắt đầu "NPC_") → Nhấn **F** → Hiển thị Tutorial
  - **Ganh Rong** (Tag "Ganh_Rong") → Nhấn **E** → Tương tác với vật phẩm

## 🔧 Setup trong Unity:

### 1. **UI Setup:**
```
Charactor_Controller Inspector:
├── Interaction Prompt (GameObject) - UI "Press F to interact"
├── Interaction Prompt E (GameObject) - UI "Press E to interact" 
└── Tutorial Manager (TutorialManager script)
```

### 2. **Tags Setup:**
```
Tags Manager:
├── NPC_SIRO, NPC_GUARD, NPC_MERCHANT... (cho NPCs)
└── Ganh_Rong (cho vật phẩm/items)
```

### 3. **GameObject Setup:**

#### **NPC Objects:**
```
- GameObject name: NPC_Siro
- Tag: "NPC_SIRO" 
- Collider: IsTrigger = true
- Kết quả: Hiển thị "Press F" → Nhấn F → Tutorial hiện
```

#### **Ganh Rong Objects:**
```
- GameObject name: GanhRong_Item
- Tag: "Ganh_Rong"
- Collider: IsTrigger = true  
- Kết quả: Hiển thị "Press E" → Nhấn E → Custom interaction
```

## 🎮 User Experience:

### **Scenario 1: Gần NPC**
```
Player → Va chạm NPC_SIRO → Hiển thị "Press F to interact"
→ Nhấn F → Tutorial panel hiện với step-by-step content
→ Rời xa → Ẩn prompt và tutorial
```

### **Scenario 2: Gần Ganh Rong**
```
Player → Va chạm Ganh_Rong → Hiển thị "Press E to interact"
→ Nhấn E → Custom logic (inventory, pickup, etc.)
→ Rời xa → Ẩn prompt
```

### **Scenario 3: Gần cả 2**
```
Nếu Player đứng giữa NPC và Ganh Rong:
- Hiển thị cả 2 prompts: "Press F" và "Press E"
- F → NPC interaction
- E → Ganh Rong interaction
- Hoạt động độc lập không conflict
```

## 🧪 Debug & Test:

### **Context Menu Commands:**
```
Right-click Charactor_Controller:
├── "Test Tutorial NPC_SIRO" - Test NPC interaction
├── "Test Ganh Rong Interaction" - Test Ganh Rong
└── "Debug Interaction State" - Xem trạng thái hiện tại
```

### **Console Debug:**
```
[Charactor_Controller] ✓ Gần NPC 'NPC_SIRO' - Nhấn F để tương tác
[Charactor_Controller] ✓ Gần Ganh Rong 'Ganh_Rong' - Nhấn E để tương tác
[Charactor_Controller] F key pressed! isNearNPC: True
[Charactor_Controller] E key pressed! isNearGanhRong: True
```

## 💡 Tùy chỉnh Ganh Rong Logic:

### **Trong method HandleGanhRongInteraction():**
```csharp
void HandleGanhRongInteraction()
{
    // Mở inventory UI
    InventoryUI.Instance.ShowInventory();
    
    // Pickup items
    ItemPickup itemPickup = GetComponent<ItemPickup>();
    itemPickup?.PickupItem();
    
    // Play sound
    AudioSource.PlayOneShot(pickupSound);
    
    // Show notification
    NotificationManager.Instance.ShowMessage("Đã nhặt vật phẩm!");
    
    // Destroy object sau khi pickup
    Destroy(currentGanhRongObject);
}
```

### **Tích hợp với Inventory System:**
```csharp
// Trong InteractWithGanhRong():
if (InventoryManager.Instance.HasSpace())
{
    InventoryManager.Instance.AddItem(ganhRongItem);
    ShowPickupEffect();
}
else
{
    ShowMessage("Túi đồ đã đầy!");
}
```

## 🔄 Flow Diagram:

```
Player Movement
        ↓
OnTriggerEnter Detected
        ↓
Check Object Tag
    ├── StartsWith("NPC_") → Show F Prompt
    └── Equals("Ganh_Rong") → Show E Prompt
        ↓
Input Detection
    ├── F Key → ShowTutorialPanel()
    └── E Key → InteractWithGanhRong()
        ↓
OnTriggerExit → Hide Prompts
```

## ⚡ Performance Notes:

- **2 tracking systems** chạy parallel không ảnh hưởng performance
- **Independent prompts** - có thể hiển thị cả 2 cùng lúc
- **Clean separation** - NPC logic và Ganh Rong logic hoàn toàn tách biệt
- **Scalable** - dễ thêm loại interaction thứ 3, 4...

## 🎨 UI Best Practices:

### **Prompt Positioning:**
```
F Prompt: Top-right của màn hình
E Prompt: Bottom-center của màn hình
→ Tránh overlap, user dễ phân biệt
```

### **Visual Distinction:**
```
F Prompt: Blue color, NPC icon
E Prompt: Green color, Item/Chest icon
→ User nhận biết ngay loại interaction
```

Hệ thống này cho phép **multiple interaction types** cùng lúc một cách clean và efficient! 🚀