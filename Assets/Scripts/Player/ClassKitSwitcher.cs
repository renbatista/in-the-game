using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.Player
{
    /// <summary>
    /// Liga/desliga os 3 kits de classe (Mago, Guerreiro, Arqueiro) sobre o mesmo
    /// protagonista base, sem duplicar o personagem.
    /// Cada peça fica parenteada diretamente ao seu osso (zero lag na animação).
    /// Teclas: 1 = Mago, 2 = Guerreiro, 3 = Arqueiro, 0 = Base limpa.
    /// </summary>
    public sealed class ClassKitSwitcher : MonoBehaviour
    {
        public enum KitType
        {
            Base = 0,
            Mago = 1,
            Guerreiro = 2,
            Arqueiro = 3
        }

        [SerializeField] private GameObject[] magoObjects = System.Array.Empty<GameObject>();
        [SerializeField] private GameObject[] guerreiroObjects = System.Array.Empty<GameObject>();
        [SerializeField] private GameObject[] arqueiroObjects = System.Array.Empty<GameObject>();
        [SerializeField] private KitType initialKit = KitType.Mago;

        public KitType CurrentKit { get; private set; }

        public void SetReferences(GameObject[] mago, GameObject[] guerreiro, GameObject[] arqueiro, KitType startKit = KitType.Mago)
        {
            magoObjects = mago ?? System.Array.Empty<GameObject>();
            guerreiroObjects = guerreiro ?? System.Array.Empty<GameObject>();
            arqueiroObjects = arqueiro ?? System.Array.Empty<GameObject>();
            initialKit = startKit;
        }

        private void Start()
        {
            SetKit((int)initialKit);
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.digit0Key.wasPressedThisFrame || kb.numpad0Key.wasPressedThisFrame) SetKit(0);
            else if (kb.digit1Key.wasPressedThisFrame || kb.numpad1Key.wasPressedThisFrame) SetKit(1);
            else if (kb.digit2Key.wasPressedThisFrame || kb.numpad2Key.wasPressedThisFrame) SetKit(2);
            else if (kb.digit3Key.wasPressedThisFrame || kb.numpad3Key.wasPressedThisFrame) SetKit(3);
        }

        public void SetKit(int kitIndex)
        {
            CurrentKit = (KitType)Mathf.Clamp(kitIndex, 0, 3);
            SetActiveArray(magoObjects, CurrentKit == KitType.Mago);
            SetActiveArray(guerreiroObjects, CurrentKit == KitType.Guerreiro);
            SetActiveArray(arqueiroObjects, CurrentKit == KitType.Arqueiro);
            Debug.Log($"[ClassKitSwitcher] Kit ativo: {CurrentKit}");
        }

        private static void SetActiveArray(GameObject[] objs, bool active)
        {
            if (objs == null) return;
            for (int i = 0; i < objs.Length; i++)
            {
                if (objs[i] != null) objs[i].SetActive(active);
            }
        }
    }
}
