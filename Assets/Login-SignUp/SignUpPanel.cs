using UnityEngine;
using UnityEngine.UI;
using TMPro;
using System.Collections;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

public class SignUpPanel : MonoBehaviour
{
    [Header("UI References")]
    [SerializeField] private TMP_InputField usernameInput;
    [SerializeField] private TMP_InputField emailInput;
    [SerializeField] private TMP_InputField passwordInput;
    
    [Header("Status Texts")]
    [SerializeField] private TextMeshProUGUI usernameStatusText;
    [SerializeField] private TextMeshProUGUI emailStatusText;
    [SerializeField] private TextMeshProUGUI passwordStatusText;
    [SerializeField] private TextMeshProUGUI generalStatusText;
    
    [Header("Buttons")]
    [SerializeField] private Button signUpButton;
    
    [Header("Settings")]
    [SerializeField] private Color successColor = Color.green;
    [SerializeField] private Color errorColor = Color.red;
    [SerializeField] private Color warningColor = Color.yellow;
    [SerializeField] private Color neutralColor = Color.white;
    
    [Header("Validation")]
    [SerializeField] private int minPasswordLength = 6; // Giảm xuống 6 ký tự theo yêu cầu
    [SerializeField] private float validationDelay = 0.5f;
    
    private FirebaseManager firebaseManager;
    private bool isUsernameValid = false;
    private bool isEmailValid = false;
    private bool isPasswordValid = false;
    
    private Coroutine validationCoroutine;
    
    void Start()
    {
        firebaseManager = FirebaseManager.Instance;
        if (firebaseManager == null)
        {
            Debug.LogError("FirebaseManager not found!");
            return;
        }
        
        // Gán event listeners
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.AddListener(OnUsernameChanged);
            usernameInput.onEndEdit.AddListener(OnUsernameEndEdit);
        }
            
        if (emailInput != null)
        {
            emailInput.onValueChanged.AddListener(OnEmailChanged);
            emailInput.onEndEdit.AddListener(OnEmailEndEdit);
        }
            
        if (passwordInput != null)
        {
            passwordInput.onValueChanged.AddListener(OnPasswordChanged);
            passwordInput.onEndEdit.AddListener(OnPasswordEndEdit);
        }
        // Button events
        if (signUpButton != null)
            signUpButton.onClick.AddListener(OnSignUpClicked);
        
        // Đăng ký events từ FirebaseManager
        firebaseManager.OnRegisterResult += OnRegisterResult;
        
        // Khởi tạo UI
        InitializeUI();
    }
    
    void OnDestroy()
    {
        if (firebaseManager != null)
        {
            firebaseManager.OnRegisterResult -= OnRegisterResult;
        }
        
        // Remove input listeners
        if (usernameInput != null)
        {
            usernameInput.onValueChanged.RemoveListener(OnUsernameChanged);
            usernameInput.onEndEdit.RemoveListener(OnUsernameEndEdit);
        }
            
        if (emailInput != null)
        {
            emailInput.onValueChanged.RemoveListener(OnEmailChanged);
            emailInput.onEndEdit.RemoveListener(OnEmailEndEdit);
        }
            
        if (passwordInput != null)
        {
            passwordInput.onValueChanged.RemoveListener(OnPasswordChanged);
            passwordInput.onEndEdit.RemoveListener(OnPasswordEndEdit);
        }
        // Remove button listeners
        if (signUpButton != null)
            signUpButton.onClick.RemoveListener(OnSignUpClicked);
    }
    
    private void InitializeUI()
    {
        ClearAllStatus();
        UpdateButtonStates();
    }
    
    #region Input Validation
    
    private void OnUsernameChanged(string value)
    {
        if (validationCoroutine != null)
            StopCoroutine(validationCoroutine);
            
        validationCoroutine = StartCoroutine(ValidateUsernameDelayed(value));
    }
    
    private void OnEmailChanged(string value)
    {
        if (validationCoroutine != null)
            StopCoroutine(validationCoroutine);
            
        validationCoroutine = StartCoroutine(ValidateEmailDelayed(value));
    }
    
    private void OnPasswordChanged(string value)
    {
        ValidatePassword(value);
    }
    

    
    private IEnumerator ValidateUsernameDelayed(string username)
    {
        yield return new WaitForSeconds(validationDelay);
        
        if (string.IsNullOrEmpty(username))
        {
            ShowUsernameStatus("", neutralColor);
            isUsernameValid = false;
        }
        else if (username.Length < 3)
        {
            ShowUsernameStatus("Username phải có ít nhất 3 ký tự", errorColor);
            isUsernameValid = false;
        }
        else if (!Regex.IsMatch(username, "^[a-zA-Z0-9_]+$"))
        {
            ShowUsernameStatus("Username chỉ được chứa chữ cái, số và dấu gạch dưới", errorColor);
            isUsernameValid = false;
        }
        else
        {
                    // Kiểm tra username có tồn tại trong Firebase không
        StartCoroutine(CheckUsernameAvailabilityAsync(username));
    }
    
    UpdateButtonStates();
}

private IEnumerator ValidateEmailDelayed(string email)
{
    yield return new WaitForSeconds(validationDelay);
    
    if (string.IsNullOrEmpty(email))
    {
        ShowEmailStatus("", neutralColor);
        isEmailValid = false;
    }
    else if (!IsValidEmail(email))
    {
        ShowEmailStatus("Email không hợp lệ", errorColor);
        isEmailValid = false;
    }
    else
    {
        // Kiểm tra email có tồn tại trong Firebase không
        StartCoroutine(CheckEmailAvailabilityAsync(email));
    }
    
    UpdateButtonStates();
}
    

    
    private void ValidatePassword(string password)
    {
        if (string.IsNullOrEmpty(password))
        {
            ShowPasswordStatus("", neutralColor);
            isPasswordValid = false;
        }
        else if (password.Length < minPasswordLength)
        {
            ShowPasswordStatus($"Mật khẩu phải có ít nhất {minPasswordLength} ký tự", errorColor);
            isPasswordValid = false;
        }
        else if (!Regex.IsMatch(password, "^(?=.*[A-Za-z])(?=.*\\d).+$"))
        {
            ShowPasswordStatus("Mật khẩu phải chứa cả chữ cái và số", errorColor);
            isPasswordValid = false;
        }
        else
        {
            ShowPasswordStatus("Mật khẩu hợp lệ", successColor);
            isPasswordValid = true;
        }
        
        UpdateButtonStates();
    }
    

    
    #endregion
    
    #region Button Events
    
    private void OnSignUpClicked()
    {
        if (!CanSignUp()) return;
        
        string username = usernameInput != null ? usernameInput.text.Trim() : "";
        string email = emailInput != null ? emailInput.text.Trim() : "";
        string password = passwordInput != null ? passwordInput.text : "";
        
        // Disable button và hiển thị trạng thái
        if (signUpButton != null)
            signUpButton.interactable = false;
            
        ShowGeneralStatus("Đang đăng ký...", warningColor);
        
        // Gọi Firebase để đăng ký
        firebaseManager.RegisterAccount(username, password, email);
    }
    
    #endregion
    
    #region Firebase Callbacks
    
    private void OnRegisterResult(bool success, string message)
    {
        if (success)
        {
            ShowGeneralStatus(message, successColor);
            // Có thể chuyển sang panel login hoặc scene khác
            Debug.Log("Registration successful!");
        }
        else
        {
            ShowGeneralStatus(message, errorColor);
            if (signUpButton != null)
                signUpButton.interactable = true;
        }
    }
    

    
    #endregion
    
    #region Helper Methods
    
    private bool CanSignUp()
    {
        return isUsernameValid && isEmailValid && isPasswordValid;
    }
    
    private void UpdateButtonStates()
    {
        // Sign up button
        if (signUpButton != null)
            signUpButton.interactable = CanSignUp();
    }
    
    private void ShowUsernameStatus(string message, Color color)
    {
        if (usernameStatusText != null)
        {
            usernameStatusText.text = message;
            usernameStatusText.color = color;
        }
    }
    
    private void ShowPasswordStatus(string message, Color color)
    {
        if (passwordStatusText != null)
        {
            passwordStatusText.text = message;
            passwordStatusText.color = color;
        }
    }
    
    private void ShowGeneralStatus(string message, Color color)
    {
        if (generalStatusText != null)
        {
            generalStatusText.text = message;
            generalStatusText.color = color;
        }
    }
    
    private void ClearAllStatus()
    {
        ShowUsernameStatus("", neutralColor);
        ShowEmailStatus("", neutralColor);
        ShowPasswordStatus("", neutralColor);
        ShowGeneralStatus("", neutralColor);
    }
    
    /// <summary>
    /// Kiểm tra username availability với Firebase
    /// </summary>
    private IEnumerator CheckUsernameAvailabilityAsync(string username)
    {
        // Gọi Firebase để check username thực tế
        bool isAvailable = false;
        
        // Gọi Firebase Manager để check username
        var task = firebaseManager.CheckUsernameExists(username);
        
        // Đợi task hoàn thành
        while (!task.IsCompleted)
        {
            yield return null;
        }
        
        // Xử lý kết quả
        if (task.IsCompletedSuccessfully)
        {
            isAvailable = !task.Result; // Đảo ngược vì CheckUsernameExists trả về true nếu tồn tại
        }
        else
        {
            Debug.LogError("Error checking username availability");
            isAvailable = false;
        }
        
        if (isAvailable)
        {
            ShowUsernameStatus("Username có sẵn", successColor);
            isUsernameValid = true;
        }
        else
        {
            ShowUsernameStatus("Username đã tồn tại", errorColor);
            isUsernameValid = false;
        }
        
        UpdateButtonStates();
    }
    
    /// <summary>
    /// Kiểm tra email availability với Firebase
    /// </summary>
    private IEnumerator CheckEmailAvailabilityAsync(string email)
    {
        // Gọi Firebase để check email thực tế
        bool isAvailable = false;
        
        // Gọi Firebase Manager để check email
        var task = firebaseManager.CheckEmailExists(email);
        
        // Đợi task hoàn thành
        while (!task.IsCompleted)
        {
            yield return null;
        }
        
        // Xử lý kết quả
        if (task.IsCompletedSuccessfully)
        {
            isAvailable = !task.Result; // Đảo ngược vì CheckEmailExists trả về true nếu tồn tại
        }
        else
        {
            Debug.LogError("Error checking email availability");
            isAvailable = false;
        }
        
        if (isAvailable)
        {
            ShowEmailStatus("Email có sẵn", successColor);
            isEmailValid = true;
        }
        else
        {
            ShowEmailStatus("Email đã được sử dụng", errorColor);
            isEmailValid = false;
        }
        
        UpdateButtonStates();
    }
    
    /// <summary>
    /// Hiển thị email status
    /// </summary>
    private void ShowEmailStatus(string message, Color color)
    {
        if (emailStatusText != null)
        {
            emailStatusText.text = message;
            emailStatusText.color = color;
        }
    }
    
    /// <summary>
    /// Kiểm tra email format hợp lệ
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
            
        if (emailInput != null)
            emailInput.text = "";
            
        if (passwordInput != null)
            passwordInput.text = "";
        
        isUsernameValid = false;
        isEmailValid = false;
        isPasswordValid = false;
        
        ClearAllStatus();
        InitializeUI();
    }
    
    /// <summary>
    /// Update để xử lý Tab key navigation
    /// </summary>
    void Update()
    {
        // Kiểm tra nếu đang focus vào username input và người dùng nhấn Tab
        if (usernameInput != null && usernameInput.isFocused && Input.GetKeyDown(KeyCode.Tab))
        {
            // Chuyển focus sang email input
            MoveToEmailField();
        }
        // Kiểm tra nếu đang focus vào email input và người dùng nhấn Tab
        else if (emailInput != null && emailInput.isFocused && Input.GetKeyDown(KeyCode.Tab))
        {
            // Chuyển focus sang password input
            MoveToPasswordField();
        }
        // Kiểm tra nếu đang focus vào password input và người dùng nhấn Enter
        else if (passwordInput != null && passwordInput.isFocused && Input.GetKeyDown(KeyCode.Return))
        {
            // Thực hiện sign up
            if (signUpButton != null && signUpButton.interactable)
            {
                OnSignUpClicked();
            }
        }
    }
    
    /// <summary>
    /// Xử lý khi kết thúc edit username (onEndEdit event)
    /// </summary>
    private void OnUsernameEndEdit(string value)
    {
        // Không cần xử lý gì đặc biệt ở đây, 
        // vì Tab key đã được xử lý trong Update()
    }
    
    /// <summary>
    /// Xử lý khi kết thúc edit email (onEndEdit event)
    /// </summary>
    private void OnEmailEndEdit(string value)
    {
        // Không cần xử lý gì đặc biệt ở đây, 
        // vì Tab key đã được xử lý trong Update()
    }
    
    /// <summary>
    /// Xử lý khi kết thúc edit password (onEndEdit event)
    /// </summary>
    private void OnPasswordEndEdit(string value)
    {
        // Không cần xử lý gì đặc biệt ở đây, 
        // vì Tab key đã được xử lý trong Update()
    }
    
    /// <summary>
    /// Chuyển focus từ username sang email field
    /// </summary>
    private void MoveToEmailField()
    {
        if (emailInput != null)
        {
            emailInput.Select();
            emailInput.ActivateInputField();
        }
    }
    
    /// <summary>
    /// Chuyển focus từ email sang password field
    /// </summary>
    private void MoveToPasswordField()
    {
        if (passwordInput != null)
        {
            passwordInput.Select();
            passwordInput.ActivateInputField();
        }
    }
    
    #endregion
}
