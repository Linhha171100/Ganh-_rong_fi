# 📝 Script-Based Tutorial System - Hướng dẫn sử dụng

## ✨ Ưu điểm của Script-based system:

✅ **Không cần setup Inspector** - Tất cả content được viết sẵn trong code  
✅ **Dễ quản lý** - Tập trung tất cả nội dung ở một chỗ  
✅ **Dễ version control** - Content được track trong Git  
✅ **Linh hoạt** - Có thể thêm logic phức tạp cho từng NPC  

## 🎯 Cách hoạt động:

1. **Player va chạm NPC** có tag (ví dụ: "NPC_SIRO")
2. **Charactor_Controller** gửi tag đến **TutorialManager**
3. **TutorialManager** tự động tìm content trong method `GetTutorialContentByTag()`
4. **Hiển thị tutorial** với typewriter effect
5. **Tự động đóng** sau 3 giây

## 🔧 Setup trong Unity:

### Bước 1: Setup TutorialManager GameObject
```
1. Tạo GameObject → Add TutorialManager script
2. Setup UI: Canvas → Panel → TextMeshPro + Buttons
3. Kết nối UI references trong Inspector:
   - Tutorial Text: TextMeshPro component
   - Next Button: Button component
   - Skip Button: Button component (optional)
```

### Bước 2: Setup Charactor_Controller  
```
1. Kéo TutorialManager GameObject vào field "Tutorial Manager"
2. Kéo Interaction Prompt UI vào field "Interaction Prompt"
3. Set Interaction Key = F
```

### Bước 3: Setup NPC GameObject
```
1. Tạo NPC GameObject (Cube, Model, etc.)
2. Add Collider + Is Trigger = true
3. Set Tag = một trong các tag có sẵn (xem danh sách bên dưới)
```

## 📋 Danh sách NPC Tags có sẵn:

| Tag | Nhân vật | Nội dung |
|-----|----------|----------|
| `NPC_SIRO` | Siro - Chủ cửa hàng | Chào mừng đến cửa hàng, bán đồ hữu ích |
| `NPC_MERCHANT` | Thương gia lang thang | Bán đồ hiếm từ khắp thế giới |  
| `NPC_GUARD` | Lính canh | Kiểm tra giấy tờ, bảo vệ an ninh |
| `NPC_VILLAGER` | Dân làng | Hướng dẫn đường đi, cuộc sống yên bình |
| `NPC_BLACKSMITH` | Thợ rèn | Chế tạo và sửa chữa vũ khí |
| `NPC_INNKEEPER` | Chủ quán trọ | Nghỉ ngơi và phục hồi sức lực |
| `NPC_WIZARD` | Pháp sư | Dạy magic và phép thuật |

## ➕ Cách thêm NPC mới:

Mở file `TutorialManager.cs` → Tìm method `GetTutorialContentByTag()` → Thêm case mới:

```csharp
case "NPC_TEN_MOI":
    return "Nội dung tutorial cho NPC mới!\n\n" +
           "Dòng thứ hai của tutorial.\n" +
           "Và dòng thứ ba!";
```

## 🧪 Test và Debug:

### Test trong Editor:
```
1. Right-click TutorialManager → "Debug Script Tutorial Content"
2. Console sẽ hiện danh sách tất cả NPCs có sẵn

3. Right-click TutorialManager → "Test Find NPC_SIRO"  
4. Sẽ hiện tutorial của NPC_SIRO ngay lập tức
```

### Test trong Game:
```
1. Di chuyển Player đến gần NPC
2. Console: "✓ Near NPC with tag 'NPC_SIRO'! Press F to interact"
3. Nhấn F → Tutorial hiện với typewriter effect
4. Tự động đóng sau 3 giây hoặc di chuyển xa NPC
```

## 🔧 Tùy chỉnh nội dung:

### Format text với line breaks:
```csharp
return "Dòng 1\n" +           // \n = xuống dòng
       "Dòng 2\n\n" +         // \n\n = cách 1 dòng  
       "Dòng 3";
```

### Thêm điều kiện logic:
```csharp
case "NPC_SIRO":
    if (PlayerLevel > 5)
        return "Chào khách VIP! Bạn được giảm giá 20%!";
    else
        return "Chào mừng khách hàng mới đến cửa hàng!";
```

### Content ngẫu nhiên:
```csharp
case "NPC_VILLAGER":
    string[] randomTexts = {
        "Thời tiết hôm nay đẹp quá!",
        "Mùa màng năm nay bội thu!",
        "Bạn có nghe tin gì mới không?"
    };
    return randomTexts[Random.Range(0, randomTexts.Length)];
```

## ⚠️ Lưu ý quan trọng:

- **Tag phải chính xác**: `NPC_SIRO` ≠ `npc_siro` ≠ `NPC_Siro`
- **NPC cần Collider**: IsTrigger = true bắt buộc
- **Tutorial Text UI**: Phải gán TextMeshPro component
- **Default case**: Nếu tag không tồn tại, sẽ hiện nội dung mặc định

## 🎨 Ưu điểm so với Inspector setup:

| Script-based | Inspector-based |
|--------------|-----------------|
| ✅ Không cần setup UI | ❌ Phải setup từng element |
| ✅ Code có thể logic phức tạp | ❌ Chỉ text tĩnh |
| ✅ Dễ backup/restore | ❌ Dễ mất data |
| ✅ Version control tốt | ❌ Khó track changes |
| ✅ Có thể random content | ❌ Content cố định |

Hệ thống này giúp quản lý tutorial content hiệu quả và dễ mở rộng! 🚀