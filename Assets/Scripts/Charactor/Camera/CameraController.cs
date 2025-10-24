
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
    [Tooltip("Fixed camera angle (rotation) that will not change during gameplay")]
    public Vector3 fixedCameraRotation = new Vector3(0, 0, 0);
    [Tooltip("Camera offset from player position (X, Y, Z)")]
    public Vector3 cameraOffset = new Vector3(0, 5, -10);
    [Tooltip("Speed of camera following player on X-axis")]
    public float followSpeed = 5f;
    [Tooltip("Zoom sensitivity when using mouse wheel")]
    public float zoomSensitivity = 10f;

    [Tooltip("Tham chiếu trực tiếp đến player transform")]
    public Transform targetPlayer;

    [Header("Cursor Control")]
    [Tooltip("Phím để bật/tắt hiển thị chuột")]
    public KeyCode toggleCursorKey = KeyCode.Tab;

    bool isCursorVisible = true; // Trạng thái hiển thị chuột
    Transform player;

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

        // Set camera to fixed rotation
        transform.rotation = Quaternion.Euler(fixedCameraRotation);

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
        if (Input.GetKeyDown(toggleCursorKey))
        {
            ToggleCursor();
        }
    }



    private void FixedUpdate()
    {
        // Kiểm tra nếu player tồn tại
        if (player == null)
        {
            return;
        }

        // Camera chỉ di chuyển theo trục X của nhân vật, giữ nguyên Y và Z
        Vector3 targetPos = new Vector3(
            player.position.x + cameraOffset.x,  // Theo trục X của nhân vật
            cameraOffset.y,                      // Giữ nguyên độ cao cố định
            cameraOffset.z                       // Giữ nguyên khoảng cách Z cố định
        );

        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * followSpeed);

        // Giữ camera ở góc cố định
        transform.rotation = Quaternion.Euler(fixedCameraRotation);

        // Set camera zoom when mouse wheel is scrolled
        if (canZoom && Input.GetAxis("Mouse ScrollWheel") != 0)
        {
            Camera.main.fieldOfView -= Input.GetAxis("Mouse ScrollWheel") * zoomSensitivity;
            // Giới hạn zoom (Field of View từ 20 đến 80 độ)
            Camera.main.fieldOfView = Mathf.Clamp(Camera.main.fieldOfView, 20f, 80f);
        }
    }
    
    public void SetTarget(Transform newTarget)
{
    player = newTarget;
    targetPlayer = newTarget;
}

}

