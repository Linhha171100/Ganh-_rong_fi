# Hướng Dẫn Xử Lý Lỗi Sau Khi Xóa Photon Fusion

## Các Lỗi Đã Được Xử Lý

Sau khi xóa Photon Fusion, bạn có thể gặp các lỗi sau:

1. **NullReferenceException** - Component Fusion còn sót lại
2. **MissingReferenceException** - Reference đến Fusion components đã bị xóa
3. **Missing Prefab Assets** - Prefab references bị broken

## Cách Sử Dụng Tools

### Bước 1: Sử Dụng Tool Tổng Hợp (Khuyến Nghị)

1. Mở Unity Editor
2. Vào menu: **Tools → Fix All Fusion Errors**
3. Click nút **"Fix All Errors"**
4. Đợi tool chạy xong
5. **Lưu tất cả scenes** (Ctrl+S)
6. **Restart Unity Editor**

### Bước 2: Xử Lý Missing Prefab References (Nếu Cần)

Nếu vẫn còn lỗi về missing prefab (như Environment.prefab, Canvas_charactor.prefab):

1. Vào menu: **Tools → Fix Missing Prefab References**
2. Click **"Fix Missing Prefab References"**
3. Tool sẽ tự động xóa các reference đến prefab đã mất

### Bước 3: Xử Lý Thủ Công (Nếu Cần)

Nếu vẫn còn lỗi sau khi dùng tools:

#### A. Xóa NetworkRunner GameObjects trong Scenes:

1. Mở từng Scene:
   - `Scene_home_1.unity`
   - `Scene_home.unity`
   - `Scene_home_Main_test.unity`
   - `HieuDepTraiASSET.unity`

2. Tìm GameObject tên **"NetworkRunner"** trong Hierarchy
3. Xóa GameObject đó (Delete)

#### B. Xóa Missing Components:

1. Trong Hierarchy, tìm các GameObject có icon **"Missing Script"**
2. Chọn GameObject đó
3. Trong Inspector, click **"Remove Component"** trên component bị missing

#### C. Xử Lý Missing Prefab Assets:

Các prefab như `Environment.prefab` và `Canvas_charactor.prefab` đang reference đến các prefab khác đã bị mất. Có 2 cách:

**Cách 1: Bỏ qua (Khuyến Nghị)**
- Các lỗi này không ảnh hưởng đến gameplay
- Unity sẽ tự động bỏ qua các reference bị broken
- Chỉ cần đảm bảo không có lỗi compile

**Cách 2: Sửa Thủ Công**
1. Mở prefab `Assets/Prefab/Environment.prefab` trong Prefab Mode
2. Tìm các GameObject có icon "Missing Prefab"
3. Xóa các GameObject đó hoặc thay thế bằng prefab khác

## Các Tools Đã Tạo

1. **Fix All Fusion Errors** (`Tools → Fix All Fusion Errors`)
   - Xóa tất cả Fusion components
   - Fix missing script references
   - Xóa NetworkRunner GameObjects
   - Clean broken prefab references

2. **Remove Fusion Components** (`Tools → Remove Fusion Components`)
   - Chỉ xóa Fusion components (không fix các lỗi khác)

3. **Fix Missing Prefab References** (`Tools → Fix Missing Prefab References`)
   - Xử lý missing prefab references trong nested prefabs

## Lưu Ý Quan Trọng

1. **Luôn backup project** trước khi chạy các tools
2. **Save tất cả scenes** sau khi fix
3. **Restart Unity Editor** sau khi fix để đảm bảo mọi thay đổi được áp dụng
4. Các missing prefab assets (như trong Environment.prefab) có thể là từ asset store - bạn cần reimport asset đó nếu cần

## Kiểm Tra Kết Quả

Sau khi fix, kiểm tra Console:
- ✅ Không còn lỗi `NullReferenceException` liên quan đến Fusion
- ✅ Không còn lỗi `MissingReferenceException` liên quan đến Fusion
- ✅ Không còn lỗi compile về Fusion types

Nếu vẫn còn lỗi, hãy:
1. Restart Unity Editor
2. Xóa thư mục `Library` và để Unity rebuild
3. Kiểm tra lại Console

