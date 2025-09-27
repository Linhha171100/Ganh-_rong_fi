# Hướng dẫn sử dụng Tag-Based NPC Tutorial System

## Cách setup đơn giản:

### 1. Setup NPC GameObject:
- Tạo NPC GameObject trong scene
- Thêm **Collider** component (Box Collider, Sphere Collider, etc.)
- **BẮT BUỘC**: Bật `IsTrigger = true` trong Collider
- Gán Tag cho NPC (ví dụ: "NPC_SIRO")

### 2. Setup Charactor_Controller:
- Kéo **TutorialManager** GameObject vào field `Tutorial Manager`
- Kéo UI **Interaction Prompt** GameObject vào field `Interaction Prompt`
- Key tương tác mặc định là phím **F** (có thể thay đổi trong `Interaction Key`)

### 3. Các Tag NPC được hỗ trợ:
- `"NPC_SIRO"` - NPC Siro cụ thể
- Bất kỳ tag nào bắt đầu bằng `"NPC_"` (ví dụ: "NPC_MERCHANT", "NPC_GUARD", etc.)

## Logic hoạt động:

1. **Player va chạm với NPC có tag hợp lệ** → Hiện interaction prompt
2. **Player nhấn phím F** → Hiện Tutorial Panel thông qua TutorialManager
3. **Player rời khỏi vùng NPC** → Ẩn prompt và đóng tutorial panel

## Debug và Test:

### Context Menu Commands:
- Right-click Charactor_Controller → **"Test NPC Interaction"**: Test mở/đóng tutorial
- Right-click Charactor_Controller → **"Debug Current NPC"**: Xem NPC tag hiện tại

### Console Logs:
```
[Charactor_Controller] ✓ Near NPC with tag 'NPC_SIRO'! Press F to interact
[Charactor_Controller] F key pressed! isNearNPC: True
[Charactor_Controller] ✓ Hiển thị tutorial cho NPC tag: NPC_SIRO
```

## Ưu điểm của Tag-based system:

✅ **Đơn giản**: Không cần kéo thả GameObjects vào danh sách  
✅ **Linh hoạt**: Dễ dàng thêm NPC mới chỉ bằng cách gán tag  
✅ **Performance**: Không cần duyệt qua danh sách GameObject  
✅ **Scale tốt**: Có thể có nhiều NPC cùng loại với cùng tag  

## Lưu ý quan trọng:

⚠️ **NPC GameObject phải có Collider với IsTrigger = true**  
⚠️ **TutorialManager phải được gán vào Charactor_Controller**  
⚠️ **Tag phải được tạo trước trong Unity Tags Manager**