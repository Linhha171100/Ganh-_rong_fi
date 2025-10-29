using UnityEngine;

public class InventoryCartManager : MonoBehaviour
{
   public InventoryCartSlot[] InventoryCartSlots; // Mảng các slot trong inventory cart

    public GameObject inventoryCartItemPrefab; // Prefab của item trong inventory cart

    [Header("Save/Load")]
    public CartItemsRegistry registry;


    public bool AddCartItem(CartItems item)
    {
        if (item == null)
        {
            Debug.LogWarning("Cannot add null cart item!");
            return false;
        }

        for (int i = 0; i < InventoryCartSlots.Length; i++)
        {
            InventoryCartSlot slot = InventoryCartSlots[i];
            if (slot == null) continue;

            InventoryCart cartInSlot = slot.GetComponentInChildren<InventoryCart>();
            if (cartInSlot == null)
            {
                SpawnerNewCartItem(item, slot);
                Debug.Log($"Added cart {item.displayName} to slot {i}");
                SaveInventory();
                return true;
            }
        }
        Debug.LogWarning("No empty slots available for cart!");
        return false;
    }

    public void SaveInventory()
    {
        var data = new InventoryCartSaveData();
        for (int i = 0; i < InventoryCartSlots.Length; i++)
        {
            var slot = InventoryCartSlots[i];
            var cart = slot != null ? slot.GetComponentInChildren<InventoryCart>() : null;
            var slotData = new InventoryCartSlotData();
            slotData.cartItemId = cart != null && cart.cartItem != null ? cart.cartItem.id : null;
            data.slots.Add(slotData);
        }

        // Merge with current game save
        GameSaveData game;
        if (!SaveSystem.TryLoad(out game)) game = new GameSaveData();
        game.cartInventory = data;
        SaveSystem.Save(game);
    }

    public void LoadInventory()
    {
        GameSaveData game;
        if (!SaveSystem.TryLoad(out game)) return;
        var data = game.cartInventory;
        if (data == null || registry == null) return;

        // Clear current
        for (int i = 0; i < InventoryCartSlots.Length; i++)
        {
            var slot = InventoryCartSlots[i];
            if (slot == null) continue;
            var existing = slot.GetComponentInChildren<InventoryCart>();
            if (existing != null) DestroyImmediate(existing.gameObject);
        }

        // Restore
        for (int i = 0; i < Mathf.Min(InventoryCartSlots.Length, data.slots.Count); i++)
        {
            var id = data.slots[i].cartItemId;
            if (string.IsNullOrEmpty(id)) continue;
            var item = registry.GetById(id);
            if (item != null) SpawnerNewCartItem(item, InventoryCartSlots[i]);
        }
    }

    public void SpawnerNewCartItem(CartItems item, InventoryCartSlot slot)
    {
        if (inventoryCartItemPrefab == null)
        {
            Debug.LogError("inventoryCartItemPrefab is null!");
            return;
        }

        GameObject newItemObj = Instantiate(inventoryCartItemPrefab, slot.transform);
        InventoryCart inventoryCart = newItemObj.GetComponent<InventoryCart>();
        
        if (inventoryCart != null)
        {
            inventoryCart.InitialiseCart(item);
        }
        else
        {
            Debug.LogError("InventoryCart component not found on prefab!");
        }
    }
}
