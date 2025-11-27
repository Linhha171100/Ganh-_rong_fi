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
            uiManager.ShowInventoryCart();
        }
        else
        {
            uiManager.HideInventoryCart();
        }
    }
}

