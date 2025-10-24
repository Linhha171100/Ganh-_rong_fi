using UnityEngine;
using UnityEngine.TextCore.Text;

public class InventoryManager : MonoBehaviour
{
    [Header("Inventory Settings")]
    public InventorySlot[] InventorySlots; // Mảng các slot trong inventory

    public GameObject inventoryItemPrefab; // Prefab của item trong inventory
    
    
    public bool AddItem(CharacterItems item)
    {
        for (int i = 0; i < InventorySlots.Length; i++)
        {
            InventorySlot slot = InventorySlots[i];
            InventoryItems itemInSlot = slot.GetComponentInChildren<InventoryItems>();
            if (itemInSlot == null)
            {
                SpawnerNewItem(item, slot);
                return true;
            }
        }
        return false;
    }

    public void SpawnerNewItem(CharacterItems item, InventorySlot slot)
    {
        GameObject newItemObj = Instantiate(inventoryItemPrefab, slot.transform);
        InventoryItems inventoryItem = newItemObj.GetComponent<InventoryItems>();
        inventoryItem.InitialiseItem(item);
    }
}
