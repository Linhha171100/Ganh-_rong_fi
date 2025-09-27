# 🔗 Hướng dẫn kết nối với TutorialManager

## Bước 1: Setup TutorialManager GameObject

### 1.1 Tạo TutorialManager GameObject:
```
1. Tạo Empty GameObject trong Scene
2. Đặt tên: "TutorialManager"
3. Add Component: TutorialManager script
4. Setup UI components (xem bước 1.2)
```

### 1.2 Setup UI cho TutorialManager:
```
TutorialManager GameObject
├── Canvas (nếu chưa có)
├── Tutorial Panel (GameObject với Image component)
    ├── Tutorial Text (TextMeshPro component)
    ├── Next Button (Button component)
    └── Skip Button (Button component - optional)
```

### 1.3 Kết nối UI References trong TutorialManager:
- **Tutorial Text**: Kéo TextMeshPro object vào field `Tutorial Text`
- **Next Button**: Kéo Button object vào field `Next Button`  
- **Skip Button**: Kéo Button object vào field `Skip Button` (tùy chọn)

## Bước 2: Setup NPC Tutorial Data

### 2.1 Trong TutorialManager Inspector:
1. Mở rộng **"NPC-based Tutorials"** section
2. Set **Size** = 1 (hoặc số lượng NPC bạn có)
3. Setup Element 0:
   - **NPC Tag**: "NPC_SIRO"
   - **NPC Name**: "Siro"
   - **Tutorial Text**: "Chào mừng đến với cửa hàng của Siro! Đây là nơi bạn có thể mua các món đồ hữu ích."
   - **Auto Close**: ✓ true
   - **Auto Close Delay**: 3.0

### 2.2 Thêm nhiều NPC:
```
Element 0: NPC_SIRO
Element 1: NPC_MERCHANT  
Element 2: NPC_GUARD
...
```

## Bước 3: Kết nối với Charactor_Controller

### 3.1 Trong Charactor_Controller Inspector:
1. Tìm **"NPC Interaction"** section
2. **Tutorial Manager**: Kéo TutorialManager GameObject vào đây
3. **Interaction Prompt**: Kéo UI prompt ("Press F to interact") vào đây
4. **Interaction Key**: F (mặc định)

## Bước 4: Setup NPC GameObject

### 4.1 Tạo NPC:
```
1. Tạo GameObject cho NPC (cube, model, etc.)
2. Add Collider component (Box/Sphere/Capsule)
3. ✅ BẮT BUỘC: Bật "Is Trigger" = true
4. Set Tag = "NPC_SIRO" (hoặc tag khác)
```

### 4.2 Tạo Tag trong Unity:
```
1. Inspector → Tag dropdown → "Add Tag..."
2. Tags → "+" → Nhập "NPC_SIRO"
3. Apply tag cho NPC GameObject
```

## Bước 5: Test hệ thống

### 5.1 Test trong Editor:
1. Right-click **Charactor_Controller** → **"Test NPC Interaction"**
2. Kiểm tra Console logs:
   ```
   [TutorialManager] Tìm tutorial cho NPC tag: NPC_SIRO
   [TutorialManager] ✓ Hiển thị tutorial cho NPC: Siro
   ```

### 5.2 Test trong Game:
1. Di chuyển Player đến gần NPC
2. Console sẽ hiện: `✓ Near NPC with tag 'NPC_SIRO'! Press F to interact`
3. Nhấn phím F → Tutorial panel xuất hiện
4. Di chuyển xa NPC → Panel tự động đóng

## Bước 6: Troubleshooting

### ❌ "Không tìm thấy tutorial data cho NPC tag":
- Kiểm tra **NPC Tag** trong TutorialManager có đúng không
- Kiểm tra **Tag** của NPC GameObject có đúng không (phân biệt hoa thường)

### ❌ "TutorialManager chưa được gán":
- Kéo TutorialManager GameObject vào field trong Charactor_Controller

### ❌ Collision không hoạt động:
- Kiểm tra NPC có **Collider component** không
- Kiểm tra **Is Trigger = true** chưa
- Kiểm tra Player có **Rigidbody** hoặc **CharacterController** không

### ❌ Tutorial không hiển thị:
- Kiểm tra **Tutorial Text** field đã được gán chưa
- Kiểm tra **Canvas** có được setup đúng không
- Kiểm tra **Tutorial Panel** có active không

## 🎯 Kết quả mong đợi:

1. **Khi Player đến gần NPC** → Hiện "Press F to interact"
2. **Khi nhấn F** → Hiện tutorial với nội dung của NPC đó  
3. **Sau 3 giây** → Tutorial tự động đóng
4. **Khi rời xa NPC** → Prompt và tutorial đóng

## 📝 Example Setup:

```csharp
// Trong TutorialManager Inspector:
NPC Tutorials:
  Element 0:
    NPC Tag: "NPC_SIRO"
    NPC Name: "Siro - Chủ cửa hàng"
    Tutorial Text: "Chào em! Tôi là Siro, chủ cửa hàng này. Bạn cần mua gì không?"
    Auto Close: true
    Auto Close Delay: 4.0

  Element 1:  
    NPC Tag: "NPC_GUARD"
    NPC Name: "Lính canh"
    Tutorial Text: "Halt! Ai đó! Hãy xuất trình giấy tờ của bạn."
    Auto Close: true
    Auto Close Delay: 3.0
```