using UnityEngine;
using UnityEngine.EventSystems;
using System.Collections;

public class PanelQuickPointerHandler : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public UIManager uiManager;
    public GameObject btnPanelQuick; // Kéo BtnPanelQuick vào đây
    public GameObject panelQuick;    // Kéo PanelQuick vào đây

    private bool isPointerOver = false;

    public void OnPointerEnter(PointerEventData eventData)
    {
        isPointerOver = true;
        if (uiManager != null)
            uiManager.ShowPanelQuick();
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        isPointerOver = false;
        // Bắt đầu kiểm tra sau 1 frame để tránh bị ẩn khi di chuyển giữa hai vùng
        uiManager.StartCoroutine(CheckPointerStillOver());
    }

    private IEnumerator CheckPointerStillOver()
    {
        yield return null; // Chờ 1 frame
        // Kiểm tra nếu chuột không nằm trên BtnPanelQuick hoặc PanelQuick thì mới ẩn
        if (!IsPointerOverGameObject(btnPanelQuick) && !IsPointerOverGameObject(panelQuick))
        {
            if (uiManager != null)
                uiManager.HidePanelQuick();
        }
    }

    private bool IsPointerOverGameObject(GameObject obj)
    {
        if (obj == null) return false;
        // Kiểm tra xem chuột có đang nằm trên obj không
        return RectTransformUtility.RectangleContainsScreenPoint(
            obj.GetComponent<RectTransform>(),
            Input.mousePosition,
            uiManager.GetComponentInParent<Canvas>().worldCamera
        );
    }
}
