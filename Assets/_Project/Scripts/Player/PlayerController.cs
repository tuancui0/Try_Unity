using UnityEngine;
using UnityEngine.InputSystem;

namespace DreamIsland.Player
{
    /// <summary>
    /// Camera-relative third-person movement on CharacterController. Reads the
    /// "Player" action map from the project's InputSystem_Actions asset by name
    /// (Move, Jump, Sprint — verified against Assets/InputSystem_Actions.inputactions)
    /// via the attached PlayerInput, so it works regardless of whether a generated
    /// C# wrapper class exists for that asset.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    [RequireComponent(typeof(PlayerInput))]
    public class PlayerController : MonoBehaviour
    {
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private float walkSpeed = 4f;
        [SerializeField] private float runSpeed = 7f;
        [SerializeField] private float jumpHeight = 1.2f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float rotationSmoothTime = 0.1f;

        private CharacterController controller;
        private PlayerInput playerInput;
        private InputAction moveAction;
        private InputAction jumpAction;
        private InputAction sprintAction;

        private float verticalVelocity;
        private float rotationVelocity;

        public bool IsGrounded => controller.isGrounded;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            playerInput = GetComponent<PlayerInput>();

            moveAction = playerInput.actions.FindAction("Move");
            jumpAction = playerInput.actions.FindAction("Jump");
            sprintAction = playerInput.actions.FindAction("Sprint");

            if (cameraTransform == null && UnityEngine.Camera.main != null)
            {
                cameraTransform = UnityEngine.Camera.main.transform;
            }
        }

        private void Update()
        {
            ApplyGravity();
            Vector3 moveDirection = ComputeCameraRelativeMove();
            HandleJump();

            Vector3 velocity = moveDirection + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);

            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                RotateTowards(moveDirection);
            }
        }

        private Vector3 ComputeCameraRelativeMove()
        {
            Vector2 input = moveAction != null ? moveAction.ReadValue<Vector2>() : Vector2.zero;
            if (input.sqrMagnitude < 0.0001f || cameraTransform == null)
            {
                return Vector3.zero;
            }

            Vector3 forward = Vector3.ProjectOnPlane(cameraTransform.forward, Vector3.up).normalized;
            Vector3 right = Vector3.ProjectOnPlane(cameraTransform.right, Vector3.up).normalized;
            Vector3 direction = (forward * input.y + right * input.x).normalized;

            bool sprinting = sprintAction != null && sprintAction.IsPressed();
            float speed = sprinting ? runSpeed : walkSpeed;
            return direction * speed;
        }

        private void RotateTowards(Vector3 moveDirection)
        {
            float targetAngle = Mathf.Atan2(moveDirection.x, moveDirection.z) * Mathf.Rad2Deg;
            float smoothedAngle = Mathf.SmoothDampAngle(
                transform.eulerAngles.y, targetAngle, ref rotationVelocity, rotationSmoothTime);
            transform.rotation = Quaternion.Euler(0f, smoothedAngle, 0f);
        }

        private void ApplyGravity()
        {
            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = -2f; // small downward value keeps the controller grounded
            }

            verticalVelocity += gravity * Time.deltaTime;
        }

        private void HandleJump()
        {
            if (controller.isGrounded && jumpAction != null && jumpAction.WasPressedThisFrame())
            {
                verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);
            }
        }
    }
}
