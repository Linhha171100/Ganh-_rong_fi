using UnityEngine;

public class SimpleCameraController : MonoBehaviour
{
    [Header("Target Settings")]
    [SerializeField] private Transform target; // Player to follow
    [SerializeField] private Vector3 offset = new Vector3(0, 5, -8); // Camera offset from player
    
    [Header("Follow Settings")]
    [SerializeField] private float followSpeed = 5f; // How fast camera follows player
    [SerializeField] private float rotationSpeed = 2f; // How fast camera rotates
    
    [Header("Look Settings")]
    [SerializeField] private float mouseSensitivity = 2f; // Mouse sensitivity for camera rotation
    [SerializeField] private float minVerticalAngle = -30f; // Minimum look down angle
    [SerializeField] private float maxVerticalAngle = 60f; // Maximum look up angle
    
    private float currentRotationX = 0f;
    private float currentRotationY = 0f;
    
    void Start()
    {
        // If no target assigned, try to find player
        if (target == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                target = player.transform;
                Debug.Log("Camera found player automatically: " + player.name);
            }
            else
            {
                Debug.LogWarning("No player found with 'Player' tag! Please assign target manually.");
            }
        }
        
        // Set initial rotation
        if (target != null)
        {
            currentRotationY = target.eulerAngles.y;
            transform.rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
        }
        
        // Lock cursor for better control
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    
    void LateUpdate()
    {
        if (target == null) return;
        
        // Handle mouse input for camera rotation
        HandleMouseInput();
        
        // Calculate desired position
        Vector3 desiredPosition = CalculateDesiredPosition();
        
        // Smoothly move camera to desired position
        transform.position = Vector3.Lerp(transform.position, desiredPosition, followSpeed * Time.deltaTime);
        
        // Apply rotation
        transform.rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
    }
    
    void HandleMouseInput()
    {
        // Get mouse input
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;
        
        // Update rotation
        currentRotationY += mouseX;
        currentRotationX -= mouseY; // Inverted for natural feel
        
        // Clamp vertical rotation
        currentRotationX = Mathf.Clamp(currentRotationX, minVerticalAngle, maxVerticalAngle);
    }
    
    Vector3 CalculateDesiredPosition()
    {
        // Calculate rotation
        Quaternion rotation = Quaternion.Euler(currentRotationX, currentRotationY, 0);
        
        // Calculate position based on target position, rotation, and offset
        Vector3 desiredPosition = target.position + rotation * offset;
        
        return desiredPosition;
    }
    
    // Public method to set target (can be called from other scripts)
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
        if (target != null)
        {
            currentRotationY = target.eulerAngles.y;
        }
    }
    
    // Public method to unlock cursor (for UI interactions)
    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
    
    // Public method to lock cursor (for gameplay)
    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
}



