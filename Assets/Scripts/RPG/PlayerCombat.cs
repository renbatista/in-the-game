using System.Collections;
using System.Collections.Generic;
using InTheGame.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.RPG
{
    /// <summary>
    /// Combate básico e especial do protagonista para as 3 classes:
    /// Guerreiro (corpo a corpo), Arqueiro (flecha) e Mago (esfera arcana).
    /// Controles: Clique esquerdo ou F = ataque básico | C = golpe especial (12 MP).
    /// </summary>
    public sealed class PlayerCombat : MonoBehaviour
    {
        [Header("Geral")]
        [SerializeField] private float attackCooldown = 0.55f;
        [SerializeField] private float specialCooldown = 1.15f;
        [SerializeField] private int specialManaCost = 12;

        [Header("Alcance")]
        [SerializeField] private float meleeRange = 2.6f;
        [SerializeField] private float rangedRange = 16f;
        [SerializeField] private float projectileSpeed = 22f;

        private float _nextAttackTime;
        private float _nextSpecialTime;
        private Transform _visualRoot;
        private Animator _animator;
        private Coroutine _swingRoutine;
        private PlayerStats _playerStats;

        private static readonly int AttackMeleeHash = Animator.StringToHash("AttackMelee");
        private static readonly int AttackSpecialHash = Animator.StringToHash("AttackSpecial");

        private void Awake()
        {
            _playerStats = GetComponent<PlayerStats>();
            _animator = GetComponentInChildren<Animator>(true);
            _visualRoot = _animator != null ? _animator.transform : transform;
        }

        private void Update()
        {
            if (ThirdPersonFollowCamera.InputBlocked) return;

            Keyboard kb = Keyboard.current;
            Mouse mouse = Mouse.current;

            bool basicPressed = (kb != null && kb.fKey.wasPressedThisFrame)
                                || (mouse != null && mouse.leftButton.wasPressedThisFrame && Cursor.lockState == CursorLockMode.Locked);
            bool specialPressed = kb != null && kb.cKey.wasPressedThisFrame;

            if (basicPressed && Time.time >= _nextAttackTime)
            {
                PerformAttack(isSpecial: false);
            }
            else if (specialPressed && Time.time >= _nextSpecialTime)
            {
                PerformAttack(isSpecial: true);
            }
        }

        /// <summary>
        /// Dispara um ataque (público para facilitar testes em Play Mode).
        /// </summary>
        public bool PerformAttack(bool isSpecial)
        {
            if (isSpecial)
            {
                if (_playerStats != null && !_playerStats.ConsumeMana(specialManaCost))
                    return false;
                if (_playerStats == null)
                {
                    if (GameSession.CurrentMP < specialManaCost)
                    {
                        GameSession.Notify("Mana insuficiente!", new Color(0.55f, 0.78f, 1f), 1.5f);
                        return false;
                    }
                    GameSession.CurrentMP -= specialManaCost;
                }
                _nextSpecialTime = Time.time + specialCooldown;
            }
            else
            {
                _nextAttackTime = Time.time + attackCooldown;
            }

            CharacterStats stats = GameSession.GetCurrentStats();
            PlayerClass cls = GameSession.SelectedClass;

            float maxDist = cls == PlayerClass.Guerreiro ? meleeRange + 2.2f : rangedRange;
            EnemyController target = FindBestTarget(maxDist);

            // Vira suavemente para o alvo próximo se existir.
            if (target != null)
            {
                Vector3 toTarget = target.transform.position - transform.position;
                toTarget.y = 0f;
                if (toTarget.sqrMagnitude > 0.01f)
                {
                    transform.rotation = Quaternion.LookRotation(toTarget.normalized, Vector3.up);
                }
            }

            if (_swingRoutine != null) StopCoroutine(_swingRoutine);
            _swingRoutine = StartCoroutine(PlaySwingFeedback(cls, isSpecial));

            // Dispara animação Humanoid real do Kevin Iglesias no Guerreiro (ou golpe especial).
            if (_animator != null && cls == PlayerClass.Guerreiro)
            {
                _animator.SetTrigger(isSpecial ? AttackSpecialHash : AttackMeleeHash);
            }

            if (cls == PlayerClass.Guerreiro)
            {
                int dmg = Mathf.RoundToInt(stats.Attack * (isSpecial ? 1.7f : 1.0f));
                ExecuteMelee(dmg, isSpecial);
            }
            else if (cls == PlayerClass.Arqueiro)
            {
                int dmg = Mathf.RoundToInt(stats.Attack * (isSpecial ? 1.6f : 1.0f));
                ExecuteProjectile(dmg, isMagic: false, isSpecial, new Color(0.95f, 0.85f, 0.35f), 0.14f, target);
            }
            else // Mago
            {
                int dmg = Mathf.RoundToInt(stats.MagicAttack * (isSpecial ? 1.8f : 1.0f));
                ExecuteProjectile(dmg, isMagic: true, isSpecial, new Color(0.35f, 0.75f, 1f), isSpecial ? 0.42f : 0.26f, target);
            }

            return true;
        }

        private void ExecuteMelee(int damage, bool isSpecial)
        {
            float range = isSpecial ? meleeRange + 1.0f : meleeRange;
            SpawnSlashEffect(isSpecial ? new Color(1f, 0.65f, 0.2f) : new Color(0.95f, 0.95f, 1f), range * 0.7f);

            Collider[] hits = Physics.OverlapSphere(transform.position + transform.forward * (range * 0.48f) + Vector3.up * 1.0f, range * 0.62f);
            var damaged = new HashSet<EnemyController>();
            for (int i = 0; i < hits.Length; i++)
            {
                EnemyController enemy = hits[i].GetComponentInParent<EnemyController>();
                if (enemy == null || enemy.IsDead || damaged.Contains(enemy)) continue;
                damaged.Add(enemy);
                enemy.TakeDamage(damage, isMagic: false);
            }

            if (damaged.Count == 0 && isSpecial)
            {
                GameSession.Notify("Golpe Giratório!", new Color(1f, 0.82f, 0.35f), 1.0f);
            }
        }

        private void ExecuteProjectile(int damage, bool isMagic, bool isSpecial, Color color, float radius, EnemyController target)
        {
            Vector3 origin = transform.position + Vector3.up * 1.3f + transform.forward * 0.7f;
            Vector3 dir = transform.forward;
            if (target != null)
            {
                dir = ((target.transform.position + Vector3.up * 1.0f) - origin).normalized;
            }

            StartCoroutine(AnimateProjectile(origin, dir, damage, isMagic, isSpecial, color, radius));
        }

        private IEnumerator AnimateProjectile(Vector3 origin, Vector3 dir, int damage, bool isMagic, bool isSpecial, Color color, float radius)
        {
            GameObject orb = GameObject.CreatePrimitive(isMagic ? PrimitiveType.Sphere : PrimitiveType.Capsule);
            orb.name = isMagic ? "_VFX_MagicBolt" : "_VFX_Arrow";
            Destroy(orb.GetComponent<Collider>());
            orb.transform.position = origin;
            orb.transform.rotation = Quaternion.LookRotation(dir, Vector3.up) * (isMagic ? Quaternion.identity : Quaternion.Euler(90f, 0f, 0f));
            orb.transform.localScale = isMagic ? Vector3.one * (radius * 2f) : new Vector3(0.08f, 0.48f, 0.08f);

            Material mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
            mat.color = color;
            orb.GetComponent<Renderer>().sharedMaterial = mat;

            float traveled = 0f;
            bool hitSomething = false;
            float speed = isSpecial ? projectileSpeed * 1.2f : projectileSpeed;

            while (traveled < rangedRange && !hitSomething)
            {
                float step = speed * Time.deltaTime;
                orb.transform.position += dir * step;
                traveled += step;

                Collider[] cols = Physics.OverlapSphere(orb.transform.position, Mathf.Max(0.35f, radius));
                for (int i = 0; i < cols.Length; i++)
                {
                    EnemyController enemy = cols[i].GetComponentInParent<EnemyController>();
                    if (enemy != null && !enemy.IsDead)
                    {
                        if (isSpecial && isMagic)
                        {
                            // Explosão arcana em área.
                            Collider[] aoe = Physics.OverlapSphere(orb.transform.position, 3.2f);
                            var seen = new HashSet<EnemyController>();
                            for (int j = 0; j < aoe.Length; j++)
                            {
                                EnemyController e = aoe[j].GetComponentInParent<EnemyController>();
                                if (e != null && !e.IsDead && seen.Add(e))
                                    e.TakeDamage(damage, isMagic: true);
                            }
                            SpawnImpactBurst(orb.transform.position, color, 2.2f);
                        }
                        else
                        {
                            enemy.TakeDamage(damage, isMagic);
                            SpawnImpactBurst(orb.transform.position, color, 0.7f);
                        }
                        hitSomething = true;
                        break;
                    }
                }
                yield return null;
            }

            Destroy(mat);
            Destroy(orb);
        }

        private IEnumerator PlaySwingFeedback(PlayerClass cls, bool isSpecial)
        {
            if (_visualRoot == null) yield break;

            Quaternion baseRot = _visualRoot.localRotation;
            Vector3 basePos = _visualRoot.localPosition;

            float duration = 0.22f;
            float elapsed = 0f;
            float spinAngle = cls == PlayerClass.Guerreiro ? (isSpecial ? 360f : 38f) : 14f;
            float lunge = cls == PlayerClass.Guerreiro ? 0.22f : 0.08f;

            while (elapsed < duration)
            {
                elapsed += Time.deltaTime;
                float t = Mathf.Clamp01(elapsed / duration);
                float pulse = Mathf.Sin(t * Mathf.PI);

                if (cls == PlayerClass.Guerreiro && isSpecial)
                {
                    _visualRoot.localRotation = baseRot * Quaternion.Euler(0f, t * spinAngle, 0f);
                }
                else
                {
                    _visualRoot.localRotation = baseRot * Quaternion.Euler(pulse * 12f, pulse * spinAngle, 0f);
                }

                _visualRoot.localPosition = basePos + Vector3.forward * (pulse * lunge);
                yield return null;
            }

            _visualRoot.localRotation = baseRot;
            _visualRoot.localPosition = basePos;
        }

        private void SpawnSlashEffect(Color color, float radius)
        {
            GameObject slash = GameObject.CreatePrimitive(PrimitiveType.Cube);
            slash.name = "_VFX_Slash";
            Destroy(slash.GetComponent<Collider>());
            slash.transform.position = transform.position + transform.forward * (radius * 0.75f) + Vector3.up * 1.15f;
            slash.transform.rotation = transform.rotation;
            slash.transform.localScale = new Vector3(radius * 1.55f, 0.14f, 0.55f);

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
            mat.color = color;
            slash.GetComponent<Renderer>().sharedMaterial = mat;

            Destroy(mat, 0.2f);
            Destroy(slash, 0.2f);
        }

        private void SpawnImpactBurst(Vector3 pos, Color color, float maxScale)
        {
            GameObject burst = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            burst.name = "_VFX_Impact";
            Destroy(burst.GetComponent<Collider>());
            burst.transform.position = pos;
            burst.transform.localScale = Vector3.one * maxScale;

            var mat = new Material(Shader.Find("Universal Render Pipeline/Unlit") ?? Shader.Find("Unlit/Color") ?? Shader.Find("Standard"));
            mat.color = color;
            burst.GetComponent<Renderer>().sharedMaterial = mat;

            Destroy(mat, 0.22f);
            Destroy(burst, 0.22f);
        }

        private EnemyController FindBestTarget(float maxDist)
        {
            EnemyController[] all = FindObjectsByType<EnemyController>(FindObjectsSortMode.None);
            EnemyController best = null;
            float bestScore = float.MaxValue;

            for (int i = 0; i < all.Length; i++)
            {
                EnemyController e = all[i];
                if (e == null || e.IsDead) continue;

                Vector3 delta = e.transform.position - transform.position;
                delta.y = 0f;
                float dist = delta.magnitude;
                if (dist > maxDist || dist < 0.01f) continue;

                float dot = Vector3.Dot(transform.forward, delta / dist);
                // Prioriza quem está na frente, mas aceita alvo muito próximo.
                if (dot < -0.15f && dist > 3.0f) continue;

                float score = dist - dot * 2.5f;
                if (score < bestScore)
                {
                    bestScore = score;
                    best = e;
                }
            }

            return best;
        }
    }
}
