using UnityEngine;

namespace InTheGame.Player
{
    /// <summary>
    /// Fecha os dedos da mão que segura a arma ativa (cajado/espada na direita,
    /// arco na esquerda) em LateUpdate após o Animator, para que o personagem
    /// realmente segure o cabo durante idle, walk e run.
    /// </summary>
    public sealed class HandGripPose : MonoBehaviour
    {
        [SerializeField] private ClassKitSwitcher kitSwitcher;
        [SerializeField] private Animator animator;
        [SerializeField] private float fingerCurlDegrees = 62f;
        [SerializeField] private float thumbCurlDegrees = 38f;

        private Transform[] rightFingers;
        private Transform[] leftFingers;
        private Transform[] rightThumb;
        private Transform[] leftThumb;
        private bool initialized;

        private void Start()
        {
            if (kitSwitcher == null) kitSwitcher = GetComponent<ClassKitSwitcher>();
            if (animator == null) animator = GetComponent<Animator>();
            CacheBones();
        }

        private void CacheBones()
        {
            if (animator == null || !animator.isHuman) return;

            rightFingers = CollectBones(
                HumanBodyBones.RightIndexProximal, HumanBodyBones.RightIndexIntermediate, HumanBodyBones.RightIndexDistal,
                HumanBodyBones.RightMiddleProximal, HumanBodyBones.RightMiddleIntermediate, HumanBodyBones.RightMiddleDistal,
                HumanBodyBones.RightRingProximal, HumanBodyBones.RightRingIntermediate, HumanBodyBones.RightRingDistal,
                HumanBodyBones.RightLittleProximal, HumanBodyBones.RightLittleIntermediate, HumanBodyBones.RightLittleDistal);

            leftFingers = CollectBones(
                HumanBodyBones.LeftIndexProximal, HumanBodyBones.LeftIndexIntermediate, HumanBodyBones.LeftIndexDistal,
                HumanBodyBones.LeftMiddleProximal, HumanBodyBones.LeftMiddleIntermediate, HumanBodyBones.LeftMiddleDistal,
                HumanBodyBones.LeftRingProximal, HumanBodyBones.LeftRingIntermediate, HumanBodyBones.LeftRingDistal,
                HumanBodyBones.LeftLittleProximal, HumanBodyBones.LeftLittleIntermediate, HumanBodyBones.LeftLittleDistal);

            rightThumb = CollectBones(HumanBodyBones.RightThumbProximal, HumanBodyBones.RightThumbIntermediate, HumanBodyBones.RightThumbDistal);
            leftThumb = CollectBones(HumanBodyBones.LeftThumbProximal, HumanBodyBones.LeftThumbIntermediate, HumanBodyBones.LeftThumbDistal);
            initialized = true;
        }

        private Transform[] CollectBones(params HumanBodyBones[] ids)
        {
            var list = new System.Collections.Generic.List<Transform>(ids.Length);
            for (int i = 0; i < ids.Length; i++)
            {
                Transform t = animator.GetBoneTransform(ids[i]);
                if (t != null) list.Add(t);
            }
            return list.ToArray();
        }

        private void LateUpdate()
        {
            if (!initialized || kitSwitcher == null) return;

            var kit = kitSwitcher.CurrentKit;
            if (kit == ClassKitSwitcher.KitType.Mago || kit == ClassKitSwitcher.KitType.Guerreiro)
            {
                CurlGroup(rightFingers, fingerCurlDegrees, isLeft: false);
                CurlGroup(rightThumb, thumbCurlDegrees, isLeft: false);
            }
            else if (kit == ClassKitSwitcher.KitType.Arqueiro)
            {
                CurlGroup(leftFingers, fingerCurlDegrees, isLeft: true);
                CurlGroup(leftThumb, thumbCurlDegrees, isLeft: true);
            }
        }

        private static void CurlGroup(Transform[] bones, float degrees, bool isLeft)
        {
            if (bones == null) return;
            // Nos ossos do Tripo os dedos flexionam em torno do eixo local Z/X; usamos Z suavemente.
            float sign = isLeft ? -1f : 1f;
            Quaternion delta = Quaternion.Euler(0f, 0f, sign * degrees);
            for (int i = 0; i < bones.Length; i++)
            {
                if (bones[i] != null)
                {
                    bones[i].localRotation = bones[i].localRotation * delta;
                }
            }
        }
    }
}
