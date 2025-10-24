using UnityEngine;

public class DemoCart : MonoBehaviour
{
    public InventoryCartManager inventoryCartManager;

    public CartItems[] CartItemsToPickup;

    public void PickUpCartItem(int id)
    {
        if (id >= 0 && id < CartItemsToPickup.Length)
        {
            bool result = inventoryCartManager.AddCartItem(CartItemsToPickup[id]);
            if (result == true)
            {
                Debug.Log($"Cart item '{CartItemsToPickup[id].displayName}' picked up successfully.");
            }
            else
            {
                Debug.Log($"Failed to pick up cart item '{CartItemsToPickup[id].displayName}'. No empty slots available.");
            }
        }
        else
        {
            Debug.LogWarning($"Invalid cart item ID: {id}. Array length: {CartItemsToPickup.Length}");
        }
    }

    // Test method để thêm cart bằng phím số
    void Update()
    {
        // Test: Nhấn phím 1, 2, 3... để thêm cart
        for (int i = 0; i < CartItemsToPickup.Length && i < 9; i++)
        {
            if (Input.GetKeyDown(KeyCode.Alpha1 + i))
            {
                PickUpCartItem(i);
            }
        }
    }

    // Method để test thêm cart ngẫu nhiên
    public void PickUpRandomCart()
    {
        if (CartItemsToPickup.Length > 0)
        {
            int randomId = Random.Range(0, CartItemsToPickup.Length);
            PickUpCartItem(randomId);
        }
        else
        {
            Debug.LogWarning("No cart items available to pick up!");
        }
    }

    // Method để clear tất cả cart slots
    public void ClearAllCartSlots()
    {
        if (inventoryCartManager != null && inventoryCartManager.InventoryCartSlots != null)
        {
            foreach (var slot in inventoryCartManager.InventoryCartSlots)
            {
                var cartInSlot = slot.GetComponentInChildren<InventoryCart>();
                if (cartInSlot != null)
                {
                    DestroyImmediate(cartInSlot.gameObject);
                }
            }
            Debug.Log("All cart slots cleared!");
        }
    }
}