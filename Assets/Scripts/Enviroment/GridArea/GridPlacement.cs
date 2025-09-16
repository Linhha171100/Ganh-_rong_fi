using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class GridPlacement : MonoBehaviour
{
    public GridManager gridManager;
    public List<GameObject> itemPrefabs;
    public Material previewValidMat;
    public Material previewInvalidMat;
    private GameObject previewObj;
    private int selectedIndex = 0;

    void Update()
    {
        HandleItemSelection();
        HandlePreview();
        HandlePlacement();
        // Thêm nút ESC để tắt preview
        if (previewObj != null && Keyboard.current.escapeKey.wasPressedThisFrame)
        {
            Destroy(previewObj);
            previewObj = null;
        }
    }

    void HandleItemSelection()
    {
        for (int i = 0; i < itemPrefabs.Count; i++)
        {
            if (Keyboard.current[(Key)((int)Key.Digit1 + i)].wasPressedThisFrame)
            {
                selectedIndex = i;
                CreatePreview();
            }
        }
    }

    void CreatePreview()
    {
    if (previewObj != null) Destroy(previewObj);
    previewObj = Instantiate(itemPrefabs[selectedIndex]);
    SetColor(previewObj, Color.green, 0.5f); // Preview mặc định màu xanh khi mới tạo
    }

    void HandlePreview()
    {
        if (previewObj == null) return;
        Ray ray = Camera.main.ScreenPointToRay(Mouse.current.position.ReadValue());
        if (Physics.Raycast(ray, out RaycastHit hit))
        {
            // Lấy vị trí chuột raycast
            Vector3 mousePos = hit.point;
            int nearest = gridManager.GetNearestFreePoint(mousePos);
            float snapDistance = 2.0f; // khoảng cách snap vào point
            bool snapped = false;
            if (nearest != -1)
            {
                float dist = Vector3.Distance(mousePos, gridManager.placePoints[nearest].position);
                if (dist < snapDistance)
                {
                    previewObj.transform.position = gridManager.placePoints[nearest].position;
                    previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
                    // Nếu point chưa bị chiếm thì màu xanh, ngược lại màu đỏ
                    if (gridManager.CanPlaceAtPoint(nearest))
                        SetColor(previewObj, Color.green, 0.5f);
                    else
                        SetColor(previewObj, Color.red, 0.5f);
                    snapped = true;
                }
            }
            if (!snapped)
            {
                previewObj.transform.position = mousePos;
                previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
                SetColor(previewObj, Color.red, 0.5f); // Không snap vào point
            }
        }
        else
        {
            Vector3 forwardPos = Camera.main.transform.position + Camera.main.transform.forward * 5f;
            previewObj.transform.position = forwardPos;
            previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
            SetColor(previewObj, Color.red, 0.5f);
        }
    }

    void SetColor(GameObject obj, Color color, float alpha)
    {
        var renderers = obj.GetComponentsInChildren<Renderer>();
        foreach (var renderer in renderers)
        {
            Color c = color;
            c.a = alpha;
            if (renderer.material.HasProperty("_Color"))
                renderer.material.color = c;
        }
    }

    void HandlePlacement()
    {
        if (previewObj == null) return;
        if (Mouse.current.leftButton.wasPressedThisFrame && !EventSystem.current.IsPointerOverGameObject())
        {
            int nearest = -1;
            float minDist = float.MaxValue;
            for (int i = 0; i < gridManager.placePoints.Count; i++)
            {
                float dist = Vector3.Distance(previewObj.transform.position, gridManager.placePoints[i].position);
                if (dist < minDist)
                {
                    minDist = dist;
                    nearest = i;
                }
            }
            if (nearest != -1 && minDist < 1.0f && gridManager.CanPlaceAtPoint(nearest))
            {
                gridManager.PlaceAtPoint(nearest, itemPrefabs[selectedIndex]);
                Destroy(previewObj); // Reset preview sau khi đặt
                previewObj = null;
            }
        }
    }
}
