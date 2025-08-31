using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class LoginPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField passwordInput;
    [SerializeField] private Button loginButton;
    [SerializeField] private TextMeshProUGUI statusText;
    
    [Header("Settings")]
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color errorColor = Color.red;
    [SerializeField] private Color warningColor = Color.yellow;
    
    private FirebaseManager firebaseManager;
    
    void Start()
    {
        Debug.Log("LoginPanel Start() called");
        
        firebaseManager = FirebaseManager.Instance;
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager not found! Make sure FirebaseManager is in the scene.");
            ShowStatus("Lỗi: FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        Debug.Log("FirebaseManager found successfully");
        
        // Gán event listeners
        if (loginButton != null)
        {
            loginButton.onClick.AddListener(OnLoginButtonClicked);
            Debug.Log("Login button listener added");
        }
        else
        {
            Debug.LogError("Login button is null!");
        }
            
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.AddListener(OnInputChanged);
            Debug.Log("Username input listener added");
        }
        else
        {
            Debug.LogError("Username input is null!");
        }
            
        if (passwordInput != null)
        {
            passwordInput.onValueChanged.AddListener(OnInputChanged);
            Debug.Log("Password input listener added");
        }
        else
        {
            Debug.LogError("Password input is null!");
        }
        
        // Đăng ký event từ FirebaseManager
        firebaseManager.OnLoginResult += OnLoginResult;
        Debug.Log("OnLoginResult event subscribed");
        
        // Khởi tạo UI
        ClearStatus();
        UpdateLoginButtonState();
        
        Debug.Log("LoginPanel initialization completed");
    }
    
    void OnDestroy()
    {
        if (firebaseManager != null)
            firebaseManager.OnLoginResult -= OnLoginResult;
            
        if (loginButton != null)
            loginButton.onClick.RemoveListener(OnLoginButtonClicked);
            
        if (usernameInput != null)
            usernameInput.onValueChanged.RemoveListener(OnInputChanged);
            
        if (passwordInput != null)
            passwordInput.onValueChanged.RemoveListener(OnInputChanged);
    }
    
    /// <summary>
    /// Xử lý khi click button login
    /// </summary>
    private void OnLoginButtonClicked()
    {
        if (firebaseManager == null) 
        {
            Debug.LogError("FirebaseManager is null!");
            ShowStatus("Lỗi: FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        string username = usernameInput != null ? usernameInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";
        
        Debug.Log($"Attempting login with username: '{username}' and password length: {password.Length}");
        
        // Kiểm tra input
        if (string.IsNullOrEmpty(username))
        {
            ShowStatus("Vui lòng nhập username!", errorColor);
            return;
        }
        
        if (string.IsNullOrEmpty(password))
        {
            ShowStatus("Vui lòng nhập mật khẩu!", errorColor);
            return;
        }
        
        // Disable button và hiển thị trạng thái đang xử lý
        SetLoginButtonState(false);
        ShowStatus("Đang đăng nhập...", warningColor);
        
        Debug.Log("Calling FirebaseManager.LoginWithUsername...");
        
        // Gọi Firebase login với username
        firebaseManager.LoginWithUsername(username, password);
    }
    
    /// <summary>
    /// Xử lý kết quả đăng nhập từ Firebase
    /// </summary>
    private void OnLoginResult(bool success, string message)
    {
        Debug.Log($"Login result received - Success: {success}, Message: {message}");
        
        if (success)
        {
            ShowStatus(message, successColor);
            // Có thể chuyển sang scene game hoặc panel khác ở đây
            Debug.Log("Login successful, redirecting to game...");
            
            // TODO: Chuyển sang scene game hoặc panel khác
            // SceneManager.LoadScene("GameScene");
        }
        else
        {
            ShowStatus(message, errorColor);
            SetLoginButtonState(true);
            Debug.LogError($"Login failed: {message}");
        }
    }
    
    /// <summary>
    /// Xử lý khi input thay đổi
    /// </summary>
    private void OnInputChanged(string value)
    {
        UpdateLoginButtonState();
        ClearStatus();
    }
    
    /// <summary>
    /// Cập nhật trạng thái button login
    /// </summary>
    private void UpdateLoginButtonState()
    {
        bool hasUsername = !string.IsNullOrEmpty(usernameInput != null ? usernameInput.text.Trim() : "");
        bool hasPassword = !string.IsNullOrEmpty(passwordInput != null ? passwordInput.text : "");
        
        SetLoginButtonState(hasUsername && hasPassword);
    }
    
    /// <summary>
    /// Set trạng thái button login
    /// </summary>
    private void SetLoginButtonState(bool interactable)
    {
        if (loginButton != null)
            loginButton.interactable = interactable;
    }
    
    /// <summary>
    /// Hiển thị status text
    /// </summary>
    private void ShowStatus(string message, Color color)
    {
        if (statusText != null)
        {
            statusText.text = message;
            statusText.color = color;
        }
    }
    
    /// <summary>
    /// Xóa status text
    /// </summary>
    private void ClearStatus()
    {
        if (statusText != null)
        {
            statusText.text = "";
        }
    }
    
    /// <summary>
    /// Kiểm tra email format
    /// </summary>
    private bool IsValidEmail(string email)
    {
        try
        {
            var addr = new System.Net.Mail.MailAddress(email);
            return addr.Address == email;
        }
        catch
        {
            return false;
        }
    }
    
    /// <summary>
    /// Reset form về trạng thái ban đầu
    /// </summary>
    public void ResetForm()
    {
        if (usernameInput != null)
            usernameInput.text = "";
            
        if (passwordInput != null)
            passwordInput.text = "";
            
        ClearStatus();
        UpdateLoginButtonState();
    }
    
    /// <summary>
    /// Test method để kiểm tra Firebase connection
    /// </summary>
    [ContextMenu("Test Firebase Connection")]
    public void TestFirebaseConnection()
    {
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager is null!");
            ShowStatus("FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        Debug.Log("Testing Firebase connection...");
        ShowStatus("Đang test Firebase connection...", warningColor);
        
        // Gọi test method từ FirebaseManager
        firebaseManager.TestFirebaseConnection();
    }
    
    /// <summary>
    /// Test method để kiểm tra username availability
    /// </summary>
    [ContextMenu("Test Username Check")]
    public async void TestUsernameCheck()
    {
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager is null!");
            return;
        }
        
        string testUsername = "testuser123";
        Debug.Log($"Testing username check for: {testUsername}");
        
        try
        {
            bool exists = await firebaseManager.CheckUsernameExists(testUsername);
            Debug.Log($"Username '{testUsername}' exists: {exists}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Error testing username check: {e.Message}");
        }
    }
}
