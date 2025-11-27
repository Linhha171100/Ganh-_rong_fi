using System.Collections.Generic;
using UnityEngine;

public class PlacementPointManager : MonoBehaviour
{
    [Header("Point Management")]
    public List<PlacementPoint> placementPoints = new List<PlacementPoint>();
    public bool autoFindPoints = true; // Tự động tìm tất cả PlacementPoint trong scene
    
    [Header("Display Settings")]
    public bool showAllGizmos = true;
    public bool showPointInfo = true;
    
    [Header("Debug")]
    public bool enableDebugLogs = true;
    
    private static PlacementPointManager instance;
    public static PlacementPointManager Instance
    {
        get
        {
            if (instance == null)
            {
                instance = FindObjectOfType<PlacementPointManager>();
            }
            return instance;
        }
    }

    public void SetAllDangerLevels(int targetPercent)
    {
        int clampedValue = Mathf.Clamp(targetPercent, 0, 100);

        if (placementPoints.Count == 0 && autoFindPoints)
        {
            FindAllPlacementPoints();
        }

        foreach (PlacementPoint point in placementPoints)
        {
            point.EnsureDefaultDangerInitialized();

            if (point.dangerLevelPercent != clampedValue)
            {
                point.dangerLevelPercent = clampedValue;
            }
        }

        if (enableDebugLogs)
        {
            Debug.Log($"All placement point danger levels set to {clampedValue}%");
        }
    }

    public void ResetAllDangerLevelsToDefault()
    {
        if (placementPoints.Count == 0 && autoFindPoints)
        {
            FindAllPlacementPoints();
        }

        foreach (PlacementPoint point in placementPoints)
        {
            point.EnsureDefaultDangerInitialized();
            if (point.dangerLevelPercent != point.defaultDangerLevelPercent)
            {
                point.dangerLevelPercent = point.defaultDangerLevelPercent;
            }
        }

        if (enableDebugLogs)
        {
            Debug.Log("All placement point danger levels reset to their defaults");
        }
    }
    
    void Awake()
    {
        // Singleton pattern
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else if (instance != this)
        {
            Destroy(gameObject);
            return;
        }
    }
    
    void Start()
    {
        if (autoFindPoints)
        {
            FindAllPlacementPoints();
        }
        
        // Cập nhật gizmo settings cho tất cả điểm
        UpdateAllPointGizmos();
        
        if (enableDebugLogs)
        {
            Debug.Log($"PlacementPointManager initialized with {placementPoints.Count} points");
        }
    }
    
    public void FindAllPlacementPoints()
    {
        placementPoints.Clear();
        PlacementPoint[] foundPoints = FindObjectsOfType<PlacementPoint>();
        
        foreach (PlacementPoint point in foundPoints)
        {
            if (!placementPoints.Contains(point))
            {
                placementPoints.Add(point);
                point.EnsureDefaultDangerInitialized();
            }
        }
        
        // Sắp xếp theo ID nếu có
        placementPoints.Sort((a, b) => a.pointID.CompareTo(b.pointID));
        
        if (enableDebugLogs)
        {
            Debug.Log($"Found {placementPoints.Count} placement points in scene");
        }
    }
    
    public void AddPlacementPoint(PlacementPoint point)
    {
        if (point != null && !placementPoints.Contains(point))
        {
            placementPoints.Add(point);
            if (enableDebugLogs)
            {
                Debug.Log($"Added placement point: {point.pointName} (ID: {point.pointID})");
            }
        }
    }
    
    public void RemovePlacementPoint(PlacementPoint point)
    {
        if (placementPoints.Contains(point))
        {
            placementPoints.Remove(point);
            if (enableDebugLogs)
            {
                Debug.Log($"Removed placement point: {point.pointName} (ID: {point.pointID})");
            }
        }
    }
    
    public PlacementPoint GetNearestAvailablePoint(Vector3 position)
    {
        PlacementPoint nearestPoint = null;
        float nearestDistance = float.MaxValue;
        
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.CanPlaceObject())
            {
                float distance = Vector3.Distance(position, point.GetPosition());
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestPoint = point;
                }
            }
        }
        
        return nearestPoint;
    }
    
    public PlacementPoint GetPointByID(int id)
    {
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.pointID == id)
            {
                return point;
            }
        }
        return null;
    }
    
    public PlacementPoint GetPointByName(string name)
    {
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.pointName == name)
            {
                return point;
            }
        }
        return null;
    }
    
    public List<PlacementPoint> GetAvailablePoints()
    {
        List<PlacementPoint> availablePoints = new List<PlacementPoint>();
        
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.CanPlaceObject())
            {
                availablePoints.Add(point);
            }
        }
        
        return availablePoints;
    }
    
    public List<PlacementPoint> GetOccupiedPoints()
    {
        List<PlacementPoint> occupiedPoints = new List<PlacementPoint>();
        
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.isOccupied)
            {
                occupiedPoints.Add(point);
            }
        }
        
        return occupiedPoints;
    }
    
    public int GetAvailablePointCount()
    {
        int count = 0;
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.CanPlaceObject())
            {
                count++;
            }
        }
        return count;
    }
    
    public int GetOccupiedPointCount()
    {
        int count = 0;
        foreach (PlacementPoint point in placementPoints)
        {
            if (point.isOccupied)
            {
                count++;
            }
        }
        return count;
    }
    
    public void ClearAllPoints()
    {
        foreach (PlacementPoint point in placementPoints)
        {
            point.RemoveObject();
        }
        
        if (enableDebugLogs)
        {
            Debug.Log("Cleared all placement points");
        }
    }
    
    public void UpdateAllPointGizmos()
    {
        foreach (PlacementPoint point in placementPoints)
        {
            point.showGizmos = showAllGizmos;
        }
    }
    
    // Method để tạo điểm đặt tự động theo grid
    public void CreateGridPoints(Vector3 startPosition, int rows, int cols, float spacing)
    {
        for (int row = 0; row < rows; row++)
        {
            for (int col = 0; col < cols; col++)
            {
                Vector3 position = startPosition + new Vector3(col * spacing, 0, row * spacing);
                CreatePlacementPoint(position, $"Grid_{row}_{col}", row * cols + col);
            }
        }
        
        if (enableDebugLogs)
        {
            Debug.Log($"Created {rows * cols} grid points");
        }
    }
    
    public PlacementPoint CreatePlacementPoint(Vector3 position, string name, int id)
    {
        GameObject pointObj = new GameObject($"PlacementPoint_{name}");
        pointObj.transform.position = position;
        
        PlacementPoint point = pointObj.AddComponent<PlacementPoint>();
        point.pointName = name;
        point.pointID = id;
        
        AddPlacementPoint(point);
        
        return point;
    }
    
    void OnDrawGizmos()
    {
        if (!showPointInfo) return;
        
        // Vẽ thông tin tổng quan
        Gizmos.color = Color.cyan;
        Gizmos.DrawWireCube(transform.position, Vector3.one * 0.5f);
        
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 1f, 
            $"Placement Points: {placementPoints.Count}\nAvailable: {GetAvailablePointCount()}\nOccupied: {GetOccupiedPointCount()}");
        #endif
    }
}
