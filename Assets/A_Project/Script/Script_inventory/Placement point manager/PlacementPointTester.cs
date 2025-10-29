using UnityEngine;

public class PlacementPointTester : MonoBehaviour
{
    [Header("Test Settings")]
    public PlacementPointManager pointManager;
    public CartItems testCartItem; // Cart item để test đặt
    
    [Header("Grid Creation")]
    public bool createTestGrid = false;
    public Vector3 gridStartPosition = Vector3.zero;
    public int gridRows = 3;
    public int gridCols = 3;
    public float gridSpacing = 2f;
    
    [Header("Debug")]
    public bool showDebugInfo = true;
    
    void Start()
    {
        // Tự động tìm PlacementPointManager nếu chưa được gán
        if (pointManager == null)
            pointManager = FindObjectOfType<PlacementPointManager>();
        
        if (pointManager == null)
        {
            Debug.LogError("PlacementPointManager not found! Please add one to the scene.");
            return;
        }
        
        // Tạo grid test nếu được yêu cầu
        if (createTestGrid)
        {
            CreateTestGrid();
        }
        
        if (showDebugInfo)
        {
            Debug.Log("PlacementPointTester initialized");
            Debug.Log($"Found PlacementPointManager: {pointManager != null}");
            Debug.Log($"Available points: {pointManager.GetAvailablePointCount()}");
            Debug.Log($"Occupied points: {pointManager.GetOccupiedPointCount()}");
        }
    }
    
    void Update()
    {
        // Test keys
        if (Input.GetKeyDown(KeyCode.G))
        {
            CreateTestGrid();
        }
        
        if (Input.GetKeyDown(KeyCode.C))
        {
            ClearAllPoints();
        }
        
        if (Input.GetKeyDown(KeyCode.R))
        {
            RefreshPointList();
        }
        
        if (Input.GetKeyDown(KeyCode.P))
        {
            PrintPointInfo();
        }
        
        // Test đặt cart tại điểm ngẫu nhiên
        if (Input.GetKeyDown(KeyCode.T))
        {
            TestPlaceCartAtRandomPoint();
        }
        
        // Test đặt cart tại điểm cụ thể
        if (Input.GetKeyDown(KeyCode.Alpha1))
        {
            TestPlaceCartAtPoint(0);
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            TestPlaceCartAtPoint(1);
        }
        
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            TestPlaceCartAtPoint(2);
        }
    }
    
    void CreateTestGrid()
    {
        if (pointManager == null) return;
        
        // Xóa grid cũ nếu có
        ClearAllPoints();
        
        // Tạo grid mới
        pointManager.CreateGridPoints(gridStartPosition, gridRows, gridCols, gridSpacing);
        
        if (showDebugInfo)
        {
            Debug.Log($"Created test grid: {gridRows}x{gridCols} at {gridStartPosition}");
        }
    }
    
    void ClearAllPoints()
    {
        if (pointManager == null) return;
        
        pointManager.ClearAllPoints();
        
        if (showDebugInfo)
        {
            Debug.Log("Cleared all placement points");
        }
    }
    
    void RefreshPointList()
    {
        if (pointManager == null) return;
        
        pointManager.FindAllPlacementPoints();
        
        if (showDebugInfo)
        {
            Debug.Log($"Refreshed point list. Found {pointManager.placementPoints.Count} points");
        }
    }
    
    void PrintPointInfo()
    {
        if (pointManager == null) return;
        
        Debug.Log("=== Placement Points Info ===");
        Debug.Log($"Total points: {pointManager.placementPoints.Count}");
        Debug.Log($"Available: {pointManager.GetAvailablePointCount()}");
        Debug.Log($"Occupied: {pointManager.GetOccupiedPointCount()}");
        
        for (int i = 0; i < pointManager.placementPoints.Count; i++)
        {
            PlacementPoint point = pointManager.placementPoints[i];
            Debug.Log($"Point {i}: {point.pointName} (ID: {point.pointID}) - {(point.isOccupied ? "Occupied" : "Available")} at {point.GetPosition()}");
        }
    }
    
    void TestPlaceCartAtRandomPoint()
    {
        if (pointManager == null || testCartItem == null || testCartItem.prefab == null)
        {
            Debug.LogWarning("Cannot test place cart: missing pointManager or testCartItem!");
            return;
        }
        
        var availablePoints = pointManager.GetAvailablePoints();
        if (availablePoints.Count == 0)
        {
            Debug.LogWarning("No available points to place cart!");
            return;
        }
        
        // Chọn điểm ngẫu nhiên
        int randomIndex = Random.Range(0, availablePoints.Count);
        PlacementPoint targetPoint = availablePoints[randomIndex];
        
        // Tạo cart
        GameObject cart = Instantiate(testCartItem.prefab);
        
        // Đặt vào điểm
        if (targetPoint.PlaceObject(cart))
        {
            Debug.Log($"Successfully placed cart at point {targetPoint.pointName}");
        }
        else
        {
            Debug.LogWarning($"Failed to place cart at point {targetPoint.pointName}");
            DestroyImmediate(cart);
        }
    }
    
    void TestPlaceCartAtPoint(int pointIndex)
    {
        if (pointManager == null || testCartItem == null || testCartItem.prefab == null)
        {
            Debug.LogWarning("Cannot test place cart: missing pointManager or testCartItem!");
            return;
        }
        
        if (pointIndex < 0 || pointIndex >= pointManager.placementPoints.Count)
        {
            Debug.LogWarning($"Invalid point index: {pointIndex}. Available points: {pointManager.placementPoints.Count}");
            return;
        }
        
        PlacementPoint targetPoint = pointManager.placementPoints[pointIndex];
        
        if (!targetPoint.CanPlaceObject())
        {
            Debug.LogWarning($"Point {targetPoint.pointName} is already occupied!");
            return;
        }
        
        // Tạo cart
        GameObject cart = Instantiate(testCartItem.prefab);
        
        // Đặt vào điểm
        if (targetPoint.PlaceObject(cart))
        {
            Debug.Log($"Successfully placed cart at point {targetPoint.pointName}");
        }
        else
        {
            Debug.LogWarning($"Failed to place cart at point {targetPoint.pointName}");
            DestroyImmediate(cart);
        }
    }
    
    void OnGUI()
    {
        if (!showDebugInfo) return;
        
        GUILayout.BeginArea(new Rect(10, 10, 300, 300));
        GUILayout.Label("Placement Point Test Controls:");
        GUILayout.Label("G - Create test grid");
        GUILayout.Label("C - Clear all points");
        GUILayout.Label("R - Refresh point list");
        GUILayout.Label("P - Print point info");
        GUILayout.Label("T - Test place cart at random point");
        GUILayout.Label("1-3 - Test place cart at specific point");
        GUILayout.Label("");
        
        if (pointManager != null)
        {
            GUILayout.Label($"Total Points: {pointManager.placementPoints.Count}");
            GUILayout.Label($"Available: {pointManager.GetAvailablePointCount()}");
            GUILayout.Label($"Occupied: {pointManager.GetOccupiedPointCount()}");
        }
        
        GUILayout.Label("");
        GUILayout.Label("Grid Settings:");
        GUILayout.Label($"Rows: {gridRows}, Cols: {gridCols}");
        GUILayout.Label($"Spacing: {gridSpacing}");
        GUILayout.Label($"Start Pos: {gridStartPosition}");
        
        GUILayout.EndArea();
    }
}
