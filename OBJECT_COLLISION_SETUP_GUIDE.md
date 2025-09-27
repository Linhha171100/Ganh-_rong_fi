# 🎯 Hướng Dẫn Setup Va Chạm Với Object Cụ Thể

## 📋 **Setup Requirements**

### **1. Player GameObject Setup:**
- ✅ `Charactor_Controller` script attached
- ✅ `Collider` component với `IsTrigger = true`
- ✅ `Rigidbody` component (để collision detection hoạt động)

### **2. NPC GameObject Setup:**
- ✅ Bất kỳ GameObject nào (không cần tag đặc biệt)
- ✅ `Collider` component với `IsTrigger = true` 
- ✅ Đặt ở vị trí player có thể tiếp cận

### **3. Inspector Assignments trong Charactor_Controller:**
- ✅ **Target NPC Object**: Kéo thả NPC GameObject vào đây
- ✅ **Tutorial Panel**: GameObject chứa UI tutorial  
- ✅ **Interaction Prompt**: GameObject hiển thị "Press F"
- ✅ **Interaction Key**: Đặt KeyCode.F

## 🔧 **Cách Thực Hiện**

### **Bước 1: Chọn Player GameObject**
```
1. Select Player GameObject trong Hierarchy
2. Tìm Charactor_Controller component trong Inspector  
3. Tìm section "NPC Interaction"
```

### **Bước 2: Assign Target NPC Object**
```
1. Trong Inspector của Player, tìm field "Target NPC Object"
2. Kéo NPC GameObject từ Hierarchy vào field này
3. Script sẽ tự động validate setup
```

### **Bước 3: Setup NPC GameObject**
```
1. Select NPC GameObject
2. Add Collider component (Box Collider, Sphere Collider, etc.)
3. Bật IsTrigger = true trong Collider component
4. Điều chỉnh kích thước Collider phù hợp với interaction range
```

## 🔍 **Debug & Validation**

### **Auto Validation trong Start():**
- ✅ `Target NPC Object: 'ObjectName' đã được assign`
- ✅ `NPC Object 'ObjectName' setup đúng với Collider IsTrigger = true`
- ⚠️ `Target NPC Object chưa được assign!`
- ❌ `NPC Object 'ObjectName' không có Collider component!`
- ⚠️ `NPC Object 'ObjectName' có Collider nhưng IsTrigger = false`

### **Runtime Debug Logs:**
```
[Charactor_Controller] OnTriggerEnter - Object: NPCName
[Charactor_Controller] ✓ Near target NPC object 'NPCName'! Press F to interact
[Charactor_Controller] ✓ Interaction prompt shown

[Charactor_Controller] F key pressed! isNearNPC: true
[Charactor_Controller] Calling ShowTutorialPanel()
[Charactor_Controller] ✓ Tutorial panel set to: true
```

## 🎮 **Cách Sử Dụng**

### **Multiple NPCs:**
```csharp
// Có thể có nhiều NPC objects khác nhau
// Chỉ cần thay đổi targetNPCObject trong Inspector
// Không cần thay đổi code
```

### **Dynamic Assignment:**
```csharp
// Có thể thay đổi target NPC runtime
public void ChangeTargetNPC(GameObject newNPC)
{
    targetNPCObject = newNPC;
}
```

## 🚨 **Troubleshooting**

### **❌ Không có collision detection**
**Kiểm tra:**
- Player có Rigidbody component?
- Player có Collider với IsTrigger = true?  
- NPC có Collider với IsTrigger = true?
- Target NPC Object đã được assign trong Inspector?

### **❌ "Object is not the target NPC object"**
**Nguyên nhân:** Va chạm với object khác, không phải target NPC
**Giải pháp:** Đảm bảo đã assign đúng NPC GameObject trong field "Target NPC Object"

### **❌ "Target NPC Object chưa được assign"**
**Giải pháp:** 
1. Select Player GameObject
2. Trong Inspector, tìm Charactor_Controller component
3. Kéo NPC GameObject vào field "Target NPC Object"

### **❌ Va chạm được detect nhưng không bấm F được**
**Kiểm tra:**
- Tutorial Panel đã được assign?
- Tutorial Panel có Canvas component?
- Interaction Prompt đã được assign?

## 🎯 **Ưu Điểm Của Cách Này**

### **So với Tag-based:**
- ✅ **Linh hoạt hơn**: Không cần tạo tag đặc biệt
- ✅ **Chính xác hơn**: Chỉ va chạm với object được chỉ định
- ✅ **Dễ debug**: Rõ ràng object nào được target
- ✅ **Multiple objects**: Dễ dàng thay đổi target NPC

### **Performance:**
- ✅ **Faster**: `gameObject == targetNPCObject` nhanh hơn `CompareTag()`
- ✅ **Memory efficient**: Không cần string comparison

---

**🔔 Lưu ý quan trọng:**
- Chỉ 1 NPC có thể được target tại 1 thời điểm
- Nếu cần multiple NPCs cùng lúc, có thể dùng List&lt;GameObject&gt; hoặc tag-based approach