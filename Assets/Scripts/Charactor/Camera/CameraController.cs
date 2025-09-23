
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

    [Tooltip("Enable to move the camera by holding the right mouse button. Does not work with joysticks.")]
    public bool clickToMoveCamera = false;
    [Tooltip("Enable zoom in/out when scrolling the mouse wheel. Does not work with joysticks.")]
    public bool canZoom = true;
    [Space]
    [Tooltip("The higher it is, the faster the camera moves. It is recommended to increase this value for games that uses joystick.")]
    public float sensitivity = 5f;

    [Tooltip("Camera Y rotation limits. The X axis is the maximum it can go up and the Y axis is the maximum it can go down.")]
    public Vector2 cameraLimit = new Vector2(-45, 50);

    [Tooltip("Tham chiếu trực tiếp đến player transform")]
    public Transform targetPlayer;

    [Header("Cursor Control")]
    [Tooltip("Phím để toggle hiển thị/ẩn chuột")]
    public KeyCode toggleCursorKey = KeyCode.Tab;
    [Tooltip("Chế độ giữ phím: true = giữ phím để hiển thị cursor, false = nhấn để toggle")]
    public bool holdToShowCursor = false;

    float mouseX;
    float mouseY;
    float offsetDistanceY;
    bool isCursorVisible = false; // Trạng thái hiển thị chuột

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
        if (player != null)
        {
            offsetDistanceY = transform.position.y - player.position.y;
        }
        else
        {
            Debug.LogWarning("CameraController: Không tìm thấy player! Hãy gán targetPlayer trong Inspector hoặc đảm bảo có GameObject với tag 'Player'");
        }

        // Lock and hide cursor with option isn't checked
        if (!clickToMoveCamera)
        {
            SetCursorState(false); // Sử dụng method mới
        }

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
        if (holdToShowCursor)
        {
            // Chế độ giữ phím: hiển thị cursor khi giữ phím, ẩn khi thả
            bool isKeyHeld = Input.GetKey(toggleCursorKey);
            
            if (isKeyHeld && !isCursorVisible)
            {
                SetCursorState(true);
                Debug.Log("Cursor shown (holding key)");
            }
            else if (!isKeyHeld && isCursorVisible)
            {
                SetCursorState(false);
                Debug.Log("Cursor hidden (released key)");
            }
        }
        else
        {
            // Chế độ toggle: nhấn phím để chuyển đổi trạng thái
            if (Input.GetKeyDown(toggleCursorKey))
            {
                ToggleCursor();
            }
        }
    }


   
    private void FixedUpdate() {
        // Kiểm tra nếu player tồn tại
        if (player == null)
        {
            return;
        }

        // Follow player - camera offset
        Vector3 targetPos = player.position + new Vector3(0, offsetDistanceY, 0);
        transform.position = Vector3.Lerp(transform.position, targetPos, Time.deltaTime * 5f);


        // Set camera zoom when mouse wheel is scrolled
        if (canZoom && Input.GetAxis("Mouse ScrollWheel") != 0)
            Camera.main.fieldOfView -= Input.GetAxis("Mouse ScrollWheel") * sensitivity * 2;
        // You can use Mathf.Clamp to set limits on the field of view

        // Checker for right click to move camera
        if (clickToMoveCamera)
            if (Input.GetAxisRaw("Fire2") == 0)
                return;

        // Chỉ cho phép di chuyển camera khi cursor không hiển thị
        if (isCursorVisible)
            return;

        

        // Calculate new position
        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        mouseY += Input.GetAxis("Mouse Y") * sensitivity;
        // Apply camera limts
        mouseY = Mathf.Clamp(mouseY, cameraLimit.x, cameraLimit.y);

        Quaternion targetRotation = Quaternion.Euler(-mouseY, mouseX, 0);
        transform.rotation = Quaternion.Lerp(transform.rotation, targetRotation, Time.deltaTime * 5f);
    }
}

