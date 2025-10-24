using UnityEngine;
using System.Collections.Generic;

public class EmissionOutlineEffect : MonoBehaviour
{
    [Header("Outline Settings")]
    [SerializeField] private Color normalEmissionColor = Color.black;
    [SerializeField] private Color hoverEmissionColor = new Color(0f, 0.5f, 1f, 2f); // Blue với intensity cao
    [SerializeField] private float emissionIntensity = 2f;
    
    [Header("Animation")]
    [SerializeField] private float fadeSpeed = 8f;
    [SerializeField] private bool useScaleAnimation = true;
    [SerializeField] private Vector3 hoverScale = new Vector3(1.05f, 1.05f, 1.05f);
    
    [Header("Backup Original Materials")]
    [SerializeField] private bool preserveOriginalEmission = true;
    
    public enum OutlineState
    {
        Normal,
        Hover
    }
    
    private OutlineState currentState = OutlineState.Normal;
    private Renderer[] renderers;
    private Vector3 originalScale;
    private Vector3 targetScale;
    private Color currentEmissionColor;
    private Color targetEmissionColor;
    
    // Backup original material properties
    private Dictionary<Renderer, Color> originalEmissionColors;
    private Dictionary<Renderer, bool> originalEmissionEnabled;
    
    private bool isInitialized = false;
    
    void Start()
    {
        InitializeOutline();
    }
    
    void Update()
    {
        UpdateAnimations();
    }
    
    /// <summary>
    /// Khởi tạo outline effect bảo toàn material gốc
    /// </summary>
    void InitializeOutline()
    {
        // Lấy tất cả renderer
        renderers = GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            Debug.LogWarning($"Không tìm thấy Renderer trong {gameObject.name}");
            return;
        }
        
        // Khởi tạo dictionaries để lưu trữ properties gốc
        originalEmissionColors = new Dictionary<Renderer, Color>();
        originalEmissionEnabled = new Dictionary<Renderer, bool>();
        
        // Lưu scale gốc
        originalScale = transform.localScale;
        targetScale = originalScale;
        
        // Backup original materials
        BackupOriginalMaterials();
        
        // Thiết lập collider
        SetupCollider();
        
        // Khởi tạo màu
        currentEmissionColor = normalEmissionColor;
        targetEmissionColor = normalEmissionColor;
        
        isInitialized = true;
        
        Debug.Log($"Khởi tạo EmissionOutlineEffect cho {gameObject.name} - Bảo toàn {renderers.Length} material(s) gốc");
    }
    
    /// <summary>
    /// Backup properties gốc của materials
    /// </summary>
    void BackupOriginalMaterials()
    {
        foreach (Renderer renderer in renderers)
        {
            if (renderer != null && renderer.material != null)
            {
                Material mat = renderer.material;
                
                // Lưu emission color gốc
                if (mat.HasProperty("_EmissionColor"))
                {
                    originalEmissionColors[renderer] = mat.GetColor("_EmissionColor");
                    originalEmissionEnabled[renderer] = mat.IsKeywordEnabled("_EMISSION");
                }
                else
                {
                    originalEmissionColors[renderer] = Color.black;
                    originalEmissionEnabled[renderer] = false;
                }
                
                Debug.Log($"Backup material cho {renderer.name}: Emission = {originalEmissionColors[renderer]}, Enabled = {originalEmissionEnabled[renderer]}");
            }
        }
    }
    
    /// <summary>
    /// Thiết lập collider
    /// </summary>
    void SetupCollider()
    {
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Bounds totalBounds = new Bounds();
            bool hasBounds = false;
            
            foreach (Renderer r in renderers)
            {
                if (r != null)
                {
                    if (!hasBounds)
                    {
                        totalBounds = r.bounds;
                        hasBounds = true;
                    }
                    else
                    {
                        totalBounds.Encapsulate(r.bounds);
                    }
                }
            }
            
            if (hasBounds)
            {
                BoxCollider box = gameObject.AddComponent<BoxCollider>();
                Vector3 center = transform.InverseTransformPoint(totalBounds.center);
                Vector3 size = totalBounds.size;
                
                size.x /= transform.lossyScale.x;
                size.y /= transform.lossyScale.y;
                size.z /= transform.lossyScale.z;
                
                box.center = center;
                box.size = size * 1.1f;
            }
        }
    }
    
    /// <summary>
    /// Cập nhật animations
    /// </summary>
    void UpdateAnimations()
    {
        if (!isInitialized) return;
        
        // Animate emission color
        currentEmissionColor = Color.Lerp(currentEmissionColor, targetEmissionColor, fadeSpeed * Time.deltaTime);
        ApplyEmissionEffect();
        
        // Animate scale
        if (useScaleAnimation)
        {
            transform.localScale = Vector3.Lerp(transform.localScale, targetScale, fadeSpeed * Time.deltaTime);
        }
    }
    
    /// <summary>
    /// Áp dụng hiệu ứng emission mà không làm mất material gốc
    /// </summary>
    void ApplyEmissionEffect()
    {
        foreach (Renderer renderer in renderers)
        {
            if (renderer != null && renderer.material != null)
            {
                Material mat = renderer.material;
                
                if (mat.HasProperty("_EmissionColor"))
                {
                    // Tính emission color hiện tại
                    Color finalEmission = currentEmissionColor;
                    
                    // Nếu đang ở trạng thái normal và muốn bảo toàn emission gốc
                    if (currentState == OutlineState.Normal && preserveOriginalEmission)
                    {
                        if (originalEmissionColors.ContainsKey(renderer))
                        {
                            finalEmission = originalEmissionColors[renderer];
                        }
                    }
                    
                    // Áp dụng emission
                    mat.SetColor("_EmissionColor", finalEmission);
                    
                    // Bật/tắt emission keyword
                    if (finalEmission != Color.black && finalEmission.a > 0.01f)
                    {
                        mat.EnableKeyword("_EMISSION");
                    }
                    else if (currentState == OutlineState.Normal && originalEmissionEnabled.ContainsKey(renderer))
                    {
                        // Khôi phục trạng thái emission gốc
                        if (originalEmissionEnabled[renderer])
                        {
                            mat.EnableKeyword("_EMISSION");
                        }
                        else
                        {
                            mat.DisableKeyword("_EMISSION");
                        }
                    }
                }
            }
        }
    }
    
    /// <summary>
    /// Thiết lập trạng thái outline
    /// </summary>
    public void SetOutlineState(OutlineState newState)
    {
        currentState = newState;
        
        switch (newState)
        {
            case OutlineState.Normal:
                targetEmissionColor = normalEmissionColor;
                targetScale = originalScale;
                break;
                
            case OutlineState.Hover:
                targetEmissionColor = hoverEmissionColor * emissionIntensity;
                targetScale = useScaleAnimation ? Vector3.Scale(originalScale, hoverScale) : originalScale;
                break;
        }
    }
    
    /// <summary>
    /// Mouse events
    /// </summary>
    void OnMouseEnter()
    {
        SetOutlineState(OutlineState.Hover);
        Debug.Log($"Mouse enter: {gameObject.name}");
        
        // Hiển thị hover light
        HandleHoverLightEnter();
    }
    
    void OnMouseExit()
    {
        SetOutlineState(OutlineState.Normal);
        Debug.Log($"Mouse exit: {gameObject.name}");
        
        // Ẩn hover light
        HandleHoverLightExit();
    }
    
    void OnMouseDown()
    {
        Debug.Log($"Clicked: {gameObject.name}");
        
        // Thông báo cho manager (không thay đổi visual)
        EmissionOutlineManager manager = FindFirstObjectByType<EmissionOutlineManager>();
        if (manager != null)
        {
            manager.SelectCharacter(this);
        }
    }
    
    /// <summary>
    /// Public methods
    /// </summary>
    public void SetHoverColor(Color color)
    {
        hoverEmissionColor = color;
    }
    
    public void SetEmissionIntensity(float intensity)
    {
        emissionIntensity = intensity;
    }
    
    public OutlineState GetCurrentState()
    {
        return currentState;
    }
    
    /// <summary>
    /// Khôi phục hoàn toàn materials gốc
    /// </summary>
    public void RestoreOriginalMaterials()
    {
        foreach (Renderer renderer in renderers)
        {
            if (renderer != null && renderer.material != null)
            {
                Material mat = renderer.material;
                
                // Khôi phục emission color gốc
                if (originalEmissionColors.ContainsKey(renderer) && mat.HasProperty("_EmissionColor"))
                {
                    mat.SetColor("_EmissionColor", originalEmissionColors[renderer]);
                }
                
                // Khôi phục emission enabled state
                if (originalEmissionEnabled.ContainsKey(renderer))
                {
                    if (originalEmissionEnabled[renderer])
                    {
                        mat.EnableKeyword("_EMISSION");
                    }
                    else
                    {
                        mat.DisableKeyword("_EMISSION");
                    }
                }
            }
        }
        
        // Reset scale
        transform.localScale = originalScale;
        
        Debug.Log($"Đã khôi phục hoàn toàn materials gốc cho {gameObject.name}");
    }
    
    /// <summary>
    /// Test methods
    /// </summary>
    [ContextMenu("Test Hover Effect")]
    public void TestHover()
    {
        SetOutlineState(OutlineState.Hover);
        Invoke(nameof(TestNormal), 2f);
    }
    
    [ContextMenu("Test Normal")]
    public void TestNormal()
    {
        SetOutlineState(OutlineState.Normal);
    }
    
    [ContextMenu("Restore Original Materials")]
    public void TestRestore()
    {
        RestoreOriginalMaterials();
    }
    
    /// <summary>
    /// Xử lý hover light khi mouse enter
    /// </summary>
    private void HandleHoverLightEnter()
    {
        EventScene_Choosen eventScene = FindFirstObjectByType<EventScene_Choosen>();
        if (eventScene != null)
        {
            string characterType = GetCharacterTypeFromName();
            
            if (characterType == "Girl")
            {
                eventScene.ShowGirlHoverLight();
            }
            else if (characterType == "Boy")
            {
                eventScene.ShowBoyHoverLight();
            }
        }
    }
    
    /// <summary>
    /// Xử lý hover light khi mouse exit
    /// </summary>
    private void HandleHoverLightExit()
    {
        EventScene_Choosen eventScene = FindFirstObjectByType<EventScene_Choosen>();
        if (eventScene != null)
        {
            eventScene.HideHoverLights();
        }
    }
    
    /// <summary>
    /// Lấy loại character từ tên GameObject
    /// </summary>
    private string GetCharacterTypeFromName()
    {
        string objName = gameObject.name.ToLower();
        
        if (objName.Contains("girl") || objName.Contains("female"))
        {
            return "Girl";
        }
        else if (objName.Contains("boy") || objName.Contains("male"))
        {
            return "Boy";
        }
        
        return "";
    }
    
    void OnDestroy()
    {
        // Đảm bảo khôi phục materials gốc khi destroy
        RestoreOriginalMaterials();
    }
}