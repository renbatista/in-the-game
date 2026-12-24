using UnityEngine;

namespace InTheGame.Player
{
    /// <summary>
    /// Câmera em terceira pessoa simples atrás do personagem, com acompanhamento suave
    /// e proteção contra atravessar o chão (SphereCast + amostra de altura do Terrain).
    /// </summary>
    public sealed class ThirdPersonFollowCamera : MonoBehaviour
    {
        [Header("Alvo")]
        [SerializeField] private Transform target;
        [SerializeField] private Vector3 lookOffset = new Vector3(0f, 1.35f, 0f);

        [Header("Enquadramento")]
        [SerializeField] private float distance = 4.8f;
        [SerializeField] private float height = 1.9f;
        [SerializeField] private float positionSmoothTime = 0.14f;
        [SerializeField] private float lookSmoothSpeed = 12f;

        [Header("Proteção contra o chão")]
        [SerializeField] private float minGroundClearance = 0.45f;
        [SerializeField] private float collisionRadius = 0.25f;
        [SerializeField] private LayerMask collisionMask = ~0;

        private Vector3 velocity;
        private float followYaw;
        private bool initialized;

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
            Quaternion yawRotation = Quaternion.Euler(0f, followYaw, 0f);
            Vector3 desiredOffset = yawRotation * new Vector3(0f, height, -distance);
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
            Vector3 focusPoint = target.position + lookOffset;
            Quaternion yawRotation = Quaternion.Euler(0f, followYaw, 0f);
            Vector3 desiredPosition = focusPoint + yawRotation * new Vector3(0f, height, -distance);
            desiredPosition = ClampAgainstCollisionsAndTerrain(focusPoint, desiredPosition);

            transform.position = desiredPosition;
            transform.LookAt(focusPoint, Vector3.up);
            velocity = Vector3.zero;
            initialized = true;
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
