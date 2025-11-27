
using Unity.VisualScripting;
using UnityEngine;

/*
    This file has a commented version with details about how each line works. 
    The commented version contains code that is easier and simpler to read. This file is minified.
*/

/// <summary>
/// Camera movement script for third person games.
/// This Script should not be applied to the camera! It is attached to an empty object and inside
/// it (as a child object) should be your game's MainCamera.
/// </summary>
public class CameraController : MonoBehaviour
{

    [Tooltip("Enable zoom in/out when scrolling the mouse wheel.")]
    public bool canZoom = true;
    [Space]
    [Tooltip("Khoảng cách camera từ nhân vật")]
    public float cameraDistance = 5f;
    [Tooltip("Độ cao camera so với nhân vật")]
    public float cameraHeight = 2f;
    [Tooltip("Tốc độ camera theo dõi nhân vật")]
    public float followSpeed = 5f;
    [Tooltip("Độ nhạy khi quay camera bằng chuột (ngang)")]
    public float mouseSensitivityX = 2f;
    [Tooltip("Độ nhạy khi quay camera bằng chuột (dọc)")]
    public float mouseSensitivityY = 2f;
    [Tooltip("Zoom sensitivity when using mouse wheel")]
    public float zoomSensitivity = 1f;
    [Tooltip("Khoảng cách zoom tối thiểu")]
    public float minDistance = 2f;
    [Tooltip("Khoảng cách zoom tối đa")]
    public float maxDistance = 10f;
    [Tooltip("Góc nhìn dọc tối thiểu (độ)")]
    public float minVerticalAngle = -30f;
    [Tooltip("Góc nhìn dọc tối đa (độ)")]
    public float maxVerticalAngle = 60f;
    [Tooltip("Tốc độ mượt của camera (càng cao càng mượt)")]
    public float smoothTime = 0.3f;
    [Tooltip("Tốc độ camera quay theo nhân vật (0 = không quay, 1 = quay ngay lập tức)")]
    public float followRotationSpeed = 2f;
    [Tooltip("Khóa góc nhìn dọc (chỉ cho phép quay ngang)")]
    public bool lockVerticalAngle = false;

    [Tooltip("Tham chiếu trực tiếp đến player transform")]
    public Transform targetPlayer;

    [Header("Cursor Control")]
    [Tooltip("Phím để bật/tắt hiển thị chuột")]
    public KeyCode toggleCursorKey = KeyCode.Tab;

    bool isCursorVisible = true; // Trạng thái hiển thị chuột
    bool isCameraLocked = false;
    bool cursorStateBeforeLock = true;
    Transform player;
    float currentYaw = 0f; // Góc quay ngang
    float currentPitch = 20f; // Góc quay dọc (mặc định nhìn hơi xuống)
    float currentDistance; // Khoảng cách hiện tại
    
    // Biến cho SmoothDamp
    Vector3 positionVelocity = Vector3.zero;

    void Start()
    {
        // Ưu tiên sử dụng target được gán trực tiếp
        if (targetPlayer != null)
        {
            player = targetPlayer;
        }
        else
        {
            // Fallback: tìm player theo tag
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        // Kiểm tra nếu tìm thấy player
        if (player == null)
        {
            Debug.LogWarning("CameraController: Không tìm thấy player! Hãy gán targetPlayer trong Inspector hoặc đảm bảo có GameObject với tag 'Player'");
        }

        // Khởi tạo khoảng cách camera
        currentDistance = cameraDistance;

        // Khởi tạo góc quay camera theo hướng nhân vật (nếu có)
        if (player != null)
        {
            currentYaw = player.eulerAngles.y;
        }

        // Show cursor by default
        SetCursorState(true);
    }

    // Method để toggle trạng thái cursor
    void ToggleCursor()
    {
        isCursorVisible = !isCursorVisible;
        SetCursorState(isCursorVisible);
        Debug.Log($"Cursor visible: {isCursorVisible}");
    }

    // Method để set trạng thái cursor
    void SetCursorState(bool visible)
    {
        isCursorVisible = visible;
        if (visible)
        {
            UnityEngine.Cursor.lockState = CursorLockMode.None;
            UnityEngine.Cursor.visible = true;
        }
        else
        {
            UnityEngine.Cursor.lockState = CursorLockMode.Locked;
            UnityEngine.Cursor.visible = false;
        }
    }

    void Update()
    {
        // Nhấn phím để bật/tắt cursor
        if (Input.GetKeyDown(toggleCursorKey) && !isCameraLocked)
        {
            ToggleCursor();
        }

        // Xử lý input chuột để quay camera (chỉ khi cursor bị khóa)
        if (!isCursorVisible && !isCameraLocked && player != null)
        {
            // Đọc input chuột
            float mouseX = Input.GetAxis("Mouse X") * mouseSensitivityX;
            float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivityY;

            // Cập nhật góc quay
            currentYaw += mouseX;
            
            // Chỉ cập nhật góc dọc nếu không bị khóa
            if (!lockVerticalAngle)
            {
                currentPitch -= mouseY; // Trừ để đảo ngược (kéo lên = nhìn lên)
                // Giới hạn góc quay dọc
                currentPitch = Mathf.Clamp(currentPitch, minVerticalAngle, maxVerticalAngle);
            }
        }
        // Nếu không có input chuột, camera tự động quay theo hướng nhân vật
        else if (player != null && followRotationSpeed > 0 && !isCameraLocked)
        {
            // Lấy hướng nhân vật đang quay
            float targetYaw = player.eulerAngles.y;
            
            // Tính toán góc quay mượt mà
            float angleDifference = Mathf.DeltaAngle(currentYaw, targetYaw);
            currentYaw += angleDifference * followRotationSpeed * Time.deltaTime;
        }

        // Xử lý zoom
        if (canZoom && Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            currentDistance -= Input.GetAxis("Mouse ScrollWheel") * zoomSensitivity;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
        }
    }



    private void LateUpdate()
    {
        // Kiểm tra nếu player tồn tại
        if (player == null)
        {
            return;
        }

        // Tính toán vị trí camera dựa trên góc quay và khoảng cách
        // Chuyển đổi góc quay thành vector hướng
        float radYaw = currentYaw * Mathf.Deg2Rad;
        float radPitch = currentPitch * Mathf.Deg2Rad;

        // Tính toán offset camera từ nhân vật
        Vector3 offset = new Vector3(
            Mathf.Sin(radYaw) * Mathf.Cos(radPitch) * currentDistance,
            Mathf.Sin(radPitch) * currentDistance + cameraHeight,
            Mathf.Cos(radYaw) * Mathf.Cos(radPitch) * currentDistance
        );

        // Vị trí mục tiêu của camera
        Vector3 targetPos = player.position + offset;

        // Di chuyển camera mượt mà đến vị trí mục tiêu bằng SmoothDamp
        transform.position = Vector3.SmoothDamp(transform.position, targetPos, ref positionVelocity, smoothTime);

        // Camera luôn nhìn về phía nhân vật
        Vector3 lookDirection = player.position - transform.position;
        if (lookDirection != Vector3.zero)
        {
            Quaternion targetRotation = Quaternion.LookRotation(lookDirection);
            // Sử dụng Slerp với tốc độ mượt hơn
            transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, Time.deltaTime * followSpeed);
        }
    }
    
    public void SetTarget(Transform newTarget)
{
    player = newTarget;
    targetPlayer = newTarget;
}

    public void LockCamera()
    {
        if (isCameraLocked)
            return;

        isCameraLocked = true;
        cursorStateBeforeLock = isCursorVisible;
        SetCursorState(true);
    }

    public void UnlockCamera()
    {
        if (!isCameraLocked)
            return;

        isCameraLocked = false;
        SetCursorState(cursorStateBeforeLock);
    }

    public bool IsCameraLocked()
    {
        return isCameraLocked;
    }

}

