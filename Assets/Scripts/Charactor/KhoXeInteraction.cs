using UnityEngine;

namespace stater.ThirdPersonCharacter
{
    /// <summary>
    /// Script xử lý tương tác với kho xe
    /// Khi nhân vật gần prop có tag "kho_xe" và nhấn E, sẽ hiển thị panel kho xe
    /// </summary>
    public class KhoXeInteraction : MonoBehaviour
    {
        [Header("UI References")]
        [Tooltip("Reference đến UIManager để hiển thị panel kho xe")]
        [SerializeField] private UIManager uiManager;
        
        [Header("Interaction Settings")]
        [Tooltip("Phím để tương tác với kho xe")]
        [SerializeField] private KeyCode interactionKey = KeyCode.E;
        
        [Tooltip("UI hiển thị prompt 'Press E to interact'")]
        [SerializeField] private GameObject interactionPrompt;
        
        [Tooltip("Tag của prop kho xe")]
        [SerializeField] private string khoXeTag = "kho_xe";
        
        [Header("Debug")]
        [Tooltip("Bật debug logs")]
        [SerializeField] private bool enableDebug = true;
        
        // Trạng thái tương tác
        private bool isNearKhoXe = false;
        private string currentKhoXeTag = null;
        private bool isPanelOpen = false;
        
        void Start()
        {
            // Tự động tìm UIManager nếu chưa được gán
            if (uiManager == null)
            {
                uiManager = FindObjectOfType<UIManager>();
                if (uiManager == null)
                {
                    Debug.LogError("[KhoXeInteraction] ⚠️ Không tìm thấy UIManager! Hãy gán UIManager trong Inspector.");
                }
                else
                {
                    if (enableDebug)
                        Debug.Log("[KhoXeInteraction] ✓ Đã tự động tìm thấy UIManager.");
                }
            }
            
            // Ẩn prompt mặc định
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }
        
        void Update()
        {
            // Kiểm tra input tương tác
            if (isNearKhoXe && Input.GetKeyDown(interactionKey))
            {
                if (enableDebug)
                    Debug.Log($"[KhoXeInteraction] ✓ Nhấn {interactionKey} - Tương tác với kho xe: {currentKhoXeTag}");
                
                ToggleKhoXePanel();
            }
            
            // Đóng panel bằng ESC khi đang mở
            if (isPanelOpen && Input.GetKeyDown(KeyCode.Escape))
            {
                CloseKhoXePanel();
            }
        }
        
        /// <summary>
        /// Bật/tắt panel kho xe
        /// </summary>
        public void ToggleKhoXePanel()
        {
            if (uiManager == null)
            {
                Debug.LogError("[KhoXeInteraction] ⚠️ UIManager chưa được gán!");
                return;
            }
            
            if (isPanelOpen)
            {
                CloseKhoXePanel();
            }
            else
            {
                OpenKhoXePanel();
            }
        }
        
        /// <summary>
        /// Mở panel kho xe
        /// </summary>
        public void OpenKhoXePanel()
        {
            if (uiManager == null)
            {
                Debug.LogError("[KhoXeInteraction] ⚠️ UIManager chưa được gán!");
                return;
            }
            
            // Gọi method ShowInventoryCarft từ UIManager
            uiManager.ShowInventoryCraft();
            isPanelOpen = true;
            
            // Ẩn prompt khi mở panel
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
            
            if (enableDebug)
                Debug.Log("[KhoXeInteraction] ✓ Đã mở panel kho xe");
        }
        
        /// <summary>
        /// Đóng panel kho xe
        /// </summary>
        public void CloseKhoXePanel()
        {
            if (uiManager == null)
            {
                Debug.LogError("[KhoXeInteraction] ⚠️ UIManager chưa được gán!");
                return;
            }
            
            uiManager.HideInventoryCraft();
            isPanelOpen = false;
            
            if (enableDebug)
                Debug.Log("[KhoXeInteraction] ✓ Đã đóng panel kho xe");
        }
        
        /// <summary>
        /// Kiểm tra xem có gần kho xe không
        /// </summary>
        private void OnTriggerEnter(Collider other)
        {
            if (enableDebug)
                Debug.Log($"[KhoXeInteraction] Va chạm với: {other.name} (Tag: {other.tag})");
            
            // Kiểm tra tag kho_xe
            if (other.CompareTag(khoXeTag))
            {
                isNearKhoXe = true;
                currentKhoXeTag = other.tag;
                
                if (enableDebug)
                    Debug.Log($"[KhoXeInteraction] ✓ Gần kho xe '{other.tag}' - Nhấn {interactionKey} để tương tác");
                
                // Hiển thị prompt
                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(true);
                }
            }
        }
        
        /// <summary>
        /// Kiểm tra khi rời khỏi kho xe
        /// </summary>
        private void OnTriggerExit(Collider other)
        {
            if (enableDebug)
                Debug.Log($"[KhoXeInteraction] Rời khỏi: {other.name} (Tag: {other.tag})");
            
            // Kiểm tra rời kho xe
            if (other.CompareTag(khoXeTag) && currentKhoXeTag == other.tag)
            {
                isNearKhoXe = false;
                currentKhoXeTag = null;
                
                if (enableDebug)
                    Debug.Log($"[KhoXeInteraction] ✓ Rời khỏi kho xe '{other.tag}'");
                
                // Ẩn prompt
                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(false);
                }
                
                // Tự động đóng panel nếu đang mở
                if (isPanelOpen)
                {
                    CloseKhoXePanel();
                }
            }
        }
        
        /// <summary>
        /// Public method để kiểm tra trạng thái
        /// </summary>
        public bool IsNearKhoXe()
        {
            return isNearKhoXe && !string.IsNullOrEmpty(currentKhoXeTag);
        }
        
        /// <summary>
        /// Public method để lấy tag kho xe hiện tại
        /// </summary>
        public string GetCurrentKhoXeTag()
        {
            return currentKhoXeTag;
        }
        
        /// <summary>
        /// Public method để kiểm tra panel có đang mở không
        /// </summary>
        public bool IsPanelOpen()
        {
            return isPanelOpen;
        }
        
        #region Context Menu Methods (for testing)
        [ContextMenu("Test Open Kho Xe Panel")]
        void TestOpenKhoXePanel()
        {
            Debug.Log("[KhoXeInteraction] Testing open kho xe panel...");
            isNearKhoXe = true;
            currentKhoXeTag = "kho_xe";
            OpenKhoXePanel();
        }
        
        [ContextMenu("Test Close Kho Xe Panel")]
        void TestCloseKhoXePanel()
        {
            Debug.Log("[KhoXeInteraction] Testing close kho xe panel...");
            CloseKhoXePanel();
        }
        
        [ContextMenu("Debug Interaction State")]
        void DebugInteractionState()
        {
            Debug.Log($"[KhoXeInteraction] ========== INTERACTION STATE ==========");
            Debug.Log($"[KhoXeInteraction] Kho Xe: isNear={isNearKhoXe}, tag='{currentKhoXeTag}'");
            Debug.Log($"[KhoXeInteraction] Panel: isOpen={isPanelOpen}");
            Debug.Log($"[KhoXeInteraction] Prompt: active={interactionPrompt?.activeSelf}");
            Debug.Log($"[KhoXeInteraction] UIManager: {(uiManager != null ? "Found" : "Not Found")}");
            Debug.Log($"[KhoXeInteraction] ========================================");
        }
        #endregion
    }
}

