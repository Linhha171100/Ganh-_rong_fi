
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;
using System;
public class UIManager : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    [Header("Panels")]
    public GameObject panelGanhRong;
    public GameObject panelMission;

    public GameObject panelTableLeft;

    public GameObject panelQuick;

    public GameObject panelInventory;

    public GameObject panelInventoryCart;

    public GameObject panelInventoryCraft;

    public GameObject panelCharacter;

    public GameObject panelTutorial;

    public GameObject panelShopMoney;

    public GameObject panelShopCart;

    public GameObject panelShopInventory;

    public GameObject panelInventoryCharacterItems;

    public GameObject panelInventoryCharactermaterial;


    
    [Header("Inventory Sync")]
    public InventoryMaterialSync materialSyncManager; // Reference tới sync manager
    
    [Header("Cart Preview Spawner")]
    public CartPlacedPreviewSpawner cartPreviewSpawner; // Reference tới spawner để hiển thị model 3D gánh rong

    [Header("Buttons")]

    [Header("Button Scene Main Menu")]
    public Button btnGanhRong;
    public Button btnMission;

    public Button btnShowBar;

    public Button btnHidenBar;

    public Button BtnPanelQuick;

    public Button BtnShowInventory;

    public Button BtnCloseInventory;

    public Button BtnShowInventoryCart;

    public Button BtnCloseInventoryCart;

    public Button BtnShowInventoryCraft;

    public Button BtnCloseInventoryCraft;

    public Button BtnShowTutorial;

    public Button BtnCloseTutorial;

    public Button BtnShowShopMoney;

    public Button BtnCloseShopMoney;

    public Button BtnShowShopCart;

    public Button BtnCloseShopCart;

    public Button BtnShowShopInventory;

    public Button BtnCloseShopInventory;

    [Header("Buttons change Inventory Character")]

    public Button BtnShowInventoryCharacterItems;

    public Button BtnShowInventoryCharactermaterial;


    [Header("Buttons Scene Inventory")]

    public Button BtnAddBeauty;

    public Button BtnAddIntelligence;

    public Button BtnAddStrength;

    void Start()
    {
        // Gán sự kiện click
        btnGanhRong.onClick.AddListener(ShowGanhRong);
        btnMission.onClick.AddListener(ShowMission);

        btnShowBar.onClick.AddListener(ShowBar);
        btnHidenBar.onClick.AddListener(HidenBar);

        BtnPanelQuick.onClick.AddListener(ShowPanelQuick);
        BtnShowInventory.onClick.AddListener(ShowInventoryScene);

        BtnCloseInventory.onClick.AddListener(HideInventoryPanel);

        BtnShowInventoryCart.onClick.AddListener(ShowInventoryCart);
        BtnCloseInventoryCart.onClick.AddListener(HideInventoryCart);

        BtnShowInventoryCraft.onClick.AddListener(ShowInventoryCraft);
        BtnCloseInventoryCraft.onClick.AddListener(HideInventoryCraft);

        BtnShowTutorial.onClick.AddListener(() => panelTutorial.SetActive(true));
        BtnCloseTutorial.onClick.AddListener(() => panelTutorial.SetActive(false));

        BtnShowShopMoney.onClick.AddListener(() => panelShopMoney.SetActive(true));
        BtnCloseShopMoney.onClick.AddListener(() => panelShopMoney.SetActive(false));

        BtnShowShopCart.onClick.AddListener(() => panelShopCart.SetActive(true));
        BtnCloseShopCart.onClick.AddListener(() => panelShopCart.SetActive(false));

        BtnShowShopInventory.onClick.AddListener(() => panelShopInventory.SetActive(true));
        BtnCloseShopInventory.onClick.AddListener(() => panelShopInventory.SetActive(false));

        BtnShowInventoryCharacterItems.onClick.AddListener(showInventoryCharacterItems);
        BtnShowInventoryCharactermaterial.onClick.AddListener(showInventoryCharactermaterial);


        // Gán sự kiện cho buttons tăng chỉ số
        BtnAddBeauty.onClick.AddListener(AddBeauty);
        BtnAddIntelligence.onClick.AddListener(AddIntelligence);
        BtnAddStrength.onClick.AddListener(AddStrength);

        // Mặc định hiển thị Panel GanhRong
        ShowBar();
        ShowGanhRong();
        showInventoryCharacterItems();
        HidePanelQuick();
        HideInventoryPanel();
        HideInventoryCart();
        HideInventoryCraft();
        HidePanelTutorial();
        HidePanelShopMoney();
        HidePanelShopCart();
        HidePanelShopInventory();
        hideInventoryCharactermaterial();

        // Khởi tạo UI character stats
        RefreshCharacterUI();

    }

    private void ShowInventoryCart()
    {
        throw new NotImplementedException();
    }

    void Update()
    {

    }

    void showInventoryCharacterItems()
    {
        panelInventoryCharacterItems.SetActive(true);
        hideInventoryCharactermaterial();
    }

    void showInventoryCharactermaterial()
    {
        panelInventoryCharactermaterial.SetActive(true);
        hideInventoryCharacterItems();
    }

    void hideInventoryCharacterItems()
    {
        panelInventoryCharacterItems.SetActive(false);
    }

    void hideInventoryCharactermaterial()
    {
        panelInventoryCharactermaterial.SetActive(false);
    }

    void ShowGanhRong()
    {
        panelGanhRong.SetActive(true);
        panelMission.SetActive(false);
    }

    void ShowMission()
    {
        panelGanhRong.SetActive(false);
        panelMission.SetActive(true);
    }

    void ShowBar()
    {
        panelTableLeft.SetActive(true);
        btnHidenBar.gameObject.SetActive(true);
        btnShowBar.gameObject.SetActive(false);
    }

    void HidenBar()
    {
        panelTableLeft.SetActive(false);
        btnShowBar.gameObject.SetActive(true);
        btnHidenBar.gameObject.SetActive(false);
    }

    public void ShowPanelQuick()
    {
        panelQuick.SetActive(true);
    }

    public void HidePanelQuick()
    {
        panelQuick.SetActive(false);
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        ShowPanelQuick();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        HidePanelQuick();
    }

    // Hiển thị Inventory Scene hoặc Panel
    public void ShowInventoryScene()
    {
        panelInventory.SetActive(true);
        
        // Sync material inventory khi hiện Panel Inventory
        if (materialSyncManager != null)
        {
            materialSyncManager.ShowInInventoryPanel();
        }
        
        // Refresh character UI khi mở inventory
        RefreshCharacterUI();
    }

    public void HideInventoryPanel()
    {
        panelInventory.SetActive(false);
        
        // Sync lại khi ẩn Panel Inventory
        if (materialSyncManager != null)
        {
            materialSyncManager.ForceSyncMaterial();
        }
    }
    public void HideInventoryCraft()
    {
        panelInventoryCraft.SetActive(false);
        panelCharacter.SetActive(true);
    }

    public void ShowInventoryCraft()
    {
        panelInventoryCraft.SetActive(true);
        panelCharacter.SetActive(false);
        
        // Refresh character UI khi mở craft panel
        RefreshCharacterUI();
    }

    public void HideInventoryCart()
    {
        panelInventoryCart.SetActive(false);
        
        // Clear preview model 3D khi đóng panel
        if (cartPreviewSpawner != null)
        {
            cartPreviewSpawner.ClearPreview();
        }
        
        // Sync lại khi ẩn Panel Kho Hàng
        if (materialSyncManager != null)
        {
            materialSyncManager.ForceSyncMaterial();
        }
    }

    /// <summary>
    /// Hiển thị panel inventory cart với model 3D của gánh rong đang tương tác
    /// </summary>
    /// <param name="cartItem">CartItems của gánh rong đang tương tác (null nếu không có)</param>
    public void ShowInventoryCart(CartItems cartItem = null)
    {
        panelInventoryCart.SetActive(true);
        
        // Spawn model 3D của gánh rong đang tương tác
        if (cartPreviewSpawner != null && cartItem != null)
        {
            cartPreviewSpawner.SpawnPreview(cartItem);
            Debug.Log($"[UIManager] Đã spawn preview cho gánh rong: {cartItem.displayName}");
        }
        else if (cartItem == null)
        {
            Debug.LogWarning("[UIManager] ShowInventoryCart được gọi nhưng không có CartItems - không thể spawn preview");
        }
        
        // Tự động sync material inventory khi mở Panel Kho Hàng
        if (materialSyncManager != null)
        {
            materialSyncManager.ShowInKhoHangPanel();
        }
    }
    
    private void ShowPanelTutorial()
    {
        panelTutorial.SetActive(true);
    }

    private void HidePanelTutorial()
    {
        panelTutorial.SetActive(false);
    }

    private void HidePanelShopMoney()
    {
        panelShopMoney.SetActive(false);
    }

    private void ShowPanelShopMoney()
    {
        panelShopMoney.SetActive(true);
    }

    private void HidePanelShopCart()
    {
        panelShopCart.SetActive(false);
    }

    private void ShowPanelShopCart()
    {
        panelShopCart.SetActive(true);
    }

    private void HidePanelShopInventory()
    {
        panelShopInventory.SetActive(false);
    }
    private void ShowPanelShopInventory()
    {
        panelShopInventory.SetActive(true);
    }
    
    #region Character Stats Methods
    /// <summary>
    /// Tăng chỉ số Beauty
    /// </summary>
    public void AddBeauty()
    {
        if (CharacterManager.Instance == null)
        {
            Debug.LogError("[UIManager] CharacterManager.Instance không tồn tại!");
            return;
        }

        // Kiểm tra có đủ Points không
        if (CharacterManager.Instance.Points >= 1f)
        {
            // Tăng Beauty và trừ Points
            CharacterManager.Instance.Beauty += 1f;
            CharacterManager.Instance.Points -= 1f;

            Debug.Log($"[UIManager] ✓ Tăng Beauty! Beauty: {CharacterManager.Instance.Beauty}, Points còn lại: {CharacterManager.Instance.Points}");

            // Cập nhật UI
            UpdateStatsUI();
        }
        else
        {
            Debug.LogWarning("[UIManager] ⚠️ Không đủ Points để tăng Beauty!");
        }
    }
    
    /// <summary>
    /// Tăng chỉ số Intelligence
    /// </summary>
    public void AddIntelligence()
    {
        if (CharacterManager.Instance == null)
        {
            Debug.LogError("[UIManager] CharacterManager.Instance không tồn tại!");
            return;
        }
        
        // Kiểm tra có đủ Points không
        if (CharacterManager.Instance.Points >= 1f)
        {
            // Tăng Intelligence và trừ Points
            CharacterManager.Instance.Intelligence += 1f;
            CharacterManager.Instance.Points -= 1f;
            
            Debug.Log($"[UIManager] ✓ Tăng Intelligence! Intelligence: {CharacterManager.Instance.Intelligence}, Points còn lại: {CharacterManager.Instance.Points}");
            
            // Cập nhật UI
            UpdateStatsUI();
        }
        else
        {
            Debug.LogWarning("[UIManager] ⚠️ Không đủ Points để tăng Intelligence!");
        }
    }
    
    /// <summary>
    /// Tăng chỉ số Strength
    /// </summary>
    public void AddStrength()
    {
        if (CharacterManager.Instance == null)
        {
            Debug.LogError("[UIManager] CharacterManager.Instance không tồn tại!");
            return;
        }
        
        // Kiểm tra có đủ Points không
        if (CharacterManager.Instance.Points >= 1f)
        {
            // Tăng Strength và trừ Points
            CharacterManager.Instance.Strength += 1f;
            CharacterManager.Instance.Points -= 1f;
            
            Debug.Log($"[UIManager] ✓ Tăng Strength! Strength: {CharacterManager.Instance.Strength}, Points còn lại: {CharacterManager.Instance.Points}");
            
            // Cập nhật UI
            UpdateStatsUI();
        }
        else
        {
            Debug.LogWarning("[UIManager] ⚠️ Không đủ Points để tăng Strength!");
        }
    }
    
    /// <summary>
    /// Cập nhật UI hiển thị chỉ số - CharactorView.cs sẽ tự động cập nhật UI
    /// </summary>
    public void UpdateStatsUI()
    {
        // CharactorView.cs đã xử lý việc hiển thị UI trong Update()
        // Method này giữ lại để tương thích với code hiện tại
        Debug.Log("[UIManager] ✓ Chỉ số đã được cập nhật - UI sẽ tự động refresh qua CharactorView");
    }
    
    /// <summary>
    /// Gọi method này để cập nhật UI khi mở panel character
    /// CharactorView.cs sẽ tự động handle việc hiển thị
    /// </summary>
    public void RefreshCharacterUI()
    {
        // CharactorView.cs tự động cập nhật UI trong Update()
        // Method này giữ lại để tương thích
        UpdateStatsUI();
    }
    #endregion
    
}
