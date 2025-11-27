using UnityEngine;

/// <summary>
/// Điều khiển NPC bán hàng (Gánh ròng).
/// Khi người chơi tiến vào vùng trigger của NPC mang tag "NPC_BANHANG_GANHRONG"
/// sẽ tự động mở panel shop kho xe. Khi rời khỏi, panel sẽ đóng (tùy chọn).
/// </summary>
public class NPC_BANHANG_GANHRONG_CONTROLLER : MonoBehaviour
{
    [Header("Detection")]
    [Tooltip("Tag của Player")]
    [SerializeField] private string playerTag = "Player";
    [Tooltip("Tag bắt buộc của NPC bán hàng")]
    [SerializeField] private string npcTag = "NPC_BANHANG_GANHRONG";
    [Tooltip("Phím tương tác để mở shop khi ở gần NPC")]
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [Tooltip("Tự động đóng panel khi player rời khỏi vùng NPC")]
    [SerializeField] private bool autoCloseWhenExit = true;

    [Header("UI")]
    [Tooltip("UIManager dùng để truy cập các panel shop")]
    [SerializeField] private UIManager uiManager;
    [Tooltip("Mở kèm panel Shop Cart (Kho Xe)")]
    [SerializeField] private bool showShopCartPanel = true;
    [Tooltip("Mở kèm panel Shop Inventory")]
    [SerializeField] private bool showShopInventoryPanel = false;
    [Tooltip("CameraController để khóa/mở khóa camera khi mở panel")]
    [SerializeField] private CameraController cameraController;
    [Tooltip("Hiển thị cursor khi panel mở")]
    [SerializeField] private bool showCursorWhenPanelOpen = true;
    [Tooltip("Ẩn cursor và khóa lại camera khi panel đóng")]
    [SerializeField] private bool restoreCameraWhenClose = true;

    private bool isPlayerInside;
    private bool isPanelOpen;

    private void Reset()
    {
        // Đảm bảo Collider được set thành Trigger
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            col.isTrigger = true;
        }

        gameObject.tag = npcTag;
    }

    private void Start()
    {
        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
            if (uiManager == null)
            {
                Debug.LogError("[NPC_BANHANG_GANHRONG_CONTROLLER] Không tìm thấy UIManager trong scene!");
            }
        }

        if (gameObject.CompareTag(npcTag) == false)
        {
            Debug.LogWarning($"[NPC_BANHANG_GANHRONG_CONTROLLER] NPC chưa gán tag '{npcTag}'. Tự động gán.");
            gameObject.tag = npcTag;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        isPlayerInside = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(playerTag))
            return;

        isPlayerInside = false;
        if (autoCloseWhenExit)
        {
            ShowShopPanels(false);
        }
        isPanelOpen = false;
    }

    private void Update()
    {
        if (!isPlayerInside || uiManager == null)
            return;

        if (Input.GetKeyDown(interactKey))
        {
            bool targetState = !isPanelOpen;
            ShowShopPanels(targetState);
            isPanelOpen = targetState;
        }
    }

    /// <summary>
    /// Bật/tắt các panel shop liên quan.
    /// </summary>
    /// <param name="show">true = mở, false = đóng</param>
    private void ShowShopPanels(bool show)
    {
        if (uiManager == null)
        {
            Debug.LogWarning("[NPC_BANHANG_GANHRONG_CONTROLLER] Không có UIManager tham chiếu.");
            return;
        }

        if (showShopCartPanel && uiManager.panelShopCart != null)
        {
            uiManager.panelShopCart.SetActive(show);
        }

        if (showShopInventoryPanel && uiManager.panelShopInventory != null)
        {
            uiManager.panelShopInventory.SetActive(show);
        }

        HandleCameraAndCursor(show);
    }

    private void HandleCameraAndCursor(bool show)
    {
        if (cameraController == null && showCursorWhenPanelOpen)
        {
            cameraController = FindObjectOfType<CameraController>();
        }

        if (show)
        {
            if (cameraController != null)
            {
                cameraController.LockCamera();
            }

            if (showCursorWhenPanelOpen)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }
        }
        else
        {
            if (cameraController != null && restoreCameraWhenClose)
            {
                cameraController.UnlockCamera();
            }

            if (restoreCameraWhenClose)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
}

