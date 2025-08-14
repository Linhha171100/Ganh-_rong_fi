using UnityEngine;

public class FirstPersonController : MonoBehaviour
{
    public float moveSpeed = 5f;
    public float mouseSensitivity = 2f;

    float verticalRotation = 0f;
    public float upDownRange = 80f;

    Transform playerCamera;
    InventoryUI inventoryUI;

    void Start()
    {
        playerCamera = Camera.main.transform;
        Cursor.lockState = CursorLockMode.Locked;
        
        // Tìm InventoryUI trong scene (Unity 6 compatible)
        inventoryUI = FindFirstObjectByType<InventoryUI>();
        
        if (inventoryUI != null)
        {
            Debug.Log("InventoryUI found successfully!");
        }
        else
        {
            Debug.LogError("InventoryUI NOT found! Check if InventoryUI script is attached to InventoryUI GameObject in scene.");
            
            // Tìm tất cả InventoryUI components để debug
            var allInventoryUIs = FindObjectsByType<InventoryUI>(FindObjectsSortMode.None);
            Debug.Log($"Found {allInventoryUIs.Length} InventoryUI components in scene");
            
            // Tìm theo GameObject name để debug
            var inventoryUIGO = GameObject.Find("InventoryUI");
            if (inventoryUIGO != null)
            {
                Debug.Log($"Found GameObject 'InventoryUI' but no InventoryUI script attached!");
            }
            else
            {
                Debug.Log("No GameObject named 'InventoryUI' found in scene");
            }
        }
    }

    void Update()
    {
        // Kiểm tra input mở inventory trước
        if (Input.GetKeyDown(KeyCode.E))
        {
            Debug.Log("Tab key pressed!");
            
            if (inventoryUI != null)
            {
                if (inventoryUI.isInventoryOpen)
                {
                    inventoryUI.CloseInventory();
                    Cursor.lockState = CursorLockMode.Locked;
                    Debug.Log("Inventory closed");
                }
                else
                {
                    inventoryUI.OpenInventory();
                    Cursor.lockState = CursorLockMode.None;
                    Debug.Log("Inventory opened");
                }
            }
            else
            {
                Debug.LogError("InventoryUI is NULL! Cannot toggle inventory.");
            }
            return; // Dừng xử lý input khác khi nhấn Tab
        }

        // Chỉ xử lý movement khi inventory đóng
        if (inventoryUI != null && inventoryUI.isInventoryOpen)
        {
            return; // Không di chuyển khi inventory mở
        }

        // Xoay bằng chuột
        float rotX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float rotY = -Input.GetAxis("Mouse Y") * mouseSensitivity;

        transform.Rotate(0, rotX, 0); // Xoay player (thân)
        verticalRotation += rotY;
        verticalRotation = Mathf.Clamp(verticalRotation, -upDownRange, upDownRange);

        playerCamera.localEulerAngles = new Vector3(verticalRotation, 0, 0); // Xoay camera (ngẩng lên/xuống)

        // Di chuyển bằng phím
        float moveX = Input.GetAxis("Horizontal"); // A/D
        float moveZ = Input.GetAxis("Vertical");   // W/S

        Vector3 moveDir = transform.right * moveX + transform.forward * moveZ;
        transform.position += moveDir * moveSpeed * Time.deltaTime;
    }
}
