
//using UnityEditor.VersionControl;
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
        public Text myText;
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
        bool inputTake;

        public float Exp = 0f;



        // Player Exp
        public float ExpBase = 100f;
        public float ExpNext = 1f;
        public float ExpMax = 0f;
        public int Level = 1;
        public float Klevel = 1f;
        public float KlevelMax = 100f;
        public float KlevelNext = 1f;

        //PLayer Money
        public float Money = 0f;
        public float USD = 0f;


        //player attributes
        public float strength = 100f;
        public float beauty = 100f;
        public float intelligence = 100f;


        Animator animator;
        CharacterController cc;

        public float takeRange = 1f;

        private GameObject targetObject = null;

        void Start()
        {
            cc = GetComponent<CharacterController>();
            animator = GetComponentInChildren<Animator>();



            if (animator == null)
                Debug.LogWarning("Hey buddy, you don't have the Animator component in your player. Without it, the animations won't work.");
        }



        void Update()
        {

            NextToLevel();
            //display the text


            //myText.text = "Money: " + Money.ToString("F0");
            //myText.text = "Exp : " + Exp.ToString("F0") + "\n" + myText.text;
            //myText.text = "Level: " + Level.ToString("F0") + "\n" + myText.text;
            //myText.text = "ExpMax: " + ExpMax.ToString("F0") + "\n" + myText.text;
            //myText.text = "ExpNext: " + ExpBase.ToString("F0") + "\n" + myText.text;


            // Input checkers
            inputHorizontal = Input.GetAxis("Horizontal");
            inputVertical = Input.GetAxis("Vertical");
            inputJump = Input.GetAxis("Jump") == 1f;
            inputSprint = Input.GetAxis("Fire3") == 1f;


            inputCrouch = Input.GetKeyDown(KeyCode.LeftControl) || Input.GetKeyDown(KeyCode.JoystickButton1);
            inputTake = Input.GetKeyDown(KeyCode.E);
            CheckForNearbyObjects();

            if (inputTake && targetObject != null)
            {
                Destroy(targetObject);
                Money += 1f;
                Exp += 2f;
                targetObject = null;
            }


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

                // Sprint
                isSprinting = cc.velocity.magnitude > minimumSpeed && inputSprint;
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


        // With the inputs and animations defined, FixedUpdate is responsible for applying movements and actions to the player
        private void FixedUpdate()
        {

            // Sprinting velocity boost or crounching desacelerate
            float velocityAdittion = 0;
            if (isSprinting)
                velocityAdittion = sprintAdittion;
            if (isCrouching)
                velocityAdittion = -(velocity * 0.50f); // -50% velocity

            // Direction movement
            float directionX = inputHorizontal * (velocity + velocityAdittion) * Time.deltaTime;
            float directionZ = inputVertical * (velocity + velocityAdittion) * Time.deltaTime;
            float directionY = 0;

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
                if (hit.CompareTag("object"))
                {
                    targetObject = hit.gameObject;

                    break;
                }
                if (hit.CompareTag("item"))
                {
                    targetObject = hit.gameObject;

                    break;
                }
                if (hit.CompareTag("pickup"))
                {
                    targetObject = hit.gameObject;

                    break;
                }
            }
        }

        // funtion Next to level
        void NextToLevel()
        {
            if (Exp >= ExpBase)
            {
                ExpNext = ExpBase * Mathf.Pow(Level, Klevel);
                ExpMax += ExpNext;


            }
            if (Exp >= ExpMax)
            {
                Exp -= ExpMax;
                Level++;
                ExpBase += Klevel;
                ExpMax = 0f;
                Money += 10f;
            }


        }
    }
}
