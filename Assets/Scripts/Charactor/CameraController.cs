
using Unity.VisualScripting;
using UnityEngine;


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

   [Header("Smooth Settings")]
    public float smoothSpeed = 5f;
    Vector3 velocity = Vector3.zero; 


    float mouseX;
    float mouseY;
    float offsetDistanceY;

    Transform player;

    void Start()
    {
        if (targetPlayer != null)
        {
            player = targetPlayer;
        }
        else
        {
            GameObject foundPlayer = GameObject.FindWithTag("Player");
            if (foundPlayer != null)
            {
                player = foundPlayer.transform;
            }
        }

        if (player != null)
        {
            offsetDistanceY = transform.position.y - player.position.y;
        }
        else
        {
            Debug.LogWarning("CameraController: Không tìm thấy player!");
        }

        if (!clickToMoveCamera)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        }
    }

    void Update()
    {
        // chỉ xử lý input
        if (clickToMoveCamera && Input.GetAxisRaw("Fire2") == 0)
            return;

        mouseX += Input.GetAxis("Mouse X") * sensitivity;
        mouseY += Input.GetAxis("Mouse Y") * sensitivity;
        mouseY = Mathf.Clamp(mouseY, cameraLimit.x, cameraLimit.y);

        if (canZoom && Input.GetAxis("Mouse ScrollWheel") != 0)
            Camera.main.fieldOfView -= Input.GetAxis("Mouse ScrollWheel") * sensitivity * 2;
    }

    void LateUpdate()
{
    if (player == null) return;

    // Follow player với SmoothDamp
    Vector3 targetPos = player.position + new Vector3(0, offsetDistanceY, 0);
    transform.position = Vector3.SmoothDamp(
        transform.position,
        targetPos,
        ref velocity,
        0.1f // smooth time, có thể chỉnh 0.05 - 0.2 cho mượt
    );

    // Rotation mượt với Lerp
    Quaternion targetRotation = Quaternion.Euler(-mouseY, mouseX, 0);
    transform.rotation = Quaternion.Lerp(
        transform.rotation,
        targetRotation,
        Time.deltaTime * smoothSpeed
    );
}

    
}