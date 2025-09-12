using UnityEngine;
using UnityEngine.UI;
using Game.Inventory;

public class SimpleInventoryDemo : MonoBehaviour
{
    [Header("Test Buttons")]
    public Button addAccessoryButton;
    public Button addMaterialButton;
    public Button clearAllButton;
    public Button refreshButton;
    
    [Header("Test Items")]
    public string testAccessoryId = "hat_001";
    public string testMaterialId = "sugarcane_001";
    
    void Start()
    {
        SetupButtons();
    }
    
    void SetupButtons()
    {
        if (addAccessoryButton != null)
            addAccessoryButton.onClick.AddListener(() => AddTestAccessory());
            
        if (addMaterialButton != null)
            addMaterialButton.onClick.AddListener(() => AddTestMaterial());
            
        if (clearAllButton != null)
            clearAllButton.onClick.AddListener(() => ClearAllItems());
            
        if (refreshButton != null)
            refreshButton.onClick.AddListener(() => RefreshInventory());
    }
    
    public void AddTestAccessory()
    {
        if (SimpleInventory.Instance != null)
        {
            SimpleInventory.Instance.AddItem(testAccessoryId, 1);
        }
    }
    
    public void AddTestMaterial()
    {
        if (SimpleInventory.Instance != null)
        {
            SimpleInventory.Instance.AddItem(testMaterialId, 5);
        }
    }
    
    public void ClearAllItems()
    {
        if (SimpleInventory.Instance != null)
        {
            SimpleInventory.Instance.ClearAllUserData();
        }
    }
    
    public void RefreshInventory()
    {
        if (SimpleInventory.Instance != null)
        {
            SimpleInventory.Instance.RefreshInventory();
        }
    }
}
