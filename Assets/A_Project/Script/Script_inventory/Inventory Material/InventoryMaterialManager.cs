using UnityEngine;

public class InventoryMaterialManager : MonoBehaviour
{
    public InventoryMaterialSlot[] InventoryMaterialSlots; // Mảng các slot trong inventory material

    public GameObject inventoryMaterialItemPrefab; // Prefab của item trong inventory material

    public bool AddMaterialItem(MaterialItems item)
    {
        if (item == null)
        {
            Debug.LogWarning("Cannot add null material item!");
            return false;
        }

        for (int i = 0; i < InventoryMaterialSlots.Length; i++)
        {
            InventoryMaterialSlot slot = InventoryMaterialSlots[i];
            if (slot == null) continue;

            InventoryMaterial materialInSlot = slot.GetComponentInChildren<InventoryMaterial>();
            if (materialInSlot == null)
            {
                SpawnerNewMaterialItem(item, slot);
                Debug.Log($"Added material {item.displayName} to slot {i}");
                return true;
            }
        }
        Debug.LogWarning("No empty slots available for material!");
        return false;
    }

    public void SpawnerNewMaterialItem(MaterialItems item, InventoryMaterialSlot slot)
    {
        if (inventoryMaterialItemPrefab == null)
        {
            Debug.LogError("inventoryMaterialItemPrefab is null!");
            return;
        }

        GameObject newItemObj = Instantiate(inventoryMaterialItemPrefab, slot.transform);
        InventoryMaterial inventoryMaterial = newItemObj.GetComponent<InventoryMaterial>();

        if (inventoryMaterial != null)
        {
            inventoryMaterial.InitialiseMaterial(item);
        }
        else
        {
            Debug.LogError("InventoryMaterial component not found on prefab!");
        }
    }
}


