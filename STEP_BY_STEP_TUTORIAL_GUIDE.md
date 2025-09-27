# 📖 Step-by-Step Tutorial System

## 🎯 Tính năng mới:
- **Chia nội dung thành từng đoạn** nhỏ để dễ đọc
- **Button "Tiếp theo"** để chuyển đoạn
- **Hiển thị progress** (1/4, 2/4, etc.)
- **Button "Hoàn thành"** ở đoạn cuối
- **Typewriter effect** cho từng đoạn

## 🔧 Setup trong Unity:

### UI Structure cần thiết:
```
TutorialManager GameObject
├── Canvas
├── Tutorial Panel (GameObject)
    ├── Tutorial Text (TextMeshPro)
    ├── Next Button (Button)
    │   └── Text (TextMeshPro) - sẽ tự động update
    └── Close Button (Button - tùy chọn)
```

### Inspector Settings:
```
✅ Tutorial Panel: Panel GameObject
✅ Tutorial Text: TextMeshPro component  
✅ Next Button: Button component
✅ Close Button: Button component (tùy chọn)
⚙️ Auto Close Time: 5 (thời gian mỗi đoạn nếu autoNextStep = true)
⚙️ Typewriter Speed: 0.05
✅ Enable Typewriter: true
❌ Auto Next Step: false (để user tự nhấn Next)
```

## 📝 Content Structure:

### NPC_SIRO (4 đoạn):
```
Đoạn 1: "À, chào em. Lại là một sinh viên muốn khởi nghiệp à?"

Đoạn 2: "Thời buổi này, không chỉ học giỏi là đủ đâu...
         Phải biết lăn xả, biết buôn bán, biết... gánh rong."

Đoạn 3: "Ở đây tôi có đầy đủ mọi thứ:
         • Vũ khí  
         • Giáp
         • Thuốc
         • Và nhiều thứ khác!"

Đoạn 4: "Hãy xem qua và chọn những gì em cần nhé!
         Chúc em thành công trên con đường khởi nghiệp!"
```

### NPC_GUARD (3 đoạn):
```
Đoạn 1: "Dừng lại! Tôi là lính canh của thành phố này."
Đoạn 2: "Bạn có vẻ là người lạ mặt..."
Đoạn 3: "Hãy xuất trình giấy tờ của bạn ngay!"
```

## 🎮 Cách hoạt động:

### 1. **User Flow:**
```
Va chạm NPC → Nhấn F → Hiển thị đoạn 1 → Nhấn "Tiếp theo (1/4)"
→ Hiển thị đoạn 2 → Nhấn "Tiếp theo (2/4)" → ... → "Hoàn thành"
```

### 2. **Button Text tự động:**
- **"Tiếp theo (1/4)"** - Khi còn đoạn tiếp theo
- **"Hoàn thành"** - Ở đoạn cuối cùng

### 3. **Typewriter cho từng đoạn:**
- Mỗi đoạn sẽ có hiệu ứng chữ chạy riêng
- Có thể skip bằng `SkipTypewriter()`

## 🧪 Test Commands:

```
Right-click TutorialManager:
├── "Test Show NPC_SIRO" - Test 4 đoạn
├── "Test Fast Typewriter" - Typewriter nhanh  
├── "Test Slow Typewriter" - Typewriter chậm
└── "Test Hide Tutorial" - Đóng ngay lập tức
```

## 💡 Thêm NPC mới:

Trong method `GetStepsByTag()`:
```csharp
case "NPC_DOCTOR":
    return new string[]
    {
        "Tôi là bác sĩ ở đây.",
        "Bạn có vấn đề gì về sức khỏe không?", 
        "Tôi có thể chữa trị cho bạn!"
    };
```

## ⚙️ Tùy chỉnh:

### Auto Next Step:
```csharp
autoNextStep = true; // Tự động chuyển đoạn sau 5 giây
```

### Custom timing cho từng đoạn:
```csharp
// Trong ShowCurrentStep(), có thể thêm:
float stepDelay = currentStepIndex == 0 ? 3f : 5f; // Đoạn đầu nhanh hơn
```

### Keyboard shortcuts:
```csharp
// Trong Update():
if (Input.GetKeyDown(KeyCode.Space)) NextStep();
if (Input.GetKeyDown(KeyCode.Escape)) HideTutorial();
```

## ✅ Ưu điểm:

- **Dễ đọc**: Nội dung không bị dài quá khung panel
- **Interactive**: User control flow bằng button clicks  
- **Progressive**: Hiển thị thông tin từ từ, không overwhelm
- **Flexible**: Dễ thêm/sửa content cho từng NPC
- **Visual feedback**: Progress indicator rõ ràng

Hệ thống này perfect cho những đoạn hội thoại dài! 🚀