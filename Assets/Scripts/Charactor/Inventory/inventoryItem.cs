    
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;   

// Chức năng kéo thả item trong inventory
public class inventoryItem : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("Image")]
    public Image image;

    [HideInInspector] public Item item;
    [HideInInspector] public Transform parentAfterDrag;

    public void InitialiseItem (Item newItem)
    {
        item = newItem;
        image.sprite = item.image;
    }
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
        transform.SetParent(parentAfterDrag);

    }

    void Awake()
    {
        if (image == null)
            image = GetComponent<Image>();
    }
}
