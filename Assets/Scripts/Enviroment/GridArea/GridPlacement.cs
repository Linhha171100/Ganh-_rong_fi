using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;
using System.Collections.Generic;

public class GridPlacement : MonoBehaviour
{
    [Header("References")]
    public GridManager gridManager;
    public Transform player; // Reference đến player transform
    public List<GameObject> itemPrefabs;
    public Material previewValidMat;
    public Material previewInvalidMat;
    
    private GameObject previewObj;
    private int selectedIndex = 0;

    void Update()
    {
        // Debug để kiểm tra script có chạy không
        if (Input.inputString.Length > 0)
        {
            Debug.Log($"Input detected: {Input.inputString}");
        }
        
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
        if (selectedIndex < 0 || selectedIndex >= itemPrefabs.Count || itemPrefabs[selectedIndex] == null)
        {
            Debug.LogWarning($"Invalid selectedIndex {selectedIndex} or null prefab");
            return;
        }
        
        if (previewObj != null) 
        {
            Destroy(previewObj);
        }
        
        previewObj = Instantiate(itemPrefabs[selectedIndex]);
        SetColor(previewObj, Color.green, 0.5f); // Preview mặc định màu xanh khi mới tạo
        
        Debug.Log($"Created preview for item {selectedIndex}: {itemPrefabs[selectedIndex].name}");
    }

    /// <summary>
    /// ✅ Helper method để tính toán vị trí placement
    /// </summary>
    private (Vector3 targetPos, int nearestPoint, bool canPlace) GetPlacementInfo()
    {
        Transform playerTransform = player != null ? player : Camera.main.transform;
        Vector3 targetPos = playerTransform.position + playerTransform.forward * 6f;
        targetPos.y = playerTransform.position.y;
        
        int nearest = gridManager.GetNearestFreePoint(targetPos);
        bool canPlace = false;
        
        if (nearest != -1 && gridManager.placePoints != null && nearest < gridManager.placePoints.Count)
        {
            float dist = Vector3.Distance(targetPos, gridManager.placePoints[nearest].position);
            canPlace = dist < 6.0f && gridManager.CanPlaceAtPoint(nearest);
        }
        
        return (targetPos, nearest, canPlace);
    }

    void HandlePreview()
    {
        if (previewObj == null || gridManager == null) return;
        
        var placementInfo = GetPlacementInfo();
        bool snapped = false;
        
        if (placementInfo.nearestPoint != -1 && gridManager.placePoints != null && placementInfo.nearestPoint < gridManager.placePoints.Count)
        {
            float dist = Vector3.Distance(placementInfo.targetPos, gridManager.placePoints[placementInfo.nearestPoint].position);
            if (dist < 6.0f)
            {
                previewObj.transform.position = gridManager.placePoints[placementInfo.nearestPoint].position;
                previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
                
                // ✅ Màu sắc dựa trên khả năng đặt
                Color previewColor = placementInfo.canPlace ? Color.green : Color.red;
                SetColor(previewObj, previewColor, 0.5f);
                snapped = true;
            }
        }
        
        if (!snapped)
        {
            // Nếu không snap được, đặt tại vị trí target (trước mặt player)
            previewObj.transform.position = placementInfo.targetPos;
            previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
            SetColor(previewObj, Color.yellow, 0.5f); // ✅ Màu vàng cho vị trí tự do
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
        if (previewObj == null) 
        {
            Debug.Log("No preview object for placement");
            return;
        }
        
        // ✅ Sử dụng InputSystem thay vì legacy Input
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E key was pressed!");
            
            if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("E key ignored - pointer over UI");
                return;
            }
            
            // ✅ Sử dụng helper method đã tạo
            var placementInfo = GetPlacementInfo();
            Debug.Log($"Placement info: nearestPoint={placementInfo.nearestPoint}, canPlace={placementInfo.canPlace}");
            
            if (placementInfo.nearestPoint != -1 && placementInfo.canPlace)
            {
                gridManager.PlaceAtPoint(placementInfo.nearestPoint, itemPrefabs[selectedIndex]);
                Destroy(previewObj);
                previewObj = null;
                Debug.Log($"✅ Successfully placed item at point {placementInfo.nearestPoint}");
            }
            else
            {
                Debug.Log("❌ Cannot place: point occupied or too far from grid");
            }
        }
    }
}
