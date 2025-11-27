# 🎯 Hệ Thống Nhiệm Vụ (Mission System) - Hướng Dẫn Sử Dụng

## 📋 Tổng Quan

Hệ thống nhiệm vụ cho phép bạn tạo và quản lý các nhiệm vụ trong game với các tính năng:
- **Phân loại nhiệm vụ**: Nhiệm vụ chính và nhiệm vụ phụ
- **Theo dõi nhiệm vụ**: Nút theo dõi để đánh dấu nhiệm vụ quan trọng
- **Auto điều hướng**: Tự động di chuyển đến vị trí NPC của nhiệm vụ
- **Quản lý trạng thái**: Theo dõi trạng thái hoàn thành của nhiệm vụ

## 🏗️ Cấu Trúc Hệ Thống

### 1. **MissionData.cs** (ScriptableObject)
- Lưu trữ thông tin của một nhiệm vụ
- Tạo trong Unity: `Right-click → Create → Game → Mission → Mission Data`

### 2. **MissionManager.cs** (Singleton)
- Quản lý tất cả nhiệm vụ trong game
- Xử lý theo dõi, hoàn thành nhiệm vụ
- Tìm NPC theo tag hoặc GameObject

### 3. **MissionUI.cs**
- Hiển thị UI danh sách nhiệm vụ
- Xử lý tương tác với buttons (theo dõi, điều hướng)

### 4. **MissionNavigation.cs**
- Xử lý auto điều hướng đến NPC
- Di chuyển player tự động đến vị trí NPC

## 🚀 Setup Trong Unity

### Bước 1: Tạo Mission Manager

1. Tạo GameObject mới trong scene: `MissionManager`
2. Add component `MissionManager`
3. Trong Inspector:
   - Thêm các MissionData vào list `All Missions`
   - Bật/tắt `Enable Debug Logs` nếu cần

### Bước 2: Tạo Mission Navigation

1. Tạo GameObject mới: `MissionNavigation`
2. Add component `MissionNavigation`
3. Trong Inspector:
   - `Stop Distance`: Khoảng cách dừng lại khi đến NPC (mặc định: 3)
   - `Navigation Speed`: Tốc độ di chuyển (mặc định: 5)
   - `Run To Target`: Có chạy khi điều hướng không (mặc định: true)

### Bước 3: Setup UI

1. Mở panel Mission trong scene (đã có sẵn trong UIManager)
2. Tạo prefab Mission Item UI với cấu trúc:
   ```
   MissionItem (GameObject)
   ├── MissionName (Text/TMP)
   ├── MissionDescription (Text/TMP)
   ├── MissionType (Text/TMP)
   ├── TrackButton (Button)
   └── NavigateButton (Button)
   ```
3. Add component `MissionUI` vào panel Mission
4. Gán các references:
   - `Main Mission Container`: Container cho nhiệm vụ chính
   - `Side Mission Container`: Container cho nhiệm vụ phụ
   - `Mission Item Prefab`: Prefab UI item vừa tạo
   - Các path strings cho UI components (hoặc để mặc định)

### Bước 4: Tạo Mission Data

1. `Right-click → Create → Game → Mission → Mission Data`
2. Đặt tên file (ví dụ: `Mission_01_Siro`)
3. Trong Inspector, điền thông tin:
   - **Basic Info**:
     - `Mission ID`: ID duy nhất (ví dụ: "mission_001")
     - `Mission Name`: Tên nhiệm vụ (ví dụ: "Gặp Siro")
     - `Mission Description`: Mô tả chi tiết
   - **Mission Type**: Chọn Main hoặc Side
   - **NPC Target**:
     - `NPC Tag`: Tag của NPC (ví dụ: "NPC_SIRO")
     - `NPC Name`: Tên hiển thị (ví dụ: "Siro")
     - `NPC Position`: Vị trí NPC (có thể để trống nếu dùng tag)
     - `NPC GameObject`: Reference trực tiếp (nếu có)
   - **Rewards**:
     - `Exp Reward`: Kinh nghiệm nhận được
     - `Money Reward`: Tiền nhận được

4. Thêm Mission Data vào `MissionManager.All Missions` list

## 🎮 Sử Dụng

### Theo Dõi Nhiệm Vụ

1. Mở panel Mission trong game
2. Click button **"Theo dõi"** trên nhiệm vụ muốn theo dõi
3. Nhiệm vụ sẽ được đánh dấu và có thể hiển thị ở UI khác (nếu có)

### Auto Điều Hướng

1. Trong panel Mission, click button **"Đi đến NPC"** (hoặc tương tự)
2. Player sẽ tự động di chuyển đến vị trí NPC của nhiệm vụ
3. Dừng lại khi đến gần NPC (theo `Stop Distance`)

### Hoàn Thành Nhiệm Vụ

Trong code, gọi:
```csharp
MissionManager.Instance.CompleteMission(missionData);
```

Phần thưởng sẽ tự động được áp dụng.

## 🔧 Tùy Chỉnh

### Thay Đổi Tốc Độ Điều Hướng

Trong `MissionNavigation` component:
- `Navigation Speed`: Tốc độ đi bộ
- `Run To Target`: Bật/tắt chạy (sẽ tự động thêm sprint speed)

### Thay Đổi Khoảng Cách Dừng

Trong `MissionNavigation` component:
- `Stop Distance`: Khoảng cách dừng lại (mặc định: 3 mét)

### Tùy Chỉnh UI

1. Sửa prefab `Mission Item Prefab`
2. Đảm bảo các path strings trong `MissionUI` khớp với tên GameObject con
3. Hoặc sửa code `MissionUI.cs` để tìm components theo cách khác

## 📝 Ví Dụ Code

### Tạo Nhiệm Vụ Mới Trong Code

```csharp
// Tạo mission data mới
MissionData newMission = ScriptableObject.CreateInstance<MissionData>();
newMission.missionID = "mission_002";
newMission.missionName = "Nhiệm vụ mới";
newMission.missionDescription = "Mô tả nhiệm vụ";
newMission.missionType = MissionType.Main;
newMission.npcTag = "NPC_SIRO";
newMission.npcName = "Siro";
newMission.expReward = 100f;
newMission.moneyReward = 50f;

// Thêm vào Mission Manager
MissionManager.Instance.allMissions.Add(newMission);
```

### Kiểm Tra Trạng Thái Nhiệm Vụ

```csharp
// Lấy nhiệm vụ đang theo dõi
MissionData tracked = MissionManager.Instance.GetTrackedMission();

// Lấy danh sách nhiệm vụ chính
List<MissionData> mainMissions = MissionManager.Instance.GetMainMissions();

// Lấy danh sách nhiệm vụ phụ
List<MissionData> sideMissions = MissionManager.Instance.GetSideMissions();
```

## ⚠️ Lưu Ý

1. **NPC Tag**: Đảm bảo NPC có tag đúng với `NPC Tag` trong Mission Data
2. **Mission Manager**: Phải có trong scene và được khởi tạo trước khi sử dụng
3. **Character Controller**: Mission Navigation cần Character Controller để di chuyển
4. **UI Prefab**: Prefab Mission Item phải có đúng cấu trúc như hướng dẫn

## 🐛 Debug

Bật `Enable Debug Logs` trong MissionManager để xem logs:
- Khi theo dõi/bỏ theo dõi nhiệm vụ
- Khi hoàn thành nhiệm vụ
- Khi điều hướng đến NPC

## 📚 API Reference

### MissionManager

- `TrackMission(MissionData mission)`: Theo dõi nhiệm vụ
- `UntrackMission()`: Bỏ theo dõi
- `CompleteMission(MissionData mission)`: Hoàn thành nhiệm vụ
- `GetTrackedMission()`: Lấy nhiệm vụ đang theo dõi
- `GetMainMissions()`: Lấy danh sách nhiệm vụ chính
- `GetSideMissions()`: Lấy danh sách nhiệm vụ phụ
- `GetNPCPosition(MissionData mission)`: Lấy vị trí NPC

### MissionNavigation

- `NavigateToMissionNPC(MissionData mission)`: Bắt đầu điều hướng
- `StopNavigation()`: Dừng điều hướng
- `IsNavigating()`: Kiểm tra đang điều hướng không

### MissionUI

- `RefreshUI()`: Làm mới UI danh sách nhiệm vụ

