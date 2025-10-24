using UnityEngine;
using UnityEngine.Events;

public class EmissionOutlineManager : MonoBehaviour
{
    [Header("Character References")]
    [SerializeField] private GameObject playerGirl;
    [SerializeField] private GameObject playerBoy;
    
    [Header("Emission Colors")]
    [SerializeField] private Color girlHoverColor = new Color(1f, 0.4f, 0.7f, 2f); // Pink với intensity
    [SerializeField] private Color boyHoverColor = new Color(0f, 0.5f, 1f, 2f);    // Blue với intensity

    [SerializeField] private float globalEmissionIntensity = 2f;
    
    [Header("Events")]
    public UnityEvent<EmissionOutlineEffect> OnCharacterSelected;
    public UnityEvent<string> OnCharacterTypeSelected;
    
    private EmissionOutlineEffect currentSelected;
    private EmissionOutlineEffect[] allOutlineEffects;
    
    void Start()
    {
        InitializeManager();
    }
    
    /// <summary>
    /// Khởi tạo manager
    /// </summary>
    void InitializeManager()
    {
        // Tự động tìm character objects nếu chưa gán
        if (playerGirl == null)
        {
            playerGirl = GameObject.Find("Obj_PlayerGirl");
        }
        
        if (playerBoy == null)
        {
            playerBoy = GameObject.Find("Obj_PlayBoy");
        }
        
        // Setup emission outline effects
        SetupEmissionEffects();
        
        Debug.Log("EmissionOutlineManager initialized - Bảo toàn materials gốc");
    }
    
    /// <summary>
    /// Thiết lập emission outline effects
    /// </summary>
    void SetupEmissionEffects()
    {
        // Setup cho Player Girl
        if (playerGirl != null)
        {
            EmissionOutlineEffect girlOutline = playerGirl.GetComponent<EmissionOutlineEffect>();
            if (girlOutline == null)
            {
                girlOutline = playerGirl.AddComponent<EmissionOutlineEffect>();
            }
            girlOutline.SetHoverColor(girlHoverColor);
   
            girlOutline.SetEmissionIntensity(globalEmissionIntensity);
            
            Debug.Log("Setup EmissionOutlineEffect cho Player Girl - Material gốc được bảo toàn");
        }
        
        // Setup cho Player Boy
        if (playerBoy != null)
        {
            EmissionOutlineEffect boyOutline = playerBoy.GetComponent<EmissionOutlineEffect>();
            if (boyOutline == null)
            {
                boyOutline = playerBoy.AddComponent<EmissionOutlineEffect>();
            }
            boyOutline.SetHoverColor(boyHoverColor);
    
            boyOutline.SetEmissionIntensity(globalEmissionIntensity);
            
            Debug.Log("Setup EmissionOutlineEffect cho Player Boy - Material gốc được bảo toàn");
        }
        
        // Lấy tất cả outline effects
        allOutlineEffects = FindObjectsByType<EmissionOutlineEffect>(FindObjectsSortMode.None);
        
        Debug.Log($"Setup emission outline effects cho {allOutlineEffects.Length} character(s)");
    }
    
    /// <summary>
    /// Chọn character
    /// </summary>
    public void SelectCharacter(EmissionOutlineEffect selectedOutline)
    {
        // Bỏ chọn character trước đó
        if (currentSelected != null && currentSelected != selectedOutline)
        {
            currentSelected.SetOutlineState(EmissionOutlineEffect.OutlineState.Normal);
        }
        
        // Chọn character mới
        currentSelected = selectedOutline;
        if (currentSelected != null)
        {
            // Không thay đổi visual, chỉ lưu trạng thái selection
            
            // Xác định loại character
            string characterType = GetCharacterType(currentSelected.gameObject);
            
            // Gọi events
            OnCharacterSelected?.Invoke(currentSelected);
            OnCharacterTypeSelected?.Invoke(characterType);
            
            Debug.Log($"Đã chọn character: {currentSelected.gameObject.name} - Loại: {characterType}");
        }
    }
    
    /// <summary>
    /// Lấy loại character
    /// </summary>
    string GetCharacterType(GameObject character)
    {
        if (character == playerGirl)
            return "Girl";
        else if (character == playerBoy)
            return "Boy";
        else
            return "Unknown";
    }
    
    /// <summary>
    /// Chọn character theo loại
    /// </summary>
    public void SelectCharacterByType(string type)
    {
        switch (type.ToLower())
        {
            case "girl":
                if (playerGirl != null)
                {
                    EmissionOutlineEffect girlOutline = playerGirl.GetComponent<EmissionOutlineEffect>();
                    if (girlOutline != null)
                        SelectCharacter(girlOutline);
                }
                break;
                
            case "boy":
                if (playerBoy != null)
                {
                    EmissionOutlineEffect boyOutline = playerBoy.GetComponent<EmissionOutlineEffect>();
                    if (boyOutline != null)
                        SelectCharacter(boyOutline);
                }
                break;
        }
    }
    
    /// <summary>
    /// Lấy character đã chọn
    /// </summary>
    public EmissionOutlineEffect GetSelectedCharacter()
    {
        return currentSelected;
    }
    
    /// <summary>
    /// Lấy loại character đã chọn
    /// </summary>
    public string GetSelectedCharacterType()
    {
        if (currentSelected != null)
        {
            return GetCharacterType(currentSelected.gameObject);
        }
        return "";
    }
    
    /// <summary>
    /// Bỏ chọn tất cả
    /// </summary>
    public void DeselectAll()
    {
        currentSelected = null;
        Debug.Log("Đã bỏ chọn tất cả character");
    }
    
    /// <summary>
    /// Khôi phục tất cả materials gốc
    /// </summary>
    public void RestoreAllOriginalMaterials()
    {
        if (allOutlineEffects != null)
        {
            foreach (EmissionOutlineEffect effect in allOutlineEffects)
            {
                if (effect != null)
                {
                    effect.RestoreOriginalMaterials();
                }
            }
        }
        
        currentSelected = null;
        Debug.Log("Đã khôi phục tất cả materials gốc");
    }
    
    /// <summary>
    /// Thiết lập màu emission
    /// </summary>
    public void SetEmissionColors(Color girlColor, Color boyColor, Color selectedColor)
    {
        girlHoverColor = girlColor;
        boyHoverColor = boyColor;
      
        
        // Cập nhật cho các character
        if (playerGirl != null)
        {
            EmissionOutlineEffect girlOutline = playerGirl.GetComponent<EmissionOutlineEffect>();
            if (girlOutline != null)
            {
                girlOutline.SetHoverColor(girlHoverColor);
          
            }
        }
        
        if (playerBoy != null)
        {
            EmissionOutlineEffect boyOutline = playerBoy.GetComponent<EmissionOutlineEffect>();
            if (boyOutline != null)
            {
                boyOutline.SetHoverColor(boyHoverColor);
           
            }
        }
    }
    
    /// <summary>
    /// Thiết lập emission intensity global
    /// </summary>
    public void SetGlobalEmissionIntensity(float intensity)
    {
        globalEmissionIntensity = intensity;
        
        if (allOutlineEffects != null)
        {
            foreach (EmissionOutlineEffect effect in allOutlineEffects)
            {
                if (effect != null)
                {
                    effect.SetEmissionIntensity(intensity);
                }
            }
        }
    }
    
    /// <summary>
    /// Bật/tắt outline cho tất cả characters
    /// </summary>
    public void SetOutlineEnabled(bool enabled)
    {
        if (allOutlineEffects != null)
        {
            foreach (EmissionOutlineEffect outline in allOutlineEffects)
            {
                if (outline != null)
                {
                    outline.enabled = enabled;
                    if (!enabled)
                    {
                        outline.RestoreOriginalMaterials();
                    }
                }
            }
        }
        
        if (!enabled)
        {
            currentSelected = null;
        }
    }
    
    /// <summary>
    /// Disable mouse input trong EmissionOutlineEffect để tránh conflict với EventScene_Choosen
    /// </summary>
    public void DisableMouseInputOnEffects()
    {
        if (allOutlineEffects != null)
        {
            foreach (EmissionOutlineEffect outline in allOutlineEffects)
            {
                if (outline != null)
                {
                    // Disable mouse events bằng cách disable collider tạm thời
                    Collider col = outline.GetComponent<Collider>();
                    if (col != null)
                    {
                        col.enabled = false;
                    }
                }
            }
        }
        
        Debug.Log("🔒 Disabled mouse input on EmissionOutlineEffects - EventScene_Choosen will handle mouse input");
    }
    
    /// <summary>
    /// Enable lại mouse input
    /// </summary>
    public void EnableMouseInputOnEffects()
    {
        if (allOutlineEffects != null)
        {
            foreach (EmissionOutlineEffect outline in allOutlineEffects)
            {
                if (outline != null)
                {
                    Collider col = outline.GetComponent<Collider>();
                    if (col != null)
                    {
                        col.enabled = true;
                    }
                }
            }
        }
        
        Debug.Log("🔓 Enabled mouse input on EmissionOutlineEffects");
    }
    
    /// <summary>
    /// Test methods
    /// </summary>
    [ContextMenu("Test Girl Selection")]
    public void TestGirlSelection()
    {
        SelectCharacterByType("Girl");
    }
    
    [ContextMenu("Test Boy Selection")]
    public void TestBoySelection()
    {
        SelectCharacterByType("Boy");
    }
    
    [ContextMenu("Test Deselect All")]
    public void TestDeselectAll()
    {
        DeselectAll();
    }
    
    [ContextMenu("Restore All Materials")]
    public void TestRestoreAll()
    {
        RestoreAllOriginalMaterials();
    }
    
    void OnDestroy()
    {
        // Đảm bảo khôi phục materials khi manager bị destroy
        RestoreAllOriginalMaterials();
    }
}