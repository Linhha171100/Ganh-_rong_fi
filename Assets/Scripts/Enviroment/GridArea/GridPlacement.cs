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

    void HandlePreview()
    {
        if (previewObj == null || gridManager == null) return;
        
        // Sử dụng player position nếu có, không thì fallback về camera
        Transform playerTransform = player != null ? player : Camera.main.transform;
        
        // Đặt preview trước mặt player theo trục Z (forward)
        Vector3 targetPos = playerTransform.position + playerTransform.forward * 6f; // Giảm từ 7f xuống 2f để khớp với placement
        // Điều chỉnh Y để đặt trên mặt đất (có thể cần điều chỉnh tùy theo setup)
        targetPos.y = playerTransform.position.y - 2f; // Hạ xuống 1m so với player
        
        // Tìm grid point gần nhất với vị trí target
        int nearest = gridManager.GetNearestFreePoint(targetPos);
        float snapDistance = 6.0f; // Tăng từ 4.0f lên 6.0f để khớp với HandlePlacement
        bool snapped = false;
        
        if (nearest != -1 && gridManager.placePoints != null && nearest < gridManager.placePoints.Count)
        {
            float dist = Vector3.Distance(targetPos, gridManager.placePoints[nearest].position);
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
            // Nếu không snap được, đặt tại vị trí target (trước mặt player)
            previewObj.transform.position = targetPos;
            previewObj.transform.rotation = Quaternion.Euler(0, 90, 0);
            SetColor(previewObj, Color.green, 0.5f); // Màu vàng cho vị trí tự do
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
        
        // Thêm debug để kiểm tra input
        if (Keyboard.current.eKey.wasPressedThisFrame)
        {
            Debug.Log("E key was pressed!");
            
            if (EventSystem.current.IsPointerOverGameObject())
            {
                Debug.Log("E key ignored - pointer over UI");
                return;
            }
            
            // Sử dụng logic tương tự như HandlePreview
            Transform playerTransform = player != null ? player : Camera.main.transform;
            Debug.Log($"Using transform: {(player != null ? "Player" : "Camera")} at position {playerTransform.position}");
            
            // Target position trước mặt player theo trục Z
            Vector3 targetPos = playerTransform.position + playerTransform.forward * 6f; // Giảm từ 3f xuống 2f để gần grid points hơn
            targetPos.y = playerTransform.position.y - 1f;
            Debug.Log($"Target position: {targetPos}");
            
            int nearest = gridManager.GetNearestFreePoint(targetPos);
            float snapDistance = 6.0f; // Tăng từ 2.0f lên 6.0f để dễ snap hơn
            Debug.Log($"Nearest point index: {nearest}");
            
            if (nearest != -1)
            {
                float dist = Vector3.Distance(targetPos, gridManager.placePoints[nearest].position);
                Debug.Log($"Distance to nearest point: {dist}, can place: {gridManager.CanPlaceAtPoint(nearest)}");
                
                if (dist < snapDistance && gridManager.CanPlaceAtPoint(nearest))
                {
                    gridManager.PlaceAtPoint(nearest, itemPrefabs[selectedIndex]);
                    Destroy(previewObj);
                    previewObj = null;
                    Debug.Log($"Successfully placed item at point {nearest} using E key");
                }
                else
                {
                    Debug.Log($"Cannot place: distance {dist} > {snapDistance} or point occupied");
                }
            }
            else
            {
                Debug.Log("No free point found near player forward position");
            }
        }
    }
}
