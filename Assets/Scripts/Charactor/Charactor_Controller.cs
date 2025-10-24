
//using UnityEditor.VersionControl;
using System.Collections;
using System.Collections.Generic;
using Fusion;
using TMPro.Examples;
using UnityEngine;
using UnityEngine.UI;

namespace stater.ThirdPersonCharacter
{
    public class Charactor_Controller : NetworkBehaviour
    {


        [Tooltip("Speed ​​at which the character moves. It is not affected by gravity or jumping.")]
        public float velocity = 5f;
        [Tooltip("This value is added to the speed value while the character is sprinting.")]
        public float sprintAdittion = 3.5f;
        [Tooltip("The higher the value, the higher the character will jump.")]
        public float jumpForce = 18f;
        [Tooltip("Stay in the air. The higher the value, the longer the character floats before falling.")]
        public float jumpTime = 0.85f;
        [Space]
        [Tooltip("Force that pulls the player down. Changing this value causes all movement, jumping and falling to be changed as well.")]
        public float gravity = 9.8f;
        float jumpElapsedTime = 0;
        // Player states
        bool isJumping = false;
        bool isSprinting = false;
        bool isCrouching = false;
        bool isTakeing = false;

        // Inputs
        float inputHorizontal;
        float inputVertical;
        bool inputJump;
        bool inputCrouch;
        bool inputSprint;
        private bool inputTake;
        private bool inputInteract;
        
        // Mouse click movement
        [Header("Mouse Movement")]
        [Tooltip("Enable right click to move character")]
        public bool enableMouseMovement = true;
        [Tooltip("Distance threshold to stop moving")]
        public float stopDistance = 1.5f;
        [Tooltip("Time window for detecting double click (seconds)")]
        public float doubleClickTime = 0.5f;
        
        private Vector3 targetPosition;
        private bool isMovingToTarget = false;
        private bool isRunningToTarget = false;
        private float lastRightClickTime = 0f;
        private int rightClickCount = 0;
        private bool shouldSprint = false;

        Animator animator;
        CharacterController cc;

        public float takeRange = 1f;

        private GameObject targetObject = null;

        [Header("NPC Interaction")]
        [SerializeField] private KeyCode interactionKey = KeyCode.F;
        [SerializeField] private TutorialManager tutorialManager;
        [SerializeField] private GameObject interactionPrompt; // UI hiển thị "Press F to interact"

        [SerializeField] private GameObject interactionPromptE; // UI hiển thị "Press E to interact"

        [SerializeField] private GameObject interactionPromptArrow; // UI hiển thị "Press W,A,S,D to move"

        [SerializeField] private GameObject interactionPromptMouse; // UI hiển thị "Hold ALT  Button to interact"

        [SerializeField] private GameObject interactionPromptSIRO; // UI hiển thị 
        
        private string currentNPCTag = null;
        private bool isNearNPC = false;
        
        // Ganh Rong interaction
        private bool isNearGanhRong = false;
        private string currentGanhRongTag = null;


        // Biến lưu vị trí trước đó để tính quãng đường di chuyển
        private Vector3 lastPosition;
        // Tổng quãng đường đã di chuyển (tích lũy)
        private float distanceTraveled = 0f;

        // Hàm trừ năng lượng khi di chuyển đủ 100m
        private void ConsumeEnergyByDistance()
        {
            float distance = Vector3.Distance(transform.position, lastPosition);
            distanceTraveled += distance;
            lastPosition = transform.position;
            if (distanceTraveled >= CharacterManager.Instance.Distance)
            {
                if (CharacterManager.Instance != null)
                {
                    CharacterManager.Instance.Enegy -= CharacterManager.Instance.EnegyConsumptionRate;
                }
                distanceTraveled -= CharacterManager.Instance.Distance;
            }
        }

        void Start()
        {
            cc = GetComponent<CharacterController>();
            animator = GetComponentInChildren<Animator>();

            lastPosition = transform.position;

            if (animator == null)
                Debug.LogWarning("Hey buddy, you don't have the Animator component in your player. Without it, the animations won't work.");
                
            // Validation cho TutorialManager
            if (tutorialManager == null)
            {
                Debug.LogWarning("[Charactor_Controller] ⚠️ TutorialManager chưa được gán! Hãy kéo TutorialManager GameObject vào field trong Inspector.");
            }
            else
            {
                Debug.Log("[Charactor_Controller] ✓ TutorialManager đã được kết nối.");
            }
            
            // Hiển thị prompt arrow trong 5 giây khi bắt đầu game
            StartCoroutine(ShowMovementPromptOnStart());
            
            // Hiển thị prompt mouse sau 20 giây
            StartCoroutine(ShowMousePromptMouse());
            
            // Hiển thị prompt SIRO sau 11 giây, trong 5 giây rồi tắt
            StartCoroutine(ShowSIROPromptAfter11s());
        }



        void Update()
        {
            // Input checkers
            inputHorizontal = Input.GetAxis("Horizontal");
            inputVertical = Input.GetAxis("Vertical");
            inputJump = Input.GetAxis("Jump") == 1f;
            inputSprint = Input.GetAxis("Fire3") == 1f;

            inputCrouch = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.JoystickButton1);
            inputTake = Input.GetKeyDown(KeyCode.E);
            inputInteract = Input.GetKeyDown(interactionKey);
            
            // Handle mouse right click movement
            HandleMouseMovement();
            
            // Reset right click counter after timeout
            if (Time.time - lastRightClickTime > doubleClickTime)
            {
                rightClickCount = 0;
            }
            
            // Debug input detection
            if (inputInteract)
            {
                Debug.Log($"[Charactor_Controller] F key pressed! isNearNPC: {isNearNPC}");
            }
            
            if (inputTake)
            {
                Debug.Log($"[Charactor_Controller] E key pressed! isNearGanhRong: {isNearGanhRong}");
            }
            
            CheckForNearbyObjects();
            CheckForNearbyNPC();
            CheckForNearbyGanhRong();

            // Gọi hàm trừ năng lượng khi di chuyển
            ConsumeEnergyByDistance();

            // Check if you pressed the crouch input key and change the player's state
            if (inputCrouch)
                isCrouching = !isCrouching;
            // Check if you pressed the take input key and change the player's state
            if (inputTake)
                isTakeing = !isTakeing;

            // Run and Crouch animation
            // If dont have animator component, this block wont run
            if (cc.isGrounded && animator != null)
            {
                // Crouch
                // Note: The crouch animation does not shrink the character's collider
                animator.SetBool("crouch", isCrouching);

                // Run
                float minimumSpeed = 0.9f;
                animator.SetBool("run", cc.velocity.magnitude > minimumSpeed);

                // Sprint - use unified sprint logic
                isSprinting = cc.velocity.magnitude > minimumSpeed && shouldSprint;
                animator.SetBool("sprint", isSprinting);

                animator.SetBool("Take", isTakeing);
            }

            // Jump animation
            if (animator != null)
                animator.SetBool("air", cc.isGrounded == false);

            // Handle can jump or not
            if (inputJump && cc.isGrounded)
            {
                isJumping = true;
                // Disable crounching when jumping
                //isCrouching = false; 
            }

            HeadHittingDetect();
        }

        // Handle mouse right click movement
        private void HandleMouseMovement()
        {
            if (!enableMouseMovement) return;
            
            // Check for right mouse button click
            if (Input.GetMouseButtonDown(1)) // Right mouse button = 1
            {
                float currentTime = Time.time;
                
                // Check if this is a double click
                if (currentTime - lastRightClickTime <= doubleClickTime)
                {
                    rightClickCount++;
                }
                else
                {
                    rightClickCount = 1; // Reset count for new click sequence
                }
                
                lastRightClickTime = currentTime;
                
                // Cast a ray from camera to mouse position
                Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
                RaycastHit hit;
                
                // Check if ray hits something on ground layer or any collider
                if (Physics.Raycast(ray, out hit))
                {
                    targetPosition = hit.point;
                    targetPosition.y = transform.position.y; // Keep same Y level
                    isMovingToTarget = true;
                    
                    // Determine if running or walking based on click count
                    if (rightClickCount >= 2)
                    {
                        isRunningToTarget = true;
                        Debug.Log($"[MouseMovement] RUNNING to target: {targetPosition}, Distance: {Vector3.Distance(transform.position, targetPosition)}, Speed: {velocity + sprintAdittion}");
                        // Draw debug line in green for running
                        Debug.DrawLine(transform.position, targetPosition, Color.green, 2f);
                    }
                    else
                    {
                        isRunningToTarget = false;
                        Debug.Log($"[MouseMovement] Walking to target: {targetPosition}, Distance: {Vector3.Distance(transform.position, targetPosition)}, Speed: {velocity}");
                        // Draw debug line in red for walking
                        Debug.DrawLine(transform.position, targetPosition, Color.red, 2f);
                    }
                }
            }
            
            // Distance check is now handled in FixedUpdate
        }

        // With the inputs and animations defined, FixedUpdate is responsible for applying movements and actions to the player
        private void FixedUpdate()
        {

            // Determine if character should sprint (keyboard input OR mouse running)
            shouldSprint = (inputSprint && (inputHorizontal != 0 || inputVertical != 0)) || isRunningToTarget;
            
            // Sprinting velocity boost or crounching desacelerate
            float velocityAdittion = 0;
            if (shouldSprint)
                velocityAdittion = sprintAdittion;
            if (isCrouching)
                velocityAdittion = -(velocity * 0.50f); // -50% velocity
                
            // Debug speed information
            if (shouldSprint && (inputHorizontal != 0 || inputVertical != 0 || isMovingToTarget))
            {
                float totalSpeed = velocity + velocityAdittion;
                Debug.Log($"[SpeedDebug] Sprinting - Total Speed: {totalSpeed} (Base: {velocity} + Sprint: {sprintAdittion})");
            }

            // Direction movement - handle both keyboard and mouse input
            float directionX = 0;
            float directionZ = 0;
            float directionY = 0;
            
            // Mouse movement takes priority over keyboard input
            if (isMovingToTarget && enableMouseMovement)
            {
                // Check if we reached the target first
                float distanceToTarget = Vector3.Distance(transform.position, targetPosition);
                if (distanceToTarget <= stopDistance)
                {
                    isMovingToTarget = false;
                    isRunningToTarget = false; // Reset running state
                    Debug.Log($"[MouseMovement] Reached target position. Final distance: {distanceToTarget}");
                    directionX = 0;
                    directionZ = 0;
                }
                else
                {
                    // Calculate direction to target in world space, then convert to camera space
                    Vector3 worldDirection = (targetPosition - transform.position).normalized;
                    
                    // Convert world direction to camera-relative direction
                    Vector3 cameraForward = Camera.main.transform.forward;
                    Vector3 cameraRight = Camera.main.transform.right;
                    
                    cameraForward.y = 0;
                    cameraRight.y = 0;
                    cameraForward.Normalize();
                    cameraRight.Normalize();
                    
                    // Project world direction onto camera axes
                    float forwardAmount = Vector3.Dot(worldDirection, cameraForward);
                    float rightAmount = Vector3.Dot(worldDirection, cameraRight);
                    
                    // Use the same speed calculation as keyboard input
                    directionX = rightAmount * (velocity + velocityAdittion) * Time.deltaTime;
                    directionZ = forwardAmount * (velocity + velocityAdittion) * Time.deltaTime;
                }
            }
            else
            {
                // Use keyboard input
                directionX = inputHorizontal * (velocity + velocityAdittion) * Time.deltaTime;
                directionZ = inputVertical * (velocity + velocityAdittion) * Time.deltaTime;
                
                // Cancel mouse movement if player uses keyboard
                if ((inputHorizontal != 0 || inputVertical != 0) && isMovingToTarget)
                {
                    isMovingToTarget = false;
                    isRunningToTarget = false; // Reset running state
                    Debug.Log("[MouseMovement] Cancelled by keyboard input");
                }
            }

            // Jump handler
            if (isJumping)
            {

                // Apply inertia and smoothness when climbing the jump
                // It is not necessary when descending, as gravity itself will gradually pulls
                directionY = Mathf.SmoothStep(jumpForce, jumpForce * 0.30f, jumpElapsedTime / jumpTime) * Time.deltaTime;

                // Jump timer
                jumpElapsedTime += Time.deltaTime;
                if (jumpElapsedTime >= jumpTime)
                {
                    isJumping = false;
                    jumpElapsedTime = 0;
                }
            }

            // Add gravity to Y axis
            directionY = directionY - gravity * Time.deltaTime;


            // --- Character rotation --- 

            Vector3 forward = Camera.main.transform.forward;
            Vector3 right = Camera.main.transform.right;

            forward.y = 0;
            right.y = 0;

            forward.Normalize();
            right.Normalize();

            // Relate the front with the Z direction (depth) and right with X (lateral movement)
            forward = forward * directionZ;
            right = right * directionX;

            if (directionX != 0 || directionZ != 0)
            {
                float angle = Mathf.Atan2(forward.x + right.x, forward.z + right.z) * Mathf.Rad2Deg;
                Quaternion rotation = Quaternion.Euler(0, angle, 0);
                transform.rotation = Quaternion.Slerp(transform.rotation, rotation, 0.15f);
            }

            // --- End rotation ---


            Vector3 verticalDirection = Vector3.up * directionY;
            Vector3 horizontalDirection = forward + right;

            Vector3 moviment = verticalDirection + horizontalDirection;
            cc.Move(moviment);

        }


        //This function makes the character end his jump if he hits his head on something
        void HeadHittingDetect()
        {
            float headHitDistance = 1.1f;
            Vector3 ccCenter = transform.TransformPoint(cc.center);
            float hitCalc = cc.height / 2f * headHitDistance;

            // Uncomment this line to see the Ray drawed in your characters head
            // Debug.DrawRay(ccCenter, Vector3.up * headHeight, Color.red);

            if (Physics.Raycast(ccCenter, Vector3.up, hitCalc))
            {
                jumpElapsedTime = 0;
                isJumping = false;
            }
        }
        void CheckForNearbyObjects()
        {
            Collider[] hitColliders = Physics.OverlapSphere(transform.position, takeRange);
            targetObject = null;

            foreach (var hit in hitColliders)
            {
                
            }
        }

        // funtion Next to level

        #region Movement Prompt Coroutine
        System.Collections.IEnumerator ShowMovementPromptOnStart()
        {
            Debug.Log("[Charactor_Controller]  Hiển thị hướng dẫn di chuyển trong 5 giây...");
            
            // Hiển thị prompt arrow
            if (interactionPromptArrow != null)
            {
                interactionPromptArrow.SetActive(true);
                Debug.Log("[Charactor_Controller] ✓ Đã hiển thị prompt: Press W,A,S,D to move");
            }
            else
            {
                Debug.LogWarning("[Charactor_Controller]  interactionPromptArrow chưa được gán!");
            }
            
            // Chờ 5 giây
            yield return new WaitForSeconds(5f);
            
            // Ẩn prompt arrow
            if (interactionPromptArrow != null)
            {
                interactionPromptArrow.SetActive(false);
                Debug.Log("[Charactor_Controller] ✓ Đã ẩn prompt di chuyển sau 5 giây");
            }
        }
        
        System.Collections.IEnumerator ShowMousePromptMouse()
        {
            Debug.Log("[Charactor_Controller]  Chờ 20 giây để hiển thị hướng dẫn mouse...");
            
            // Chờ 20 giây
            yield return new WaitForSeconds(10f);
            
            // Hiển thị prompt mouse
            if (interactionPromptMouse != null)
            {
                interactionPromptMouse.SetActive(true);
                Debug.Log("[Charactor_Controller] ✓ Đã hiển thị prompt: Hold ALT Button to interact");
            }
            else
            {
                Debug.LogWarning("[Charactor_Controller]  interactionPromptMouse chưa được gán!");
            }
            
            yield return new WaitForSeconds(5f);
            
            // Ẩn prompt arrow
            if (interactionPromptMouse != null)
            {
                interactionPromptMouse.SetActive(false);
                Debug.Log("[Charactor_Controller] ✓ Đã ẩn prompt di chuyển sau 5 giây");
            }
        }
        
        System.Collections.IEnumerator ShowSIROPromptAfter11s()
        {
            Debug.Log("[Charactor_Controller] 👤 Chờ 11 giây để hiển thị hướng dẫn SIRO...");
            
            // Chờ 11 giây
            yield return new WaitForSeconds(15f);
            
            // Hiển thị prompt SIRO
            if (interactionPromptSIRO != null)
            {
                interactionPromptSIRO.SetActive(true);
                Debug.Log("[Charactor_Controller] ✓ Đã hiển thị prompt SIRO sau 11 giây");
            }
            else
            {
                Debug.LogWarning("[Charactor_Controller]  interactionPromptSIRO chưa được gán!");
            }
            
            // Chờ 5 giây rồi ẩn
            yield return new WaitForSeconds(15f);
            
            // Ẩn prompt SIRO
            if (interactionPromptSIRO != null)
            {
                interactionPromptSIRO.SetActive(false);
                Debug.Log("[Charactor_Controller] ✓ Đã ẩn prompt SIRO sau 5 giây hiển thị");
            }
        }
        #endregion

        #region NPC Interaction Methods
        void CheckForNearbyNPC()
        {
            if (isNearNPC && inputInteract)
            {
                Debug.Log($"[Charactor_Controller] ✓ Nhấn F - Hiển thị tutorial cho NPC: {currentNPCTag}");
                ShowTutorialPanel();
            }
        }
        
        void CheckForNearbyGanhRong()
        {
            if (isNearGanhRong && inputTake)
            {
                Debug.Log($"[Charactor_Controller] ✓ Nhấn E - Tương tác với Ganh Rong: {currentGanhRongTag}");
                InteractWithGanhRong();
            }
        }

        void ShowTutorialPanel()
        {
            if (tutorialManager == null)
            {
                Debug.LogError("[Charactor_Controller]  TutorialManager chưa được gán!");
                return;
            }
            
            if (string.IsNullOrEmpty(currentNPCTag))
            {
                Debug.LogError("[Charactor_Controller]  Không có NPC tag!");
                return;
            }
            
            // Hiển thị tutorial
            tutorialManager.ShowTutorialByTag(currentNPCTag);
            
            // Ẩn interaction prompt
            if (interactionPrompt != null)
            {
                interactionPrompt.SetActive(false);
            }
        }
        
        void InteractWithGanhRong()
        {
            Debug.Log($"[Charactor_Controller] ✓ Tương tác với Ganh Rong: {currentGanhRongTag}");
            
            // Ẩn prompt E
            if (interactionPromptE != null)
            {
                interactionPromptE.SetActive(false);
            }
            
            // TODO: Thêm logic tương tác với Ganh Rong ở đây
            // Ví dụ: mở inventory, pickup items, etc.
            HandleGanhRongInteraction();
        }
        
        void HandleGanhRongInteraction()
        {
            // Logic xử lý tương tác với Ganh Rong
            Debug.Log("[Charactor_Controller]  Mở Ganh Rong - Hiển thị inventory/items");
            
            // TODO: Thêm code specific cho Ganh Rong ở đây
            // Ví dụ:
            // - Mở UI inventory
            // - Hiển thị items có thể lấy
            // - Trigger animation pickup
            // - Play sound effects
        }

        // Phương thức để NPC gọi từ bên ngoài
        public void InteractWithNPC()
        {
            ShowTutorialPanel();
        }

        // Collision detection methods for NPC interaction
        private void OnTriggerEnter(Collider other)
        {
            Debug.Log($"[Charactor_Controller] Va chạm với: {other.name} (Tag: {other.tag})");
            
            // Kiểm tra tag NPC
            if (other.tag.StartsWith("NPC_"))
            {
                isNearNPC = true;
                currentNPCTag = other.tag;
                Debug.Log($"[Charactor_Controller] ✓ Gần NPC '{other.tag}' - Nhấn F để tương tác");
                
                // Hiển thị prompt F
                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(true);
                }
            }
            // Kiểm tra tag Ganh_Rong
            else if (other.CompareTag("Ganh_Rong"))
            {
                isNearGanhRong = true;
                currentGanhRongTag = other.tag;
                Debug.Log($"[Charactor_Controller] ✓ Gần Ganh Rong '{other.tag}' - Nhấn E để tương tác");
                
                // Hiển thị prompt E
                if (interactionPromptE != null)
                {
                    interactionPromptE.SetActive(true);
                }
            }
        }

        private void OnTriggerExit(Collider other)
        {
            Debug.Log($"[Charactor_Controller] Rời khỏi: {other.name} (Tag: {other.tag})");
            
            // Kiểm tra rời NPC
            if (other.tag.StartsWith("NPC_") && currentNPCTag == other.tag)
            {
                isNearNPC = false;
                currentNPCTag = null;
                Debug.Log($"[Charactor_Controller] ✓ Rời khỏi NPC '{other.tag}'");
                
                // Ẩn prompt F
                if (interactionPrompt != null)
                {
                    interactionPrompt.SetActive(false);
                }
                
                // Đóng tutorial
                if (tutorialManager != null)
                {
                    tutorialManager.HideTutorial();
                }
            }
            // Kiểm tra rời Ganh_Rong
            else if (other.CompareTag("Ganh_Rong") && currentGanhRongTag == other.tag)
            {
                isNearGanhRong = false;
                currentGanhRongTag = null;
                Debug.Log($"[Charactor_Controller] ✓ Rời khỏi Ganh Rong '{other.tag}'");
                
                // Ẩn prompt E
                if (interactionPromptE != null)
                {
                    interactionPromptE.SetActive(false);
                }
            }
        }


        // Public methods for tag-based NPC system
        public bool IsNearAnyNPC()
        {
            return isNearNPC && !string.IsNullOrEmpty(currentNPCTag);
        }
        
        public string GetCurrentNPCTag()
        {
            return currentNPCTag;
        }
        
        // Public methods for Ganh Rong system
        public bool IsNearGanhRong()
        {
            return isNearGanhRong && !string.IsNullOrEmpty(currentGanhRongTag);
        }
        
        public string GetCurrentGanhRongTag()
        {
            return currentGanhRongTag;
        }

        [ContextMenu("Test Tutorial NPC_SIRO")]
        void TestTutorialSiro()
        {
            if (tutorialManager != null)
            {
                tutorialManager.ShowTutorialByTag("NPC_SIRO");
            }
        }
        
        [ContextMenu("Test Ganh Rong Interaction")]
        void TestGanhRongInteraction()
        {
            Debug.Log("[Charactor_Controller] Testing Ganh Rong interaction...");
            
            // Giả lập va chạm với Ganh Rong
            isNearGanhRong = true;
            currentGanhRongTag = "Ganh_Rong";
            
            // Test interaction
            InteractWithGanhRong();
        }
        
        [ContextMenu("Debug Interaction State")]
        void DebugInteractionState()
        {
            Debug.Log($"[Charactor_Controller] ========== INTERACTION STATE ==========");
            Debug.Log($"[Charactor_Controller] NPC: isNear={isNearNPC}, tag='{currentNPCTag}'");
            Debug.Log($"[Charactor_Controller] Ganh Rong: isNear={isNearGanhRong}, tag='{currentGanhRongTag}'");
            Debug.Log($"[Charactor_Controller] Prompts: F={interactionPrompt?.activeSelf}, E={interactionPromptE?.activeSelf}");
            Debug.Log($"[Charactor_Controller] Movement Arrow: {interactionPromptArrow?.activeSelf}");
            Debug.Log($"[Charactor_Controller] Mouse Prompt: {interactionPromptMouse?.activeSelf}");
            Debug.Log($"[Charactor_Controller] SIRO Prompt: {interactionPromptSIRO?.activeSelf}");
            Debug.Log($"[Charactor_Controller] ========================================");
        }
        
        [ContextMenu("Test Movement Prompt")]
        void TestMovementPrompt()
        {
            Debug.Log("[Charactor_Controller] Testing movement prompt for 5 seconds...");
            StartCoroutine(ShowMovementPromptOnStart());
        }
        
        [ContextMenu("Test Mouse Prompt")]
        void TestMousePrompt()
        {
            Debug.Log("[Charactor_Controller] Testing mouse prompt after 20 seconds...");
            StartCoroutine(ShowMousePromptMouse());
        }
        
        [ContextMenu("Test SIRO Prompt")]
        void TestSIROPrompt()
        {
            Debug.Log("[Charactor_Controller] Testing SIRO prompt: 11s delay + 5s display...");
            StartCoroutine(ShowSIROPromptAfter11s());
        }
        #endregion
       
    }
}
