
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
    
    [Header("Inventory Sync")]
    public InventoryMaterialSync materialSyncManager; // Reference tới sync manager

    [Header("Buttons")]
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



        // Mặc định hiển thị Panel GanhRong
        ShowBar();
        ShowGanhRong();
        HidePanelQuick();
        HideInventoryPanel();
        HideInventoryCart();
        HideInventoryCraft();

    }


    void Update()
    {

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
    }

    public void HideInventoryPanel()
    {
        panelInventory.SetActive(false);
        
        // Sync lại khi ẩn Panel Inventory
        if (materialSyncManager != null)
        {
            materialSyncManager.ForceSyncNow();
        }
    }
    private void HideInventoryCraft()
    {
        panelInventoryCraft.SetActive(false);
        panelCharacter.SetActive(true);
    }

    private void ShowInventoryCraft()
    {
        panelInventoryCraft.SetActive(true);
        panelCharacter.SetActive(false);
    }

    private void HideInventoryCart()
    {
        panelInventoryCart.SetActive(false);
        
        // Sync lại khi ẩn Panel Kho Hàng
        if (materialSyncManager != null)
        {
            materialSyncManager.ForceSyncNow();
        }
    }

    private void ShowInventoryCart()
    {
        panelInventoryCart.SetActive(true);
        
        // Tự động sync material inventory khi mở Panel Kho Hàng
        if (materialSyncManager != null)
        {
            materialSyncManager.ShowInKhoHangPanel();
        }
    }
    
}
