# 🔥 Firebase Setup Guide cho Unity

## **Bước 1: Tạo Firebase Project**

1. **Truy cập [Firebase Console](https://console.firebase.google.com/)**
2. **Click "Create a project"**
3. **Nhập tên project** (ví dụ: "farming-game-2025")
4. **Chọn Google Analytics** (không bắt buộc)
5. **Click "Create project"**

## **Bước 2: Cấu hình Authentication**

1. **Trong Firebase Console, chọn "Authentication"**
2. **Click "Get started"**
3. **Chọn tab "Sign-in method"**
4. **Enable "Email/Password"**
5. **Click "Save"**

## **Bước 3: Cấu hình Firestore Database**

1. **Chọn "Firestore Database"**
2. **Click "Create database"**
3. **Chọn "Start in test mode"** (cho development)
4. **Chọn location gần nhất** (ví dụ: asia-southeast1)
5. **Click "Done"**

## **Bước 4: Cài đặt Firebase Unity SDK**

### **Option 1: Unity Package Manager (Khuyến nghị)**
1. **Mở Unity Package Manager** (Window > Package Manager)
2. **Click "+" > "Add package from git URL"**
3. **Nhập từng package một:**
   - `com.google.firebase.app`
   - `com.google.firebase.auth`
   - `com.google.firebase.firestore`
4. **Đợi mỗi package cài xong trước khi cài package tiếp theo**

### **Option 2: Download từ GitHub (Nếu Package Manager không hoạt động)**
1. **Truy cập [Firebase Unity SDK Releases](https://github.com/firebase/firebase-unity-sdk/releases)**
2. **Download latest release** (ví dụ: `firebase_unity_sdk_11.0.0.zip`)
3. **Giải nén và import vào Unity** (Import Package > Custom Package)
4. **Chọn tất cả files** và click Import

### **Option 3: Firebase Console (Khuyến nghị nhất)**
1. **Trong Firebase Console, chọn project `ganhrongfi`**
2. **Click ⚙️ (Settings) > Project settings**
3. **Tab "General" > "Your apps"**
4. **Click "Unity" icon để thêm Unity app**
5. **Download `google-services.json`** (Android) hoặc `GoogleService-Info.plist` (iOS)
6. **Import vào Unity theo hướng dẫn bên dưới**

## **Bước 5: Cấu hình Unity Project**

### **Tạo cấu trúc thư mục:**
1. **Tạo thư mục:** `Assets/Plugins/Android`
2. **Tạo thư mục:** `Assets/Plugins/iOS` (nếu cần)

### **Import Firebase config files:**
1. **Android:** Copy `google-services.json` vào `Assets/Plugins/Android`
2. **iOS:** Copy `GoogleService-Info.plist` vào `Assets/Plugins/iOS`

### **Kiểm tra Firebase packages:**
1. **Mở Package Manager** (Window > Package Manager)
2. **Đảm bảo có các package:**
   - `com.google.firebase.app`
   - `com.google.firebase.auth`
   - `com.google.firebase.firestore`
3. **Nếu thiếu package nào, cài đặt theo Option 1 hoặc 2 ở trên**

## **Bước 6: Cập nhật FirebaseManager.cs**

```csharp
[SerializeField] private string projectId = "ganhrongfi"; // Đã cập nhật Project ID
```

**Lấy Project ID:**
1. **Trong Firebase Console, click ⚙️ (Settings)**
2. **Tab "General"**
3. **Copy "Project ID"**

**✅ Project ID hiện tại:** `ganhrongfi`

## **Bước 7: Kiểm tra cài đặt**

### **Kiểm tra Firebase packages:**
1. **Mở Package Manager** (Window > Package Manager)
2. **Tìm kiếm "Firebase"**
3. **Đảm bảo có 3 packages:**
   - ✅ `com.google.firebase.app`
   - ✅ `com.google.firebase.auth`
   - ✅ `com.google.firebase.firestore`

### **Kiểm tra config files:**
1. **Trong Project window, tìm:**
   - `Assets/Plugins/Android/google-services.json` (Android)
   - `Assets/Plugins/iOS/GoogleService-Info.plist` (iOS)
2. **Nếu không có, import theo hướng dẫn Bước 5**

## **Bước 8: Test Connection**

1. **Chạy game trong Unity**
2. **Right-click FirebaseManager trong Inspector**
3. **Chọn "Test Firebase Connection"**
4. **Kiểm tra Console log**
5. **Nếu thành công:** "Firebase connection test successful!"
6. **Nếu lỗi:** Kiểm tra lại các bước trên

## **Cấu trúc Database (Firestore)**

### **Collection: users**
```
Document ID: {userId}
{
  username: "player123",
  createdAt: timestamp,
  lastLogin: timestamp,
  coins: 1000,
  level: 1,
  experience: 0,
  // Thêm các field khác cho game farming
  inventory: [],
  farmData: {},
  achievements: []
}
```

## **Lưu ý quan trọng:**

⚠️ **Security Rules:** Cập nhật Firestore security rules cho production
⚠️ **API Keys:** Không commit config files lên git
⚠️ **Quotas:** Firebase có free tier limits
⚠️ **Testing:** Luôn test trên device thật

## **Troubleshooting:**

### **Lỗi "Firebase not initialized":**
- Kiểm tra config files đã import đúng chưa
- Đợi Firebase khởi tạo xong (async)
- Kiểm tra Firebase packages đã cài đầy đủ chưa

### **Lỗi "Permission denied":**
- Kiểm tra Firestore security rules
- Đảm bảo user đã authenticate
- Kiểm tra Firebase project settings

### **Lỗi "Network error":**
- Kiểm tra internet connection
- Kiểm tra Firebase service status
- Kiểm tra Firebase project có active không

### **Lỗi "SignOutAsync not found":**
- Đây là lỗi API version mismatch
- Sử dụng `auth.SignOut()` thay vì `auth.SignOutAsync()`
- Đã được sửa trong code

### **Lỗi "AuthError conversion":**
- Đây là lỗi type casting
- Sử dụng `(int)AuthError.ErrorType` thay vì `AuthError.ErrorType`
- Đã được sửa trong code

### **Lỗi "Package not found":**
- Cài đặt Firebase packages theo hướng dẫn Option 1
- Nếu không được, dùng Option 2 (GitHub download)
- Đảm bảo Unity version tương thích (2020.3 LTS trở lên)

## **Next Steps:**

✅ **Setup Firebase hoàn tất**
✅ **Test login/signup**
✅ **Implement game data storage**
✅ **Add multiplayer features**
✅ **Deploy to production**

---

**🎯 Mục tiêu:** Tạo hệ thống login/signup đơn giản với username/password
**🔥 Platform:** Firebase Authentication + Firestore
**🎮 Game Type:** 3D Farming Game với multiplayer
**📱 Platform:** Unity PC + Mobile
