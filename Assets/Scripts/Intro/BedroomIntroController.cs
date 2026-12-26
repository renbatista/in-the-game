using InTheGame.Player;
using InTheGame.RPG;
using InTheGame.World;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

namespace InTheGame.Intro
{
    /// <summary>
    /// Introdução jogável em primeira pessoa (POV) na cena Fase0_Quarto:
    /// acordar no dia de folga -> pegar café e sentar no PC -> biblioteca de jogos
    /// com anúncio oculto (In The Game, beta fechada R$ 20) -> compra/instalação ->
    /// ser sugado para dentro da tela -> seleção de classe -> spawn em Fase1_Vila.
    /// </summary>
    public sealed class BedroomIntroController : MonoBehaviour
    {
        public enum IntroStep
        {
            WakeUp = 0,
            MoveToDesk = 1,
            PcLibrary = 2,
            StorePage = 3,
            SuckedIntoScreen = 4,
            ClassSelect = 5
        }

        [Header("Referências da Câmera POV")]
        [SerializeField] private Vector3 bedEyePos = new Vector3(-2.1f, 1.48f, -1.8f);
        [SerializeField] private Vector3 deskEyePos = new Vector3(0.0f, 1.38f, 0.55f);
        [SerializeField] private Vector3 monitorCenter = new Vector3(0.0f, 1.32f, 2.02f);

        private Camera _cam;
        private IntroStep _step = IntroStep.WakeUp;
        private float _stepTimer;
        private float _walletBalance = 20f;
        private bool _owned;
        private bool _installing;
        private bool _installed;
        private float _installProgress;
        private float _flashAlpha;

        private Texture2D _whiteTex;
        private GUIStyle _titleStyle;
        private GUIStyle _subTitleStyle;
        private GUIStyle _bodyStyle;
        private GUIStyle _smallStyle;
        private GUIStyle _btnStyle;

        public void Configure(Vector3 bedPos, Vector3 deskPos, Vector3 monitorPos)
        {
            bedEyePos = bedPos;
            deskEyePos = deskPos;
            monitorCenter = monitorPos;
        }

        private void Awake()
        {
            _cam = GetComponent<Camera>();
            if (_cam == null) _cam = Camera.main;

            PrototypeHUD.HideHud = true;
            ThirdPersonFollowCamera.InputBlocked = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            if (_cam != null)
            {
                _cam.transform.position = bedEyePos;
                _cam.transform.LookAt(monitorCenter);
                _cam.fieldOfView = 60f;
            }
        }

        private void OnDestroy()
        {
            PrototypeHUD.HideHud = false;
            ThirdPersonFollowCamera.InputBlocked = false;
        }

        public void JumpToStepForTest(int stepIndex)
        {
            _step = (IntroStep)Mathf.Clamp(stepIndex, 0, 5);
            _stepTimer = 0f;
            _flashAlpha = 0f;
            if (_cam != null)
            {
                if (_step == IntroStep.WakeUp)
                {
                    _cam.transform.position = bedEyePos;
                    _cam.transform.LookAt(monitorCenter);
                    _cam.fieldOfView = 60f;
                }
                else
                {
                    _cam.transform.position = deskEyePos;
                    _cam.transform.LookAt(monitorCenter);
                    _cam.fieldOfView = 55f;
                }
            }
        }

        private void Update()
        {
            Keyboard kb = Keyboard.current;

            if (_step == IntroStep.WakeUp)
            {
                if (kb != null && (kb.eKey.wasPressedThisFrame || kb.enterKey.wasPressedThisFrame || kb.spaceKey.wasPressedThisFrame))
                {
                    StartMoveToDesk();
                }
            }
            else if (_step == IntroStep.MoveToDesk)
            {
                _stepTimer += Time.deltaTime;
                float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(_stepTimer / 1.25f));
                if (_cam != null)
                {
                    _cam.transform.position = Vector3.Lerp(bedEyePos, deskEyePos, t);
                    _cam.transform.LookAt(monitorCenter);
                    _cam.fieldOfView = Mathf.Lerp(60f, 55f, t);
                }
                if (_stepTimer >= 1.25f)
                {
                    _step = IntroStep.PcLibrary;
                    _stepTimer = 0f;
                }
            }
            else if (_step == IntroStep.StorePage && _installing && !_installed)
            {
                _installProgress = Mathf.Clamp01(_installProgress + Time.deltaTime * 0.68f);
                if (_installProgress >= 1f)
                {
                    _installing = false;
                    _installed = true;
                }
            }
            else if (_step == IntroStep.SuckedIntoScreen)
            {
                _stepTimer += Time.deltaTime;
                float t = Mathf.Clamp01(_stepTimer / 1.35f);
                float ease = t * t;
                if (_cam != null)
                {
                    _cam.transform.position = Vector3.Lerp(deskEyePos, monitorCenter - new Vector3(0f, 0f, 0.06f), ease);
                    _cam.transform.LookAt(monitorCenter);
                    _cam.fieldOfView = Mathf.Lerp(55f, 112f, ease);
                }
                _flashAlpha = Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(0.35f, 1.0f, t));

                if (_stepTimer >= 1.35f)
                {
                    _step = IntroStep.ClassSelect;
                    _stepTimer = 0f;
                }
            }
        }

        private void StartMoveToDesk()
        {
            _step = IntroStep.MoveToDesk;
            _stepTimer = 0f;
        }

        private void EnterGameWithClass(PlayerClass chosenClass)
        {
            GameSession.ResetSession(chosenClass);
            PrototypeHUD.HideHud = false;
            ThirdPersonFollowCamera.InputBlocked = false;
            PortalSpawnReceiver.PendingSpawnId = "Default";
            SceneManager.LoadScene("Fase1_Vila");
        }

        private void OnGUI()
        {
            EnsureStyles();

            switch (_step)
            {
                case IntroStep.WakeUp:
                    DrawWakeUpUI();
                    break;
                case IntroStep.PcLibrary:
                    DrawPcLibraryUI();
                    break;
                case IntroStep.StorePage:
                    DrawStorePageUI();
                    break;
                case IntroStep.SuckedIntoScreen:
                    DrawFlashOverlay();
                    break;
                case IntroStep.ClassSelect:
                    DrawClassSelectUI();
                    break;
            }
        }

        private void DrawWakeUpUI()
        {
            float w = Mathf.Min(640f, Screen.width - 48f);
            float h = 132f;
            Rect box = new Rect((Screen.width - w) * 0.5f, Screen.height - h - 30f, w, h);
            DrawBox(box, new Color(0.04f, 0.06f, 0.10f, 0.88f));
            GUI.Label(new Rect(box.x + 20f, box.y + 14f, w - 40f, 26f), "Dia de Folga — Quarto", _titleStyle);
            GUI.Label(new Rect(box.x + 20f, box.y + 42f, w - 40f, 40f),
                "Você acorda cedo no seu dia de folga. Nada melhor que um café quente e sentar em frente ao PC para descansar jogando.",
                _bodyStyle);
            if (GUI.Button(new Rect(box.x + w - 256f, box.y + h - 46f, 236f, 34f), "Pegar café e sentar no PC [E]", _btnStyle))
            {
                StartMoveToDesk();
            }
        }

        private void DrawPcLibraryUI()
        {
            float w = Mathf.Min(760f, Screen.width - 40f);
            float h = Mathf.Min(460f, Screen.height - 40f);
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            DrawBox(win, new Color(0.07f, 0.09f, 0.14f, 0.96f));
            DrawBox(new Rect(win.x, win.y, w, 46f), new Color(0.11f, 0.14f, 0.21f, 1f));

            GUI.Label(new Rect(win.x + 20f, win.y + 11f, 360f, 26f), "BIBLIOTECA DE JOGOS", _titleStyle);
            GUI.Label(new Rect(win.x + w - 210f, win.y + 13f, 190f, 24f), $"Saldo: R$ {_walletBalance:0.00}", _subTitleStyle);

            // 3 jogos genéricos sem graça.
            string[] boringTitles = { "Corrida de Blocos 2019", "Fazenda Clássica DX", "Paciência Espacial" };
            string[] boringDesc = { "Você já zerou 3 vezes.", "Nada de novo por aqui...", "Muito parado para hoje." };
            float cardW = (w - 64f) / 3f;
            for (int i = 0; i < 3; i++)
            {
                Rect c = new Rect(win.x + 20f + i * (cardW + 12f), win.y + 68f, cardW, 180f);
                DrawBox(c, new Color(0.12f, 0.15f, 0.20f, 0.95f));
                GUI.Label(new Rect(c.x + 12f, c.y + 18f, cardW - 24f, 44f), boringTitles[i], _subTitleStyle);
                GUI.Label(new Rect(c.x + 12f, c.y + 68f, cardW - 24f, 46f), boringDesc[i], _smallStyle);
                GUI.enabled = false;
                GUI.Button(new Rect(c.x + 12f, c.y + 130f, cardW - 24f, 32f), "Sem interesse");
                GUI.enabled = true;
            }

            // Anúncio meio escondido no rodapé da biblioteca.
            Rect ad = new Rect(win.x + 20f, win.y + h - 148f, w - 40f, 124f);
            DrawBox(ad, new Color(0.08f, 0.18f, 0.24f, 0.98f));
            DrawBox(new Rect(ad.x, ad.y, 6f, ad.height), new Color(0.25f, 0.90f, 1f, 1f));
            GUI.Label(new Rect(ad.x + 18f, ad.y + 12f, ad.width - 200f, 22f), "ANÚNCIO OCULTO · BETA FECHADA", _smallStyle);
            GUI.Label(new Rect(ad.x + 18f, ad.y + 34f, ad.width - 210f, 28f), "IN THE GAME — Aventura Real", _titleStyle);
            GUI.Label(new Rect(ad.x + 18f, ad.y + 66f, ad.width - 210f, 44f),
                "\"As mecânicas e os gráficos mais realistas já criados.\" Vaga limitada na beta fechada por apenas R$ 20,00.",
                _bodyStyle);

            if (GUI.Button(new Rect(ad.x + ad.width - 178f, ad.y + 42f, 158f, 42f), "Ver oferta (R$ 20)", _btnStyle))
            {
                _step = IntroStep.StorePage;
            }
        }

        private void DrawStorePageUI()
        {
            float w = Mathf.Min(640f, Screen.width - 40f);
            float h = 340f;
            Rect win = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            DrawBox(win, new Color(0.06f, 0.09f, 0.14f, 0.97f));
            DrawBox(new Rect(win.x, win.y, w, 48f), new Color(0.10f, 0.22f, 0.30f, 1f));

            GUI.Label(new Rect(win.x + 20f, win.y + 12f, 380f, 26f), "IN THE GAME — Beta Fechada", _titleStyle);
            GUI.Label(new Rect(win.x + w - 190f, win.y + 14f, 170f, 24f), $"Saldo: R$ {_walletBalance:0.00}", _subTitleStyle);

            GUI.Label(new Rect(win.x + 24f, win.y + 72f, w - 48f, 96f),
                "Um RPG de ação misterioso que promete uma aventura completamente real.\nSem muitas expectativas, você pensa: \"Só tenho R$ 20 sobrando... por que não testar?\"",
                _bodyStyle);

            Rect actionArea = new Rect(win.x + 24f, win.y + 188f, w - 48f, 118f);
            DrawBox(actionArea, new Color(0.09f, 0.13f, 0.19f, 0.95f));

            if (!_owned)
            {
                GUI.Label(new Rect(actionArea.x + 18f, actionArea.y + 18f, 360f, 28f), "Acesso Beta Fechada: R$ 20,00", _subTitleStyle);
                if (GUI.Button(new Rect(actionArea.x + actionArea.width - 210f, actionArea.y + 38f, 190f, 42f), "Comprar por R$ 20,00", _btnStyle))
                {
                    _walletBalance = Mathf.Max(0f, _walletBalance - 20f);
                    _owned = true;
                }
                if (GUI.Button(new Rect(actionArea.x + 18f, actionArea.y + 66f, 120f, 30f), "Voltar"))
                {
                    _step = IntroStep.PcLibrary;
                }
            }
            else if (!_installed && !_installing)
            {
                GUI.Label(new Rect(actionArea.x + 18f, actionArea.y + 18f, 360f, 28f), "Compra concluída! Pronto para instalar.", _subTitleStyle);
                if (GUI.Button(new Rect(actionArea.x + actionArea.width - 210f, actionArea.y + 38f, 190f, 42f), "Instalar agora", _btnStyle))
                {
                    _installing = true;
                    _installProgress = 0f;
                }
            }
            else if (_installing)
            {
                GUI.Label(new Rect(actionArea.x + 18f, actionArea.y + 18f, 360f, 26f),
                    $"Instalando In The Game... {Mathf.RoundToInt(_installProgress * 100f)}%", _subTitleStyle);
                Rect barBg = new Rect(actionArea.x + 18f, actionArea.y + 56f, actionArea.width - 36f, 24f);
                DrawBox(barBg, new Color(0.14f, 0.17f, 0.22f, 1f));
                DrawBox(new Rect(barBg.x + 2f, barBg.y + 2f, (barBg.width - 4f) * _installProgress, barBg.height - 4f),
                    new Color(0.25f, 0.85f, 1f, 1f));
            }
            else
            {
                GUI.Label(new Rect(actionArea.x + 18f, actionArea.y + 18f, 360f, 28f), "Instalação completa! Bom jogo...", _subTitleStyle);
                if (GUI.Button(new Rect(actionArea.x + actionArea.width - 210f, actionArea.y + 38f, 190f, 42f), "JOGAR", _btnStyle))
                {
                    _step = IntroStep.SuckedIntoScreen;
                    _stepTimer = 0f;
                }
            }
        }

        private void DrawFlashOverlay()
        {
            DrawBox(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.65f, 0.94f, 1f, _flashAlpha));
            if (_flashAlpha > 0.45f)
            {
                Color prev = _titleStyle.normal.textColor;
                _titleStyle.normal.textColor = new Color(0.05f, 0.12f, 0.22f, _flashAlpha);
                GUI.Label(new Rect(Screen.width * 0.5f - 220f, Screen.height * 0.5f - 20f, 440f, 40f),
                    "ENTRANDO NO JOGO...", _titleStyle);
                _titleStyle.normal.textColor = prev;
            }
        }

        private void DrawClassSelectUI()
        {
            DrawBox(new Rect(0f, 0f, Screen.width, Screen.height), new Color(0.04f, 0.07f, 0.12f, 0.96f));

            GUI.Label(new Rect(0f, 34f, Screen.width, 34f), "VOCÊ FOI SUGADO PARA DENTRO DO JOGO!", _titleStyle);
            GUI.Label(new Rect(0f, 68f, Screen.width, 28f), "Escolha sua classe para começar a aventura na Vila:", _bodyStyle);

            float totalW = Mathf.Min(820f, Screen.width - 40f);
            float cardW = (totalW - 36f) / 3f;
            float startX = (Screen.width - totalW) * 0.5f;
            float cardY = 122f;
            float cardH = 310f;

            DrawClassCard(new Rect(startX, cardY, cardW, cardH), PlayerClass.Guerreiro,
                "Espada & Escudo.\nAlta vida e defesa para lutar corpo a corpo.",
                new Color(0.85f, 0.34f, 0.26f));

            DrawClassCard(new Rect(startX + cardW + 18f, cardY, cardW, cardH), PlayerClass.Arqueiro,
                "Arco & Agilidade.\nAlta velocidade (maior chance de miss inimigo).",
                new Color(0.28f, 0.78f, 0.42f));

            DrawClassCard(new Rect(startX + (cardW + 18f) * 2f, cardY, cardW, cardH), PlayerClass.Mago,
                "Cajado & Grimório.\nAlto ataque mágico e muita mana.",
                new Color(0.30f, 0.58f, 0.95f));
        }

        private void DrawClassCard(Rect rect, PlayerClass cls, string desc, Color accent)
        {
            CharacterStats s = GameSession.ComputePlayerStats(cls, 1);
            DrawBox(rect, new Color(0.09f, 0.12f, 0.19f, 0.98f));
            DrawBox(new Rect(rect.x, rect.y, rect.width, 8f), accent);

            GUI.Label(new Rect(rect.x + 16f, rect.y + 20f, rect.width - 32f, 28f), GameSession.GetClassDisplayName(cls), _titleStyle);
            GUI.Label(new Rect(rect.x + 16f, rect.y + 54f, rect.width - 32f, 52f), desc, _smallStyle);

            GUI.Label(new Rect(rect.x + 16f, rect.y + 118f, rect.width - 32f, 118f),
                $"HP: {s.MaxHP}\nMP: {s.MaxMP}\nAtaque: {s.Attack}\nAtaque Mágico: {s.MagicAttack}\nDefesa: {s.Defense}\nVelocidade: {s.Speed} (Esquiva {Mathf.RoundToInt(s.EnemyMissChance * 100f)}%)",
                _bodyStyle);

            if (GUI.Button(new Rect(rect.x + 16f, rect.y + rect.height - 50f, rect.width - 32f, 36f), $"Escolher {GameSession.GetClassDisplayName(cls)}", _btnStyle))
            {
                EnterGameWithClass(cls);
            }
        }

        private void DrawBox(Rect rect, Color color)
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
            if (_titleStyle == null)
            {
                _titleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 18,
                    fontStyle = FontStyle.Bold,
                    alignment = TextAnchor.MiddleLeft,
                    normal = { textColor = new Color(1f, 0.94f, 0.72f) }
                };
            }
            if (_subTitleStyle == null)
            {
                _subTitleStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 14,
                    fontStyle = FontStyle.Bold,
                    wordWrap = true,
                    normal = { textColor = new Color(0.85f, 0.95f, 1f) }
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
            if (_smallStyle == null)
            {
                _smallStyle = new GUIStyle(GUI.skin.label)
                {
                    fontSize = 12,
                    wordWrap = true,
                    normal = { textColor = new Color(0.75f, 0.82f, 0.90f) }
                };
            }
            if (_btnStyle == null)
            {
                _btnStyle = new GUIStyle(GUI.skin.button)
                {
                    fontSize = 13,
                    fontStyle = FontStyle.Bold
                };
            }
        }
    }
}
