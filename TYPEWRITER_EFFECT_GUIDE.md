# ✨ Typewriter Effect Tutorial System

## 🎯 Hiệu ứng Typewriter:
- **Chữ chạy từ từ** với tốc độ có thể điều chỉnh
- **Smooth animation** khi hiển thị text
- **Có thể bỏ qua** để hiện full text ngay lập tức
- **Tự động dừng** khi đóng panel

## ⚙️ Cài đặt Typewriter:

### Trong TutorialManager Inspector:
```
✅ Enable Typewriter: true
⏱️ Typewriter Speed: 0.05 (giây/ký tự)
   - 0.02: Nhanh
   - 0.05: Vừa phải  
   - 0.1: Chậm
🕐 Auto Close Time: 5 giây
```

## 🎮 Cách sử dụng:

### 1. **Hiệu ứng tự động:**
- Va chạm NPC → Nhấn F → Chữ chạy từ từ
- **Không cần làm gì thêm!**

### 2. **Bỏ qua hiệu ứng:**
```csharp
tutorialManager.SkipTypewriter(); // Hiện full text ngay
```

### 3. **Thay đổi tốc độ:**
```csharp
tutorialManager.SetTypewriterSpeed(0.02f); // Nhanh hơn
tutorialManager.SetTypewriterSpeed(0.1f);  // Chậm hơn
```

### 4. **Tắt typewriter:**
```csharp
// Trong Inspector: Enable Typewriter = false
// Hoặc code:
enableTypewriter = false;
```

## 🧪 Test Typewriter:

```
Right-click TutorialManager:
├── "Test Show NPC_SIRO" - Hiệu ứng bình thường
├── "Test Fast Typewriter" - Hiệu ứng nhanh
└── "Test Slow Typewriter" - Hiệu ứng chậm
```

## 💡 Content được cải thiện:

### NPC_SIRO:
```
"Chào mừng bạn đến với cửa hàng của Siro!

Tôi có rất nhiều đồ hữu ích cho cuộc phiêu lưu của bạn...
Vũ khí, giáp, thuốc, và nhiều thứ khác nữa!

Hãy xem qua và chọn những gì bạn cần nhé!"
```

## 🔧 Tùy chỉnh:

### Thêm âm thanh typewriter:
```csharp
// Trong TypewriterEffect coroutine:
if (audioSource && typewriterSound)
{
    audioSource.PlayOneShot(typewriterSound);
}
```

### Hiệu ứng nhấp nháy cursor:
```csharp
tutorialText.text = fullText.Substring(0, i) + "_";
```

### Pause tại dấu câu:
```csharp
if (fullText[i-1] == '.' || fullText[i-1] == '!')
{
    yield return new WaitForSeconds(typewriterSpeed * 3);
}
```

## ⚡ Performance:

- **Lightweight**: Chỉ 1 Coroutine đơn giản
- **Memory efficient**: Không cache text
- **Smooth**: 60 FPS không bị drop
- **Responsive**: Có thể dừng/skip bất kỳ lúc nào

## 🎨 Hiệu ứng visual:

- **Smooth character reveal**
- **Natural reading pace**  
- **Professional game feel**
- **Player engagement tăng**

Typewriter effect làm cho text trở nên **sinh động** và **hấp dẫn** hơn! ✨