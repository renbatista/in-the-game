using InTheGame.Player;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace InTheGame.RPG
{
    /// <summary>
    /// Liga o personagem na cena ao GameSession: sincroniza o kit visual da classe,
    /// consome poções (Q = vida, R = mana), aplica dano com defesa/esquiva e
    /// trata morte com retorno à Vila.
    /// </summary>
    public sealed class PlayerStats : MonoBehaviour
    {
        [Header("Referências (auto-preenchidas se vazias)")]
        [SerializeField] private ClassKitSwitcher kitSwitcher;
        [SerializeField] private CharacterController controller;

        private bool _isRespawning;
        private ClassKitSwitcher.KitType _lastSyncedKit;

        private void Awake()
        {
            GameSession.EnsureInitialized();

            if (kitSwitcher == null) kitSwitcher = GetComponentInChildren<ClassKitSwitcher>(true);
            if (controller == null) controller = GetComponent<CharacterController>();
        }

        private void OnEnable()
        {
            GameSession.OnClassChanged += ApplyClassKit;
        }

        private void OnDisable()
        {
            GameSession.OnClassChanged -= ApplyClassKit;
        }

        private void Start()
        {
            ApplyClassKit();
        }

        private void Update()
        {
            // Sincroniza troca rápida de classe via teclas 1/2/3 no ClassKitSwitcher.
            if (kitSwitcher != null && kitSwitcher.CurrentKit != _lastSyncedKit)
            {
                _lastSyncedKit = kitSwitcher.CurrentKit;
                if (_lastSyncedKit != ClassKitSwitcher.KitType.Base)
                {
                    PlayerClass mapped = (PlayerClass)(int)_lastSyncedKit;
                    if (GameSession.SelectedClass != mapped)
                    {
                        GameSession.SelectClass(mapped, restoreVitals: false);
                        GameSession.Notify($"Classe: {GameSession.GetClassDisplayName(mapped)}", new Color(0.85f, 0.92f, 1f), 1.8f);
                    }
                }
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (kb.qKey.wasPressedThisFrame)
            {
                GameSession.UseHealthPotion();
            }
            else if (kb.rKey.wasPressedThisFrame)
            {
                GameSession.UseManaPotion();
            }
        }

        public void ApplyClassKit()
        {
            if (kitSwitcher == null) return;
            var target = (ClassKitSwitcher.KitType)(int)GameSession.SelectedClass;
            if (target == ClassKitSwitcher.KitType.Base) target = ClassKitSwitcher.KitType.Guerreiro;
            kitSwitcher.SetKit((int)target);
            _lastSyncedKit = target;
        }

        /// <summary>
        /// Aplica dano ao jogador considerando esquiva (Speed -> EnemyMissChance) e defesa.
        /// Retorna true se acertou, false se foi MISS.
        /// </summary>
        public bool ReceiveEnemyHit(int rawDamage, string attackerName = "Inimigo")
        {
            if (_isRespawning) return false;

            CharacterStats stats = GameSession.GetCurrentStats();
            if (Random.value < stats.EnemyMissChance)
            {
                GameSession.Notify($"MISS! ({attackerName} errou)", new Color(0.75f, 0.95f, 1f), 1.6f);
                return false;
            }

            int mitigated = Mathf.Max(2, rawDamage - Mathf.RoundToInt(stats.Defense * 0.65f));
            GameSession.CurrentHP = Mathf.Max(0, GameSession.CurrentHP - mitigated);
            GameSession.Notify($"-{mitigated} HP ({attackerName})", new Color(1f, 0.42f, 0.42f), 1.5f);

            if (GameSession.CurrentHP <= 0)
            {
                HandleDeath();
            }

            return true;
        }

        public bool ConsumeMana(int amount)
        {
            if (GameSession.CurrentMP < amount)
            {
                GameSession.Notify("Mana insuficiente!", new Color(0.55f, 0.78f, 1f), 1.5f);
                return false;
            }
            GameSession.CurrentMP -= amount;
            return true;
        }

        private void HandleDeath()
        {
            if (_isRespawning) return;
            _isRespawning = true;

            CharacterStats stats = GameSession.GetCurrentStats();
            GameSession.CurrentHP = Mathf.Max(1, Mathf.RoundToInt(stats.MaxHP * 0.5f));
            GameSession.CurrentMP = stats.MaxMP;
            GameSession.Notify("Você caiu! Retornando à Vila...", new Color(1f, 0.55f, 0.35f), 3.2f);

            if (Application.CanStreamedLevelBeLoaded("Fase1_Vila"))
            {
                SceneManager.LoadScene("Fase1_Vila");
            }
            else
            {
                // Fallback enquanto a cena da Vila não existe.
                if (controller != null) controller.enabled = false;
                transform.position = Vector3.zero;
                if (controller != null) controller.enabled = true;
                _isRespawning = false;
            }
        }
    }
}
