using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventoryMaterialSlot : MonoBehaviour, IDropHandler, IPointerClickHandler
{
    
    // Helper method để kiểm tra slot có material không
    private bool HasMaterial()
    {
        InventoryMaterial material = GetComponentInChildren<InventoryMaterial>();
        return material != null && material.materialItem != null;
    }

    // Helper method để xóa material khỏi slot
    public void RemoveMaterial()
    {
        InventoryMaterial material = GetComponentInChildren<InventoryMaterial>();
        if (material != null)
        {
            DestroyImmediate(material.gameObject);
            Debug.Log($"Removed material from slot {gameObject.name}");
        }
    }

    // Drag and drop
    public void OnDrop(PointerEventData eventData)
    {
        if (transform.childCount == 0)
        {
            InventoryMaterial inventoryMaterial = eventData.pointerDrag.GetComponent<InventoryMaterial>();
            if (inventoryMaterial != null)
            {
                inventoryMaterial.transform.SetParent(transform, false);
                inventoryMaterial.transform.localPosition = Vector3.zero;
                inventoryMaterial.transform.localScale = Vector3.one;
                inventoryMaterial.parentAfterDrag = transform;

                Debug.Log($"Material {inventoryMaterial.materialItem.displayName} đã được thả vào slot");
            }
        }
        else
        {
            Debug.LogWarning("Slot đã có material, không thể thả thêm!");
        }
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        throw new System.NotImplementedException();
    }
}


