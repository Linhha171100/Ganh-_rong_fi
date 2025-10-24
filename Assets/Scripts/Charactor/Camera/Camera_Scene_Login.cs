using UnityEngine;

public class Camera_Scene_Login : MonoBehaviour
{
    [Header("Camera Movement Settings")]
    [Tooltip("Vị trí bắt đầu của camera")]
    public Vector3 startPosition = new Vector3(109f, 8f, 120f);
    
    [Tooltip("Vị trí đích của camera")]
    public Vector3 endPosition = new Vector3(45f, 8f, 120f);
    
    [Tooltip("Tốc độ di chuyển của camera (chậm hơn = mượt hơn)")]
    public float moveSpeed = 0.3f;  // Giảm từ 1f xuống 0.3f để chậm hơn
    
    [Tooltip("Thời gian dừng ở mỗi vị trí trước khi quay lại")]
    public float pauseDuration = 3f;  // Tăng thời gian dừng để tạo cảm giác thư thái
    
    [Tooltip("Sử dụng chuyển động mượt (SmoothDamp)")]
    public bool useSmoothMovement = true;
    
    [Tooltip("Thời gian để đạt được 63% quãng đường (càng cao càng mượt)")]
    public float smoothTime = 2f;  // Thêm tham số smoothTime
    
    [Tooltip("Tốc độ tối đa khi sử dụng SmoothDamp")]
    public float maxSpeed = 5f;
    
    private Vector3 targetPosition;
    private bool movingToEnd = true;
    private bool isPausing = false;
    private float pauseTimer = 0f;
    private Vector3 velocity = Vector3.zero;  // Velocity cho SmoothDamp
    
    void Start()
    {
        // Đặt camera ở vị trí bắt đầu
        transform.position = startPosition;
        
        // Bắt đầu di chuyển đến vị trí đích
        targetPosition = endPosition;
        
        Debug.Log($"[Camera_Scene_Login] Camera bắt đầu tại {startPosition}, di chuyển đến {endPosition}");
    }
    
    void Update()
    {
        if (isPausing)
        {
            // Đang trong thời gian dừng
            pauseTimer += Time.deltaTime;
            if (pauseTimer >= pauseDuration)
            {
                // Hết thời gian dừng, đổi hướng
                isPausing = false;
                pauseTimer = 0f;
                movingToEnd = !movingToEnd;
                
                // Cập nhật target mới
                targetPosition = movingToEnd ? endPosition : startPosition;
                
                string direction = movingToEnd ? "end position" : "start position";
                Debug.Log($"[Camera_Scene_Login] Đổi hướng, di chuyển đến {direction}");
            }
        }
        else
        {
            // Di chuyển camera
            if (useSmoothMovement)
            {
                // Sử dụng SmoothDamp để di chuyển cực kỳ mượt mà
                transform.position = Vector3.SmoothDamp(
                    transform.position, 
                    targetPosition, 
                    ref velocity, 
                    smoothTime,     // Thời gian để đạt 63% quãng đường
                    maxSpeed,       // Tốc độ tối đa
                    Time.deltaTime
                );
                
                // Kiểm tra khi đến gần target (khoảng cách < 1.0 đơn vị)
                if (Vector3.Distance(transform.position, targetPosition) < 1.0f)
                {
                    transform.position = targetPosition;
                    velocity = Vector3.zero; // Reset velocity khi đến đích
                    StartPause();
                }
            }
            else
            {
                // Di chuyển với tốc độ cố định chậm hơn
                transform.position = Vector3.MoveTowards(transform.position, targetPosition, moveSpeed * Time.deltaTime);
                
                // Kiểm tra khi đến target
                if (Vector3.Distance(transform.position, targetPosition) < 0.2f)
                {
                    StartPause();
                }
            }
        }
    }
    
    private void StartPause()
    {
        isPausing = true;
        pauseTimer = 0f;
        string currentPos = movingToEnd ? "end position" : "start position";
        Debug.Log($"[Camera_Scene_Login] Đã đến {currentPos}, dừng {pauseDuration} giây");
    }
    
    // Method để reset camera về vị trí bắt đầu
    public void ResetCamera()
    {
        transform.position = startPosition;
        targetPosition = endPosition;
        movingToEnd = true;
        isPausing = false;
        pauseTimer = 0f;
        velocity = Vector3.zero;  // Reset velocity
        Debug.Log("[Camera_Scene_Login] Camera được reset về vị trí ban đầu");
    }
    
    // Method để tạm dừng/tiếp tục di chuyển
    public void SetMovementActive(bool active)
    {
        enabled = active;
        if (active)
        {
            Debug.Log("[Camera_Scene_Login] Kích hoạt di chuyển camera");
        }
        else
        {
            Debug.Log("[Camera_Scene_Login] Tạm dừng di chuyển camera");
        }
    }
    
    // Method để thay đổi tốc độ di chuyển realtime
    public void SetMoveSpeed(float newSpeed)
    {
        moveSpeed = newSpeed;
        Debug.Log($"[Camera_Scene_Login] Tốc độ di chuyển đã thay đổi thành {newSpeed}");
    }
    
    // Method để thay đổi độ mượt mà
    public void SetSmoothness(float newSmoothTime)
    {
        smoothTime = newSmoothTime;
        Debug.Log($"[Camera_Scene_Login] Độ mượt mà đã thay đổi thành {newSmoothTime}");
    }
    
    // Hiển thị gizmos trong Scene view để debug
    void OnDrawGizmosSelected()
    {
        // Vẽ đường di chuyển
        Gizmos.color = Color.cyan;
        Gizmos.DrawLine(startPosition, endPosition);
        
        // Vẽ vị trí bắt đầu
        Gizmos.color = Color.green;
        Gizmos.DrawSphere(startPosition, 1f);
        
        // Vẽ vị trí đích
        Gizmos.color = Color.red;
        Gizmos.DrawSphere(endPosition, 1f);
        
        // Vẽ target hiện tại khi đang chạy
        if (Application.isPlaying)
        {
            Gizmos.color = Color.yellow;
            Gizmos.DrawSphere(targetPosition, 0.8f);
            
            // Vẽ vị trí hiện tại của camera
            Gizmos.color = Color.white;
            Gizmos.DrawSphere(transform.position, 0.5f);
        }
    }
}
