using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.Player
{
    /// <summary>
    /// Controle simples de movimento em terceira pessoa usando CharacterController e Input System.
    /// Move o personagem relativo à câmera, gira suavemente na direção do movimento,
    /// aplica gravidade simples e alimenta o parâmetro Speed do Animator.
    /// </summary>
    [RequireComponent(typeof(CharacterController))]
    public sealed class ThirdPersonMotor : MonoBehaviour
    {
        [Header("Referências")]
        [SerializeField] private Transform cameraTransform;
        [SerializeField] private Animator animator;

        [Header("Movimento")]
        [SerializeField] private float walkSpeed = 3.2f;
        [SerializeField] private float rotationSpeed = 10f;
        [SerializeField] private float gravity = -20f;
        [SerializeField] private float groundedStickForce = -2f;

        [Header("Animação")]
        [SerializeField] private float speedDampTime = 0.1f;
        [SerializeField] private string speedParameterName = "Speed";

        private CharacterController controller;
        private int speedHash;
        private float verticalVelocity;

        public float CurrentPlanarSpeed { get; private set; }
        public bool IsGrounded => controller != null && controller.isGrounded;

        private void Awake()
        {
            controller = GetComponent<CharacterController>();
            speedHash = Animator.StringToHash(speedParameterName);

            if (animator == null)
            {
                animator = GetComponentInChildren<Animator>();
            }
            if (cameraTransform == null && Camera.main != null)
            {
                cameraTransform = Camera.main.transform;
            }
        }

        private void Update()
        {
            Vector2 input = ReadMoveInput();
            Vector3 moveDirection = ComputeCameraRelativeDirection(input);

            float targetPlanarSpeed = moveDirection.magnitude * walkSpeed;
            Vector3 horizontalVelocity = moveDirection * walkSpeed;

            if (moveDirection.sqrMagnitude > 0.0001f)
            {
                Quaternion targetRotation = Quaternion.LookRotation(moveDirection, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    targetRotation,
                    1f - Mathf.Exp(-rotationSpeed * Time.deltaTime));
            }

            if (controller.isGrounded && verticalVelocity < 0f)
            {
                verticalVelocity = groundedStickForce;
            }
            else
            {
                verticalVelocity += gravity * Time.deltaTime;
            }

            Vector3 velocity = horizontalVelocity + Vector3.up * verticalVelocity;
            controller.Move(velocity * Time.deltaTime);

            Vector3 actualHorizontal = new Vector3(controller.velocity.x, 0f, controller.velocity.z);
            CurrentPlanarSpeed = input.sqrMagnitude > 0.0001f
                ? Mathf.Max(targetPlanarSpeed, actualHorizontal.magnitude)
                : 0f;

            if (animator != null)
            {
                animator.SetFloat(speedHash, CurrentPlanarSpeed, speedDampTime, Time.deltaTime);
            }
        }

        private Vector2 ReadMoveInput()
        {
            Keyboard keyboard = Keyboard.current;
            if (keyboard == null)
            {
                return Vector2.zero;
            }

            float x = 0f;
            float y = 0f;

            if (keyboard.aKey.isPressed || keyboard.leftArrowKey.isPressed) x -= 1f;
            if (keyboard.dKey.isPressed || keyboard.rightArrowKey.isPressed) x += 1f;
            if (keyboard.sKey.isPressed || keyboard.downArrowKey.isPressed) y -= 1f;
            if (keyboard.wKey.isPressed || keyboard.upArrowKey.isPressed) y += 1f;

            Vector2 raw = new Vector2(x, y);
            return raw.sqrMagnitude > 1f ? raw.normalized : raw;
        }

        private Vector3 ComputeCameraRelativeDirection(Vector2 input)
        {
            if (input.sqrMagnitude < 0.0001f)
            {
                return Vector3.zero;
            }

            Vector3 forward;
            Vector3 right;

            if (cameraTransform != null)
            {
                forward = cameraTransform.forward;
                right = cameraTransform.right;
            }
            else
            {
                forward = Vector3.forward;
                right = Vector3.right;
            }

            forward.y = 0f;
            right.y = 0f;
            forward.Normalize();
            right.Normalize();

            Vector3 direction = forward * input.y + right * input.x;
            return direction.sqrMagnitude > 1f ? direction.normalized : direction;
        }
    }
}
