using UnityEngine;
using UnityEngine.InputSystem;

namespace InTheGame.RPG
{
    /// <summary>
    /// HUD do protótipo via OnGUI: vida, mana, XP, ouro, poções, missão atual,
    /// painel de status (Tab) e mensagens flutuantes.
    /// </summary>
    public sealed class PrototypeHUD : MonoBehaviour
    {
        public static bool HideHud { get; set; }

        private bool _showStatsPanel;
        private GUIStyle _boxStyle;
        private GUIStyle _labelStyle;
        private GUIStyle _titleStyle;
        private GUIStyle _centerMsgStyle;
        private Texture2D _whiteTex;

        private void Awake()
        {
            GameSession.EnsureInitialized();
        }

        private void Update()
        {
            GameSession.TickMessages(Time.unscaledDeltaTime);

            Keyboard kb = Keyboard.current;
            if (kb != null && kb.tabKey.wasPressedThisFrame)
            {
                _showStatsPanel = !_showStatsPanel;
            }
        }

        private void OnGUI()
        {
            if (HideHud) return;
            EnsureStyles();

            CharacterStats stats = GameSession.GetCurrentStats();

            // Canto superior esquerdo: Classe, nível, barras, ouro e poções.
            Rect panel = new Rect(14f, 14f, 310f, 152f);
            DrawSolidBox(panel, new Color(0.06f, 0.08f, 0.12f, 0.80f));

            GUI.Label(new Rect(24f, 20f, 290f, 22f),
                $"{GameSession.GetClassDisplayName(GameSession.SelectedClass)}  ·  Nv {GameSession.Level}/{GameSession.MaxLevel}",
                _titleStyle);

            DrawBar(new Rect(24f, 46f, 290f, 18f),
                GameSession.CurrentHP, stats.MaxHP,
                new Color(0.84f, 0.22f, 0.24f),
                $"HP {GameSession.CurrentHP}/{stats.MaxHP}");

            DrawBar(new Rect(24f, 68f, 290f, 18f),
                GameSession.CurrentMP, stats.MaxMP,
                new Color(0.22f, 0.52f, 0.92f),
                $"MP {GameSession.CurrentMP}/{stats.MaxMP}");

            int xpNext = GameSession.XPToNextLevel;
            float xpRatio = xpNext > 0 ? Mathf.Clamp01((float)GameSession.CurrentXP / xpNext) : 1f;
            string xpText = xpNext > 0 ? $"XP {GameSession.CurrentXP}/{xpNext}" : "XP MÁX";
            DrawBarRatio(new Rect(24f, 90f, 290f, 15f), xpRatio,
                new Color(0.92f, 0.78f, 0.22f), xpText);

            GUI.Label(new Rect(24f, 112f, 290f, 20f),
                $"Ouro: {GameSession.Gold}   ·   [Q] HP: {GameSession.HealthPotions}   [R] MP: {GameSession.ManaPotions}",
                _labelStyle);

            GUI.Label(new Rect(24f, 134f, 290f, 20f),
                "[Tab] Status   [1/2/3] Classe   [Clique] Atacar",
                _labelStyle);

            // Canto superior direito: missão atual.
            float qWidth = 330f;
            Rect qPanel = new Rect(Screen.width - qWidth - 14f, 14f, qWidth, 56f);
            DrawSolidBox(qPanel, new Color(0.06f, 0.08f, 0.12f, 0.80f));
            GUI.Label(new Rect(qPanel.x + 12f, qPanel.y + 6f, qWidth - 24f, 20f), "MISSÃO ATUAL", _titleStyle);
            GUI.Label(new Rect(qPanel.x + 12f, qPanel.y + 26f, qWidth - 24f, 24f), GameSession.GetQuestHudText(), _labelStyle);

            // Painel expandido de status (Tab).
            if (_showStatsPanel)
            {
                Rect sPanel = new Rect(14f, 178f, 310f, 168f);
                DrawSolidBox(sPanel, new Color(0.05f, 0.07f, 0.11f, 0.90f));
                GUI.Label(new Rect(24f, 186f, 290f, 22f), "STATUS DO PERSONAGEM", _titleStyle);
                GUI.Label(new Rect(24f, 212f, 290f, 20f), $"Ataque físico: {stats.Attack}", _labelStyle);
                GUI.Label(new Rect(24f, 234f, 290f, 20f), $"Ataque mágico: {stats.MagicAttack}", _labelStyle);
                GUI.Label(new Rect(24f, 256f, 290f, 20f), $"Defesa: {stats.Defense}", _labelStyle);
                GUI.Label(new Rect(24f, 278f, 290f, 20f), $"Velocidade: {stats.Speed}", _labelStyle);
                GUI.Label(new Rect(24f, 300f, 290f, 20f),
                    $"Esquiva (miss inimigo): {Mathf.RoundToInt(stats.EnemyMissChance * 100f)}%", _labelStyle);
                GUI.Label(new Rect(24f, 322f, 290f, 18f),
                    $"Custos: Poção {GameSession.HealthPotionPrice}g · Pousada {GameSession.InnRestPrice}g", _labelStyle);
            }

            // Topo central: mensagens flutuantes.
            float msgY = 18f;
            for (int i = GameSession.Messages.Count - 1; i >= 0; i--)
            {
                FloatingMessage m = GameSession.Messages[i];
                Color prev = _centerMsgStyle.normal.textColor;
                float alpha = Mathf.Clamp01(m.RemainingTime * 1.4f);
                _centerMsgStyle.normal.textColor = new Color(m.Color.r, m.Color.g, m.Color.b, alpha);
                GUI.Label(new Rect(Screen.width * 0.5f - 220f, msgY, 440f, 28f), m.Text, _centerMsgStyle);
                _centerMsgStyle.normal.textColor = prev;
                msgY += 24f;
            }
        }

        private void DrawBar(Rect rect, int value, int max, Color fill, string label)
        {
            float ratio = max > 0 ? Mathf.Clamp01((float)value / max) : 0f;
            DrawBarRatio(rect, ratio, fill, label);
        }

        private void DrawBarRatio(Rect rect, float ratio, Color fill, string label)
        {
            DrawSolidBox(rect, new Color(0.14f, 0.14f, 0.18f, 0.95f));
            Rect fillRect = new Rect(rect.x + 1f, rect.y + 1f, Mathf.Max(0f, (rect.width - 2f) * ratio), rect.height - 2f);
            DrawSolidBox(fillRect, fill);

            Color prev = _labelStyle.normal.textColor;
            TextAnchor prevAlign = _labelStyle.alignment;
            _labelStyle.normal.textColor = Color.white;
            _labelStyle.alignment = TextAnchor.MiddleCenter;
            GUI.Label(rect, label, _labelStyle);
            _labelStyle.normal.textColor = prev;
            _labelStyle.alignment = prevAlign;
        }

        private void DrawSolidBox(Rect rect, Color color)
        {
            Color prev = GUI.color;
            GUI.color = color;
            GUI.DrawTexture(rect, _whiteTex);
            GUI.color = prev;
        }

        private void EnsureStyles()
        {
            if (_whiteTex == null)
            {
                _whiteTex = new Texture2D(1, 1);
                _whiteTex.SetPixel(0, 0, Color.white);
                _whiteTex.Apply();
            }

            if (_boxStyle == null)
            {
                _boxStyle = new GUIStyle(GUI.skin.box);
            }

            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold,
                    normal = { textColor = new Color(1f, 0.93f, 0.72f) }
                };
            }

            if (_labelStyle == null)
            {
                _labelStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    normal = { textColor = new Color(0.92f, 0.94f, 0.98f) }
                };
            }

            if (_centerMsgStyle == null)
            {
                _centerMsgStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 16,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleCenter,
                    normal = { textColor = Color.white }
                };
            }
        }
    }
}
