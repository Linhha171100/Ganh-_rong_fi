using UnityEngine;
using Firebase;
using Firebase.Auth;
using Firebase.Firestore;
using System;
using System.Collections;
using System.Threading.Tasks;
using System.Collections.Generic;
using Firebase.Extensions;

public class FirebaseManager : MonoBehaviour
{
    [Header("Firebase Settings")]
    [SerializeField] private string projectId = "ganhrongfi"; // Thay bằng Project ID của bạn
    
    public static FirebaseManager Instance { get; private set; }
    
    // Firebase components
    private FirebaseAuth auth;
    private FirebaseFirestore db;
    
    // User data
    public bool IsLoggedIn { get; private set; }
    public string UserId { get; private set; }
    public string Username { get; private set; }
    
    // Events
    public event Action<bool, string> OnLoginResult;
    public event Action<bool, string> OnRegisterResult;
    public event Action<bool, string> OnLogoutResult;
    
    void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject);
            InitializeFirebase();
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
    /// <summary>
    /// Khởi tạo Firebase
    /// </summary>
    private async void InitializeFirebase()
    {
        try
        {
            // Khởi tạo Firebase
            await FirebaseApp.CheckAndFixDependenciesAsync();
            
            // Khởi tạo Auth và Firestore
            auth = FirebaseAuth.DefaultInstance;
            db = FirebaseFirestore.DefaultInstance;
            
            // Đăng ký listener cho auth state changes
            auth.StateChanged += AuthStateChanged;
            
            Debug.Log($"Firebase initialized successfully for project: {projectId}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Firebase initialization failed: {e.Message}");
        }
    }
    
    /// <summary>
    /// Xử lý khi auth state thay đổi
    /// </summary>
    private void AuthStateChanged(object sender, EventArgs e)
    {
        if (auth.CurrentUser != null)
        {
            // User đã đăng nhập
            IsLoggedIn = true;
            UserId = auth.CurrentUser.UserId;
            
            // Lấy thông tin user từ Firestore
            GetUserData();
        }
        else
        {
            // User đã đăng xuất
            IsLoggedIn = false;
            UserId = null;
            Username = null;
        }
    }
    
    /// <summary>
    /// Đăng ký tài khoản mới với username, password và email
    /// </summary>
    public async void RegisterAccount(string username, string password, string email)
    {
        try
        {
            // Kiểm tra username đã tồn tại chưa
            bool usernameExists = await CheckUsernameExists(username);
            if (usernameExists)
            {
                OnRegisterResult?.Invoke(false, "Username đã tồn tại!");
                return;
            }
            
            // Kiểm tra email đã tồn tại chưa
            bool emailExists = await CheckEmailExists(email);
            if (emailExists)
            {
                OnRegisterResult?.Invoke(false, "Email đã được sử dụng!");
                return;
            }
            
            // Tạo tài khoản Firebase Auth với email thật
            var result = await auth.CreateUserWithEmailAndPasswordAsync(email, password);
            
            if (result != null)
            {
                // Gửi email verification
                await SendEmailVerification(result.User);
                
                // Lưu thông tin user vào Firestore
                await SaveUserData(result.User.UserId, username, email);
                
                OnRegisterResult?.Invoke(true, "Đăng ký thành công! Vui lòng kiểm tra email để xác thực.");
                Debug.Log($"User registered: {result.User.UserId}");
            }
        }
        catch (Exception e)
        {
            string errorMessage = GetFirebaseErrorMessage(e);
            OnRegisterResult?.Invoke(false, $"Đăng ký thất bại: {errorMessage}");
            Debug.LogError($"Registration failed: {e.Message}");
        }
    }
    
    /// <summary>
    /// Đăng nhập với username/password (Firebase sẽ dùng email + password)
    /// </summary>
    public async void LoginWithUsername(string username, string password)
    {
        try
        {
            // Lấy email từ username trong Firestore
            string email = await GetEmailFromUsername(username);
            if (string.IsNullOrEmpty(email))
            {
                OnLoginResult?.Invoke(false, "Username không tồn tại!");
                return;
            }
            
            // Đăng nhập với email thật
            var result = await auth.SignInWithEmailAndPasswordAsync(email, password);
            
            if (result != null)
            {
                // Kiểm tra email đã verify chưa
                if (!result.User.IsEmailVerified)
                {
                    OnLoginResult?.Invoke(false, "Vui lòng xác thực email trước khi đăng nhập!");
                    return;
                }
                
                // Lấy thông tin user từ Firestore
                await GetUserData();
                
                OnLoginResult?.Invoke(true, "Đăng nhập thành công!");
                Debug.Log($"User logged in: {result.User.UserId}");
            }
        }
        catch (Exception e)
        {
            string errorMessage = GetFirebaseErrorMessage(e);
            OnLoginResult?.Invoke(false, $"Đăng nhập thất bại: {errorMessage}");
            Debug.LogError($"Login failed: {e.Message}");
        }
    }
    
    /// <summary>
    /// Đăng xuất
    /// </summary>
    public async void Logout()
    {
        try
        {
            if (auth.CurrentUser != null)
            {
                auth.SignOut();
                OnLogoutResult?.Invoke(true, "Đăng xuất thành công!");
                Debug.Log("User logged out successfully");
            }
        }
        catch (Exception e)
        {
            OnLogoutResult?.Invoke(false, $"Đăng xuất thất bại: {e.Message}");
            Debug.LogError($"Logout failed: {e.Message}");
        }
    }
    
    /// <summary>
    /// Kiểm tra username có tồn tại không
    /// </summary>
    public async Task<bool> CheckUsernameExists(string username)
    {
        try
        {
            var query = db.Collection("users").WhereEqualTo("username", username);
            var snapshot = await query.GetSnapshotAsync();
            return snapshot.Count > 0;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error checking username: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// Lưu thông tin user vào Firestore
    /// </summary>
    private async Task SaveUserData(string userId, string username, string email)
    {
        try
        {
            var userData = new
            {
                username = username,
                email = email,
                createdAt = FieldValue.ServerTimestamp,
                lastLogin = FieldValue.ServerTimestamp,
                emailVerified = false,
                // Thêm các field khác cho game farming
                coins = 1000,
                level = 1,
                experience = 0
            };
            
            await db.Collection("users").Document(userId).SetAsync(userData);
            Debug.Log($"User data saved for: {username}");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error saving user data: {e.Message}");
        }
    }
    
    /// <summary>
    /// Lấy thông tin user từ Firestore
    /// </summary>
    private async Task GetUserData()
    {
        try
        {
            if (auth.CurrentUser == null) return;
            
            var doc = await db.Collection("users").Document(auth.CurrentUser.UserId).GetSnapshotAsync();
            if (doc.Exists)
            {
                var data = doc.ConvertTo<Dictionary<string, object>>();
                Username = data["username"].ToString();
                Debug.Log($"User data loaded: {Username}");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Error getting user data: {e.Message}");
        }
    }
    
    /// <summary>
    /// Chuyển đổi Firebase error thành message dễ hiểu
    /// </summary>
    private string GetFirebaseErrorMessage(Exception e)
    {
        // Kiểm tra Firebase Auth errors
        if (e is FirebaseException firebaseException)
        {
            switch ((int)firebaseException.ErrorCode)
            {
                case (int)AuthError.EmailAlreadyInUse:
                    return "Tài khoản đã tồn tại!";
                case (int)AuthError.WeakPassword:
                    return "Mật khẩu quá yếu!";
                case (int)AuthError.InvalidEmail:
                    return "Email không hợp lệ!";
                case (int)AuthError.WrongPassword:
                    return "Mật khẩu không đúng!";
                case (int)AuthError.UserNotFound:
                    return "Tài khoản không tồn tại!";
                default:
                    return firebaseException.Message;
            }
        }
        
        // Kiểm tra AggregateException (Firebase Unity SDK)
        if (e is AggregateException aggregateException)
        {
            foreach (var innerException in aggregateException.InnerExceptions)
            {
                if (innerException is FirebaseException innerFirebaseException)
                {
                    switch ((int)innerFirebaseException.ErrorCode)
                    {
                        case (int)AuthError.EmailAlreadyInUse:
                            return "Tài khoản đã tồn tại!";
                        case (int)AuthError.WeakPassword:
                            return "Mật khẩu quá yếu!";
                        case (int)AuthError.InvalidEmail:
                            return "Email không hợp lệ!";
                        case (int)AuthError.WrongPassword:
                            return "Mật khẩu không đúng!";
                        case (int)AuthError.UserNotFound:
                            return "Tài khoản không tồn tại!";
                        default:
                            return innerFirebaseException.Message;
                    }
                }
            }
        }
        
        return e.Message;
    }
    
    /// <summary>
    /// Kiểm tra email có tồn tại không
    /// </summary>
    public async Task<bool> CheckEmailExists(string email)
    {
        try
        {
            var query = db.Collection("users").WhereEqualTo("email", email);
            var snapshot = await query.GetSnapshotAsync();
            return snapshot.Count > 0;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error checking email: {e.Message}");
            return false;
        }
    }
    
    /// <summary>
    /// Lấy email từ username
    /// </summary>
    private async Task<string> GetEmailFromUsername(string username)
    {
        try
        {
            var query = db.Collection("users").WhereEqualTo("username", username);
            var snapshot = await query.GetSnapshotAsync();
            if (snapshot.Count > 0)
            {
                var data = snapshot[0].ConvertTo<Dictionary<string, object>>();
                return data["email"].ToString();
            }
            return null;
        }
        catch (Exception e)
        {
            Debug.LogError($"Error getting email from username: {e.Message}");
            return null;
        }
    }
    
    /// <summary>
    /// Gửi email verification
    /// </summary>
    private async Task SendEmailVerification(FirebaseUser user)
    {
        try
        {
            await user.SendEmailVerificationAsync();
            Debug.Log("Email verification sent successfully");
        }
        catch (Exception e)
        {
            Debug.LogError($"Error sending email verification: {e.Message}");
        }
    }
    
    /// <summary>
    /// Test method để kiểm tra Firebase connection
    /// </summary>
    [ContextMenu("Test Firebase Connection")]
    public async void TestFirebaseConnection()
    {
        try
        {
            Debug.Log("Testing Firebase connection...");
            
            // Test Firestore connection
            var testDoc = await db.Collection("test").Document("connection").GetSnapshotAsync();
            Debug.Log("Firebase Firestore connection test successful!");
            
            // Test Auth connection
            if (auth != null)
            {
                Debug.Log("Firebase Auth connection test successful!");
            }
            else
            {
                Debug.LogError("Firebase Auth is null!");
            }
        }
        catch (Exception e)
        {
            Debug.LogError($"Firebase connection test failed: {e.Message}");
            Debug.LogError($"Exception type: {e.GetType().Name}");
        }
    }
    
    /// <summary>
    /// Test method để kiểm tra Firestore permissions
    /// </summary>
    [ContextMenu("Test Firestore Permissions")]
    public async void TestFirestorePermissions()
    {
        try
        {
            Debug.Log("Testing Firestore permissions...");
            
            // Test read permission
            var query = db.Collection("users").Limit(1);
            var snapshot = await query.GetSnapshotAsync();
            Debug.Log($"Firestore read test successful! Found {snapshot.Count} documents");
            
            // Test write permission (create test document)
            var testData = new Dictionary<string, object>
            {
                { "test", true },
                { "timestamp", FieldValue.ServerTimestamp }
            };
            
            await db.Collection("test").Document("permissions").SetAsync(testData);
            Debug.Log("Firestore write test successful!");
            
            // Clean up test document
            await db.Collection("test").Document("permissions").DeleteAsync();
            Debug.Log("Firestore delete test successful!");
        }
        catch (Exception e)
        {
            Debug.LogError($"Firestore permissions test failed: {e.Message}");
            Debug.LogError($"Exception type: {e.GetType().Name}");
        }
    }
}
