# Hướng Dẫn Setup Hệ Thống Preview Cart

## Tổng Quan
Hệ thống preview cart cho phép người chơi xem trước vị trí đặt cart trước khi xác nhận, với khả năng di chuyển theo chuột và kiểm tra vị trí hợp lệ.

## Các Component Mới

### 1. CartPreviewManager
- **Chức năng**: Quản lý toàn bộ hệ thống preview
- **Tính năng**:
  - Tạo preview object theo chuột
  - Kiểm tra vị trí đặt hợp lệ
  - Thay đổi màu sắc preview (xanh = hợp lệ, đỏ = không hợp lệ)
  - Xử lý input (click trái = đặt, click phải/ESC = hủy)

### 2. CartPreviewMaterial
- **Chức năng**: Quản lý material và màu sắc cho preview
- **Tính năng**:
  - Tạo material trong suốt cho preview
  - Định nghĩa màu sắc cho vị trí hợp lệ/không hợp lệ

## Cách Setup

### Bước 1: Tạo CartPreviewManager
1. Tạo empty GameObject trong scene
2. Đặt tên: "CartPreviewManager"
3. Add component `CartPreviewManager`
4. Cấu hình các thông số:
   - **Ground Layer Mask**: Layer của mặt đất (thường là Default)
   - **Preview Height**: Độ cao preview so với mặt đất (0.1f)
   - **Preview Material**: Material cho preview (có thể để null, sẽ tự tạo)
   - **Valid Placement Color**: Màu xanh cho vị trí hợp lệ
   - **Invalid Placement Color**: Màu đỏ cho vị trí không hợp lệ

### Bước 2: Cập nhật InventoryCartSlot
1. Mở các InventoryCartSlot trong scene
2. Trong component `InventoryCartSlot`, gán reference:
   - **Preview Manager**: Kéo CartPreviewManager vào đây
3. Đặt **Shortcut Key** cho từng slot (ví dụ: KeyCode.Alpha1, KeyCode.Alpha2, ...)

### Bước 3: Tạo Preview Material (Tùy chọn)
1. Right-click trong Project window
2. Create > Game > Materials > CartPreviewMaterial
3. Cấu hình màu sắc và material
4. Gán vào CartPreviewManager

## Cách Sử Dụng

### Cho Người Chơi:
1. **Bắt đầu preview**: 
   - Nhấn phím shortcut của slot có cart
   - Hoặc double-click vào slot có cart
2. **Di chuyển preview**: Di chuyển chuột để xem vị trí đặt
3. **Đặt cart**: Click chuột trái khi preview màu xanh
   - **Cart item sẽ bị tiêu thụ** khỏi inventory sau khi đặt thành công
4. **Hủy preview**: Click chuột phải hoặc nhấn ESC
   - **Cart item vẫn còn** trong inventory nếu hủy preview

### Cho Developer:
- **Test**: Sử dụng DemoCart để thêm cart vào inventory
- **Debug**: Kiểm tra Console để xem log messages
- **Customize**: Sửa đổi logic trong `IsValidPlacementPosition()` để thay đổi điều kiện đặt cart

## Tính Năng Nâng Cao

### 1. Kiểm Tra Vị Trí Hợp Lệ
Sửa đổi method `IsValidPlacementPosition()` trong CartPreviewManager:
```csharp
bool IsValidPlacementPosition(Vector3 position)
{
    // Kiểm tra khoảng cách với player
    float distanceToPlayer = Vector3.Distance(position, playerTransform.position);
    if (distanceToPlayer < minPlacementDistance) return false;
    
    // Kiểm tra collision với objects khác
    Collider[] colliders = Physics.OverlapSphere(position, placementRadius);
    // ... logic kiểm tra
    
    return true;
}
```

### 2. Thêm Effects
Trong method `PlaceCart()`:
```csharp
// Thêm particle effect
if (placementEffect != null)
{
    Instantiate(placementEffect, spawnPosition, Quaternion.identity);
}

// Thêm sound
if (placementSound != null)
{
    AudioSource.PlayClipAtPoint(placementSound, spawnPosition);
}
```

### 3. Animation Preview
Thêm animation cho preview object:
```csharp
void UpdatePreviewPosition()
{
    // ... existing code ...
    
    // Thêm animation floating
    float floatingOffset = Mathf.Sin(Time.time * 2f) * 0.1f;
    currentPreview.transform.position = targetPosition + Vector3.up * floatingOffset;
}
```

## Troubleshooting

### Preview không hiển thị:
- Kiểm tra Camera reference trong CartPreviewManager
- Đảm bảo Ground Layer Mask đúng
- Kiểm tra prefab có Renderer component

### Không thể đặt cart:
- Kiểm tra method `IsValidPlacementPosition()`
- Đảm bảo không có collision với objects khác
- Kiểm tra Ground Layer Mask

### Material preview không hoạt động:
- Kiểm tra Shader của material
- Đảm bảo material có alpha blending
- Kiểm tra render queue

## Lưu Ý
- Hệ thống này tương thích với hệ thống inventory cart hiện tại
- Có thể mở rộng để hỗ trợ nhiều loại object khác
- Performance: Preview object được tối ưu bằng cách tắt các component không cần thiết
