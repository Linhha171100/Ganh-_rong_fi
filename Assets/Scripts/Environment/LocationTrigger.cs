using UnityEngine;
using TMPro;

public class LocationTrigger : MonoBehaviour
{
    [Header("Location Settings")]
    [Tooltip("Tên địa điểm sẽ hiển thị")]
    public string locationName = "VTC Academy";
    
    [Header("Display Settings")]
    [Tooltip("Thời gian hiển thị tên địa điểm (giây)")]
    public float displayDuration = 3f;
    
    [Tooltip("Có hiển thị ngay khi vào không?")]
    public bool showOnEnter = true;
    
    [Tooltip("Có ẩn khi ra khỏi vùng không?")]
    public bool hideOnExit = true;

    private LocationDisplay locationDisplay;
    private bool playerInside = false;

    void Start()
    {
        // Tìm LocationDisplay trong scene
        locationDisplay = FindObjectOfType<LocationDisplay>();
        
        if (locationDisplay == null)
        {
            Debug.LogWarning($"LocationTrigger ({gameObject.name}): Không tìm thấy LocationDisplay trong scene!");
        }

        // Đảm bảo có Collider và là Trigger
        Collider col = GetComponent<Collider>();
        if (col == null)
        {
            Debug.LogWarning($"LocationTrigger ({gameObject.name}): Không có Collider component!");
        }
        else if (!col.isTrigger)
        {
            Debug.LogWarning($"LocationTrigger ({gameObject.name}): Collider chưa được set là Trigger!");
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Kiểm tra xem có phải player không
        if (IsPlayer(other))
        {
            playerInside = true;
            Debug.Log($"Player entered location: {locationName}");
            
            if (showOnEnter && locationDisplay != null)
            {
                locationDisplay.ShowLocation(locationName, displayDuration);
            }
        }
    }

    void OnTriggerExit(Collider other)
    {
        // Kiểm tra xem có phải player không
        if (IsPlayer(other))
        {
            playerInside = false;
            Debug.Log($"Player exited location: {locationName}");
            
            if (hideOnExit && locationDisplay != null)
            {
                locationDisplay.HideLocation();
            }
        }
    }

    // Kiểm tra xem object có phải player không
    bool IsPlayer(Collider other)
    {
        // Kiểm tra theo tag
        if (other.CompareTag("Player"))
            return true;
            
        // Kiểm tra theo tên
        if (other.name.ToLower().Contains("player"))
            return true;
            
        // Kiểm tra component CharacterController hoặc các component player khác
        if (other.GetComponent<CharacterController>() != null)
            return true;
            
        return false;
    }

    // Method để thay đổi tên địa điểm runtime
    public void SetLocationName(string newName)
    {
        locationName = newName;
    }

    // Method để hiển thị manual
    public void ShowLocationManual()
    {
        if (locationDisplay != null)
        {
            locationDisplay.ShowLocation(locationName, displayDuration);
        }
    }

    void OnDrawGizmos()
    {
        // Vẽ gizmo để dễ nhìn trigger area
        Collider col = GetComponent<Collider>();
        if (col != null)
        {
            Gizmos.color = playerInside ? Color.green : Color.yellow;
            Gizmos.matrix = transform.localToWorldMatrix;
            
            if (col is BoxCollider)
            {
                BoxCollider boxCol = col as BoxCollider;
                Gizmos.DrawWireCube(boxCol.center, boxCol.size);
            }
            else
            {
                Gizmos.DrawWireCube(Vector3.zero, Vector3.one);
            }
        }
    }
}