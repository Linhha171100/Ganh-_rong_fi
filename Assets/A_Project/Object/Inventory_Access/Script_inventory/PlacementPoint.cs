using UnityEngine;

public class PlacementPoint : MonoBehaviour
{
    [Header("Point Settings")]
    public bool isOccupied = false; // Điểm đã được sử dụng chưa
    public GameObject placedObject; // Object đã được đặt tại điểm này
    public bool showGizmos = true; // Hiển thị gizmos trong Scene view
    
    [Header("Visual Settings")]
    public Color availableColor = Color.green;
    public Color occupiedColor = Color.red;
    public Color previewColor = Color.yellow;
    public float gizmoSize = 1f;
    
    [Header("Placement Rotation")]
    public Vector3 placeRotationOffset = new Vector3(0, 0, 0); // Offset cộng thêm khi đặt
    
    [Header("Point Info")]
    public string pointName = "Placement Point";
    public int pointID = 0;
    
    private bool isInPreview = false;
    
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
            $"{pointName}\nID: {pointID}\nStatus: {(isOccupied ? "Occupied" : "Available")}");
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
}
