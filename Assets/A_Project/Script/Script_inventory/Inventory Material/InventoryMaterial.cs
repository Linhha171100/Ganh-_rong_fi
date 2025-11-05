using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryMaterial : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("UI")]
    public Image image;
    private CanvasGroup canvasGroup;

    [HideInInspector] public MaterialItems materialItem;
    [HideInInspector] public Transform parentAfterDrag;

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
        if (canvasGroup == null)
            canvasGroup = gameObject.AddComponent<CanvasGroup>();
    }

    public void InitialiseMaterial(MaterialItems newMaterial)
    {
        materialItem = newMaterial;
        image.sprite = newMaterial.image;
        image.enabled = true; // Đảm bảo luôn hiện hình ảnh khi tạo mới
    }

    // Drag and drop
    public void OnBeginDrag(PointerEventData eventData)
    {
        image.raycastTarget = false;
        canvasGroup.blocksRaycasts = false;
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
        canvasGroup.blocksRaycasts = true;
        // Nếu material đã được chuyển sang slot equipment thì không trả về parent cũ
        if (transform.parent == transform.root || transform.parent == null)
        {
            transform.SetParent(parentAfterDrag);
        }
        // Reset scale về 1 để tránh bị phóng to/nhỏ do layout
        transform.localScale = Vector3.one;
    }

    
}

