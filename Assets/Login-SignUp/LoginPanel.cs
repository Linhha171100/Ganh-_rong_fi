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
        Debug.Log("LoginPanel Start() đã được gọi");
        
        firebaseManager = FirebaseManager.Instance;
        if (firebaseManager == null)
        {
            Debug.LogError("Không tìm thấy FirebaseManager! Đảm bảo FirebaseManager có trong scene.");
            ShowStatus("Lỗi: FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        Debug.Log("Tìm thấy FirebaseManager thành công");
        
        // Gán event listeners
        if (loginButton != null)
        {
            loginButton.onClick.AddListener(OnLoginButtonClicked);
            Debug.Log("Đã thêm listener cho nút đăng nhập");
        }
        else
        {
            Debug.LogError("Nút đăng nhập là null!");
        }
            
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.AddListener(OnInputChanged);
            // Thêm listener để xử lý phím Tab
            usernameInput.onEndEdit.AddListener(OnUsernameEndEdit);
            Debug.Log("Đã thêm listener cho ô nhập tên đăng nhập");
        }
        else
        {
            Debug.LogError("Ô nhập tên đăng nhập là null!");
        }
            
        if (passwordInput != null)
        {
            passwordInput.onValueChanged.AddListener(OnInputChanged);
            Debug.Log("Đã thêm listener cho ô nhập mật khẩu");
        }
        else
        {
            Debug.LogError("Ô nhập mật khẩu là null!");
        }
        
        // Đăng ký event từ FirebaseManager
        firebaseManager.OnLoginResult += OnLoginResult;
        Debug.Log("Đã đăng ký sự kiện OnLoginResult");
        
        // Khởi tạo UI
        ClearStatus();
        UpdateLoginButtonState();
        
        Debug.Log("Khởi tạo LoginPanel hoàn tất");
    }
    
    void OnDestroy()
    {
        if (firebaseManager != null)
            firebaseManager.OnLoginResult -= OnLoginResult;
            
        if (loginButton != null)
            loginButton.onClick.RemoveListener(OnLoginButtonClicked);
            
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.RemoveListener(OnInputChanged);
            usernameInput.onEndEdit.RemoveListener(OnUsernameEndEdit);
        }
            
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
            Debug.LogError("FirebaseManager là null!");
            ShowStatus("Lỗi: FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        string username = usernameInput != null ? usernameInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";
        
        Debug.Log($"Đang thử đăng nhập với tên đăng nhập: '{username}' và độ dài mật khẩu: {password.Length}");
        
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
        
        // Vô hiệu hóa nút và hiển thị trạng thái đang xử lý
        SetLoginButtonState(false);
        ShowStatus("Đang đăng nhập...", warningColor);
        
        Debug.Log("Đang gọi FirebaseManager.LoginWithUsername...");
        
        // Gọi Firebase đăng nhập với tên đăng nhập
        firebaseManager.LoginWithUsername(username, password);
    }
    
    /// <summary>
    /// Xử lý kết quả đăng nhập từ Firebase
    /// </summary>
    private void OnLoginResult(bool success, string message)
    {
        Debug.Log($"Nhận kết quả đăng nhập - Thành công: {success}, Thông báo: {message}");
        
        if (success)
        {
            ShowStatus(message, successColor);
            // Có thể chuyển sang scene game hoặc panel khác ở đây
            Debug.Log("Đăng nhập thành công, đang chuyển hướng đến game...");
            
            // TODO: Chuyển sang scene game hoặc panel khác
            // SceneManager.LoadScene("GameScene");
        }
        else
        {
            ShowStatus(message, errorColor);
            SetLoginButtonState(true);
            Debug.LogError($"Đăng nhập thất bại: {message}");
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
    /// Update để xử lý phím Tab
    /// </summary>
    void Update()
    {
        // Kiểm tra nếu đang focus vào ô nhập tên đăng nhập và người dùng nhấn Tab
        if (usernameInput != null && usernameInput.isFocused && Input.GetKeyDown(KeyCode.Tab))
        {
            // Chuyển focus sang ô nhập mật khẩu
            MoveToPasswordField();
        }
        
        // Kiểm tra nếu đang focus vào ô nhập mật khẩu và người dùng nhấn Enter
        if (passwordInput != null && passwordInput.isFocused && Input.GetKeyDown(KeyCode.Return))
        {
            // Thực hiện đăng nhập
            if (loginButton != null && loginButton.interactable)
            {
                OnLoginButtonClicked();
            }
        }
    }
    
    /// <summary>
    /// Xử lý khi kết thúc chỉnh sửa tên đăng nhập (sự kiện onEndEdit)
    /// </summary>
    private void OnUsernameEndEdit(string value)
    {
        // Không cần xử lý gì đặc biệt ở đây, 
        // vì phím Tab đã được xử lý trong Update()
    }
    
    /// <summary>
    /// Chuyển focus từ ô tên đăng nhập sang ô mật khẩu
    /// </summary>
    private void MoveToPasswordField()
    {
        if (passwordInput != null)
        {
            passwordInput.Select();
            passwordInput.ActivateInputField();
        }
    }
    
    /// <summary>
    /// Cập nhật trạng thái nút đăng nhập
    /// </summary>
    private void UpdateLoginButtonState()
    {
        bool hasUsername = !string.IsNullOrEmpty(usernameInput != null ? usernameInput.text.Trim() : "");
        bool hasPassword = !string.IsNullOrEmpty(passwordInput != null ? passwordInput.text : "");
        
        SetLoginButtonState(hasUsername && hasPassword);
    }
    
    /// <summary>
    /// Thiết lập trạng thái nút đăng nhập
    /// </summary>
    private void SetLoginButtonState(bool interactable)
    {
        if (loginButton != null)
            loginButton.interactable = interactable;
    }
    
    /// <summary>
    /// Hiển thị văn bản trạng thái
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
    /// Xóa văn bản trạng thái
    /// </summary>
    private void ClearStatus()
    {
        if (statusText != null)
        {
            statusText.text = "";
        }
    }
    
    /// <summary>
    /// Kiểm tra định dạng email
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
    /// Đặt lại form về trạng thái ban đầu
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
    /// Phương thức kiểm tra để thử kết nối Firebase
    /// </summary>
    [ContextMenu("Kiểm tra kết nối Firebase")]
    public void TestFirebaseConnection()
    {
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager là null!");
            ShowStatus("FirebaseManager không tìm thấy!", errorColor);
            return;
        }
        
        Debug.Log("Đang kiểm tra kết nối Firebase...");
        ShowStatus("Đang kiểm tra kết nối Firebase...", warningColor);
        
        // Gọi phương thức kiểm tra từ FirebaseManager
        firebaseManager.TestFirebaseConnection();
    }
    
    /// <summary>
    /// Phương thức kiểm tra để thử kiểm tra tính khả dụng của tên đăng nhập
    /// </summary>
    [ContextMenu("Kiểm tra tên đăng nhập")]
    public async void TestUsernameCheck()
    {
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager là null!");
            return;
        }
        
        string testUsername = "testuser123";
        Debug.Log($"Đang kiểm tra tên đăng nhập: {testUsername}");
        
        try
        {
            bool exists = await firebaseManager.CheckUsernameExists(testUsername);
            Debug.Log($"Tên đăng nhập '{testUsername}' tồn tại: {exists}");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lỗi khi kiểm tra tên đăng nhập: {e.Message}");
        }
    }
}
