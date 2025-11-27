using UnityEngine;
using UnityEngine.AI;
using System.Collections;

/// <summary>
/// Xử lý điều hướng tự động đến NPC của nhiệm vụ với obstacle avoidance
/// </summary>
public class MissionNavigation : MonoBehaviour
{
    [Header("References")]
    [Tooltip("Character Controller để di chuyển")]
    private stater.ThirdPersonCharacter.Charactor_Controller characterController;
    
    [Header("Navigation Settings")]
    [Tooltip("Khoảng cách dừng lại khi đến gần NPC")]
    public float stopDistance = 3f;
    
    [Tooltip("Tốc độ di chuyển khi auto navigate")]
    public float navigationSpeed = 5f;
    
    [Tooltip("Có chạy khi điều hướng không")]
    public bool runToTarget = true;
    
    [Tooltip("Tốc độ quay nhân vật theo hướng di chuyển (0-1, càng cao quay càng nhanh)")]
    [Range(0.1f, 1f)]
    public float rotationSpeed = 0.15f;
    
    [Header("Obstacle Avoidance")]
    [Tooltip("Khoảng cách phát hiện vật cản phía trước")]
    public float obstacleDetectionDistance = 2f;
    
    [Tooltip("Góc quét để tìm hướng tránh vật cản (độ)")]
    [Range(30f, 90f)]
    public float avoidanceAngle = 45f;
    
    [Tooltip("Số lượng raycast để kiểm tra vật cản")]
    [Range(3, 9)]
    public int avoidanceRayCount = 5;
    
    [Tooltip("Layer mask cho vật cản (chọn layer của vật cản)")]
    public LayerMask obstacleLayerMask = -1;
    
    [Tooltip("Sử dụng NavMesh nếu có (tự động phát hiện)")]
    public bool useNavMesh = true;
    
    private Vector3 targetPosition;
    private bool isNavigating = false;
    private MissionData currentMission;
    private CharacterController characterControllerComponent;
    private NavMeshAgent navMeshAgent;
    private bool hasNavMesh = false;
    private Vector3 currentDirection;
    private float stuckTimer = 0f;
    private Vector3 lastPosition;
    private const float STUCK_THRESHOLD = 0.1f; // Khoảng cách tối thiểu để coi là không bị kẹt
    private const float STUCK_TIME = 2f; // Thời gian tối đa bị kẹt trước khi tìm đường khác
    
    private void Start()
    {
        // Tìm Character Controller
        characterController = FindObjectOfType<stater.ThirdPersonCharacter.Charactor_Controller>();
        
        if (characterController != null)
        {
            characterControllerComponent = characterController.GetComponent<CharacterController>();
            lastPosition = characterController.transform.position;
            
            // Kiểm tra và setup NavMesh
            if (useNavMesh)
            {
                SetupNavMesh();
            }
        }
        
        if (characterController == null)
        {
            Debug.LogWarning("[MissionNavigation] Character Controller not found!");
        }
    }
    
    /// <summary>
    /// Setup NavMesh Agent nếu có NavMesh trong scene
    /// </summary>
    private void SetupNavMesh()
    {
        // Kiểm tra xem có NavMesh data không
        if (NavMesh.SamplePosition(characterController.transform.position, out NavMeshHit hit, 5f, NavMesh.AllAreas))
        {
            // Có NavMesh, tạo NavMeshAgent tạm thời hoặc sử dụng pathfinding
            hasNavMesh = true;
            Debug.Log("[MissionNavigation] NavMesh detected, using pathfinding");
        }
        else
        {
            hasNavMesh = false;
            Debug.Log("[MissionNavigation] No NavMesh found, using obstacle avoidance");
        }
    }
    
    private void Update()
    {
        // Xử lý di chuyển nếu đang điều hướng
        if (isNavigating && characterController != null && characterControllerComponent != null)
        {
            HandleNavigation();
        }
    }
    
    /// <summary>
    /// Bắt đầu điều hướng đến NPC của nhiệm vụ
    /// </summary>
    public void NavigateToMissionNPC(MissionData mission)
    {
        if (mission == null)
        {
            Debug.LogWarning("[MissionNavigation] Cannot navigate to null mission");
            return;
        }
        
        if (characterController == null)
        {
            Debug.LogWarning("[MissionNavigation] Character Controller not found!");
            return;
        }
        
        currentMission = mission;
        Vector3 npcPosition = MissionManager.Instance.GetNPCPosition(mission);
        
        if (npcPosition == Vector3.zero)
        {
            Debug.LogWarning($"[MissionNavigation] Cannot find NPC position for mission: {mission.missionName}");
            return;
        }
        
        targetPosition = npcPosition;
        targetPosition.y = characterController.transform.position.y; // Giữ cùng độ cao với player
        isNavigating = true;
        
        Debug.Log($"[MissionNavigation] Navigating to NPC: {mission.npcName} at {targetPosition}");
    }
    
    /// <summary>
    /// Xử lý di chuyển đến target
    /// </summary>
    private void HandleNavigation()
    {
        if (characterControllerComponent == null)
        {
            return;
        }
        
        Vector3 currentPos = characterController.transform.position;
        float distanceToTarget = Vector3.Distance(currentPos, targetPosition);
        
        // Kiểm tra đã đến đích chưa
        if (distanceToTarget <= stopDistance)
        {
            Debug.Log("[MissionNavigation] Reached NPC position");
            StopNavigation();
            return;
        }
        
        // Kiểm tra bị kẹt
        CheckIfStuck(currentPos);
        
        // Tính hướng di chuyển với obstacle avoidance
        Vector3 direction = CalculateDirectionWithAvoidance(currentPos);
        direction.y = 0; // Chỉ di chuyển trên mặt phẳng ngang
        
        // Quay nhân vật theo hướng di chuyển
        if (direction.magnitude > 0.1f) // Chỉ quay nếu có hướng di chuyển rõ ràng
        {
            // Tính góc quay từ hướng di chuyển
            float angle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg;
            Quaternion targetRotation = Quaternion.Euler(0, angle, 0);
            
            // Quay mượt mà theo hướng di chuyển (tương tự Character Controller)
            characterController.transform.rotation = Quaternion.Slerp(
                characterController.transform.rotation, 
                targetRotation, 
                rotationSpeed
            );
        }
        
        // Di chuyển player
        float moveSpeed = runToTarget ? (navigationSpeed + 3.5f) : navigationSpeed; // Thêm sprint speed nếu chạy
        Vector3 movement = direction.normalized * moveSpeed * Time.deltaTime;
        
        // Áp dụng gravity
        movement.y = -9.8f * Time.deltaTime;
        
        characterControllerComponent.Move(movement);
        
        // Vẽ debug line
        Debug.DrawLine(currentPos, targetPosition, Color.cyan, 0.1f);
        Debug.DrawRay(currentPos, direction * obstacleDetectionDistance, Color.yellow, 0.1f);
    }
    
    /// <summary>
    /// Tính hướng di chuyển với obstacle avoidance
    /// </summary>
    private Vector3 CalculateDirectionWithAvoidance(Vector3 currentPos)
    {
        // Hướng trực tiếp đến target
        Vector3 directDirection = (targetPosition - currentPos).normalized;
        directDirection.y = 0;
        
        // Nếu sử dụng NavMesh và có NavMesh
        if (useNavMesh && hasNavMesh)
        {
            return CalculateNavMeshDirection(currentPos, directDirection);
        }
        
        // Sử dụng obstacle avoidance với raycast
        return CalculateAvoidanceDirection(currentPos, directDirection);
    }
    
    /// <summary>
    /// Tính hướng sử dụng NavMesh pathfinding
    /// </summary>
    private Vector3 CalculateNavMeshDirection(Vector3 currentPos, Vector3 directDirection)
    {
        NavMeshPath path = new NavMeshPath();
        
        if (NavMesh.CalculatePath(currentPos, targetPosition, NavMesh.AllAreas, path))
        {
            if (path.corners.Length > 1)
            {
                // Lấy điểm tiếp theo trên path
                Vector3 nextCorner = path.corners[1];
                Vector3 direction = (nextCorner - currentPos).normalized;
                direction.y = 0;
                
                // Vẽ debug path
                for (int i = 0; i < path.corners.Length - 1; i++)
                {
                    Debug.DrawLine(path.corners[i], path.corners[i + 1], Color.green, 0.1f);
                }
                
                return direction;
            }
        }
        
        // Nếu không tìm được path, fallback về obstacle avoidance
        return CalculateAvoidanceDirection(currentPos, directDirection);
    }
    
    /// <summary>
    /// Tính hướng tránh vật cản sử dụng raycast
    /// </summary>
    private Vector3 CalculateAvoidanceDirection(Vector3 currentPos, Vector3 directDirection)
    {
        // Kiểm tra vật cản phía trước
        if (!HasObstacleAhead(currentPos, directDirection))
        {
            return directDirection; // Không có vật cản, đi thẳng
        }
        
        // Có vật cản, tìm hướng tránh
        Vector3 bestDirection = FindBestAvoidanceDirection(currentPos, directDirection);
        
        return bestDirection;
    }
    
    /// <summary>
    /// Kiểm tra có vật cản phía trước không
    /// </summary>
    private bool HasObstacleAhead(Vector3 currentPos, Vector3 direction)
    {
        // Raycast từ vị trí hiện tại theo hướng di chuyển
        RaycastHit hit;
        Vector3 rayStart = currentPos + Vector3.up * 0.5f; // Bắt đầu từ giữa người
        
        if (Physics.Raycast(rayStart, direction, out hit, obstacleDetectionDistance, obstacleLayerMask))
        {
            // Kiểm tra xem có phải là target không (không coi target là vật cản)
            if (hit.collider.CompareTag("NPC_SIRO") || hit.collider.CompareTag("Player"))
            {
                return false;
            }
            
            Debug.DrawRay(rayStart, direction * hit.distance, Color.red, 0.1f);
            return true;
        }
        
        return false;
    }
    
    /// <summary>
    /// Tìm hướng tốt nhất để tránh vật cản
    /// </summary>
    private Vector3 FindBestAvoidanceDirection(Vector3 currentPos, Vector3 directDirection)
    {
        Vector3 bestDirection = directDirection;
        float bestScore = -1f;
        
        // Tính góc cơ bản
        float baseAngle = Mathf.Atan2(directDirection.x, directDirection.z) * Mathf.Rad2Deg;
        
        // Quét các hướng xung quanh để tìm hướng tốt nhất
        for (int i = 0; i < avoidanceRayCount; i++)
        {
            // Tính góc quét từ -avoidanceAngle đến +avoidanceAngle
            float angleOffset = Mathf.Lerp(-avoidanceAngle, avoidanceAngle, (float)i / (avoidanceRayCount - 1));
            float testAngle = baseAngle + angleOffset;
            
            // Chuyển góc thành direction
            Vector3 testDirection = new Vector3(
                Mathf.Sin(testAngle * Mathf.Deg2Rad),
                0,
                Mathf.Cos(testAngle * Mathf.Deg2Rad)
            );
            
            // Kiểm tra hướng này có vật cản không
            if (!HasObstacleAhead(currentPos, testDirection))
            {
                // Tính điểm số: hướng nào gần target nhất và không có vật cản
                float score = Vector3.Dot(testDirection, directDirection);
                
                // Thêm điểm bonus nếu hướng này vẫn hướng về target
                if (score > bestScore)
                {
                    bestScore = score;
                    bestDirection = testDirection;
                }
            }
        }
        
        // Nếu không tìm được hướng tốt, thử quay ngược lại
        if (bestScore < 0.1f)
        {
            Vector3 reverseDirection = -directDirection;
            if (!HasObstacleAhead(currentPos, reverseDirection))
            {
                return reverseDirection;
            }
        }
        
        return bestDirection;
    }
    
    /// <summary>
    /// Kiểm tra xem nhân vật có bị kẹt không
    /// </summary>
    private void CheckIfStuck(Vector3 currentPos)
    {
        float distanceMoved = Vector3.Distance(currentPos, lastPosition);
        
        if (distanceMoved < STUCK_THRESHOLD)
        {
            stuckTimer += Time.deltaTime;
            
            if (stuckTimer >= STUCK_TIME)
            {
                // Bị kẹt quá lâu, thử tìm đường khác
                Debug.LogWarning("[MissionNavigation] Character seems stuck, trying alternative path");
                
                // Reset stuck timer
                stuckTimer = 0f;
                
                // Thử quay ngược lại một chút
                Vector3 directionToTarget = (targetPosition - currentPos).normalized;
                Vector3 alternativeDirection = Quaternion.Euler(0, 90f, 0) * directionToTarget;
                
                // Kiểm tra hướng này có khả thi không
                if (!HasObstacleAhead(currentPos, alternativeDirection))
                {
                    currentDirection = alternativeDirection;
                }
            }
        }
        else
        {
            stuckTimer = 0f; // Đang di chuyển, reset timer
        }
        
        lastPosition = currentPos;
    }
    
    /// <summary>
    /// Dừng điều hướng
    /// </summary>
    public void StopNavigation()
    {
        isNavigating = false;
        currentMission = null;
        Debug.Log("[MissionNavigation] Navigation stopped");
    }
    
    /// <summary>
    /// Kiểm tra xem có đang điều hướng không
    /// </summary>
    public bool IsNavigating()
    {
        return isNavigating;
    }
    
    /// <summary>
    /// Lấy nhiệm vụ hiện tại đang điều hướng
    /// </summary>
    public MissionData GetCurrentNavigatingMission()
    {
        return currentMission;
    }
    
    /// <summary>
    /// Lấy vị trí target hiện tại
    /// </summary>
    public Vector3 GetTargetPosition()
    {
        return targetPosition;
    }
}
