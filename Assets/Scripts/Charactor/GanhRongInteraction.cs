using UnityEngine;

/// <summary>
/// Cho phép người chơi tương tác với các gánh rong trong scene.
/// Khi đứng trong vùng trigger của object tag "GANH_RONG" và nhấn phím E,
/// panel gánh rong trong UIManager sẽ được bật/tắt.
/// </summary>
public class GanhRongInteraction : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private string ganhRongTag = "GANH_RONG";
    [SerializeField] private KeyCode interactKey = KeyCode.E;
    [SerializeField] private bool autoCloseWhenExit = true;

    [Header("UI References")]
    [SerializeField] private UIManager uiManager;

    private Collider currentGanhRong;
    private bool panelOpen;

    private void Start()
    {
        if (uiManager == null)
        {
            uiManager = FindObjectOfType<UIManager>();
            if (uiManager == null)
            {
                Debug.LogError("[GanhRongInteraction] Không tìm thấy UIManager trong scene!");
            }
        }
    }

    private void Update()
    {
        if (currentGanhRong == null || uiManager == null)
            return;

        if (Input.GetKeyDown(interactKey))
        {
            panelOpen = !panelOpen;
            SetGanhRongPanel(panelOpen);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(ganhRongTag))
            return;

        currentGanhRong = other;
    }

    private void OnTriggerExit(Collider other)
    {
        if (currentGanhRong == null || other != currentGanhRong)
            return;

        currentGanhRong = null;
        if (autoCloseWhenExit)
        {
            panelOpen = false;
            SetGanhRongPanel(false);
        }
    }

    private void SetGanhRongPanel(bool show)
    {
        if (uiManager == null)
            return;

        if (show)
        {
            // Lấy CartItems từ gánh rong đang tương tác
            CartItems cartItem = GetCartItemFromGanhRong(currentGanhRong);
            uiManager.ShowInventoryCart(cartItem);
        }
        else
        {
            uiManager.HideInventoryCart();
        }
    }

    /// <summary>
    /// Lấy CartItems từ GameObject gánh rong đang tương tác
    /// </summary>
    private CartItems GetCartItemFromGanhRong(Collider ganhRongCollider)
    {
        if (ganhRongCollider == null)
            return null;

        // Tìm CartPlacedContext trên GameObject của collider
        CartPlacedContext context = ganhRongCollider.GetComponent<CartPlacedContext>();
        if (context != null && context.cartItem != null)
        {
            Debug.Log($"[GanhRongInteraction] Tìm thấy CartItems: {context.cartItem.displayName}");
            return context.cartItem;
        }

        // Nếu không tìm thấy trên collider, tìm trên parent hoặc children
        Transform parent = ganhRongCollider.transform.parent;
        if (parent != null)
        {
            context = parent.GetComponent<CartPlacedContext>();
            if (context != null && context.cartItem != null)
            {
                Debug.Log($"[GanhRongInteraction] Tìm thấy CartItems trên parent: {context.cartItem.displayName}");
                return context.cartItem;
            }
        }

        // Tìm trong children
        context = ganhRongCollider.GetComponentInChildren<CartPlacedContext>();
        if (context != null && context.cartItem != null)
        {
            Debug.Log($"[GanhRongInteraction] Tìm thấy CartItems trong children: {context.cartItem.displayName}");
            return context.cartItem;
        }

        Debug.LogWarning($"[GanhRongInteraction] Không tìm thấy CartItems từ gánh rong: {ganhRongCollider.name}");
        return null;
    }
}

