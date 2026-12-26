using UnityEngine;

namespace OnFire.Player
{
    /// <summary>
    /// Starter third-person motor for the first ON FIRE greybox prototype.
    /// Requires a CharacterController and a camera pivot assigned in the Inspector.
    /// Input is supplied by the Input System or a temporary test input adapter.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class OnFirePlayerMotor : MonoBehaviour
    {
        [Header("Movement")]
        [SerializeField, Min(0f)] private float moveSpeed = 4.5f;
        [SerializeField, Min(0f)] private float sprintSpeed = 6.5f;
        [SerializeField, Min(0f)] private float rotationSharpness = 12f;
        [SerializeField] private float gravity = -22f;
        [SerializeField] private float jumpHeight = 1.1f;

        [Header("Camera")]
        [SerializeField] private Transform cameraTransform;

        private CharacterController controller;
        private Vector2 moveInput;
        private Vector3 verticalVelocity;
        private bool sprintHeld;
        private bool jumpQueued;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
        }

        /// <summary>Assigns the active third-person camera used to orient movement.</summary>
        public void SetCameraTransform(Transform value) => cameraTransform = value;

        /// <summary>Called by the mobile input UI or an input adapter.</summary>
        public void SetMoveInput(Vector2 value) => moveInput = Vector2.ClampMagnitude(value, 1f);

        /// <summary>Called by the sprint button (true on press, false on release).</summary>
        public void SetSprint(bool value) => sprintHeld = value;

        /// <summary>Called once by the jump button.</summary>
        public void QueueJump() => jumpQueued = true;

        private void Update()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            // Editor-only fallback so the prototype can be smoke-tested without touch UI.
            if (moveInput.sqrMagnitude < 0.001f)
            {
                Vector2 keyboardMove = new Vector2(
                    UnityEngine.Input.GetAxisRaw("Horizontal"),
                    UnityEngine.Input.GetAxisRaw("Vertical"));
                if (keyboardMove.sqrMagnitude > 0.001f)
                    moveInput = Vector2.ClampMagnitude(keyboardMove, 1f);
            }
            if (UnityEngine.Input.GetKeyDown(KeyCode.Space)) QueueJump();
            sprintHeld = sprintHeld || UnityEngine.Input.GetKey(KeyCode.LeftShift);
#endif
            Vector3 forward = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized
                : Vector3.forward;
            Vector3 right = cameraTransform != null
                ? Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized
                : Vector3.right;

            Vector3 desiredMove = forward * moveInput.y + right * moveInput.x;
            desiredMove = Vector3.ClampMagnitude(desiredMove, 1f);

            float speed = sprintHeld ? sprintSpeed : moveSpeed;
            if (desiredMove.sqrMagnitude > 0.001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(desiredMove, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    rotationSharpness * Time.deltaTime);
            }

            if (controller.isGrounded && verticalVelocity.y < 0f)
                verticalVelocity.y = -2f;

            if (jumpQueued && controller.isGrounded)
                verticalVelocity.y = Mathf.Sqrt(jumpHeight * -2f * gravity);

            jumpQueued = false;
            verticalVelocity.y += gravity * Time.deltaTime;

            Vector3 velocity = desiredMove * speed + verticalVelocity;
            controller.Move(velocity * Time.deltaTime);
#if ENABLE_LEGACY_INPUT_MANAGER
            if (UnityEngine.Input.GetAxisRaw("Horizontal") != 0f || UnityEngine.Input.GetAxisRaw("Vertical") != 0f)
                moveInput = Vector2.zero;
            if (!UnityEngine.Input.GetKey(KeyCode.LeftShift)) sprintHeld = false;
#endif
        }
    }
}
