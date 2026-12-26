using System;
using System.Collections.Generic;
using UnityEngine;

namespace InTheGame.RPG
{
    public enum PlayerClass
    {
        None = 0,
        Mago = 1,
        Guerreiro = 2,
        Arqueiro = 3
    }

    public enum EnemyKind
    {
        Slime = 0,
        Goblin = 1,
        DemonioVoador = 2,
        Troll = 3
    }

    public struct CharacterStats
    {
        public int Level;
        public int MaxHP;
        public int MaxMP;
        public int Attack;
        public int Defense;
        public int MagicAttack;
        public int Speed;

        // Chance de o inimigo errar o ataque (0.05 a 0.45).
        public float EnemyMissChance => Mathf.Clamp(Speed * 0.015f, 0.05f, 0.45f);
    }

    public struct EnemyStats
    {
        public EnemyKind Kind;
        public string DisplayName;
        public int DisplayLevel;
        public int MaxHP;
        public int Attack;
        public int Defense;
        public int XPReward;
        public int GoldReward;
    }

    public struct FloatingMessage
    {
        public string Text;
        public Color Color;
        public float RemainingTime;
    }

    /// <summary>
    /// Estado global persistente da sessão do protótipo (nível, XP, status, ouro,
    /// poções, classe escolhida e progresso das 3 missões encadeadas).
    /// </summary>
    public static class GameSession
    {
        public const int MaxLevel = 10;
        public const int HealthPotionPrice = 15;
        public const int ManaPotionPrice = 15;
        public const int InnRestPrice = 20;

        public const string VillageScenePath = "Assets/Cenas/Fase1_Vila.unity";
        public const string FarmScenePath = "Assets/Cenas/Fase2_ValeDoCorrego.unity";
        public const string BossScenePath = "Assets/Cenas/Fase3_CovilDoTroll.unity";

        // Identidade e progressão do jogador.
        public static PlayerClass SelectedClass { get; set; } = PlayerClass.Mago;
        public static int Level { get; private set; } = 1;
        public static int CurrentXP { get; private set; } = 0;
        public static int CurrentHP { get; set; } = 100;
        public static int CurrentMP { get; set; } = 50;

        // Economia e consumíveis.
        public static int Gold { get; set; } = 30;
        public static int HealthPotions { get; set; } = 2;
        public static int ManaPotions { get; set; } = 1;

        // Missões encadeadas (0 = falar com NPC; 1 = 3 Slimes; 2 = 2 Goblins + 2 Demônios; 3 = Troll; 4 = todas concluídas).
        public static int QuestStage { get; private set; } = 0;
        public static bool QuestAccepted { get; private set; } = false;
        public static int SlimesDefeated { get; private set; } = 0;
        public static int GoblinsDefeated { get; private set; } = 0;
        public static int DemonsDefeated { get; private set; } = 0;
        public static int TrollDefeated { get; private set; } = 0;

        // Fila de mensagens flutuantes lida pelo PrototypeHUD.
        public static readonly List<FloatingMessage> Messages = new List<FloatingMessage>();

        public static event Action OnStatsChanged;
        public static event Action OnClassChanged;

        private static bool _initialized = false;

        public static int XPToNextLevel => Level >= MaxLevel ? 0 : 40 + (Level - 1) * 35;

        public static void EnsureInitialized()
        {
            if (!_initialized) ResetSession(PlayerClass.Mago);
        }

        public static void ResetSession(PlayerClass startClass = PlayerClass.None)
        {
            _initialized = true;
            SelectedClass = startClass == PlayerClass.None ? PlayerClass.Mago : startClass;
            Level = 1;
            CurrentXP = 0;
            Gold = 30;
            HealthPotions = 2;
            ManaPotions = 1;

            QuestStage = 0;
            QuestAccepted = false;
            SlimesDefeated = 0;
            GoblinsDefeated = 0;
            DemonsDefeated = 0;
            TrollDefeated = 0;

            Messages.Clear();

            CharacterStats stats = GetCurrentStats();
            CurrentHP = stats.MaxHP;
            CurrentMP = stats.MaxMP;

            OnClassChanged?.Invoke();
            OnStatsChanged?.Invoke();
        }

        public static void SelectClass(PlayerClass newClass, bool restoreVitals = true)
        {
            _initialized = true;
            SelectedClass = newClass == PlayerClass.None ? PlayerClass.Guerreiro : newClass;
            CharacterStats stats = GetCurrentStats();
            if (restoreVitals)
            {
                CurrentHP = stats.MaxHP;
                CurrentMP = stats.MaxMP;
            }
            else
            {
                CurrentHP = Mathf.Clamp(CurrentHP, 1, stats.MaxHP);
                CurrentMP = Mathf.Clamp(CurrentMP, 0, stats.MaxMP);
            }

            OnClassChanged?.Invoke();
            OnStatsChanged?.Invoke();
        }

        public static CharacterStats GetCurrentStats()
        {
            return ComputePlayerStats(SelectedClass, Level);
        }

        public static CharacterStats ComputePlayerStats(PlayerClass playerClass, int level)
        {
            int lv = Mathf.Clamp(level, 1, MaxLevel) - 1;

            // Valores base e crescimento por nível diferenciados por classe.
            switch (playerClass)
            {
                case PlayerClass.Mago:
                    return new CharacterStats
                    {
                        Level = lv + 1,
                        MaxHP = 85 + lv * 12,
                        MaxMP = 95 + lv * 14,
                        Attack = 7 + lv * 2,
                        Defense = 4 + lv * 1,
                        MagicAttack = 18 + lv * 5,
                        Speed = 8 + lv * 2
                    };

                case PlayerClass.Arqueiro:
                    return new CharacterStats
                    {
                        Level = lv + 1,
                        MaxHP = 95 + lv * 15,
                        MaxMP = 55 + lv * 7,
                        Attack = 14 + lv * 4,
                        Defense = 6 + lv * 2,
                        MagicAttack = 7 + lv * 1,
                        Speed = 12 + lv * 2
                    };

                case PlayerClass.Guerreiro:
                default:
                    return new CharacterStats
                    {
                        Level = lv + 1,
                        MaxHP = 125 + lv * 22,
                        MaxMP = 40 + lv * 5,
                        Attack = 15 + lv * 4,
                        Defense = 10 + lv * 3,
                        MagicAttack = 5 + lv * 1,
                        Speed = 6 + lv * 1
                    };
            }
        }

        /// <summary>
        /// Escala inimigos comuns a cada 3 níveis do jogador (faixas 1-3, 4-6, 7-9, 10).
        /// O chefe Troll é sempre fixo no nível 10.
        /// </summary>
        public static EnemyStats ComputeEnemyStats(EnemyKind kind, int playerLevel)
        {
            int tier = Mathf.Clamp((playerLevel - 1) / 3, 0, 3);
            int displayLevel = tier * 3 + 1;
            if (tier == 3) displayLevel = MaxLevel;

            float hpMult = 1f + tier * 0.45f;
            float dmgMult = 1f + tier * 0.35f;
            float rewardMult = 1f + tier * 0.40f;

            switch (kind)
            {
                case EnemyKind.Slime:
                    return new EnemyStats
                    {
                        Kind = kind,
                        DisplayName = "Slime",
                        DisplayLevel = displayLevel,
                        MaxHP = Mathf.RoundToInt(42 * hpMult),
                        Attack = Mathf.RoundToInt(9 * dmgMult),
                        Defense = 2 + tier * 2,
                        XPReward = Mathf.RoundToInt(22 * rewardMult),
                        GoldReward = Mathf.RoundToInt(10 * rewardMult)
                    };

                case EnemyKind.Goblin:
                    return new EnemyStats
                    {
                        Kind = kind,
                        DisplayName = "Goblin",
                        DisplayLevel = displayLevel,
                        MaxHP = Mathf.RoundToInt(68 * hpMult),
                        Attack = Mathf.RoundToInt(14 * dmgMult),
                        Defense = 4 + tier * 2,
                        XPReward = Mathf.RoundToInt(35 * rewardMult),
                        GoldReward = Mathf.RoundToInt(18 * rewardMult)
                    };

                case EnemyKind.DemonioVoador:
                    return new EnemyStats
                    {
                        Kind = kind,
                        DisplayName = "Demônio Voador",
                        DisplayLevel = displayLevel,
                        MaxHP = Mathf.RoundToInt(60 * hpMult),
                        Attack = Mathf.RoundToInt(16 * dmgMult),
                        Defense = 3 + tier * 2,
                        XPReward = Mathf.RoundToInt(42 * rewardMult),
                        GoldReward = Mathf.RoundToInt(22 * rewardMult)
                    };

                case EnemyKind.Troll:
                default:
                    // Chefe fixo no nível 10 independente do nível do jogador.
                    return new EnemyStats
                    {
                        Kind = EnemyKind.Troll,
                        DisplayName = "Troll (Chefe)",
                        DisplayLevel = MaxLevel,
                        MaxHP = 520,
                        Attack = 42,
                        Defense = 14,
                        XPReward = 260,
                        GoldReward = 180
                    };
            }
        }

        public static void AddXPAndGold(int xp, int gold)
        {
            if (gold > 0)
            {
                Gold += gold;
                Notify($"+{gold} Ouro", new Color(1f, 0.85f, 0.25f));
            }

            if (xp > 0 && Level < MaxLevel)
            {
                CurrentXP += xp;
                Notify($"+{xp} XP", new Color(0.45f, 0.85f, 1f));

                while (Level < MaxLevel && CurrentXP >= XPToNextLevel)
                {
                    CurrentXP -= XPToNextLevel;
                    Level++;
                    CharacterStats s = GetCurrentStats();
                    CurrentHP = s.MaxHP;
                    CurrentMP = s.MaxMP;
                    Notify($"LEVEL UP! Nível {Level}", new Color(1f, 0.95f, 0.35f), 3.5f);
                }

                if (Level >= MaxLevel)
                {
                    CurrentXP = 0;
                }
            }

            OnStatsChanged?.Invoke();
        }

        public static void RegisterEnemyDefeated(EnemyKind kind)
        {
            if (QuestAccepted && QuestStage == 1 && kind == EnemyKind.Slime)
            {
                SlimesDefeated = Mathf.Min(SlimesDefeated + 1, 3);
                if (SlimesDefeated >= 3)
                    Notify("Missão 1 concluída! Volte à Vila.", new Color(0.45f, 1f, 0.55f), 3.5f);
            }
            else if (QuestAccepted && QuestStage == 2)
            {
                if (kind == EnemyKind.Goblin) GoblinsDefeated = Mathf.Min(GoblinsDefeated + 1, 2);
                else if (kind == EnemyKind.DemonioVoador) DemonsDefeated = Mathf.Min(DemonsDefeated + 1, 2);

                if (GoblinsDefeated >= 2 && DemonsDefeated >= 2)
                    Notify("Missão 2 concluída! Volte à Vila.", new Color(0.45f, 1f, 0.55f), 3.5f);
            }
            else if (QuestAccepted && QuestStage == 3 && kind == EnemyKind.Troll)
            {
                TrollDefeated = 1;
                Notify("Troll derrotado! Volte à Vila para finalizar.", new Color(1f, 0.9f, 0.3f), 4f);
            }

            OnStatsChanged?.Invoke();
        }

        public static bool CanTurnInActiveQuest()
        {
            if (!QuestAccepted) return false;
            if (QuestStage == 1) return SlimesDefeated >= 3;
            if (QuestStage == 2) return GoblinsDefeated >= 2 && DemonsDefeated >= 2;
            if (QuestStage == 3) return TrollDefeated >= 1;
            return false;
        }

        public static void AcceptNextQuest()
        {
            if (QuestStage == 0)
            {
                QuestStage = 1;
                QuestAccepted = true;
                SlimesDefeated = 0;
                Notify("Missão 1 aceita: Derrote 3 Slimes!", new Color(0.95f, 0.9f, 0.4f), 3.2f);
            }
            else if (!QuestAccepted && QuestStage < 4)
            {
                QuestAccepted = true;
                Notify($"Missão {QuestStage} aceita!", new Color(0.95f, 0.9f, 0.4f), 3f);
            }

            OnStatsChanged?.Invoke();
        }

        public static void TurnInQuest()
        {
            if (!CanTurnInActiveQuest()) return;

            if (QuestStage == 1)
            {
                Notify("Recompensa da Missão 1!", new Color(0.5f, 1f, 0.6f), 3f);
                AddXPAndGold(60, 40);
                QuestStage = 2;
                QuestAccepted = false;
                GoblinsDefeated = 0;
                DemonsDefeated = 0;
            }
            else if (QuestStage == 2)
            {
                Notify("Recompensa da Missão 2!", new Color(0.5f, 1f, 0.6f), 3f);
                AddXPAndGold(110, 75);
                QuestStage = 3;
                QuestAccepted = false;
                TrollDefeated = 0;
            }
            else if (QuestStage == 3)
            {
                Notify("PARABÉNS! Todas as missões concluídas!", new Color(1f, 0.9f, 0.3f), 5f);
                AddXPAndGold(200, 150);
                QuestStage = 4;
                QuestAccepted = false;
            }

            OnStatsChanged?.Invoke();
        }

        public static string GetQuestHudText()
        {
            if (QuestStage == 0) return "Fale com o Mestre da Vila para iniciar a Missão 1.";
            if (QuestStage == 4) return "Todas as missões concluídas!";

            if (!QuestAccepted)
                return $"Fale com o Mestre da Vila para aceitar a Missão {QuestStage}.";

            switch (QuestStage)
            {
                case 1:
                    return SlimesDefeated >= 3
                        ? "Missão 1 (Pronta!): Retorne ao Mestre da Vila."
                        : $"Missão 1: Derrote Slimes ({SlimesDefeated}/3)";
                case 2:
                    return (GoblinsDefeated >= 2 && DemonsDefeated >= 2)
                        ? "Missão 2 (Pronta!): Retorne ao Mestre da Vila."
                        : $"Missão 2: Goblins ({GoblinsDefeated}/2) · Demônios ({DemonsDefeated}/2)";
                case 3:
                    return TrollDefeated >= 1
                        ? "Missão 3 (Pronta!): Retorne ao Mestre da Vila."
                        : $"Missão 3: Derrote o Troll no covil ({TrollDefeated}/1)";
                default:
                    return string.Empty;
            }
        }

        public static bool UseHealthPotion()
        {
            CharacterStats stats = GetCurrentStats();
            if (HealthPotions <= 0 || CurrentHP >= stats.MaxHP) return false;
            HealthPotions--;
            int heal = Mathf.RoundToInt(stats.MaxHP * 0.45f);
            CurrentHP = Mathf.Min(stats.MaxHP, CurrentHP + heal);
            Notify($"+{heal} HP (Poção)", new Color(0.45f, 1f, 0.55f));
            OnStatsChanged?.Invoke();
            return true;
        }

        public static bool UseManaPotion()
        {
            CharacterStats stats = GetCurrentStats();
            if (ManaPotions <= 0 || CurrentMP >= stats.MaxMP) return false;
            ManaPotions--;
            int recover = Mathf.RoundToInt(stats.MaxMP * 0.55f);
            CurrentMP = Mathf.Min(stats.MaxMP, CurrentMP + recover);
            Notify($"+{recover} MP (Poção)", new Color(0.45f, 0.78f, 1f));
            OnStatsChanged?.Invoke();
            return true;
        }

        public static bool BuyHealthPotion()
        {
            if (Gold < HealthPotionPrice)
            {
                Notify("Ouro insuficiente!", new Color(1f, 0.45f, 0.4f));
                return false;
            }
            Gold -= HealthPotionPrice;
            HealthPotions++;
            Notify("Comprou Poção de Vida!", new Color(0.45f, 1f, 0.55f));
            OnStatsChanged?.Invoke();
            return true;
        }

        public static bool BuyManaPotion()
        {
            if (Gold < ManaPotionPrice)
            {
                Notify("Ouro insuficiente!", new Color(1f, 0.45f, 0.4f));
                return false;
            }
            Gold -= ManaPotionPrice;
            ManaPotions++;
            Notify("Comprou Poção de Mana!", new Color(0.45f, 0.78f, 1f));
            OnStatsChanged?.Invoke();
            return true;
        }

        public static bool RestAtInn()
        {
            if (Gold < InnRestPrice)
            {
                Notify("Ouro insuficiente para descansar!", new Color(1f, 0.45f, 0.4f));
                return false;
            }
            Gold -= InnRestPrice;
            RestoreFullVitals();
            Notify("Descansou na pousada! HP/MP cheios.", new Color(0.6f, 1f, 0.8f), 3f);
            return true;
        }

        public static void RestoreFullVitals()
        {
            CharacterStats stats = GetCurrentStats();
            CurrentHP = stats.MaxHP;
            CurrentMP = stats.MaxMP;
            OnStatsChanged?.Invoke();
        }

        public static void Notify(string text, Color color, float duration = 2.4f)
        {
            Messages.Add(new FloatingMessage
            {
                Text = text,
                Color = color,
                RemainingTime = duration
            });
            if (Messages.Count > 6) Messages.RemoveAt(0);
        }

        public static void TickMessages(float deltaTime)
        {
            for (int i = Messages.Count - 1; i >= 0; i--)
            {
                FloatingMessage msg = Messages[i];
                msg.RemainingTime -= deltaTime;
                if (msg.RemainingTime <= 0f) Messages.RemoveAt(i);
                else Messages[i] = msg;
            }
        }

        public static string GetClassDisplayName(PlayerClass playerClass)
        {
            switch (playerClass)
            {
                case PlayerClass.Mago: return "Mago";
                case PlayerClass.Guerreiro: return "Guerreiro";
                case PlayerClass.Arqueiro: return "Arqueiro";
                default: return "Sem Classe";
            }
        }
    }
}
