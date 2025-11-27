using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class LoginSignUpManager : MonoBehaviour
{
    [Header("Scene Settings")]
    [SerializeField] private string gameSceneName = "GameScene"; // Tên scene game chính
    [SerializeField] private float sceneTransitionDelay = 1f;
    
    [Header("Panel References")]
    [SerializeField] private GameObject loginPanel;
    [SerializeField] private GameObject signUpPanel;
    [SerializeField] private LoadingPanel loadingPanel;
    
    [Header("Button References")]
    [SerializeField] private Button createAccountButton;
    [SerializeField] private Button loginButton;
    [SerializeField] private Button exitButton;
    
    private FirebaseManager firebaseManager;
    
    void Start()
    {
        firebaseManager = FirebaseManager.Instance;
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager not found!");
            return;
        }
        
        // Đăng ký events
        firebaseManager.OnLoginResult += OnLoginResult;
        firebaseManager.OnRegisterResult += OnRegisterResult;
        
        // Gán các button event
        if (createAccountButton != null)
            createAccountButton.onClick.AddListener(ShowSignUpPanel);
            
        if (loginButton != null)
            loginButton.onClick.AddListener(ShowLoginPanel);
            
        if (exitButton != null)
            exitButton.onClick.AddListener(ExitGame);
        
        // Khởi tạo UI
        InitializeUI();
    }
    
    void OnDestroy()
    {
        if (firebaseManager != null)
        {
            firebaseManager.OnLoginResult -= OnLoginResult;
            firebaseManager.OnRegisterResult -= OnRegisterResult;
        }
        
        // Xóa event listeners để tránh memory leak
        if (createAccountButton != null)
            createAccountButton.onClick.RemoveListener(ShowSignUpPanel);
            
        if (loginButton != null)
            loginButton.onClick.RemoveListener(ShowLoginPanel);
            
        if (exitButton != null)
            exitButton.onClick.RemoveListener(ExitGame);
    }
    
    private void InitializeUI()
    {
        // Đảm bảo panel login hiển thị mặc định
        ShowLoginPanel();
        

    }
    
    /// <summary>
    /// Xử lý kết quả đăng nhập
    /// </summary>
    private void OnLoginResult(bool success, string message)
    {
        if (success)
        {
            Debug.Log("Login successful, preparing to load game scene...");
            // Chuyển sang scene game sau một khoảng thời gian
            Invoke(nameof(LoadGameScene), sceneTransitionDelay);
        }
    }
    
    /// <summary>
    /// Xử lý kết quả đăng ký
    /// </summary>
    private void OnRegisterResult(bool success, string message)
    {
        if (success)
        {
            Debug.Log("Registration successful, switching to login panel...");
            // Chuyển về panel login sau khi đăng ký thành công
            Invoke(nameof(SwitchToLoginPanel), sceneTransitionDelay);
        }
    }
    
    /// <summary>
    /// Chuyển sang scene game với loading panel
    /// </summary>
    private void LoadGameScene()
    {
        if (!string.IsNullOrEmpty(gameSceneName))
        {
            // Sử dụng LoadingPanel nếu có
            if (loadingPanel != null)
            {
                loadingPanel.LoadScene(gameSceneName);
            }
            else
            {
                // Fallback về cách load cũ nếu không có LoadingPanel
                SceneManager.LoadScene(gameSceneName);
            }
        }
        else
        {
            Debug.LogWarning("Game scene name not set!");
        }
    }
    

    
    /// <summary>
    /// Chuyển sang panel sign up
    /// </summary>
    public void SwitchToSignUpPanel()
    {
        ShowSignUpPanel();
    }
    
    /// <summary>
    /// Chuyển về panel login
    /// </summary>
    public void SwitchToLoginPanel()
    {
        ShowLoginPanel();
    }
    
    /// <summary>
    /// Hiển thị panel login và ẩn panel sign up
    /// </summary>
    public void ShowLoginPanel()
    {
        if (loginPanel != null)
            loginPanel.SetActive(true);
            
        if (signUpPanel != null)
            signUpPanel.SetActive(false);
    }
    
    /// <summary>
    /// Hiển thị panel sign up và ẩn panel login
    /// </summary>
    public void ShowSignUpPanel()
    {
        if (signUpPanel != null)
            signUpPanel.SetActive(true);
            
        if (loginPanel != null)
            loginPanel.SetActive(false);
    }
    
    /// <summary>
    /// Kiểm tra trạng thái đăng nhập
    /// </summary>
    public bool IsUserLoggedIn()
    {
        return firebaseManager != null && firebaseManager.IsLoggedIn;
    }
    
    /// <summary>
    /// Lấy thông tin user hiện tại
    /// </summary>
    public string GetCurrentUsername()
    {
        return firebaseManager != null ? firebaseManager.Username : "";
    }
    
    /// <summary>
    /// Đăng xuất
    /// </summary>
    public void Logout()
    {
        if (firebaseManager != null)
        {
            firebaseManager.Logout();
            Debug.Log("User logged out");
        }
    }
    
    /// <summary>
    /// Thoát game
    /// </summary>
    public void ExitGame()
    {
        Debug.Log("Thoát game...");
        
        // Lưu dữ liệu trước khi thoát (nếu có)
        SaveGameData();
        
        // Thoát game
        QuitApplication();
    }
    
    /// <summary>
    /// Lưu dữ liệu game trước khi thoát
    /// </summary>
    private void SaveGameData()
    {
        try
        {
            // Lưu character data nếu có
            if (CharacterManager.Instance != null)
            {
                CharacterManager.Instance.SaveCharacter();
                Debug.Log("✓ Đã lưu dữ liệu nhân vật");
            }
            
            // Có thể thêm lưu inventory, settings, etc. ở đây
            Debug.Log("✓ Đã lưu tất cả dữ liệu game");
        }
        catch (System.Exception e)
        {
            Debug.LogError($"Lỗi khi lưu dữ liệu: {e.Message}");
        }
    }
    
    /// <summary>
    /// Thoát ứng dụng
    /// </summary>
    private void QuitApplication()
    {
        #if UNITY_EDITOR
            // Trong Unity Editor
            EditorApplication.isPlaying = false;
        #else
            // Trong build game
            Application.Quit();
        #endif
    }

}
