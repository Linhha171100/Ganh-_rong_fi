
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItems : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{

    [Header("UI")]
    public Image image;

    [HideInInspector] public CharacterItems characterItem;
    [HideInInspector] public Transform parentAfterDrag;
    
 

    public void InitialiseItem(CharacterItems newitem)
    {
    characterItem = newitem;
    image.sprite = newitem.image;
    image.enabled = true; // Đảm bảo luôn hiện hình ảnh khi tạo mới

    }
    // Drag and drop
    public void OnBeginDrag(PointerEventData eventData)
    {
        image.raycastTarget = false;
        parentAfterDrag = transform.parent;
        transform.SetParent(transform.root);
    }

    public void OnDrag(PointerEventData eventData)
    {
        transform.position = Input.mousePosition;
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        image.raycastTarget = true;
        // Nếu item đã được chuyển sang slot equipment thì không trả về parent cũ
        if (transform.parent == transform.root || transform.parent == null)
        {
            transform.SetParent(parentAfterDrag);
        }
        // Reset scale về 1 để tránh bị phóng to/nhỏ do layout
        transform.localScale = Vector3.one;
    }
}
