using UnityEngine;

namespace InTheGame.Player
{
    /// <summary>
    /// Flutuação suave (senoide vertical + leve oscilação) para props mágicos como o grimório.
    /// </summary>
    public sealed class FloatingProp : MonoBehaviour
    {
        [SerializeField] private float bobAmplitude = 0.045f;
        [SerializeField] private float bobFrequency = 2.0f;
        [SerializeField] private float tiltDegrees = 5.0f;

        private Vector3 baseLocalPosition;
        private Quaternion baseLocalRotation;
        private bool initialized;

        private void Start()
        {
            baseLocalPosition = transform.localPosition;
            baseLocalRotation = transform.localRotation;
            initialized = true;
        }

        private void LateUpdate()
        {
            if (!initialized) return;
            float t = Time.time * bobFrequency;
            transform.localPosition = baseLocalPosition + Vector3.up * (Mathf.Sin(t) * bobAmplitude);
            transform.localRotation = baseLocalRotation * Quaternion.Euler(Mathf.Sin(t * 0.7f) * tiltDegrees, 0f, Mathf.Cos(t * 0.5f) * tiltDegrees * 0.6f);
        }
    }
}
