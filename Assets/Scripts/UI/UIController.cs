using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Controller để quản lý UI và inventory display
/// Sử dụng để bind với buttons và keyboard inputs
/// </summary>
public class UIController : MonoBehaviour
{
    [Header("UI References")]
    public Button showInventoryButton;
    public Button hideInventoryButton;
    public Button toggleInventoryButton;
    
    [Header("Inventory Reference")]
    public SimpleInventory inventoryPanel; // Direct reference tới inventory
    
    [Header("Keyboard Shortcuts")]
    public KeyCode inventoryToggleKey = KeyCode.I;
    public KeyCode inventoryHideKey = KeyCode.Escape;
    
    void Start()
    {
        SetupButtons();
    }
    
    void Update()
    {
        HandleKeyboardInput();
    }
    
    void SetupButtons()
    {
        // Setup button events
        if (showInventoryButton != null)
        {
            showInventoryButton.onClick.AddListener(ShowInventory);
        }
        
        if (hideInventoryButton != null)
        {
            hideInventoryButton.onClick.AddListener(HideInventory);
        }
        
        if (toggleInventoryButton != null)
        {
            toggleInventoryButton.onClick.AddListener(ToggleInventory);
        }
    }
    
    void HandleKeyboardInput()
    {
        // Toggle inventory với phím I
        if (Input.GetKeyDown(inventoryToggleKey))
        {
            ToggleInventory();
        }
        
        // Đóng inventory với ESC
        if (Input.GetKeyDown(inventoryHideKey))
        {
            if (IsInventoryVisible())
            {
                HideInventory();
            }
        }
    }
    
    // Method để hiển thị inventory
    public void ShowInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.gameObject.SetActive(true);
            Debug.Log("Inventory shown");
        }
    }
    
    // Method để ẩn inventory
    public void HideInventory()
    {
        if (inventoryPanel != null)
        {
            inventoryPanel.gameObject.SetActive(false);
            Debug.Log("Inventory hidden");
        }
    }
    
    // Method để toggle inventory
    public void ToggleInventory()
    {
        if (inventoryPanel != null)
        {
            bool isActive = inventoryPanel.gameObject.activeSelf;
            inventoryPanel.gameObject.SetActive(!isActive);
            Debug.Log($"Inventory toggled: {!isActive}");
        }
    }
    
    // Method để kiểm tra inventory có hiển thị không
    private bool IsInventoryVisible()
    {
        return inventoryPanel != null && inventoryPanel.gameObject.activeSelf;
    }
}