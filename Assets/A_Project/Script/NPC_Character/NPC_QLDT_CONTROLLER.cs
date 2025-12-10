using UnityEngine;

public class NPC_QLDT_CONTROLLER : MonoBehaviour
{
    

    [Header("Movement Settings")]
    public float moveSpeed = 3.5f;
    public float arriveDistance = 0.5f;

    [Header("Target State")]
    public PlacementPoint currentTargetPoint;

    private float baseY; // giữ nguyên trục Y
    [Header("Filters")]
    [Tooltip("Chỉ xử lý khi object đặt có tag này. Để trống để bỏ qua kiểm tra tag.")]
    public string ganhRongTag = ""; // ví dụ: "Ganhrong"
    private bool aiEnabled = false;
    
    [Header("Raycast Settings")]
    [Tooltip("Đưa NPC sang layer Ignore Raycast để không chặn chuột.")]
    public bool moveToIgnoreRaycastLayer = true;
    private int originalLayer;

    [Header("Axis Locks")]
    [Tooltip("Giữ Y cố định khi di chuyển tới/khỏi mục tiêu")] public bool lockYPosition = true;
    [Tooltip("Khóa xoay Rigidbody X/Z để không bị ngã")] public bool freezeRigidBodyRotationXZ = true;
    private Rigidbody cachedRb;

    private enum AiState { Idle, GoingToTarget, ReturningHome }
    private AiState state = AiState.Idle;
    private Vector3 homePosition;
    
    [Header("Rotation Target")]
    [Tooltip("Transform sẽ được xoay (để trống dùng chính GameObject này)")]
    public Transform rotationTarget;
    [Tooltip("Xoay theo localRotation của target thay vì rotation thế giới")]
    public bool useLocalRotation = true;
    [Tooltip("Giữ trục Z cố định về giá trị ban đầu khi về nhà và (tùy chọn) khi di chuyển")]
    public bool lockZToInitial = true;
    private Quaternion initialLocalRotation;
    private Quaternion initialWorldRotation;
    private float initialLocalZSigned;
    private float initialWorldZSigned;

    // Không tự ý chỉnh collider ở đây để tránh xung đột với điều khiển nhân vật

    private void start()
    {
        // Đặt layer ban đầu
        if (gameObject.layer != 2) // Ignore Raycast
        {
            originalLayer = gameObject.layer;
        }
        else
        {
            originalLayer = 0; // Lưu layer gốc nếu đã là Ignore Raycast
        }
    }

    private void OnEnable()
    {
        PlacementPoint.OnHighDangerPlaced += HandleHighDangerPlaced;
        baseY = transform.position.y;
        originalLayer = gameObject.layer;
        if (moveToIgnoreRaycastLayer)
        {
            gameObject.layer = 2; // Ignore Raycast
        }
        cachedRb = GetComponent<Rigidbody>();
        if (cachedRb != null && freezeRigidBodyRotationXZ)
        {
            cachedRb.freezeRotation = true; // full freeze rotation for safety
        }
        homePosition = transform.position;
        if (rotationTarget == null) rotationTarget = transform;
        initialLocalRotation = rotationTarget.localRotation;
        initialWorldRotation = rotationTarget.rotation;
        initialLocalZSigned = ToSignedAngle(rotationTarget.localEulerAngles.z);
        initialWorldZSigned = ToSignedAngle(rotationTarget.eulerAngles.z);
    }

    private void OnDisable()
    {
        PlacementPoint.OnHighDangerPlaced -= HandleHighDangerPlaced;
        // Khôi phục layer ban đầu
        gameObject.layer = originalLayer;
    }

    private void HandleHighDangerPlaced(PlacementPoint point)
    {
        if (point == null) return;
        if (!point.isOccupied) return;
        if (point.placedObject == null) return;
        {
            if (!string.IsNullOrEmpty(ganhRongTag))
            {
                if (!point.placedObject.CompareTag(ganhRongTag))
                {
                    return;
                }
            }
            currentTargetPoint = point;
            aiEnabled = true;
            state = AiState.GoingToTarget;
        }
    }

    void Update()
    {
        // Di chuyển tới điểm mục tiêu nếu có
        if (aiEnabled)
        {
            Vector3 targetPos;
            if (state == AiState.GoingToTarget)
            {
                // Hủy nếu mục tiêu không còn hợp lệ
                if (currentTargetPoint == null || !currentTargetPoint.isOccupied || currentTargetPoint.placedObject == null)
                {
                    currentTargetPoint = null;
                    aiEnabled = false;
                    state = AiState.Idle;
                    return;
                }
                targetPos = currentTargetPoint.GetPosition();
            }
            else if (state == AiState.ReturningHome)
            {
                targetPos = homePosition;
            }
            else
            {
                return;
            }
            Vector3 currentPos = transform.position;
            Vector3 flatCurrent = new Vector3(currentPos.x, 0f, currentPos.z);
            Vector3 flatTarget = new Vector3(targetPos.x, 0f, targetPos.z);
            Vector3 flatDir = (flatTarget - flatCurrent);

            float distance = flatDir.magnitude;
            if (distance > arriveDistance)
            {
                Vector3 step = flatDir.normalized * moveSpeed * Time.deltaTime;
                float y = lockYPosition ? baseY : currentPos.y;
                Vector3 newPos = new Vector3(currentPos.x + step.x, y, currentPos.z + step.z);
                transform.position = newPos;

                if (flatDir.sqrMagnitude > 0.0001f)
                {
                    float targetYaw = Mathf.Atan2(flatDir.x, flatDir.z) * Mathf.Rad2Deg;
                    Quaternion yawRotWorld = Quaternion.AngleAxis(targetYaw, Vector3.up);
                    // Apply yaw around world Y while preserving initial tilt
                    Quaternion desiredWorld = yawRotWorld * initialWorldRotation;
                    if (useLocalRotation)
                    {
                        Quaternion parentWorld = rotationTarget.parent ? rotationTarget.parent.rotation : Quaternion.identity;
                        Quaternion desiredLocal = Quaternion.Inverse(parentWorld) * desiredWorld;
                        Quaternion slerped = Quaternion.Slerp(rotationTarget.localRotation, desiredLocal, 0.2f);
                        if (lockZToInitial)
                        {
                            Vector3 e = slerped.eulerAngles;
                            slerped = Quaternion.Euler(e.x, e.y, initialLocalZSigned);
                        }
                        rotationTarget.localRotation = slerped;
                    }
                    else
                    {
                        Quaternion slerped = Quaternion.Slerp(rotationTarget.rotation, desiredWorld, 0.2f);
                        if (lockZToInitial)
                        {
                            Vector3 e = slerped.eulerAngles;
                            slerped = Quaternion.Euler(e.x, e.y, initialWorldZSigned);
                        }
                        rotationTarget.rotation = slerped;
                    }
                }
            }
            else
            {
                if (state == AiState.GoingToTarget)
                {
                    // Đã tới: nếu còn gánh rong, xóa và giải phóng điểm
                    if (currentTargetPoint != null && currentTargetPoint.isOccupied && currentTargetPoint.placedObject != null)
                    {
                        currentTargetPoint.RemoveObjectRuntime();
                    }
                    state = AiState.ReturningHome;
                }
                else if (state == AiState.ReturningHome)
                {
                    currentTargetPoint = null;
                    aiEnabled = false;
                    state = AiState.Idle;
                    if (lockYPosition)
                    {
                        Vector3 p = transform.position;
                        transform.position = new Vector3(p.x, baseY, p.z);
                    }
                    // Ép trả trục Z về giá trị ban đầu ngay khi về tới nhà
                    if (useLocalRotation)
                    {
                        Vector3 baseE = initialLocalRotation.eulerAngles;
                        rotationTarget.localRotation = Quaternion.Euler(baseE.x, baseE.y, baseE.z);
                    }
                    else
                    {
                        Vector3 baseE = initialWorldRotation.eulerAngles;
                        rotationTarget.rotation = Quaternion.Euler(baseE.x, baseE.y, baseE.z);
                    }
                }
            }
        }
    }

    private static float ToSignedAngle(float degrees)
    {
        return degrees > 180f ? degrees - 360f : degrees;
    }
}
