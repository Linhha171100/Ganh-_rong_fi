using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class InventoryManagers : MonoBehaviour
{
    public static InventoryManagers Instance { get; private set;}
    public List<inventorySlots> slots = new List<inventorySlots>();
    public GameObject inventoryItemPrefab;

    // Thêm item vào inventory, spawn prefab nếu slot trống
    public bool AddItemToInventory(Item item)
    {
        // Tìm slot trống
        foreach (var slot in slots)
        {
            inventoryItem itemInSlot = slot.GetComponentInChildren<inventoryItem>();
            if (itemInSlot == null || itemInSlot.item == null)
            {
                SpawnNewItem(item, slot);
                return true;
            }
        }
        // Nếu không còn slot trống, có thể báo full hoặc mở rộng inventory
        Debug.LogWarning("Inventory is full!");
        return false;
    }

    // Spawn prefab 3D hoặc 2D cho item vào slot
    void SpawnNewItem(Item item, inventorySlots slot)
    {
        if (inventoryItemPrefab == null)
        {
            Debug.LogWarning($"InventoryItemPrefab is not assigned in InventoryManagers!");
            return;
        }
        GameObject newItem = Instantiate(inventoryItemPrefab, slot.transform);
        inventoryItem invItem = newItem.GetComponent<inventoryItem>();

        if (invItem != null)
        {
            invItem.InitialiseItem(item);
        }
        else
        {
            Debug.LogWarning("Prefab missing inventoryItem script!");
        }
    }

    private void Awake()
    {
        if (Instance == null || Instance == this)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }

}
