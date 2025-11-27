using UnityEngine;
using System;

public class PlacementPoint : MonoBehaviour
{
    public static event Action<PlacementPoint> OnHighDangerPlaced;
    [Header("Point Settings")]
    public bool isOccupied = false; // Điểm đã được sử dụng chưa
    public GameObject placedObject; // Object đã được đặt tại điểm này
    public bool showGizmos = true; // Hiển thị gizmos trong Scene view
    
    [Header("Visual Settings")]
    public Color availableColor = Color.green;
    public Color occupiedColor = Color.red;
    public Color previewColor = Color.yellow;
    public float gizmoSize = 1f;
    
    [Header("Danger Settings")]
    [Range(0, 100)]
    [Tooltip("Mức độ nguy hiểm của điểm đặt (0% - 100%).")]
    public int dangerLevelPercent = 0;
    [NonSerialized] public int defaultDangerLevelPercent = 0;
    [NonSerialized] private bool hasCapturedDefaultDanger = false;
    
    [Header("Placement Rotation")]
    public Vector3 placeRotationOffset = new Vector3(0, 0, 0); // Offset cộng thêm khi đặt
    
    [Header("Point Info")]
    public string pointName = "Placement Point";
    public int pointID = 0;
    
    private bool isInPreview = false;

    public float GetDanger01()
    {
        return dangerLevelPercent / 100f;
    }
    
    void Awake()
    {
        CaptureDefaultDangerLevel();
    }

    void Start()
    {
        // Đảm bảo có collider để detect
        if (GetComponent<Collider>() == null)
        {
            BoxCollider collider = gameObject.AddComponent<BoxCollider>();
            collider.isTrigger = true;
            collider.size = Vector3.one * 2f; // Kích thước phù hợp
        }
    }

    public void EnsureDefaultDangerInitialized()
    {
        if (!hasCapturedDefaultDanger)
        {
            CaptureDefaultDangerLevel();
        }
    }

    private void CaptureDefaultDangerLevel()
    {
        defaultDangerLevelPercent = dangerLevelPercent;
        hasCapturedDefaultDanger = true;
    }

#if UNITY_EDITOR
    void OnValidate()
    {
        if (!Application.isPlaying)
            CaptureDefaultDangerLevel();
    }
#endif
    
    public bool CanPlaceObject()
    {
        return !isOccupied;
    }
    
    public bool PlaceObject(GameObject objectToPlace)
    {
        if (isOccupied || objectToPlace == null)
        {
            return false;
        }
        
        // Đặt object tại vị trí điểm
        objectToPlace.transform.position = transform.position;
        // Giữ nguyên rotation đã được set bởi hệ thống đặt (không chỉnh tại đây)
        
        // Lưu reference
        placedObject = objectToPlace;
        isOccupied = true;
        
        Debug.Log($"Placed object at point {pointName} (ID: {pointID})");

        // Thông báo cho NPC nếu đây là điểm 100% nguy hiểm
        if (dangerLevelPercent >= 100)
        {
            OnHighDangerPlaced?.Invoke(this);
        }
        return true;
    }
    
    public bool RemoveObject()
    {
        if (!isOccupied || placedObject == null)
        {
            return false;
        }
        
        // Xóa object
        DestroyImmediate(placedObject);
        placedObject = null;
        isOccupied = false;
        
        Debug.Log($"Removed object from point {pointName} (ID: {pointID})");
        return true;
    }
    
    public void SetPreviewMode(bool preview)
    {
        isInPreview = preview;
    }
    
    public Vector3 GetPosition()
    {
        return transform.position;
    }
    
    public Quaternion GetRotation()
    {
        return transform.rotation;
    }
    
    // Gizmos để hiển thị trong Scene view
    void OnDrawGizmos()
    {
        if (!showGizmos) return;
        
        // Chọn màu dựa trên trạng thái
        Color gizmoColor;
        if (isInPreview)
        {
            gizmoColor = previewColor;
        }
        else if (isOccupied)
        {
            gizmoColor = occupiedColor;
        }
        else
        {
            gizmoColor = availableColor;
        }
        
        Gizmos.color = gizmoColor;
        
        // Vẽ sphere tại vị trí điểm
        Gizmos.DrawWireSphere(transform.position, gizmoSize);
        
        // Vẽ cube nhỏ ở giữa
        Gizmos.DrawCube(transform.position, Vector3.one * 0.2f);
        
        // Vẽ line chỉ hướng
        Gizmos.DrawRay(transform.position, transform.forward * gizmoSize);

        // Vẽ vòng màu biểu thị mức độ nguy hiểm (xanh -> đỏ theo %)
        Color dangerColor = Color.Lerp(Color.green, Color.red, GetDanger01());
        Gizmos.color = dangerColor;
        Gizmos.DrawWireSphere(transform.position, gizmoSize * 1.1f);
    }
    
    void OnDrawGizmosSelected()
    {
        if (!showGizmos) return;
        
        // Hiển thị thông tin khi được chọn
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position, gizmoSize * 1.2f);
        
        // Vẽ text label (chỉ trong Scene view)
        #if UNITY_EDITOR
        UnityEditor.Handles.Label(transform.position + Vector3.up * 0.5f, 
            $"{pointName}\nID: {pointID}\nStatus: {(isOccupied ? "Occupied" : "Available")}\nDanger: {dangerLevelPercent}%");
        #endif
    }
    
    // Trigger events để detect khi có object khác vào vùng
    void OnTriggerEnter(Collider other)
    {
        // Có thể thêm logic để detect collision với objects khác
        if (other.gameObject != placedObject)
        {
            // Logic xử lý khi có object khác vào vùng điểm
        }
    }
    
    void OnTriggerExit(Collider other)
    {
        // Logic xử lý khi object rời khỏi vùng điểm
    }
    
    // Xóa object theo runtime, an toàn trong Play Mode
    public bool RemoveObjectRuntime()
    {
        if (!isOccupied || placedObject == null)
        {
            return false;
        }
        Destroy(placedObject);
        placedObject = null;
        isOccupied = false;
        Debug.Log($"Runtime removed object at point {pointName} (ID: {pointID})");
        return true;
    }
}
