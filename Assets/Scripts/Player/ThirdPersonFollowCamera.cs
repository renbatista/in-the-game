using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.Player
{
    /// <summary>
    /// Câmera orbital em terceira pessoa controlada pelo mouse (Input System).
    /// Gira com o mouse quando o cursor está travado (clique esquerdo) ou enquanto
    /// o botão direito estiver pressionado; scroll ajusta o zoom; ESC solta o cursor.
    /// Mantém proteção contra atravessar paredes (SphereCast) e o chão (Terrain).
    /// </summary>
    public sealed class ThirdPersonFollowCamera : MonoBehaviour
    {
        [Header("Alvo")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.35f, 0f);

        [Header("Enquadramento e Zoom")]
        [SerializeField] private float distance = 5.0f;
        [SerializeField] private float minDistance = 3.0f;
        [SerializeField] private float maxDistance = 12.0f;
        [SerializeField] private float zoomSensitivity = 0.6f;
        [SerializeField] private float positionSmoothTime = 0.08f;
        [SerializeField] private float lookSmoothSpeed = 16f;

        [Header("Controle do Mouse")]
        [SerializeField] private float mouseSensitivityX = 0.22f;
        [SerializeField] private float mouseSensitivityY = 0.16f;
        [SerializeField] private float defaultPitch = 16f;
        [SerializeField] private float minPitch = -10f;
        [SerializeField] private float maxPitch = 58f;
        [SerializeField] private bool lockCursorOnClick = true;

        [Header("Proteção contra paredes e chão")]
        [SerializeField] private float minGroundClearance = 0.45f;
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private Vector3 velocity;
        private float followYaw;
        private float pitch;
        private bool initialized;

        public static bool InputBlocked { get; set; }

        public float Yaw => followYaw;
        public float Pitch => pitch;
        public float Distance => distance;

        public void SetTarget(Transform newTarget)
        {
            target = newTarget;
            if (target != null)
            {
                SnapBehindTarget();
            }
        }

        private void Start()
        {
            if (target != null)
            {
                SnapBehindTarget();
            }
        }

        private void Update()
        {
            HandleCursorAndMouseInput();
        }

        private void LateUpdate()
        {
            if (target == null)
            {
                return;
            }

            if (!initialized)
            {
                SnapBehindTarget();
                return;
            }

            Vector3 focusPoint = target.position + lookOffset;
            Quaternion orbitRotation = Quaternion.Euler(pitch, followYaw, 0f);
            Vector3 desiredOffset = orbitRotation * new Vector3(0f, 0f, -distance);
            Vector3 desiredPosition = focusPoint + desiredOffset;

            desiredPosition = ClampAgainstCollisionsAndTerrain(focusPoint, desiredPosition);

            transform.position = Vector3.SmoothDamp(
                transform.position,
                desiredPosition,
                ref velocity,
                positionSmoothTime);

            Vector3 toTarget = focusPoint - transform.position;
            if (toTarget.sqrMagnitude > 0.0001f)
            {
                Quaternion desiredRotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    desiredRotation,
                    1f - Mathf.Exp(-lookSmoothSpeed * Time.deltaTime));
            }
        }

        public void SnapBehindTarget()
        {
            if (target == null)
            {
                return;
            }

            followYaw = target.eulerAngles.y;
            pitch = Mathf.Clamp(defaultPitch, minPitch, maxPitch);

            Vector3 focusPoint = target.position + lookOffset;
            Quaternion orbitRotation = Quaternion.Euler(pitch, followYaw, 0f);
            Vector3 desiredPosition = focusPoint + orbitRotation * new Vector3(0f, 0f, -distance);
            desiredPosition = ClampAgainstCollisionsAndTerrain(focusPoint, desiredPosition);

            transform.position = desiredPosition;
            transform.LookAt(focusPoint, Vector3.up);
            velocity = Vector3.zero;
            initialized = true;
        }

        private void HandleCursorAndMouseInput()
        {
            if (InputBlocked)
            {
                if (Cursor.lockState != CursorLockMode.None || !Cursor.visible)
                {
                    Cursor.lockState = CursorLockMode.None;
                    Cursor.visible = true;
                }
                return;
            }

            Keyboard keyboard = Keyboard.current;
            if (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.None;
                Cursor.visible = true;
            }

            Mouse mouse = Mouse.current;
            if (mouse == null)
            {
                return;
            }

            if (lockCursorOnClick && Cursor.lockState != CursorLockMode.Locked && mouse.leftButton.wasPressedThisFrame)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }

            // Gira a câmera com o cursor travado OU enquanto segura o botão direito (útil no Editor).
            bool canOrbit = Cursor.lockState == CursorLockMode.Locked || mouse.rightButton.isPressed;
            if (canOrbit)
            {
                Vector2 delta = mouse.delta.ReadValue();
                followYaw += delta.x * mouseSensitivityX;
                pitch = Mathf.Clamp(pitch - delta.y * mouseSensitivityY, minPitch, maxPitch);
            }

            float scrollY = mouse.scroll.ReadValue().y;
            if (Mathf.Abs(scrollY) > 0.01f)
            {
                float scrollSteps = scrollY / 120f;
                distance = Mathf.Clamp(distance - scrollSteps * zoomSensitivity, minDistance, maxDistance);
            }
        }

        private Vector3 ClampAgainstCollisionsAndTerrain(Vector3 focusPoint, Vector3 desiredPosition)
        {
            Vector3 ray = desiredPosition - focusPoint;
            float rayLength = ray.magnitude;

            if (rayLength > 0.01f)
            {
                Vector3 rayDir = ray / rayLength;
                RaycastHit[] hits = Physics.SphereCastAll(
                    focusPoint,
                    collisionRadius,
                    rayDir,
                    rayLength,
                    collisionMask,
                    QueryTriggerInteraction.Ignore);

                float closestDistance = rayLength;
                for (int i = 0; i < hits.Length; i++)
                {
                    Transform hitTransform = hits[i].transform;
                    if (hitTransform == target || hitTransform.IsChildOf(target))
                    {
                        continue;
                    }

                    if (hits[i].distance < closestDistance)
                    {
                        closestDistance = Mathf.Max(0.8f, hits[i].distance - 0.1f);
                    }
                }

                desiredPosition = focusPoint + rayDir * closestDistance;
            }

            Terrain activeTerrain = Terrain.activeTerrain;
            if (activeTerrain != null)
            {
                float terrainY = activeTerrain.SampleHeight(desiredPosition) + activeTerrain.transform.position.y;
                float minY = terrainY + minGroundClearance;
                if (desiredPosition.y < minY)
                {
                    desiredPosition.y = minY;
                }
            }

            return desiredPosition;
        }
    }
}
