using UnityEngine;

public class CartPreviewTester : MonoBehaviour
{
    [Header("Test Settings")]
    public InventoryCartManager inventoryCartManager;
    public CartPreviewManager previewManager;
    public CartItems[] testCartItems;
    
    [Header("Debug Info")]
    public bool showDebugInfo = true;
    
    void Start()
    {
        // Tự động tìm components nếu chưa được gán
        if (inventoryCartManager == null)
            inventoryCartManager = FindObjectOfType<InventoryCartManager>();
            
        if (previewManager == null)
            previewManager = FindObjectOfType<CartPreviewManager>();
            
        if (showDebugInfo)
        {
            Debug.Log("CartPreviewTester initialized");
            Debug.Log($"Found InventoryCartManager: {inventoryCartManager != null}");
            Debug.Log($"Found CartPreviewManager: {previewManager != null}");
            Debug.Log($"Test Cart Items count: {testCartItems?.Length ?? 0}");
        }
    }
    
    void Update()
    {
        // Test keys để thêm cart vào inventory
        if (Input.GetKeyDown(KeyCode.T))
        {
            AddRandomCartToInventory();
        }
        
        if (Input.GetKeyDown(KeyCode.C))
        {
            ClearAllCarts();
        }
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            TestPreviewSystem();
        }
        
        // Test phím số để thêm cart cụ thể
        for (int i = 0; i < testCartItems.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                AddSpecificCart(i);
            }
        }
    }
    
    void AddRandomCartToInventory()
    {
        if (testCartItems == null || testCartItems.Length == 0)
        {
            Debug.LogWarning("No test cart items available!");
            return;
        }
        
        int randomIndex = Random.Range(0, testCartItems.Length);
        CartItems randomCart = testCartItems[randomIndex];
        
        if (inventoryCartManager != null)
        {
            bool success = inventoryCartManager.AddCartItem(randomCart);
            if (success)
            {
                Debug.Log($"Added random cart: {randomCart.displayName}");
            }
            else
            {
                Debug.LogWarning("Failed to add cart - no empty slots available");
            }
        }
        else
        {
            Debug.LogError("InventoryCartManager not found!");
        }
    }
    
    void AddSpecificCart(int index)
    {
        if (testCartItems == null || index >= testCartItems.Length)
        {
            Debug.LogWarning($"Invalid cart index: {index}");
            return;
        }
        
        CartItems cart = testCartItems[index];
        
        if (inventoryCartManager != null)
        {
            bool success = inventoryCartManager.AddCartItem(cart);
            if (success)
            {
                Debug.Log($"Added cart: {cart.displayName}");
            }
            else
            {
                Debug.LogWarning("Failed to add cart - no empty slots available");
            }
        }
        else
        {
            Debug.LogError("InventoryCartManager not found!");
        }
    }
    
    void ClearAllCarts()
    {
        if (inventoryCartManager != null && inventoryCartManager.InventoryCartSlots != null)
        {
            int clearedCount = 0;
            foreach (var slot in inventoryCartManager.InventoryCartSlots)
            {
                var cartInSlot = slot.GetComponentInChildren<InventoryCart>();
                if (cartInSlot != null)
                {
                    DestroyImmediate(cartInSlot.gameObject);
                    clearedCount++;
                }
            }
            Debug.Log($"Cleared {clearedCount} carts from inventory");
        }
        else
        {
            Debug.LogError("InventoryCartManager or slots not found!");
        }
    }
    
    void TestPreviewSystem()
    {
        if (previewManager == null)
        {
            Debug.LogError("CartPreviewManager not found!");
            return;
        }
        
        if (previewManager.IsInPreviewMode())
        {
            Debug.Log("Stopping current preview");
            previewManager.StopPreview();
        }
        else
        {
            Debug.Log("No preview currently active");
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 200));
        GUILayout.Label("Cart Preview Test Controls:");
        GUILayout.Label("T - Add random cart to inventory");
        GUILayout.Label("C - Clear all carts");
        GUILayout.Label("P - Test preview system");
        GUILayout.Label("1-9 - Add specific cart");
        GUILayout.Label("");
        
        if (previewManager != null)
        {
            GUILayout.Label($"Preview Mode: {(previewManager.IsInPreviewMode() ? "ACTIVE" : "INACTIVE")}");
        }
        
        if (inventoryCartManager != null && inventoryCartManager.InventoryCartSlots != null)
        {
            int cartCount = 0;
            foreach (var slot in inventoryCartManager.InventoryCartSlots)
            {
                if (slot.GetComponentInChildren<InventoryCart>() != null)
                    cartCount++;
            }
            GUILayout.Label($"Carts in inventory: {cartCount}");
        }
        
        GUILayout.EndArea();
    }
}
