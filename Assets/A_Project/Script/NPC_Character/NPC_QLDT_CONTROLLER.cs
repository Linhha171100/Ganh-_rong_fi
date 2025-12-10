using UnityEngine;

public class NPC_QLDT_CONTROLLER : MonoBehaviour
{
    [Header("Components")]
    public Animator animator;
    
    [Header("Waypoints")]
    [Tooltip("Các điểm di chuyển (1,2,3,4...)")]
    public Transform[] waypoints;
    [Tooltip("Thời gian dừng tại mỗi điểm")]
    public float waitTimeAtWaypoint = 2f;
    
    [Header("Movement")]
    public float moveSpeed = 3.5f;
    public float arriveDistance = 0.5f;
    public float rotationSpeed = 5f;
    
    [Header("Collection")]
    [Tooltip("Tag của gánh rong")]
    public string ganhRongTag = "Ganhrong";
    [Tooltip("Thời gian animation Talking")]
    public float talkingDuration = 2f;
    
    // Private variables
    private int currentWaypointIndex = 0;
    private bool movingForward = true;
    private float waitTimer = 0f;
    private bool isWaiting = false;
    private bool isCollecting = false;
    private float collectTimer = 0f;
    private PlacementPoint targetGanhRong = null;
    private int returnToWaypointIndex = 0;

    void Start()
    {
        if (animator == null) animator = GetComponent<Animator>();
        
        // Bắt đầu di chuyển
        if (waypoints != null && waypoints.Length > 0)
        {
            SetAnimation(true);
        }
    }

    void Update()
    {
        // Đang thu gánh rong
        if (isCollecting)
        {
            collectTimer += Time.deltaTime;
            if (collectTimer >= talkingDuration)
            {
                // Thu gánh rong
                if (targetGanhRong != null && targetGanhRong.isOccupied)
                {
                    targetGanhRong.RemoveObjectRuntime();
                }
                
                // Quay lại waypoint
                isCollecting = false;
                collectTimer = 0f;
                targetGanhRong = null;
                currentWaypointIndex = returnToWaypointIndex;
                
                // Tắt Talking, bật Run
                if (animator != null)
                {
                    animator.SetBool("IsTalking", false);
                    animator.SetBool("IsRun", true);
                }
            }
            return;
        }

        // Đang đợi tại waypoint
        if (isWaiting)
        {
            waitTimer += Time.deltaTime;
            if (waitTimer >= waitTimeAtWaypoint)
            {
                isWaiting = false;
                waitTimer = 0f;
                NextWaypoint();
                SetAnimation(true);
            }
            return;
        }

        // Di chuyển đến waypoint
        if (waypoints != null && waypoints.Length > 0)
        {
            MoveToWaypoint();
        }
    }

    void MoveToWaypoint()
    {
        Transform target = waypoints[currentWaypointIndex];
        if (target == null) return;

        Vector3 targetPos = target.position;
        Vector3 direction = targetPos - transform.position;
        direction.y = 0f;

        float distance = direction.magnitude;

        if (distance > arriveDistance)
        {
            // Di chuyển
            transform.position += direction.normalized * moveSpeed * Time.deltaTime;
            
            // Xoay nhìn theo hướng di chuyển
            if (direction.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(direction);
                transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSpeed * Time.deltaTime);
            }
        }
        else
        {
            // Đã tới waypoint - dừng lại
            isWaiting = true;
            SetAnimation(false);
        }
    }

    void NextWaypoint()
    {
        if (movingForward)
        {
            currentWaypointIndex++;
            if (currentWaypointIndex >= waypoints.Length)
            {
                currentWaypointIndex = waypoints.Length - 1;
                movingForward = false;
            }
        }
        else
        {
            currentWaypointIndex--;
            if (currentWaypointIndex < 0)
            {
                currentWaypointIndex = 0;
                movingForward = true;
            }
        }
    }

    void OnTriggerEnter(Collider other)
    {
        // Kiểm tra gánh rong trong trigger
        if (!isCollecting && (string.IsNullOrEmpty(ganhRongTag) || other.CompareTag(ganhRongTag)))
        {
            PlacementPoint point = other.GetComponentInParent<PlacementPoint>();
            if (point != null && point.isOccupied && point.placedObject != null)
            {
                // Tìm waypoint gần nhất để quay lại sau
                returnToWaypointIndex = FindNearestWaypointIndex();
                
                // Đi đến gánh rong
                targetGanhRong = point;
                isCollecting = true;
                isWaiting = false;
                collectTimer = 0f;
                
                // Dừng Run, bật Talking
                if (animator != null)
                {
                    animator.SetBool("IsRun", false);
                    animator.SetBool("IsTalking", true);
                }
            }
        }
    }

    int FindNearestWaypointIndex()
    {
        int nearest = currentWaypointIndex;
        float minDist = float.MaxValue;

        for (int i = 0; i < waypoints.Length; i++)
        {
            if (waypoints[i] == null) continue;
            float dist = Vector3.Distance(transform.position, waypoints[i].position);
            if (dist < minDist)
            {
                minDist = dist;
                nearest = i;
            }
        }

        return nearest;
    }

    void SetAnimation(bool isRunning)
    {
        if (animator != null)
        {
            animator.SetBool("IsRun", isRunning);
        }
    }
}
