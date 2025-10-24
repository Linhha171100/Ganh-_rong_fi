# Hướng Dẫn Hệ Thống Điểm Đặt Cart

## Tổng Quan
Hệ thống điểm đặt cart cho phép người chơi đặt cart tại các vị trí cố định được định sẵn, thay vì đặt tự do theo chuột. Điều này giúp game có cấu trúc hơn và dễ quản lý.

## Các Component Chính

### 1. PlacementPoint
- **Chức năng**: Đại diện cho một điểm đặt cart
- **Tính năng**:
  - Kiểm tra trạng thái occupied/available
  - Quản lý object được đặt tại điểm
  - Hiển thị gizmos trong Scene view
  - Tự động tạo collider để detect

### 2. PlacementPointManager
- **Chức năng**: Quản lý tất cả điểm đặt trong scene
- **Tính năng**:
  - Singleton pattern để truy cập từ mọi nơi
  - Tự động tìm tất cả PlacementPoint
  - Cung cấp methods để tìm điểm gần nhất, available, occupied
  - Tạo grid điểm tự động
  - Thống kê số lượng điểm

### 3. CartPreviewManager (Đã cập nhật)
- **Chức năng**: Hỗ trợ preview với hệ thống điểm đặt
- **Tính năng mới**:
  - Snap preview vào điểm đặt gần nhất
  - Chuyển đổi giữa chế độ điểm đặt và đặt tự do
  - Visual feedback cho điểm đặt

## Cách Setup

### Bước 1: Tạo PlacementPointManager
1. Tạo empty GameObject trong scene
2. Đặt tên: "PlacementPointManager"
3. Add component `PlacementPointManager`
4. Cấu hình:
   - **Auto Find Points**: true (tự động tìm điểm)
   - **Show All Gizmos**: true (hiển thị gizmos)
   - **Show Point Info**: true (hiển thị thông tin)

### Bước 2: Tạo PlacementPoint
#### Cách 1: Tạo thủ công
1. Tạo empty GameObject
2. Add component `PlacementPoint`
3. Cấu hình:
   - **Point Name**: Tên điểm (ví dụ: "Cart Point 1")
   - **Point ID**: ID duy nhất (0, 1, 2, ...)
   - **Show Gizmos**: true
   - **Available Color**: Màu xanh
   - **Occupied Color**: Màu đỏ
   - **Preview Color**: Màu vàng
   - **Gizmo Size**: 1f

#### Cách 2: Tạo grid tự động
1. Add `PlacementPointTester` vào scene
2. Cấu hình grid settings:
   - **Grid Start Position**: Vị trí bắt đầu
   - **Grid Rows**: Số hàng
   - **Grid Cols**: Số cột
   - **Grid Spacing**: Khoảng cách giữa các điểm
3. Nhấn G trong game để tạo grid

### Bước 3: Cập nhật CartPreviewManager
1. Mở CartPreviewManager trong scene
2. Cấu hình:
   - **Use Placement Points**: true
   - **Only Place At Points**: true (CHỈ cho phép đặt tại điểm đặt)
   - **Point Snap Distance**: 2f (khoảng cách snap)
   - Các setting khác giữ nguyên

## Cách Sử Dụng

### Cho Người Chơi:
1. **Bắt đầu preview**: Nhấn phím shortcut hoặc double-click
2. **Di chuyển chuột**: Preview sẽ snap vào điểm đặt gần nhất
3. **Đặt cart**: Click chuột trái khi preview ở điểm đặt (màu xanh)
4. **Hủy preview**: Click chuột phải hoặc ESC

### Chế Độ Đặt:
- **Only Place At Points = true**: CHỈ cho phép đặt tại điểm đặt cố định
- **Only Place At Points = false**: Cho phép đặt tự do khi không có điểm đặt gần

### Cho Developer:
- **Test**: Sử dụng PlacementPointTester
- **Debug**: Kiểm tra Console và Scene view gizmos
- **Customize**: Sửa đổi logic trong các script

## Test Controls (PlacementPointTester)

- **G**: Tạo test grid
- **C**: Xóa tất cả điểm
- **R**: Refresh danh sách điểm
- **P**: In thông tin điểm
- **T**: Test đặt cart tại điểm ngẫu nhiên
- **1-3**: Test đặt cart tại điểm cụ thể

## Tính Năng Nâng Cao

### 1. Tạo Grid Tự Động
```csharp
// Trong PlacementPointManager
pointManager.CreateGridPoints(Vector3.zero, 5, 5, 2f);
```

### 2. Tìm Điểm Gần Nhất
```csharp
PlacementPoint nearest = PlacementPointManager.Instance.GetNearestAvailablePoint(playerPosition);
```

### 3. Kiểm Tra Điểm Available
```csharp
List<PlacementPoint> available = PlacementPointManager.Instance.GetAvailablePoints();
```

### 4. Custom Placement Logic
```csharp
// Trong PlacementPoint
public bool CanPlaceObject()
{
    // Thêm logic custom
    return !isOccupied && CheckCustomConditions();
}
```

## Visual Feedback

### Gizmos Colors:
- **Xanh**: Điểm available
- **Đỏ**: Điểm occupied
- **Vàng**: Điểm đang preview

### Scene View:
- Sphere wireframe: Vùng điểm đặt
- Cube: Vị trí chính xác
- Ray: Hướng đặt object

## Troubleshooting

### Preview không snap vào điểm:
- Kiểm tra Point Snap Distance
- Đảm bảo Use Placement Points = true
- Kiểm tra PlacementPointManager có tồn tại

### Điểm không hiển thị gizmos:
- Kiểm tra Show Gizmos = true
- Đảm bảo Scene view có bật Gizmos
- Kiểm tra Gizmo Size > 0

### Không thể đặt cart:
- Kiểm tra điểm có available không
- Đảm bảo cart item có prefab
- Kiểm tra collision với objects khác

## Lưu Ý
- Hệ thống tương thích với preview system cũ
- Có thể chuyển đổi giữa chế độ điểm đặt và đặt tự do
- Performance tốt với số lượng điểm lớn
- Dễ mở rộng và tùy chỉnh
