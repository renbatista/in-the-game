using System.Collections;
using InTheGame.Player;
using InTheGame.World;
using UnityEngine;

namespace InTheGame.RPG
{
    /// <summary>
    /// IA simples dos inimigos (Slime, Goblin, Demônio Voador e chefe Troll).
    /// Escala automaticamente com o nível do jogador (exceto Troll, fixo no nível 10).
    /// Frente nativa dos prefabs Quaternius: +Z.
    /// </summary>
    public sealed class EnemyController : MonoBehaviour
    {
        [Header("Identidade")]
        [SerializeField] private EnemyKind enemyKind = EnemyKind.Slime;
        [SerializeField] private bool allowRespawn = true;
        [SerializeField] private float respawnDelay = 12f;

        [Header("Comportamento")]
        [SerializeField] private float aggroRange = 11f;
        [SerializeField] private float attackRange = 2.1f;
        [SerializeField] private float moveSpeed = 3.2f;
        [SerializeField] private float attackCooldown = 1.4f;
        [SerializeField] private float leashRadius = 18f;

        public EnemyKind Kind => enemyKind;
        public bool IsDead { get; private set; }
        public int CurrentHP { get; private set; }
        public int MaxHP => _stats.MaxHP;
        public int DisplayLevel => _stats.DisplayLevel;
        public string DisplayName => _stats.DisplayName;

        private EnemyStats _stats;
        private Vector3 _homePosition;
        private Animator _animator;
        private Collider _mainCollider;
        private Renderer[] _renderers;
        private Transform _player;
        private PlayerStats _playerStats;
        private float _nextAttackTime;
        private float _hitFlashTimer;
        private GUIStyle _hpTextStyle;
        private Texture2D _whiteTex;

        private int _speedHash;
        private int _attackHash;
        private int _dieHash;

        public void Configure(EnemyKind kind, bool respawn, float customAggro = 11f, float customAttackRange = 2.1f, float customSpeed = 3.2f)
        {
            enemyKind = kind;
            allowRespawn = respawn;
            aggroRange = customAggro;
            attackRange = customAttackRange;
            moveSpeed = customSpeed;
        }

        private void Awake()
        {
            _homePosition = transform.position;
            _animator = GetComponentInChildren<Animator>(true);
            _mainCollider = GetComponent<Collider>();
            _renderers = GetComponentsInChildren<Renderer>(true);

            _speedHash = Animator.StringToHash("Speed");
            _attackHash = Animator.StringToHash("Attack");
            _dieHash = Animator.StringToHash("Die");
        }

        private void Start()
        {
            GameSession.EnsureInitialized();
            ApplyStatsFromSession();
            FindPlayer();
        }

        private void ApplyStatsFromSession()
        {
            _stats = GameSession.ComputeEnemyStats(enemyKind, GameSession.Level);
            CurrentHP = _stats.MaxHP;
            IsDead = false;
        }

        private void FindPlayer()
        {
            ThirdPersonMotor motor = FindFirstObjectByType<ThirdPersonMotor>();
            if (motor != null)
            {
                _player = motor.transform;
                _playerStats = motor.GetComponent<PlayerStats>();
            }
        }

        private void Update()
        {
            if (_hitFlashTimer > 0f) _hitFlashTimer -= Time.deltaTime;
            if (IsDead) return;

            if (_player == null)
            {
                FindPlayer();
                if (_player == null) return;
            }

            Vector3 toPlayer = _player.position - transform.position;
            toPlayer.y = 0f;
            float distToPlayer = toPlayer.magnitude;

            Vector3 toHome = _homePosition - transform.position;
            toHome.y = 0f;
            float distFromHome = toHome.magnitude;

            // Se o jogador entrar numa zona segura da vila ou fugir demais, volta pra casa.
            bool playerSafe = MonsterBlocker.IsInsideSafeZone(_player.position);
            bool shouldChase = !playerSafe && distToPlayer <= aggroRange && distFromHome <= leashRadius;

            float animSpeed = 0f;

            if (shouldChase)
            {
                Vector3 dir = distToPlayer > 0.01f ? toPlayer / distToPlayer : transform.forward;
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir, Vector3.up),
                    1f - Mathf.Exp(-9f * Time.deltaTime));

                if (distToPlayer > attackRange)
                {
                    Vector3 candidate = transform.position + dir * (moveSpeed * Time.deltaTime);
                    if (!MonsterBlocker.IsInsideSafeZone(candidate))
                    {
                        candidate = ClampToTerrain(candidate);
                        transform.position = candidate;
                        animSpeed = moveSpeed;
                    }
                }
                else if (Time.time >= _nextAttackTime)
                {
                    PerformAttack();
                }
            }
            else if (distFromHome > 0.6f)
            {
                Vector3 dir = toHome / distFromHome;
                transform.rotation = Quaternion.Slerp(
                    transform.rotation,
                    Quaternion.LookRotation(dir, Vector3.up),
                    1f - Mathf.Exp(-6f * Time.deltaTime));
                Vector3 candidate = ClampToTerrain(transform.position + dir * (moveSpeed * 0.75f * Time.deltaTime));
                transform.position = candidate;
                animSpeed = moveSpeed * 0.75f;
            }

            if (_animator != null)
            {
                _animator.SetFloat(_speedHash, animSpeed, 0.1f, Time.deltaTime);
            }
        }

        private Vector3 ClampToTerrain(Vector3 pos)
        {
            Terrain t = Terrain.activeTerrain;
            if (t != null)
            {
                pos.y = t.SampleHeight(pos) + t.transform.position.y;
            }
            return pos;
        }

        private void PerformAttack()
        {
            _nextAttackTime = Time.time + attackCooldown;
            if (_animator != null) _animator.SetTrigger(_attackHash);

            if (_playerStats != null)
            {
                _playerStats.ReceiveEnemyHit(_stats.Attack, _stats.DisplayName);
            }
        }

        public void TakeDamage(int rawDamage, bool isMagic)
        {
            if (IsDead) return;

            float defMitigation = isMagic ? _stats.Defense * 0.25f : _stats.Defense * 0.5f;
            int finalDamage = Mathf.Max(3, rawDamage - Mathf.RoundToInt(defMitigation));
            CurrentHP = Mathf.Max(0, CurrentHP - finalDamage);
            _hitFlashTimer = 0.14f;

            // Recuo curto visual.
            if (_player != null)
            {
                Vector3 knock = transform.position - _player.position;
                knock.y = 0f;
                if (knock.sqrMagnitude > 0.01f)
                {
                    Vector3 candidate = ClampToTerrain(transform.position + knock.normalized * 0.35f);
                    if (!MonsterBlocker.IsInsideSafeZone(candidate))
                        transform.position = candidate;
                }
            }

            GameSession.Notify($"{_stats.DisplayName}: -{finalDamage}", isMagic ? new Color(0.5f, 0.85f, 1f) : new Color(1f, 0.9f, 0.45f), 1.1f);

            if (CurrentHP <= 0)
            {
                Die();
            }
        }

        private void Die()
        {
            IsDead = true;
            if (_animator != null)
            {
                _animator.SetFloat(_speedHash, 0f);
                _animator.SetTrigger(_dieHash);
            }
            if (_mainCollider != null) _mainCollider.enabled = false;

            GameSession.AddXPAndGold(_stats.XPReward, _stats.GoldReward);
            GameSession.RegisterEnemyDefeated(enemyKind);

            StartCoroutine(DeathSequence());
        }

        private IEnumerator DeathSequence()
        {
            yield return new WaitForSeconds(1.8f);
            SetVisible(false);

            if (allowRespawn)
            {
                yield return new WaitForSeconds(respawnDelay);
                transform.position = _homePosition;
                ApplyStatsFromSession();
                if (_mainCollider != null) _mainCollider.enabled = true;
                SetVisible(true);
            }
            else
            {
                Destroy(gameObject);
            }
        }

        private void SetVisible(bool visible)
        {
            if (_renderers == null) return;
            for (int i = 0; i < _renderers.Length; i++)
            {
                if (_renderers[i] != null) _renderers[i].enabled = visible;
            }
        }

        private void OnGUI()
        {
            if (IsDead || PrototypeHUD.HideHud) return;
            Camera cam = Camera.main;
            if (cam == null) return;

            float camDist = Vector3.Distance(cam.transform.position, transform.position);
            if (camDist > 18f) return;

            float headOffset = enemyKind == EnemyKind.Troll ? 3.8f : (enemyKind == EnemyKind.DemonioVoador ? 3.1f : 1.85f);
            Vector3 screenPos = cam.WorldToScreenPoint(transform.position + Vector3.up * headOffset);
            if (screenPos.z <= 0f) return;

            EnsureGui();
            float barW = enemyKind == EnemyKind.Troll ? 136f : 92f;
            float x = screenPos.x - barW * 0.5f;
            float y = Screen.height - screenPos.y - 24f;

            GUI.Label(new Rect(x - 16f, y - 18f, barW + 32f, 18f), $"{_stats.DisplayName} Nv {_stats.DisplayLevel}", _hpTextStyle);

            Color prev = GUI.color;
            GUI.color = new Color(0.1f, 0.1f, 0.12f, 0.85f);
            GUI.DrawTexture(new Rect(x, y, barW, 8f), _whiteTex);

            float ratio = _stats.MaxHP > 0 ? Mathf.Clamp01((float)CurrentHP / _stats.MaxHP) : 0f;
            GUI.color = _hitFlashTimer > 0f ? Color.white : (enemyKind == EnemyKind.Troll ? new Color(0.95f, 0.35f, 0.15f) : new Color(0.88f, 0.22f, 0.24f));
            GUI.DrawTexture(new Rect(x + 1f, y + 1f, (barW - 2f) * ratio, 6f), _whiteTex);
            GUI.color = prev;
        }

        private void EnsureGui()
        {
            if (_whiteTex == null)
            {
                _whiteTex = new Texture2D(1, 1);
                _whiteTex.SetPixel(0, 0, Color.white);
                _whiteTex.Apply();
            }
            if (_hpTextStyle == null)
            {
                _hpTextStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 11,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white }
                };
            }
        }
    }
}
