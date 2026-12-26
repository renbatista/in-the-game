using InTheGame.Player;
using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.RPG
{
    public enum NpcRole
    {
        QuestGiver = 0,
        Shop = 1,
        Inn = 2,
        Villager = 3
    }

    /// <summary>
    /// NPC interativo da Vila via tecla E: Mestre das 3 missões, Loja de poções,
    /// Pousada paga e Aldeões com falas genéricas.
    /// </summary>
    public sealed class NpcInteractable : MonoBehaviour
    {
        [SerializeField] private string npcName = "Aldeão";
        [SerializeField] private NpcRole role = NpcRole.Villager;
        [SerializeField] private float interactRadius = 3.2f;
        [SerializeField] private string[] genericLines = { "Que dia bonito na vila!" };

        private static NpcInteractable _activeDialogNpc;
        private Transform _player;
        private int _lineIndex;
        private bool _isOpen;

        private Texture2D _whiteTex;
        private GUIStyle _titleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _tagStyle;

        public void Configure(string displayName, NpcRole npcRole, string[] lines = null, float radius = 3.2f)
        {
            npcName = displayName;
            role = npcRole;
            if (lines != null && lines.Length > 0) genericLines = lines;
            interactRadius = radius;
        }

        private void OnDisable()
        {
            if (_activeDialogNpc == this)
            {
                CloseDialog();
            }
        }

        private void Update()
        {
            if (_player == null)
            {
                ThirdPersonMotor motor = FindFirstObjectByType<ThirdPersonMotor>();
                if (motor != null) _player = motor.transform;
                if (_player == null) return;
            }

            Keyboard kb = Keyboard.current;
            if (kb == null) return;

            if (_isOpen)
            {
                if (kb.escapeKey.wasPressedThisFrame)
                {
                    CloseDialog();
                }
                return;
            }

            if (_activeDialogNpc != null) return;

            float dist = Vector3.Distance(_player.position, transform.position);
            if (dist <= interactRadius && kb.eKey.wasPressedThisFrame)
            {
                OpenDialog();
            }
        }

        private void OpenDialog()
        {
            _isOpen = true;
            _activeDialogNpc = this;
            ThirdPersonFollowCamera.InputBlocked = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }

        private void CloseDialog()
        {
            _isOpen = false;
            if (_activeDialogNpc == this) _activeDialogNpc = null;
            ThirdPersonFollowCamera.InputBlocked = false;
        }

        private void OnGUI()
        {
            if (PrototypeHUD.HideHud) return;
            EnsureGui();

            Camera cam = Camera.main;
            if (cam != null)
            {
                float camDist = Vector3.Distance(cam.transform.position, transform.position);
                if (camDist <= 14f)
                {
                    Vector3 screen = cam.WorldToScreenPoint(transform.position + Vector3.up * 2.25f);
                    if (screen.z > 0f)
                    {
                        string suffix = GetRoleBadge();
                        GUI.Label(new Rect(screen.x - 100f, Screen.height - screen.y - 20f, 200f, 22f),
                            $"{npcName}{suffix}", _tagStyle);
                    }
                }
            }

            if (!_isOpen && _activeDialogNpc == null && _player != null)
            {
                float dist = Vector3.Distance(_player.position, transform.position);
                if (dist <= interactRadius)
                {
                    Rect prompt = new Rect(Screen.width * 0.5f - 150f, Screen.height - 86f, 300f, 36f);
                    DrawBox(prompt, new Color(0.06f, 0.08f, 0.12f, 0.85f));
                    GUI.Label(prompt, $"[E] Falar com {npcName}", _tagStyle);
                }
            }

            if (_isOpen)
            {
                DrawDialogWindow();
            }
        }

        private string GetRoleBadge()
        {
            switch (role)
            {
                case NpcRole.QuestGiver:
                    if (GameSession.CanTurnInActiveQuest()) return " [✓]";
                    if (!GameSession.QuestAccepted && GameSession.QuestStage < 4) return " [!]";
                    return "";
                case NpcRole.Shop: return " (Loja)";
                case NpcRole.Inn: return " (Pousada)";
                default: return "";
            }
        }

        private void DrawDialogWindow()
        {
            float w = 440f;
            float h = 230f;
            Rect box = new Rect(Screen.width * 0.5f - w * 0.5f, Screen.height * 0.5f - h * 0.5f, w, h);
            DrawBox(box, new Color(0.05f, 0.07f, 0.12f, 0.94f));

            GUI.Label(new Rect(box.x + 18f, box.y + 14f, w - 36f, 26f), npcName, _titleStyle);

            Rect bodyRect = new Rect(box.x + 18f, box.y + 46f, w - 36f, 96f);
            float btnY = box.y + h - 54f;

            switch (role)
            {
                case NpcRole.QuestGiver:
                    DrawQuestGiverContent(box, bodyRect, btnY);
                    break;
                case NpcRole.Shop:
                    GUI.Label(bodyRect,
                        $"Bem-vindo à Loja de Poções!\nSeu Ouro atual: {GameSession.Gold}g\n\nPoção de Vida (+45% HP): {GameSession.HealthPotionPrice}g\nPoção de Mana (+55% MP): {GameSession.ManaPotionPrice}g",
                        _bodyStyle);
                    if (GUI.Button(new Rect(box.x + 18f, btnY - 38f, 196f, 32f), $"Poção Vida ({GameSession.HealthPotionPrice}g)"))
                        GameSession.BuyHealthPotion();
                    if (GUI.Button(new Rect(box.x + 226f, btnY - 38f, 196f, 32f), $"Poção Mana ({GameSession.ManaPotionPrice}g)"))
                        GameSession.BuyManaPotion();
                    break;
                case NpcRole.Inn:
                    GUI.Label(bodyRect,
                        $"Bem-vindo à Pousada da Vila!\nDescanse para recuperar todo o HP e MP.\n\nSeu Ouro atual: {GameSession.Gold}g\nDiária: {GameSession.InnRestPrice}g",
                        _bodyStyle);
                    if (GUI.Button(new Rect(box.x + 18f, btnY - 38f, 240f, 32f), $"Descansar ({GameSession.InnRestPrice}g)"))
                        GameSession.RestAtInn();
                    break;
                case NpcRole.Villager:
                    string line = (genericLines != null && genericLines.Length > 0)
                        ? genericLines[_lineIndex % genericLines.Length]
                        : "Que dia tranquilo na vila!";
                    GUI.Label(bodyRect, line, _bodyStyle);
                    if (genericLines != null && genericLines.Length > 1 && GUI.Button(new Rect(box.x + 18f, btnY - 38f, 150f, 32f), "Próxima fala"))
                        _lineIndex++;
                    break;
            }

            if (GUI.Button(new Rect(box.x + w - 118f, btnY, 100f, 32f), "Fechar (ESC)"))
            {
                CloseDialog();
            }
        }

        private void DrawQuestGiverContent(Rect box, Rect bodyRect, float btnY)
        {
            if (GameSession.QuestStage == 0)
            {
                GUI.Label(bodyRect,
                    "Aventureiro, a cerca protege nossa vila, mas o Vale do Córrego está tomado!\n\nMissão 1: Derrote 3 Slimes fora da vila.\nRecompensa: 60 XP e 40 Ouro.",
                    _bodyStyle);
                if (GUI.Button(new Rect(box.x + 18f, btnY, 180f, 32f), "Aceitar Missão 1"))
                {
                    GameSession.AcceptNextQuest();
                    CloseDialog();
                }
            }
            else if (GameSession.CanTurnInActiveQuest())
            {
                GUI.Label(bodyRect,
                    $"Incrível! Você concluiu a Missão {GameSession.QuestStage}.\nEntregue agora para receber sua recompensa!",
                    _bodyStyle);
                if (GUI.Button(new Rect(box.x + 18f, btnY, 220f, 32f), "Entregar Missão"))
                {
                    GameSession.TurnInQuest();
                }
            }
            else if (!GameSession.QuestAccepted && GameSession.QuestStage == 2)
            {
                GUI.Label(bodyRect,
                    "Ótimo trabalho com os Slimes!\n\nMissão 2: Derrote 2 Goblins e 2 Demônios Voadores no Vale.\nRecompensa: 110 XP e 75 Ouro.",
                    _bodyStyle);
                if (GUI.Button(new Rect(box.x + 18f, btnY, 180f, 32f), "Aceitar Missão 2"))
                {
                    GameSession.AcceptNextQuest();
                    CloseDialog();
                }
            }
            else if (!GameSession.QuestAccepted && GameSession.QuestStage == 3)
            {
                GUI.Label(bodyRect,
                    "Chegou a hora final!\n\nMissão 3: Entre na caverna no fundo do Vale e derrote o Troll (Nível 10)!\nRecompensa: 200 XP e 150 Ouro.",
                    _bodyStyle);
                if (GUI.Button(new Rect(box.x + 18f, btnY, 180f, 32f), "Aceitar Missão 3"))
                {
                    GameSession.AcceptNextQuest();
                    CloseDialog();
                }
            }
            else if (GameSession.QuestStage >= 4)
            {
                GUI.Label(bodyRect,
                    "Você salvou nossa vila e derrotou o Troll! Obrigado, herói!",
                    _bodyStyle);
            }
            else
            {
                GUI.Label(bodyRect,
                    $"Você ainda tem uma missão em andamento:\n{GameSession.GetQuestHudText()}",
                    _bodyStyle);
            }
        }

        private void DrawBox(Rect rect, Color color)
        {
            Color prev = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _whiteTex);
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
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(1f, 0.92f, 0.65f) }
                };
            }
            if (_bodyStyle == null)
            {
                _bodyStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    wordWrap = true,
                    normal = { textColor = new Color(0.92f, 0.94f, 0.98f) }
                };
            }
            if (_tagStyle == null)
            {
                _tagStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white }
                };
            }
        }
    }
}
