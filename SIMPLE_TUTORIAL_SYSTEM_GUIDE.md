# 🎯 Hướng dẫn Tutorial System đơn giản

## 📋 Tóm tắt:
- **Va chạm với NPC có tag** → Hiện "Press F"
- **Nhấn phím F** → Hiện Tutorial Panel
- **Tự động đóng** sau 5 giây hoặc rời xa NPC

## 🔧 Setup trong Unity:

### 1. Setup TutorialManager:
```
1. Tạo GameObject → Đặt tên "TutorialManager"
2. Add Component: TutorialManager script
3. Tạo UI:
   - Canvas > Panel (tutorialPanel)
   - Panel > Text-TextMeshPro (tutorialText)
   - Panel > Button (closeButton - tùy chọn)
4. Kéo các UI vào fields trong Inspector:
   - Tutorial Panel: Panel GameObject
   - Tutorial Text: TextMeshPro component
   - Close Button: Button component
```

### 2. Setup Charactor_Controller:
```
1. Kéo TutorialManager GameObject vào field "Tutorial Manager"
2. Tạo UI "Press F to interact" → Kéo vào field "Interaction Prompt"
```

### 3. Setup NPC:
```
1. Tạo GameObject cho NPC (Cube, Model, etc.)
2. Add Collider component
3. ✅ Bật "Is Trigger" = true
4. Set Tag = "NPC_SIRO" (hoặc bất kỳ tag bắt đầu với "NPC_")
```

### 4. Tạo Tags:
```
1. Inspector → Tag dropdown → "Add Tag..."
2. Tags → "+" → Nhập "NPC_SIRO"
3. Apply cho NPC GameObject
```

## 📝 NPC Tags có sẵn:

- `NPC_SIRO` - "Chào mừng bạn đến cửa hàng của Siro!..."
- `NPC_GUARD` - "Dừng lại! Tôi là lính canh..."
- `NPC_MERCHANT` - "Xin chào! Tôi là thương gia..."

## 🧪 Test:
```
Right-click TutorialManager → "Test Show NPC_SIRO"
Right-click Charactor_Controller → "Test Tutorial NPC_SIRO"
```

## 🎮 Cách thêm NPC mới:

Trong `TutorialManager.cs` → method `GetContentByTag()` → Thêm case:
```csharp
case "NPC_NEWNAME":
    return "Nội dung tutorial mới!";
```

## ⚠️ Lưu ý:
- NPC phải có **Collider** với **IsTrigger = true**
- Tag phải bắt đầu với **"NPC_"**
- **TutorialManager** phải được gán vào Charactor_Controller
- **UI components** phải được kết nối đúng

Hệ thống này rất đơn giản và dễ sử dụng! 🚀