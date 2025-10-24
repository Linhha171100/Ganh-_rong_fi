using UnityEngine;
using UnityEngine.Events;
using System.Collections;

public class EventScene_Choosen : MonoBehaviour
{
    [Header("Character Objects")]
    [SerializeField] private GameObject obj_PlayerGirl;
    [SerializeField] private GameObject obj_PlayerBoy;

    [Header("Lighting")]
    [SerializeField] private GameObject LightGirl;
    [SerializeField] private GameObject LightBoy;

    [Header("UI Panels")]
    [SerializeField] private GameObject panelLeft;  // Panel hiển thị khi chọn Girl
    [SerializeField] private GameObject panelRight; // Panel hiển thị khi chọn Boy

    [Header("Button")]
    [SerializeField] private GameObject btnClosePanelLeft;
    [SerializeField] private GameObject btnClosePanelRight;

    [SerializeField] private GameObject btnSelectCharacterGirl;

    [SerializeField] private GameObject btnSelectCharacterBoy;


    [Header("Events")]
    public UnityEvent OnPlayerGirlClicked;
    public UnityEvent OnPlayerBoyClicked;
    
    [Header("Integration")]
    [SerializeField] private EmissionOutlineManager emissionOutlineManager;
    
    [Header("Settings")]
    [SerializeField] private LayerMask clickableLayer = -1; // Tất cả layers
    
    [Header("Camera Movement")]
    [SerializeField] private float cameraMoveDuration = 1.5f; // Thời gian di chuyển camera
    [SerializeField] private AnimationCurve moveCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // Curve di chuyển
    
    [Header("Panel Animation")]
    [SerializeField] private float panelAnimationDuration = 0.5f; // Thời gian animation panel
    [SerializeField] private AnimationCurve panelCurve = AnimationCurve.EaseInOut(0, 0, 1, 1); // Curve animation panel
    
    // Vị trí camera
    private Vector3 normalCameraPosition = new Vector3(710.3f, 276.79f, -317.51f);
    private Vector3 girlCameraPosition = new Vector3(706.3f, 276.79f, -313.47f);
    private Vector3 boyCameraPosition = new Vector3(714.21f, 276.79f, -313.47f);
    
    private Camera mainCamera;
    private bool isCameraMoving = false;
    private bool isPanelAnimating = false;
    private string selectedCharacter = ""; // "Girl", "Boy", hoặc ""
    private bool isHoverEnabled = true; // Điều khiển hover light
    
    void Start()
    {
        // Lấy main camera
        mainCamera = Camera.main;
        if (mainCamera == null)
            mainCamera = FindFirstObjectByType<Camera>();
        
        // Thiết lập vị trí camera ban đầu
        SetupInitialCameraPosition();
        
        // Thiết lập UI Panels ban đầu
        SetupInitialPanels();
        
        // Thiết lập Button Events
        SetupButtonEvents();
        
        // Kiểm tra các object có Collider không
        CheckColliders();
        
        // Setup integration với EmissionOutlineManager
        SetupEmissionIntegration();
        
        // Setup Light system
        SetupLightSystem();
    }

    void Update()
    {
        // Xử lý sự kiện chuột bấm
        HandleMouseClick();
    }
    
    private void HandleMouseClick()
    {
        // Chỉ xử lý khi bấm chuột trái và không có animation nào đang chạy
        if (Input.GetMouseButtonDown(0) && !isCameraMoving && !isPanelAnimating)
        {
            // Tạo ray từ camera theo vị trí chuột
            Ray ray = mainCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            // Kiểm tra ray có hit object nào không
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, clickableLayer))
            {
                GameObject clickedObject = hit.collider.gameObject;
                
                // Kiểm tra object được click là gì
                if (IsPlayerGirl(clickedObject))
                {
                    OnPlayerGirlClicked_Internal();
                }
                else if (IsPlayerBoy(clickedObject))
                {
                    OnPlayerBoyClicked_Internal();
                }
            }
        }
        else if (Input.GetMouseButtonDown(0) && (isCameraMoving || isPanelAnimating))
        {
            Debug.Log(" Vui lòng chờ animation hoàn thành...");
        }
    }
    
    private bool IsPlayerGirl(GameObject obj)
    {
        if (obj_PlayerGirl == null) return false;
        
        // Kiểm tra chính object đó hoặc parent/child của nó
        return obj == obj_PlayerGirl || 
               obj.transform.IsChildOf(obj_PlayerGirl.transform) ||
               obj_PlayerGirl.transform.IsChildOf(obj.transform);
    }
    
    /// <summary>
    /// Kiểm tra object có phải Player Boy không
    /// </summary>
    private bool IsPlayerBoy(GameObject obj)
    {
        if (obj_PlayerBoy == null) return false;
        
        // Kiểm tra chính object đó hoặc parent/child của nó
        return obj == obj_PlayerBoy || 
               obj.transform.IsChildOf(obj_PlayerBoy.transform) ||
               obj_PlayerBoy.transform.IsChildOf(obj.transform);
    }
    
    /// <summary>
    /// Xử lý khi click Player Girl
    /// </summary>
    private void OnPlayerGirlClicked_Internal()
    {
        Debug.Log(" Player Girl được chọn!");
        
        // Bật Girl Light, tắt Boy Light
        TurnOnGirlLight();
        
        // Áp dụng emission effect
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.SelectCharacterByType("Girl");
        }
        
        // Di chuyển camera, panel sẽ được hiển thị trong MoveCameraToGirl()
        MoveCameraToGirl();
        
        // Gọi UnityEvent
        OnPlayerGirlClicked?.Invoke();
    }
    
    /// <summary>
    /// Xử lý khi click Player Boy
    /// </summary>
    private void OnPlayerBoyClicked_Internal()
    {
        Debug.Log(" Player Boy được chọn!");
        
        // Bật Boy Light, tắt Girl Light
        TurnOnBoyLight();
        
        // Áp dụng emission effect
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.SelectCharacterByType("Boy");
        }
        
        // Di chuyển camera, panel sẽ được hiển thị trong MoveCameraToBoy()
        MoveCameraToBoy();
        
        // Gọi UnityEvent
        OnPlayerBoyClicked?.Invoke();
    }
    
    /// <summary>
    /// Kiểm tra các object có Collider không
    /// </summary>
    private void CheckColliders()
    {
        if (obj_PlayerGirl != null && obj_PlayerGirl.GetComponent<Collider>() == null)
        {
            Debug.LogWarning(" Obj_PlayerGirl không có Collider! Hãy thêm BoxCollider hoặc MeshCollider");
        }
        
        if (obj_PlayerBoy != null && obj_PlayerBoy.GetComponent<Collider>() == null)
        {
            Debug.LogWarning(" Obj_PlayerBoy không có Collider! Hãy thêm BoxCollider hoặc MeshCollider");
        }
    }
    
    /// <summary>
    /// Thiết lập objects từ code (nếu cần)
    /// </summary>
    public void SetCharacterObjects(GameObject playerGirl, GameObject playerBoy)
    {
        obj_PlayerGirl = playerGirl;
        obj_PlayerBoy = playerBoy;
        CheckColliders();
    }
    
    #region Light Management
    
    /// <summary>
    /// Setup Light system - Tắt tất cả lights ban đầu
    /// </summary>
    void SetupLightSystem()
    {
        // Auto find lights nếu chưa assign
        AutoFindLights();
        
        // Tắt tất cả lights ban đầu
        TurnOffAllLights();
        
        // Kiểm tra Light components
        CheckLightComponents();
        
        Debug.Log("💡 Light system initialized - All lights OFF initially");
    }
    
    /// <summary>
    /// Tự động tìm Light objects
    /// </summary>
    void AutoFindLights()
    {
        if (LightGirl == null)
        {
            // Tìm theo nhiều tên có thể
            string[] girlLightNames = { "LightGirl", "Light Girl", "Light_Girl", "GirlLight", "Girl_Light" };
            foreach (string name in girlLightNames)
            {
                GameObject found = GameObject.Find(name);
                if (found != null)
                {
                    LightGirl = found;
                    Debug.Log($" Auto found LightGirl: {found.name}");
                    break;
                }
            }
        }
        
        if (LightBoy == null)
        {
            // Tìm theo nhiều tên có thể
            string[] boyLightNames = { "LightBoy", "Light Boy", "Light_Boy", "BoyLight", "Boy_Light" };
            foreach (string name in boyLightNames)
            {
                GameObject found = GameObject.Find(name);
                if (found != null)
                {
                    LightBoy = found;
                    Debug.Log($" Auto found LightBoy: {found.name}");
                    break;
                }
            }
        }
    }
    
    /// <summary>
    /// Kiểm tra Light components
    /// </summary>
    void CheckLightComponents()
    {
        if (LightGirl != null)
        {
            Light girlLight = LightGirl.GetComponent<Light>();
            if (girlLight == null)
            {
                Debug.LogWarning(" LightGirl GameObject không có Light component!");
            }
            else
            {
                Debug.Log($" LightGirl Light component found - Type: {girlLight.type}, Intensity: {girlLight.intensity}");
            }
        }
        else
        {
            Debug.LogWarning(" LightGirl GameObject chưa được assign!");
        }
        
        if (LightBoy != null)
        {
            Light boyLight = LightBoy.GetComponent<Light>();
            if (boyLight == null)
            {
                Debug.LogWarning(" LightBoy GameObject không có Light component!");
            }
            else
            {
                Debug.Log($" LightBoy Light component found - Type: {boyLight.type}, Intensity: {boyLight.intensity}");
            }
        }
        else
        {
            Debug.LogWarning(" LightBoy GameObject chưa được assign!");
        }
    }
    
    /// <summary>
    /// Tắt tất cả lights
    /// </summary>
    public void TurnOffAllLights()
    {
        if (LightGirl != null)
        {
            LightGirl.SetActive(false);
        }
        
        if (LightBoy != null)
        {
            LightBoy.SetActive(false);
        }
        
        Debug.Log(" All lights turned OFF");
    }
    
    /// <summary>
    /// Bật Light Girl, tắt Light Boy
    /// </summary>
    public void TurnOnGirlLight()
    {
        if (LightGirl != null)
        {
            LightGirl.SetActive(true);
            Debug.Log(" Girl Light turned ON");
        }
        else
        {
            Debug.LogWarning(" Cannot turn on Girl Light - GameObject is null!");
        }
        
        if (LightBoy != null)
        {
            LightBoy.SetActive(false);
            Debug.Log(" Boy Light turned OFF");
        }
    }
    
    /// <summary>
    /// Bật Light Boy, tắt Light Girl
    /// </summary>
    public void TurnOnBoyLight()
    {
        if (LightBoy != null)
        {
            LightBoy.SetActive(true);
            Debug.Log(" Boy Light turned ON");
        }
        else
        {
            Debug.LogWarning("Cannot turn on Boy Light - GameObject is null!");
        }
        
        if (LightGirl != null)
        {
            LightGirl.SetActive(false);
            Debug.Log(" Girl Light turned OFF");
        }
    }
    
    /// <summary>
    /// Bật Light Girl chỉ cho hover (không ảnh hưởng selection)
    /// </summary>
    public void ShowGirlHoverLight()
    {
        // Chỉ hoạt động khi hover được enable
        if (!isHoverEnabled)
        {
            Debug.Log("🚫 Hover disabled - Girl light không thay đổi");
            return;
        }
        
        if (LightGirl != null)
        {
            LightGirl.SetActive(true);
            Debug.Log("🔦 Girl Hover Light ON");
        }
    }
    
    /// <summary>
    /// Bật Light Boy chỉ cho hover (không ảnh hưởng selection)
    /// </summary>
    public void ShowBoyHoverLight()
    {
        // Chỉ hoạt động khi hover được enable
        if (!isHoverEnabled)
        {
            Debug.Log("🚫 Hover disabled - Boy light không thay đổi");
            return;
        }
        
        if (LightBoy != null)
        {
            LightBoy.SetActive(true);
            Debug.Log("🔦 Boy Hover Light ON");
        }
    }
    
    /// <summary>
    /// Tắt tất cả lights khi hover exit (không ảnh hưởng selection)
    /// </summary>
    public void HideHoverLights()
    {
        // Chỉ hoạt động khi hover được enable
        if (!isHoverEnabled)
        {
            Debug.Log("� Hover disabled - Lights không thay đổi");
            return;
        }
        
        // Tắt tất cả lights (trạng thái mặc định)
        TurnOffAllLights();
        Debug.Log("🔦 Hover exit - Tắt tất cả lights");
    }
    
    /// <summary>
    /// Enable/Disable hover light system
    /// </summary>
    public void SetHoverEnabled(bool enabled)
    {
        isHoverEnabled = enabled;
        Debug.Log($"🎛️ Hover light system: {(enabled ? "ENABLED" : "DISABLED")}");
    }

    /// <summary>
    /// Toggle Light Girl
    /// </summary>
    public void ToggleGirlLight()
    {
        if (LightGirl != null)
        {
            bool currentState = LightGirl.activeSelf;
            if (currentState)
            {
                TurnOffAllLights(); // Nếu đang bật thì tắt hết
            }
            else
            {
                TurnOnGirlLight(); // Nếu đang tắt thì bật Girl Light
            }
        }
    }
    
    /// <summary>
    /// Toggle Light Boy
    /// </summary>
    public void ToggleBoyLight()
    {
        if (LightBoy != null)
        {
            bool currentState = LightBoy.activeSelf;
            if (currentState)
            {
                TurnOffAllLights(); // Nếu đang bật thì tắt hết
            }
            else
            {
                TurnOnBoyLight(); // Nếu đang tắt thì bật Boy Light
            }
        }
    }
    
    /// <summary>
    /// Thiết lập Light objects từ code
    /// </summary>
    public void SetLightObjects(GameObject lightGirl, GameObject lightBoy)
    {
        LightGirl = lightGirl;
        LightBoy = lightBoy;
        CheckLightComponents();
    }
    
    /// <summary>
    /// Lấy trạng thái Light hiện tại
    /// </summary>
    public string GetActiveLightState()
    {
        bool girlActive = LightGirl != null && LightGirl.activeSelf;
        bool boyActive = LightBoy != null && LightBoy.activeSelf;
        
        if (girlActive && !boyActive) return "Girl";
        if (!girlActive && boyActive) return "Boy";
        if (!girlActive && !boyActive) return "None";
        
        return "Conflict"; // Cả hai đều bật (không nên xảy ra)
    }
    
    #endregion
    
    /// <summary>
    /// Setup integration với EmissionOutlineManager
    /// </summary>
    void SetupEmissionIntegration()
    {
        // Tự động tìm EmissionOutlineManager nếu chưa assign
        if (emissionOutlineManager == null)
        {
            emissionOutlineManager = FindFirstObjectByType<EmissionOutlineManager>();
        }
        
        if (emissionOutlineManager != null)
        {
            // Disable mouse input của EmissionOutlineEffect để tránh conflict
            emissionOutlineManager.DisableMouseInputOnEffects();
            Debug.Log(" Integrated with EmissionOutlineManager - Mouse input managed by EventScene_Choosen");
        }
        else
        {
            Debug.LogWarning(" EmissionOutlineManager not found - Visual effects may not work");
        }
    }
    
    /// <summary>
    /// Public methods để gọi từ bên ngoài
    /// </summary>
    public void SelectPlayerGirl()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            OnPlayerGirlClicked_Internal();
        }
        else
        {
            Debug.Log(" Không thể chọn Girl - animation đang chạy...");
        }
    }
    
    public void SelectPlayerBoy()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            OnPlayerBoyClicked_Internal();
        }
        else
        {
            Debug.Log(" Không thể chọn Boy - animation đang chạy...");
        }
    }
    
    #region Button Management
    
    /// <summary>
    /// Thiết lập sự kiện cho các buttons
    /// </summary>
    private void SetupButtonEvents()
    {
        // Setup Back buttons
        SetupBackButtons();
        
        // Setup Select buttons  
        SetupSelectButtons();
        
        
    }
    
    /// <summary>
    /// Thiết lập Back buttons (Left và Right)
    /// </summary>
    private void SetupBackButtons()
    {
        // Back Left button
        if (btnClosePanelLeft != null)
        {
            UnityEngine.UI.Button backLeftBtn = btnClosePanelLeft.GetComponent<UnityEngine.UI.Button>();
            if (backLeftBtn != null)
            {
                backLeftBtn.onClick.RemoveAllListeners();
                backLeftBtn.onClick.AddListener(OnBackLeftButtonClicked);
      
            }
            else
            {
                Debug.LogWarning(" btnClosePanelLeft không có Button component!");
            }
        }
        else
        {
            Debug.LogWarning("btnClosePanelLeft chưa được assign!");
        }
        
        // Back Right button
        if (btnClosePanelRight != null)
        {
            UnityEngine.UI.Button backRightBtn = btnClosePanelRight.GetComponent<UnityEngine.UI.Button>();
            if (backRightBtn != null)
            {
                backRightBtn.onClick.RemoveAllListeners();
                backRightBtn.onClick.AddListener(OnBackRightButtonClicked);
     
            }
            else
            {
                Debug.LogWarning(" btnClosePanelRight không có Button component!");
            }
        }
        else
        {
            Debug.LogWarning(" btnClosePanelRight chưa được assign!");
        }
    }
    
    /// <summary>
    /// Thiết lập Select buttons (Girl và Boy)
    /// </summary>
    private void SetupSelectButtons()
    {
        // Select Girl button
        if (btnSelectCharacterGirl != null)
        {
            UnityEngine.UI.Button selectGirlBtn = btnSelectCharacterGirl.GetComponent<UnityEngine.UI.Button>();
            if (selectGirlBtn != null)
            {
                selectGirlBtn.onClick.RemoveAllListeners();
                selectGirlBtn.onClick.AddListener(OnSelectGirlButtonClicked);
                Debug.Log(" Select Girl button được setup");
            }
            else
            {
                Debug.LogWarning(" btnSelectCharacterGirl không có Button component!");
            }
        }
        else
        {
            Debug.LogWarning(" btnSelectCharacterGirl chưa được assign!");
        }
        
        // Select Boy button
        if (btnSelectCharacterBoy != null)
        {
            UnityEngine.UI.Button selectBoyBtn = btnSelectCharacterBoy.GetComponent<UnityEngine.UI.Button>();
            if (selectBoyBtn != null)
            {
                selectBoyBtn.onClick.RemoveAllListeners();
                selectBoyBtn.onClick.AddListener(OnSelectBoyButtonClicked);

            }
            else
            {
                Debug.LogWarning(" btnSelectCharacterBoy không có Button component!");
            }
        }
        else
        {
            Debug.LogWarning(" btnSelectCharacterBoy chưa được assign!");
        }
    }
    
    /// <summary>
    /// Xử lý khi bấm Back Left button
    /// </summary>
    public void OnBackLeftButtonClicked()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            MoveCameraToNormal();
        }
        else
        {
            Debug.Log("⏳ Không thể Back - animation đang chạy...");
        }
    }
    
    /// <summary>
    /// Xử lý khi bấm Back Right button
    /// </summary>
    public void OnBackRightButtonClicked()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            MoveCameraToNormal();
        }
        else
        {
            Debug.Log(" Không thể Back - animation đang chạy...");
        }
    }
    
    /// <summary>
    /// Xử lý khi bấm Select Girl button
    /// </summary>
    public void OnSelectGirlButtonClicked()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            SelectCharacterAndLoadScene("Girl");
        }
        else
        {
            Debug.Log(" Không thể Select Girl - animation đang chạy...");
        }
    }
    
    /// <summary>
    /// Xử lý khi bấm Select Boy button
    /// </summary>
    public void OnSelectBoyButtonClicked()
    {
        if (!isCameraMoving && !isPanelAnimating)
        {
            SelectCharacterAndLoadScene("Boy");
        }
        else
        {
            Debug.Log(" Không thể Select Boy - animation đang chạy...");
        }
    }
    
    /// <summary>
    /// Kiểm tra tất cả button references
    /// </summary>
    [ContextMenu("Check All Buttons")]
    public void CheckAllButtons()
    {
        // Check Button components
        if (btnClosePanelLeft != null)
            Debug.Log($"Back Left Button component: {(btnClosePanelLeft.GetComponent<UnityEngine.UI.Button>() != null ? "✅" : "❌")}");
        
        if (btnClosePanelRight != null)
            Debug.Log($"Back Right Button component: {(btnClosePanelRight.GetComponent<UnityEngine.UI.Button>() != null ? "✅" : "❌")}");
        
        if (btnSelectCharacterGirl != null)
            Debug.Log($"Select Girl Button component: {(btnSelectCharacterGirl.GetComponent<UnityEngine.UI.Button>() != null ? "✅" : "❌")}");
        
        if (btnSelectCharacterBoy != null)
            Debug.Log($"Select Boy Button component: {(btnSelectCharacterBoy.GetComponent<UnityEngine.UI.Button>() != null ? "✅" : "❌")}");
    }
    
    /// <summary>
    /// Test Light system từ Inspector
    /// </summary>
    [ContextMenu("💡 Test Light System")]
    public void TestLightSystem()
    {
        Debug.Log("=== LIGHT SYSTEM TEST ===");
        Debug.Log($"Current Light State: {GetActiveLightState()}");
        
        // Test Girl Light
        Debug.Log("Testing Girl Light...");
        TurnOnGirlLight();
        
        // Test Boy Light sau 2 giây
        StartCoroutine(TestLightSequence());
    }
    
    [ContextMenu("💖 Test Girl Light")]
    public void TestGirlLightOnly()
    {
        TurnOnGirlLight();
    }
    
    [ContextMenu("💙 Test Boy Light")]
    public void TestBoyLightOnly()
    {
        TurnOnBoyLight();
    }
    
    [ContextMenu("🔄 Turn Off All Lights")]
    public void TestTurnOffAllLights()
    {
        TurnOffAllLights();
    }
    
    [ContextMenu("📊 Check Light Status")]
    public void CheckLightStatus()
    {
        Debug.Log("=== LIGHT STATUS ===");
        Debug.Log($"Selected Character: '{selectedCharacter}'");
        Debug.Log($"Hover Enabled: {isHoverEnabled}");
        Debug.Log($"LightGirl: {(LightGirl != null ? $"{LightGirl.name} (Active: {LightGirl.activeSelf})" : "❌ NULL")}");
        Debug.Log($"LightBoy: {(LightBoy != null ? $"{LightBoy.name} (Active: {LightBoy.activeSelf})" : "❌ NULL")}");
        Debug.Log($"Active Light State: {GetActiveLightState()}");
        Debug.Log("===================");
    }
    
    [ContextMenu("🎛️ Toggle Hover System")]
    public void ToggleHoverSystem()
    {
        SetHoverEnabled(!isHoverEnabled);
    }
    
    private System.Collections.IEnumerator TestLightSequence()
    {
        yield return new WaitForSeconds(2f);
        
        Debug.Log("Testing Boy Light...");
        TurnOnBoyLight();
        
        yield return new WaitForSeconds(2f);
        
        Debug.Log("Testing Turn Off All...");
        TurnOffAllLights();
        
        Debug.Log(" Light system test completed!");
    }
    
    #endregion
    
    #region Camera Movement Methods
    
    /// <summary>
    /// Thiết lập vị trí camera ban đầu
    /// </summary>
    private void SetupInitialCameraPosition()
    {
        if (mainCamera != null)
        {
            mainCamera.transform.position = normalCameraPosition;
            Debug.Log($" Camera đã được thiết lập ở vị trí ban đầu: {normalCameraPosition}");
        }
    }
    
    /// <summary>
    /// Di chuyển camera đến Girl
    /// </summary>
    public void MoveCameraToGirl()
    {
        if (selectedCharacter == "Girl")
        {
            // Nếu đã chọn Girl rồi, quay về vị trí ban đầu
            MoveCameraToNormal();
        }
        else
        {
            // Disable hover light system khi selection
            SetHoverEnabled(false);
            
            // Set LightGirl ON cố định
            TurnOnGirlLight();
            
            // Bắt đầu sequence: Camera → Panel
            StartCoroutine(SelectGirlSequence());
        }
    }
    
    /// <summary>
    /// Di chuyển camera đến Boy
    /// </summary>
    public void MoveCameraToBoy()
    {
        if (selectedCharacter == "Boy")
        {
            // Nếu đã chọn Boy rồi, quay về vị trí ban đầu
            MoveCameraToNormal();
        }
        else
        {
            // Disable hover light system khi selection
            SetHoverEnabled(false);
            
            // Set LightBoy ON cố định
            TurnOnBoyLight();
            
            // Bắt đầu sequence: Camera → Panel
            StartCoroutine(SelectBoySequence());
        }
    }
    
    /// <summary>
    /// Di chuyển camera về vị trí ban đầu
    /// </summary>
    public void MoveCameraToNormal()
    {
        // Bắt đầu sequence: Ẩn Panel → Camera về vị trí ban đầu
        StartCoroutine(BackToNormalSequence());
    }
    
    /// <summary>
    /// Di chuyển camera đến vị trí cụ thể với animation mượt
    /// </summary>
    private void MoveCameraToPosition(Vector3 targetPosition, string characterType)
    {
        if (mainCamera == null)
        {
            Debug.LogError(" Không tìm thấy Main Camera!");
            return;
        }
        
        if (isCameraMoving)
        {
            Debug.Log(" Camera đang di chuyển, vui lòng chờ...");
            return;
        }
        
        StartCoroutine(MoveCameraCoroutine(targetPosition, characterType));
    }
    
    /// <summary>
    /// Coroutine di chuyển camera mượt mà
    /// </summary>
    private IEnumerator MoveCameraCoroutine(Vector3 targetPosition, string characterType)
    {
        isCameraMoving = true;
        Vector3 startPosition = mainCamera.transform.position;
        float elapsedTime = 0f;
        
        // Log bắt đầu di chuyển
        string logMessage = characterType switch
        {
            "Girl" => $" Camera di chuyển đến Girl: {targetPosition}",
            "Boy" => $" Camera di chuyển đến Boy: {targetPosition}",
            _ => $" Camera quay về vị trí ban đầu: {targetPosition}"
        };
        Debug.Log(logMessage);
        
        while (elapsedTime < cameraMoveDuration)
        {
            elapsedTime += Time.deltaTime;
            float progress = elapsedTime / cameraMoveDuration;
            
            // Áp dụng animation curve để di chuyển mượt mà
            float smoothProgress = moveCurve.Evaluate(progress);
            
            // Interpolate position
            Vector3 currentPosition = Vector3.Lerp(startPosition, targetPosition, smoothProgress);
            mainCamera.transform.position = currentPosition;
            
            yield return null;
        }
        
        // Đảm bảo camera ở đúng vị trí cuối
        mainCamera.transform.position = targetPosition;
        selectedCharacter = characterType;
        isCameraMoving = false;
        
        // Log hoàn thành
        Debug.Log($" Camera đã di chuyển xong đến {(string.IsNullOrEmpty(characterType) ? "vị trí ban đầu" : characterType)}");
    }
    
    /// <summary>
    /// Kiểm tra camera có đang di chuyển không
    /// </summary>
    public bool IsCameraMoving()
    {
        return isCameraMoving;
    }
    
    /// <summary>
    /// Kiểm tra panel có đang animation không
    /// </summary>
    public bool IsPanelAnimating()
    {
        return isPanelAnimating;
    }
    
    /// <summary>
    /// Lấy thông tin nhân vật đang được chọn
    /// </summary>
    public string GetSelectedCharacter()
    {
        return selectedCharacter;
    }
    
    /// <summary>
    /// Kiểm tra có animation nào đang chạy không
    /// </summary>
    public bool IsAnyAnimationRunning()
    {
        return isCameraMoving || isPanelAnimating;
    }
    
    /// <summary>
    /// Chọn nhân vật và chuyển scene
    /// </summary>
    /// <param name="characterType">"Girl" hoặc "Boy"</param>
    private void SelectCharacterAndLoadScene(string characterType)
    {
          
        
    }
    
    /// <summary>
    /// Reset camera về trạng thái ban đầu
    /// </summary>
    [ContextMenu("Reset Camera")]
    public void ResetCamera()
    {
        StopAllCoroutines();
        isCameraMoving = false;
        selectedCharacter = "";
        
        // Reset camera position
        if (mainCamera != null)
        {
            mainCamera.transform.position = normalCameraPosition;
        }
        
        // Tắt tất cả lights (trạng thái ban đầu)
        TurnOffAllLights();
        
        // Deselect emission effects
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.DeselectAll();
        }
        
        // Ẩn tất cả panels ngay lập tức khi reset
        HideAllPanelsImmediate();
        
        // Enable lại hover system
        SetHoverEnabled(true);
        
        Debug.Log("🔄 Camera và Light system đã được reset về trạng thái ban đầu - Hover enabled");
    }
    
    /// <summary>
    /// Test di chuyển camera từ Inspector
    /// </summary>
    [ContextMenu("Test Camera Movement")]
    public void TestCameraMovement()
    {
        StartCoroutine(TestCameraSequence());
    }
    
    /// <summary>
    /// Test Panel Animation từ Inspector
    /// </summary>
    [ContextMenu("Test Panel Animation")]
    public void TestPanelAnimation()
    {
        StartCoroutine(TestPanelSequence());
    }
    
    private IEnumerator TestCameraSequence()
    {
        Debug.Log(" Bắt đầu test camera movement...");
        
        // Di chuyển đến Girl
        MoveCameraToGirl();
        yield return new WaitForSeconds(cameraMoveDuration + panelAnimationDuration + 0.5f);
        
        // Di chuyển đến Boy
        MoveCameraToBoy();
        yield return new WaitForSeconds(cameraMoveDuration + panelAnimationDuration + 0.5f);
        
        // Quay về vị trí ban đầu
        MoveCameraToNormal();
        yield return new WaitForSeconds(cameraMoveDuration + panelAnimationDuration + 0.5f);
        
        Debug.Log(" Test camera movement hoàn thành!");
    }
    
    private IEnumerator TestPanelSequence()
    {
        Debug.Log(" Bắt đầu test panel animation...");
        
        // Test Panel Left
        ShowPanelLeft();
        yield return new WaitForSeconds(panelAnimationDuration + 1f);
        
        // Test Panel Right
        ShowPanelRight();
        yield return new WaitForSeconds(panelAnimationDuration + 1f);
        
        // Test Hide All
        HideAllPanels();
        yield return new WaitForSeconds(panelAnimationDuration + 0.5f);
        
        Debug.Log(" Test panel animation hoàn thành!");
    }
    
    /// <summary>
    /// Sequence đồng bộ: Di chuyển camera đến Girl → Hiển thị Panel Left
    /// </summary>
    private IEnumerator SelectGirlSequence()
    {
        // Bước 0: Khôi phục materials về trạng thái gốc
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.RestoreAllOriginalMaterials();
        }
        
        // Bước 1: Di chuyển camera
        MoveCameraToPosition(girlCameraPosition, "Girl");
        
        // Bước 2: Đợi camera di chuyển xong
        yield return new WaitWhile(() => isCameraMoving);
        
        // Bước 3: Hiển thị Panel Left
        ShowPanelLeft();
        
        Debug.Log(" Girl selection sequence hoàn thành");
    }
    
    /// <summary>
    /// Sequence đồng bộ: Di chuyển camera đến Boy → Hiển thị Panel Right
    /// </summary>
    private IEnumerator SelectBoySequence()
    {
        // Bước 0: Khôi phục materials về trạng thái gốc
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.RestoreAllOriginalMaterials();
        }
        
        // Bước 1: Di chuyển camera
        MoveCameraToPosition(boyCameraPosition, "Boy");
        
        // Bước 2: Đợi camera di chuyển xong
        yield return new WaitWhile(() => isCameraMoving);
        
        // Bước 3: Hiển thị Panel Right
        ShowPanelRight();
        
        Debug.Log("Boy selection sequence hoàn thành");
    }
    
    /// <summary>
    /// Sequence đồng bộ: Ẩn Panel → Di chuyển camera về vị trí ban đầu
    /// </summary>
    private IEnumerator BackToNormalSequence()
    {
        // Bước 0: Tắt tất cả lights
        TurnOffAllLights();
        
        // Bước 1: Deselect emission effects
        if (emissionOutlineManager != null)
        {
            emissionOutlineManager.DeselectAll();
        }
        
        // Bước 2: Ẩn tất cả panels trước
        HideAllPanels();
        
        // Bước 3: Đợi panel animation hoàn thành
        yield return new WaitWhile(() => isPanelAnimating);
        
        // Bước 4: Di chuyển camera về vị trí ban đầu
        MoveCameraToPosition(normalCameraPosition, "");
        
        // Bước 5: Enable lại hover light system
        SetHoverEnabled(true);
        
        Debug.Log("🔄 Back to normal sequence hoàn thành - Hover enabled");
    }
    
    #endregion
    
    #region UI Panel Management
    
    /// <summary>
    /// Thiết lập UI Panels ban đầu
    /// </summary>
    private void SetupInitialPanels()
    {
        // Ẩn tất cả panels ban đầu (không cần animation)
        HideAllPanelsImmediate();
        
        // Kiểm tra panel references
        CheckPanelReferences();
        
        Debug.Log("UI Panels đã được thiết lập ban đầu");
    }
    
    /// <summary>
    /// Kiểm tra panel references
    /// </summary>
    private void CheckPanelReferences()
    {
        if (panelLeft == null)
        {
            Debug.LogWarning(" Panel Left chưa được assign! Hãy kéo Panel Left vào Inspector");
        }
        
        if (panelRight == null)
        {
            Debug.LogWarning(" Panel Right chưa được assign! Hãy kéo Panel Right vào Inspector");
        }
    }
    
    /// <summary>
    /// Hiển thị Panel Left (cho Girl)
    /// </summary>
    public void ShowPanelLeft()
    {
        if (isPanelAnimating) return;
        
        StartCoroutine(ShowPanelLeftAnimated());
    }
    
    /// <summary>
    /// Hiển thị Panel Right (cho Boy)
    /// </summary>
    public void ShowPanelRight()
    {
        if (isPanelAnimating) return;
        
        StartCoroutine(ShowPanelRightAnimated());
    }
    
    /// <summary>
    /// Animation hiển thị Panel Left
    /// </summary>
    private IEnumerator ShowPanelLeftAnimated()
    {
        isPanelAnimating = true;
        
        // Ẩn panel Right trước
        if (panelRight != null)
        {
            panelRight.SetActive(false);
        }
        
        // Kích hoạt panel Left và thiết lập scale = 0
        if (panelLeft != null)
        {
            panelLeft.SetActive(true);
            Vector3 originalScale = panelLeft.transform.localScale;
            panelLeft.transform.localScale = Vector3.zero;
            
            float elapsedTime = 0f;
            
            while (elapsedTime < panelAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / panelAnimationDuration;
                float smoothProgress = panelCurve.Evaluate(progress);
                
                panelLeft.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, smoothProgress);
                
                yield return null;
            }
            
            panelLeft.transform.localScale = originalScale;
            Debug.Log(" Panel Left đã hiển thị với animation");
        }
        
        isPanelAnimating = false;
    }
    
    /// <summary>
    /// Animation hiển thị Panel Right
    /// </summary>
    private IEnumerator ShowPanelRightAnimated()
    {
        isPanelAnimating = true;
        
        // Ẩn panel Left trước
        if (panelLeft != null)
        {
            panelLeft.SetActive(false);
        }
        
        // Kích hoạt panel Right và thiết lập scale = 0
        if (panelRight != null)
        {
            panelRight.SetActive(true);
            Vector3 originalScale = panelRight.transform.localScale;
            panelRight.transform.localScale = Vector3.zero;
            
            float elapsedTime = 0f;
            
            while (elapsedTime < panelAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / panelAnimationDuration;
                float smoothProgress = panelCurve.Evaluate(progress);
                
                panelRight.transform.localScale = Vector3.Lerp(Vector3.zero, originalScale, smoothProgress);
                
                yield return null;
            }
            
            panelRight.transform.localScale = originalScale;
            Debug.Log(" Panel Right đã hiển thị với animation");
        }
        
        isPanelAnimating = false;
    }
    
    /// <summary>
    /// Ẩn tất cả panels
    /// </summary>
    public void HideAllPanels()
    {
        if (isPanelAnimating) return;
        
        StartCoroutine(HideAllPanelsAnimated());
    }
    
    /// <summary>
    /// Ẩn tất cả panels ngay lập tức (không animation)
    /// </summary>
    public void HideAllPanelsImmediate()
    {
        // Ẩn tất cả panels ngay lập tức
        if (panelLeft != null)
        {
            panelLeft.SetActive(false);
            panelLeft.transform.localScale = Vector3.one; // Đảm bảo scale về 1
        }
        
        if (panelRight != null)
        {
            panelRight.SetActive(false);
            panelRight.transform.localScale = Vector3.one; // Đảm bảo scale về 1
        }
        
        // Reset trạng thái animation
        isPanelAnimating = false;
    }
    
    /// <summary>
    /// Animation ẩn tất cả panels
    /// </summary>
    private IEnumerator HideAllPanelsAnimated()
    {
        isPanelAnimating = true;
        
        // Tìm panel nào đang hiển thị
        GameObject activePanel = null;
        Vector3 originalScale = Vector3.one;
        
        if (panelLeft != null && panelLeft.activeSelf)
        {
            activePanel = panelLeft;
            originalScale = panelLeft.transform.localScale;
        }
        else if (panelRight != null && panelRight.activeSelf)
        {
            activePanel = panelRight;
            originalScale = panelRight.transform.localScale;
        }
        
        // Nếu có panel đang hiển thị, thực hiện animation ẩn
        if (activePanel != null)
        {
            float elapsedTime = 0f;
            
            while (elapsedTime < panelAnimationDuration)
            {
                elapsedTime += Time.deltaTime;
                float progress = elapsedTime / panelAnimationDuration;
                float smoothProgress = panelCurve.Evaluate(progress);
                
                activePanel.transform.localScale = Vector3.Lerp(originalScale, Vector3.zero, smoothProgress);
                
                yield return null;
            }
            
            activePanel.SetActive(false);
            activePanel.transform.localScale = originalScale; // Khôi phục scale gốc
            Debug.Log(" Panel đã ẩn với animation");
        }
        
        // Đảm bảo tất cả panels đều ẩn
        if (panelLeft != null)
        {
            panelLeft.SetActive(false);
        }
        
        if (panelRight != null)
        {
            panelRight.SetActive(false);
        }
        
        isPanelAnimating = false;
    }
    
    /// <summary>
    /// Toggle Panel Left
    /// </summary>
    public void TogglePanelLeft()
    {
        if (panelLeft != null)
        {
            bool isActive = panelLeft.activeSelf;
            if (isActive)
            {
                HideAllPanels();
            }
            else
            {
                ShowPanelLeft();
            }
        }
    }
    
    /// <summary>
    /// Toggle Panel Right
    /// </summary>
    public void TogglePanelRight()
    {
        if (panelRight != null)
        {
            bool isActive = panelRight.activeSelf;
            if (isActive)
            {
                HideAllPanels();
            }
            else
            {
                ShowPanelRight();
            }
        }
    }
    
    /// <summary>
    /// Kiểm tra panel nào đang hiển thị
    /// </summary>
    public string GetActivePanel()
    {
        if (panelLeft != null && panelLeft.activeSelf)
            return "Left";
        
        if (panelRight != null && panelRight.activeSelf)
            return "Right";
        
        return "None";
    }
    
    /// <summary>
    /// Thiết lập panels từ code (nếu cần)
    /// </summary>
    public void SetPanelReferences(GameObject left, GameObject right)
    {
        panelLeft = left;
        panelRight = right;
        CheckPanelReferences();
        SetupInitialPanels();
    }
    
    /// <summary>
    /// Auto tìm panels theo tên
    /// </summary>
    [ContextMenu("Auto Find Panels")]
    public void AutoFindPanels()
    {
        // Tìm theo tên thông dụng
        if (panelLeft == null)
        {
            GameObject foundLeft = GameObject.Find("Panel Left") ?? 
                                 GameObject.Find("PanelLeft") ?? 
                                 GameObject.Find("Panel_Left") ??
                                 GameObject.Find("--- Panel Left ---");
            if (foundLeft != null)
            {
                panelLeft = foundLeft;
            
            }
        }
        
        if (panelRight == null)
        {
            GameObject foundRight = GameObject.Find("Panel Right") ?? 
                                  GameObject.Find("PanelRight") ?? 
                                  GameObject.Find("Panel_Right") ??
                                  GameObject.Find("--- Panel Right ---");
            if (foundRight != null)
            {
                panelRight = foundRight;
             
            }
        }
        
        CheckPanelReferences();
    }
    
    #endregion
}
