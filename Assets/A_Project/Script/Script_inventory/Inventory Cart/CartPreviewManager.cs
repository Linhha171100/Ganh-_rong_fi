using UnityEngine;
using UnityEngine.EventSystems;

public class CartPreviewManager : MonoBehaviour
{
    [Header("Preview Settings")]
    public LayerMask groundLayerMask = 1; // Layer mask cho mặt đất
    public float previewHeight = 0.1f; // Độ cao preview so với mặt đất
    public Material previewMaterial; // Material cho preview (có thể là transparent)
    
    [Header("Preview Colors")]
    public Color validPlacementColor = Color.green;
    public Color invalidPlacementColor = Color.red;
    
    [Header("Placement Mode")]
    public bool usePlacementPoints = true; // Sử dụng điểm đặt cố định
    public bool onlyPlaceAtPoints = true; // CHỈ cho phép đặt tại điểm đặt (không đặt tự do)
    public float pointSnapDistance = 2f; // Khoảng cách để snap vào điểm
    public Vector3 rotationOffset = new Vector3(0, 90, 0); // Offset rotation khi đặt cart
    
    private GameObject currentPreview;
    private CartItems currentCartItem;
    private InventoryCartSlot sourceSlot; // Slot gốc chứa cart item
    private bool isPreviewMode = false;
    private Camera playerCamera;
    private PlacementPoint currentTargetPoint; // Điểm đặt hiện tại đang target
    
    void Start()
    {
        playerCamera = Camera.main;
        if (playerCamera == null)
        {
            playerCamera = FindObjectOfType<Camera>();
        }
    }
    
    void Update()
    {
        if (isPreviewMode && currentPreview != null)
        {
            UpdatePreviewPosition();
            HandlePreviewInput();
        }
    }
    
    public void StartPreview(CartItems cartItem, InventoryCartSlot slot = null)
    {
        if (cartItem == null || cartItem.prefab == null)
        {
            Debug.LogWarning("Cannot start preview: cart item or prefab is null!");
            return;
        }
        
        currentCartItem = cartItem;
        sourceSlot = slot; // Lưu reference đến slot gốc
        isPreviewMode = true;
        
        // Tạo preview object
        currentPreview = Instantiate(cartItem.prefab);
        
        // Tắt các component không cần thiết cho preview
        DisableComponentsForPreview(currentPreview);
        
        // Áp dụng material preview
        ApplyPreviewMaterial(currentPreview);
        
        // Đảm bảo cursor hiển thị khi bắt đầu preview
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        Debug.Log($"Started preview for {cartItem.displayName}");
    }
    
    public void StopPreview()
    {
        if (currentPreview != null)
        {
            Destroy(currentPreview);
            currentPreview = null;
        }
        
        // Reset target point
        if (currentTargetPoint != null)
        {
            currentTargetPoint.SetPreviewMode(false);
            currentTargetPoint = null;
        }
        
        isPreviewMode = false;
        currentCartItem = null;
        sourceSlot = null; // Reset source slot
        
        // Đảm bảo cursor luôn hiển thị
        Cursor.visible = true;
        Cursor.lockState = CursorLockMode.None;
        
        Debug.Log("Stopped preview");
    }
    
    void UpdatePreviewPosition()
    {
        if (playerCamera == null) return;
        
        Vector3 targetPosition;
        bool isValidPosition = false;
        PlacementPoint nearestPoint = null;
        
        if (usePlacementPoints && PlacementPointManager.Instance != null)
        {
            // Sử dụng hệ thống điểm đặt
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayerMask))
            {
                // Tìm điểm đặt gần nhất
                nearestPoint = PlacementPointManager.Instance.GetNearestAvailablePoint(hit.point);
                
                if (nearestPoint != null && Vector3.Distance(hit.point, nearestPoint.GetPosition()) <= pointSnapDistance)
                {
                    // Snap vào điểm đặt
                    targetPosition = nearestPoint.GetPosition();
                    targetPosition.y += previewHeight;
                    isValidPosition = true;
                    
                    // Cập nhật target point
                    if (currentTargetPoint != nearestPoint)
                    {
                        if (currentTargetPoint != null)
                            currentTargetPoint.SetPreviewMode(false);
                        
                        currentTargetPoint = nearestPoint;
                        currentTargetPoint.SetPreviewMode(true);
                    }
                }
                else
                {
                    // Không có điểm đặt gần, KHÔNG cho phép đặt
                    targetPosition = hit.point;
                    targetPosition.y += previewHeight;
                    isValidPosition = false; // Luôn false khi không có điểm đặt
                    
                    // Reset target point
                    if (currentTargetPoint != null)
                    {
                        currentTargetPoint.SetPreviewMode(false);
                        currentTargetPoint = null;
                    }
                }
            }
            else
            {
                return; // Không raycast được
            }
        }
        else
        {
            // Sử dụng hệ thống đặt tự do (như cũ)
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayerMask))
            {
                targetPosition = hit.point;
                targetPosition.y += previewHeight;
                isValidPosition = IsValidPlacementPosition(hit.point);
            }
            else
            {
                return;
            }
        }
        
        // Cập nhật vị trí preview
        currentPreview.transform.position = targetPosition;
        
        // Preview giữ nguyên rotation gốc (không áp dụng offset)
        if (usePlacementPoints && currentTargetPoint != null)
        {
            currentPreview.transform.rotation = currentTargetPoint.GetRotation();
        }
        
        // Cập nhật màu sắc
        UpdatePreviewColor(isValidPosition);
    }
    
    void HandlePreviewInput()
    {
        // Click chuột trái để đặt cart
        if (Input.GetMouseButtonDown(0))
        {
            PlaceCart();
        }
        
        // Click chuột phải hoặc ESC để hủy
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape))
        {
            StopPreview();
        }
    }
    
    void PlaceCart()
    {
        if (currentPreview == null || currentCartItem == null) return;
        
        Vector3 spawnPosition = currentPreview.transform.position;
        Quaternion spawnRotation = currentPreview.transform.rotation;
        bool canPlace = false;
        
        if (usePlacementPoints && currentTargetPoint != null)
        {
            // Đặt tại điểm đặt
            if (currentTargetPoint.CanPlaceObject())
            {
                // Áp dụng rotation offset
                Quaternion finalRotation = spawnRotation * Quaternion.Euler(rotationOffset);
                
                // Tạo cart thật
                GameObject placedCart = Instantiate(currentCartItem.prefab, spawnPosition, finalRotation);
                
                // Kích hoạt lại các component cần thiết
                EnableComponentsForCart(placedCart);
                // Khởi động timer nếu có
                InitialisePlacementTimer(placedCart);
                
                // Gắn context
                var ctx = placedCart.GetComponent<CartPlacedContext>();
                if (ctx == null) ctx = placedCart.AddComponent<CartPlacedContext>();
                ctx.sourcePoint = currentTargetPoint;
                ctx.cartItem = currentCartItem;

                // Đặt vào điểm đặt
                currentTargetPoint.PlaceObject(placedCart);

                // Chuẩn bị harvestable (player có thể set runtime)
                var harvestable = placedCart.GetComponent<CartHarvestable>();
                if (harvestable == null) harvestable = placedCart.AddComponent<CartHarvestable>();
                
                Debug.Log($"Placed cart {currentCartItem.displayName} at placement point {currentTargetPoint.pointName}");
                canPlace = true;
            }
            else
            {
                Debug.LogWarning($"Điểm đặt {currentTargetPoint.pointName} đã được sử dụng!");
            }
        }
        else if (usePlacementPoints && currentTargetPoint == null)
        {
            // Có sử dụng điểm đặt nhưng không có điểm nào được chọn
            Debug.LogWarning("Không có điểm đặt nào được chọn! Chỉ có thể đặt cart tại các điểm đặt cố định.");
        }
        else
        {
            // Đặt tự do (chế độ cũ - khi tắt usePlacementPoints)
            Ray ray = playerCamera.ScreenPointToRay(Input.mousePosition);
            RaycastHit hit;
            
            if (Physics.Raycast(ray, out hit, Mathf.Infinity, groundLayerMask))
            {
                if (IsValidPlacementPosition(hit.point))
                {
                    // Tạo cart thật tại vị trí này
                    spawnPosition = hit.point;
                    spawnPosition.y += previewHeight;
                    
                    // Áp dụng rotation offset
                    Quaternion finalRotation = spawnRotation * Quaternion.Euler(rotationOffset);
                    
                    GameObject placedCart = Instantiate(currentCartItem.prefab, spawnPosition, finalRotation);
                    
                    // Kích hoạt lại các component cần thiết
                    EnableComponentsForCart(placedCart);
                    var ctx2 = placedCart.GetComponent<CartPlacedContext>();
                    if (ctx2 == null) ctx2 = placedCart.AddComponent<CartPlacedContext>();
                    ctx2.cartItem = currentCartItem;
                    var harvestable2 = placedCart.GetComponent<CartHarvestable>();
                    if (harvestable2 == null) harvestable2 = placedCart.AddComponent<CartHarvestable>();
                    // Khởi động timer nếu có
                    InitialisePlacementTimer(placedCart);
                    
                    Debug.Log($"Placed cart {currentCartItem.displayName} at free position {spawnPosition}");
                    canPlace = true;
                }
                else
                {
                    Debug.LogWarning("Cannot place cart at this position!");
                }
            }
        }
        
        if (canPlace)
        {
            // Xóa cart item khỏi inventory slot
            RemoveCartFromSlot();
            
            // Đảm bảo cursor hiển thị trước khi dừng preview
            Cursor.visible = true;
            Cursor.lockState = CursorLockMode.None;
            
            // Dừng preview
            StopPreview();
        }
    }
    
    void RemoveCartFromSlot()
    {
        if (sourceSlot != null)
        {
            // Sử dụng method helper của slot để xóa cart
            sourceSlot.RemoveCart();
            Debug.Log($"Removed cart {currentCartItem.displayName} from inventory slot");
        }
        else
        {
            Debug.LogWarning("No source slot reference to remove cart from!");
        }
    }
    
    bool IsValidPlacementPosition(Vector3 position)
    {
        // Kiểm tra xem vị trí có hợp lệ không
        // Có thể thêm logic kiểm tra collision, khoảng cách với player, etc.
        
        // Kiểm tra collision với các object khác
        Collider[] colliders = Physics.OverlapSphere(position, 1f);
        foreach (Collider col in colliders)
        {
            // Bỏ qua ground collider
            if (col.gameObject.layer == 0) continue; // Default layer thường là ground
            
            // Nếu có object khác trong vùng đặt, không hợp lệ
            if (col.gameObject != currentPreview)
            {
                return false;
            }
        }
        
        return true;
    }
    
    void DisableComponentsForPreview(GameObject preview)
    {
        // Tắt các component không cần thiết cho preview
        Collider[] colliders = preview.GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = false;
        }
        
        // Tắt các script behavior
        MonoBehaviour[] scripts = preview.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            if (script != this) // Không tắt script này
            {
                script.enabled = false;
            }
        }
    }
    
    void EnableComponentsForCart(GameObject cart)
    {
        // Kích hoạt lại các component cần thiết
        Collider[] colliders = cart.GetComponentsInChildren<Collider>();
        foreach (Collider col in colliders)
        {
            col.enabled = true;
        }
        
        MonoBehaviour[] scripts = cart.GetComponentsInChildren<MonoBehaviour>();
        foreach (MonoBehaviour script in scripts)
        {
            script.enabled = true;
        }
    }
    
    void InitialisePlacementTimer(GameObject cart)
    {
        if (cart == null || currentCartItem == null) return;

        var timer = cart.GetComponent<CartPlacementTimer>();
        if (timer == null)
        {
            timer = cart.AddComponent<CartPlacementTimer>();
        }
        // Chỉ chuẩn bị timer, không chạy tự động
        timer.PrepareTimer(currentCartItem.activeDurationSeconds);

        // Spawn mô hình 3D preview tại Point_Spawner_cart (nếu có)
        var spawner = FindObjectOfType<CartPlacedPreviewSpawner>();
        if (spawner != null)
        {
            spawner.SpawnPreview(currentCartItem);
        }
    }
    
    void ApplyPreviewMaterial(GameObject preview)
    {
        if (previewMaterial == null) return;
        
        Renderer[] renderers = preview.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            Material[] materials = new Material[renderer.materials.Length];
            for (int i = 0; i < materials.Length; i++)
            {
                materials[i] = previewMaterial;
            }
            renderer.materials = materials;
        }
    }
    
    void UpdatePreviewColor(bool isValid)
    {
        if (currentPreview == null) return;
        
        Color targetColor = isValid ? validPlacementColor : invalidPlacementColor;
        
        Renderer[] renderers = currentPreview.GetComponentsInChildren<Renderer>();
        foreach (Renderer renderer in renderers)
        {
            foreach (Material mat in renderer.materials)
            {
                if (mat.HasProperty("_Color"))
                {
                    mat.color = targetColor;
                }
            }
        }
    }
    
    public bool IsInPreviewMode()
    {
        return isPreviewMode;
    }
}
