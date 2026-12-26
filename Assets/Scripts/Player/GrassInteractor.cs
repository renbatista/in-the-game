using UnityEngine;

namespace InTheGame.Player
{
    /// <summary>
    /// Envia a posição suavizada do jogador para o shader da grama interativa
    /// (URP_Grass.shader / Wind Grass), sem substituir o ThirdPersonMotor.
    /// </summary>
    public sealed class GrassInteractor : MonoBehaviour
    {
        [SerializeField] private float pushRadius = 1.85f;
        [SerializeField] private float smoothTime = 0.08f;

        private static readonly int GlobalPlayerPosId = Shader.PropertyToID("_GlobalPlayerPos");
        private static readonly int GlobalPlayerRadiusId = Shader.PropertyToID("_GlobalPlayerRadius");

        private Vector3 _smoothedPos;
        private Vector3 _velocity;

        private void Awake()
        {
            _smoothedPos = transform.position;
        }

        private void Update()
        {
            _smoothedPos = Vector3.SmoothDamp(_smoothedPos, transform.position, ref _velocity, smoothTime);
            Shader.SetGlobalVector(GlobalPlayerPosId, _smoothedPos);
            Shader.SetGlobalFloat(GlobalPlayerRadiusId, pushRadius);
        }
    }
}
