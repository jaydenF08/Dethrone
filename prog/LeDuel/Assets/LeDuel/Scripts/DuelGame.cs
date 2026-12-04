using System.Collections;
using Newtonsoft.Json.Linq;
using Splatter.Pmc;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LeDuel
{
    /// <summary>
    /// LE DUEL — roche-papier-ciseaux version escrime : Attaque, Parade, Feinte.
    ///
    /// • Le joueur choisit son action (souris, clavier 1/2/3 + Entrée, ou téléphone).
    /// • L'ordinateur choisit au hasard au moment où le joueur confirme.
    /// • Écran VICTOIRE / DÉFAITE / ÉGALITÉ, puis « Rejouer ».
    ///
    /// Le téléphone se connecte grâce au package « Phone Mass Controllers » (PmcHost) :
    /// le jeu héberge lui-même la page manette (Assets/StreamingAssets/Controller) et affiche un QR code.
    ///
    /// Toute l'interface est construite en code à partir des images de Assets/LeDuel/Resources/Sprites,
    /// en coordonnées de la maquette 1920×1080 (x depuis la gauche, y depuis le haut).
    /// </summary>
    [RequireComponent(typeof(PmcHost))]
    public sealed class DuelGame : MonoBehaviour
    {
        [Header("Téléphone")]
        [Tooltip("Active la manette téléphone (QR code). Décoche pour jouer seulement à la souris / au clavier.")]
        [SerializeField] private bool phoneEnabled = true;
        [Tooltip("Port réseau du mini-serveur. S'il est occupé, le suivant libre est utilisé.")]
        [SerializeField] private int port = 8080;
        [Tooltip("Dossier de la page manette envoyée au téléphone.")]
        [SerializeField] private string controllerDir = "StreamingAssets/Controller";
        [Tooltip("Afficher le panneau QR code au lancement (touche T pour l'afficher / le cacher).")]
        [SerializeField] private bool showPhonePanel = true;

        [Header("Rythme")]
        [Tooltip("Durée du « mélange » des cartes de l'ordinateur (secondes).")]
        [SerializeField] private float shuffleSeconds = 1.1f;
        [Tooltip("Temps pendant lequel les deux cartes restent affichées avant le résultat (secondes).")]
        [SerializeField] private float revealHoldSeconds = 1.3f;

        [Header("Sons (Assets/LeDuel/Resources/Sounds)")]
        [Tooltip("Volume de la musique d'ambiance.")]
        [Range(0f, 1f)] [SerializeField] private float ambianceVolume = 0.35f;
        [Tooltip("Volume des effets sonores (sélection, tambour, fanfares, connexion).")]
        [Range(0f, 1f)] [SerializeField] private float effectsVolume = 0.9f;
        [Tooltip("L'ambiance baisse à ce pourcentage pendant le roulement de tambour et les fanfares.")]
        [Range(0f, 1f)] [SerializeField] private float ambianceDuck = 0.3f;
        [Tooltip("La carte de l'ordinateur apparaît ce nombre de secondes avant la fin du roulement de tambour (sur le coup final).")]
        [SerializeField] private float drumHitFromEnd = 0.38f;

        // ------------------------------------------------------------------ couleurs (tirées des maquettes)
        private static readonly Color BG = new Color32(18, 12, 14, 255);
        private static readonly Color GOLD = new Color32(240, 200, 125, 255);
        private static readonly Color DIM = new Color32(176, 152, 118, 255);
        private static readonly Color PANEL = new Color32(42, 29, 20, 235);
        private static readonly Color GOOD = new Color32(132, 214, 140, 255);
        private static readonly Color BAD = new Color32(240, 128, 120, 255);
        private static readonly Color CARD_DIMMED = new Color(0.5f, 0.5f, 0.5f, 1f);

        private enum Phase { Choose, Reveal, Result }

        // ------------------------------------------------------------------ état du jeu
        private PmcHost _host;
        private Phase _phase = Phase.Choose;
        private bool _hasSelection;
        private Choice _selected;
        private Choice _playerChoice;
        private Choice _cpuChoice;
        private Outcome _outcome;
        private int _scoreYou;
        private int _scoreCpu;
        private bool _phoneRunning;

        // ------------------------------------------------------------------ ressources
        private Font _font;
        private Font _fontBold;
        private readonly Sprite[] _cardSprites = new Sprite[3];
        private Sprite _sprVictoire, _sprDefaite, _sprEgalite;
        private AudioClip _sndAmbiance, _sndConnexion, _sndSelection, _sndTambour, _sndVictoire, _sndDefaite;

        // ------------------------------------------------------------------ audio
        private AudioSource _ambianceSrc;   // musique en boucle
        private AudioSource _sfxSrc;        // petits effets (sélection, connexion)
        private AudioSource _stingSrc;      // tambour + fanfares (qu'on peut arrêter)
        private bool _ducked;

        // ------------------------------------------------------------------ UI
        private RectTransform _header;
        private Text _bannerText;
        private GameObject _chooseGroup, _revealGroup, _resultGroup;
        private readonly DuelClickable[] _cardSlots = new DuelClickable[3];
        private readonly Image[] _cardImages = new Image[3];
        private readonly GameObject[] _cardGlows = new GameObject[3];
        private DuelClickable _confirm;
        private Image _confirmImage;
        private Image _revealPlayer, _revealCpu;
        private Image _plate;
        private Text _explain;
        private Text _score;
        private GameObject _phonePanel;
        private RawImage _qr;
        private Text _urlText;
        private Text _phoneStatus;

        // ================================================================== cycle de vie

        private void Awake()
        {
            Application.runInBackground = true; // le téléphone doit marcher même si la fenêtre n'a pas le focus
            _host = GetComponent<PmcHost>();
            LoadResources();
            EnsureCameraAndEventSystem();
            SetupAudio();
            BuildUi();
            ShowPhase();
        }

        private void Start()
        {
            StartPhone();
            if (_sndAmbiance != null)
            {
                _ambianceSrc.clip = _sndAmbiance;
                _ambianceSrc.loop = true;
                _ambianceSrc.volume = ambianceVolume;
                _ambianceSrc.Play();
            }
        }

        private void Update()
        {
            HandleKeyboard();
            UpdateAmbianceVolume();
        }

        private void OnDestroy()
        {
            if (_host != null)
            {
                _host.PlayerJoined -= OnPlayerJoined;
                _host.PlayerRejoined -= OnPlayerJoined;
                _host.PlayerDisconnected -= OnPlayerGone;
                _host.PlayerLeft -= OnPlayerLeft;
                _host.MessageReceived -= OnPhoneMessage;
                _host.JoinUrlChanged -= OnJoinUrlChanged;
            }
        }

        // ================================================================== logique du duel

        private void Select(Choice c)
        {
            if (_phase != Phase.Choose) return;
            _hasSelection = true;
            _selected = c;
            PlayEffect(_sndSelection);
            RefreshChooseVisuals();
            BroadcastState();
        }

        private void MoveSelection(int delta)
        {
            int i = _hasSelection ? (int)_selected : (delta > 0 ? -1 : 3);
            i = (i + delta + 3) % 3;
            Select((Choice)i);
        }

        private void Confirm()
        {
            if (_phase != Phase.Choose || !_hasSelection) return;
            _playerChoice = _selected;
            _cpuChoice = (Choice)Random.Range(0, 3);          // choix aléatoire de l'ordinateur
            _outcome = DuelRules.Resolve(_playerChoice, _cpuChoice);
            StartCoroutine(RevealRoutine());
        }

        private IEnumerator RevealRoutine()
        {
            _phase = Phase.Reveal;
            _revealPlayer.sprite = _cardSprites[(int)_playerChoice];
            _revealPlayer.color = Color.white;
            _revealCpu.color = Color.white;
            _bannerText.text = "L'ordinateur choisit…";
            ShowPhase();
            BroadcastState();

            // roulement de tambour : la carte de l'ordi tombe sur le coup final
            PlaySting(_sndTambour);
            _ducked = true;
            float duration = _sndTambour != null ? Mathf.Max(0.8f, _sndTambour.length - drumHitFromEnd) : shuffleSeconds;

            // petit « mélange » des cartes de l'ordinateur, qui ralentit
            float start = Time.unscaledTime, next = 0f, step = 0.06f;
            int i = Random.Range(0, 3);
            while (Time.unscaledTime - start < duration)
            {
                if (Time.unscaledTime - start >= next)
                {
                    _revealCpu.sprite = _cardSprites[i % 3];
                    i++;
                    next += step;
                    step = Mathf.Min(step * 1.12f, 0.35f);
                }
                yield return null;
            }
            _revealCpu.sprite = _cardSprites[(int)_cpuChoice];
            _revealCpu.transform.localScale = Vector3.one * 1.12f;
            _bannerText.text = DuelRules.Label(_playerChoice) + " contre " + DuelRules.Label(_cpuChoice);
            if (_outcome == Outcome.Victoire) _revealCpu.color = CARD_DIMMED;
            if (_outcome == Outcome.Defaite) _revealPlayer.color = CARD_DIMMED;

            float k = 0f;
            while (k < revealHoldSeconds)
            {
                k += Time.unscaledDeltaTime;
                float s = Mathf.Lerp(_revealCpu.transform.localScale.x, 1f, 1f - Mathf.Exp(-10f * Time.unscaledDeltaTime));
                _revealCpu.transform.localScale = new Vector3(s, s, 1f);
                yield return null;
            }
            _revealCpu.transform.localScale = Vector3.one;

            if (_outcome == Outcome.Victoire) _scoreYou++;
            if (_outcome == Outcome.Defaite) _scoreCpu++;
            _phase = Phase.Result;
            if (_outcome == Outcome.Victoire) PlaySting(_sndVictoire);
            else if (_outcome == Outcome.Defaite) PlaySting(_sndDefaite);
            else _ducked = false;
            ShowPhase();
            BroadcastState();
        }

        private void Replay()
        {
            if (_phase != Phase.Result) return;
            _stingSrc.Stop();
            _ducked = false;
            _phase = Phase.Choose;
            _hasSelection = false;
            ShowPhase();
            BroadcastState();
        }

        // ================================================================== clavier (mode sans téléphone)

        private void HandleKeyboard()
        {
#if ENABLE_LEGACY_INPUT_MANAGER
            if (Input.GetKeyDown(KeyCode.T) && _phonePanel != null && _phoneRunning)
                _phonePanel.SetActive(!_phonePanel.activeSelf);

            bool enter = Input.GetKeyDown(KeyCode.Return) || Input.GetKeyDown(KeyCode.KeypadEnter) || Input.GetKeyDown(KeyCode.Space);
            if (_phase == Phase.Choose)
            {
                if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1)) Select(Choice.Attaque);
                if (Input.GetKeyDown(KeyCode.Alpha2) || Input.GetKeyDown(KeyCode.Keypad2)) Select(Choice.Parade);
                if (Input.GetKeyDown(KeyCode.Alpha3) || Input.GetKeyDown(KeyCode.Keypad3)) Select(Choice.Feinte);
                if (Input.GetKeyDown(KeyCode.LeftArrow)) MoveSelection(-1);
                if (Input.GetKeyDown(KeyCode.RightArrow)) MoveSelection(+1);
                if (enter) Confirm();
            }
            else if (_phase == Phase.Result)
            {
                if (enter || Input.GetKeyDown(KeyCode.R)) Replay();
            }
#endif
        }

        // ================================================================== téléphone (Phone Mass Controllers)

        private void StartPhone()
        {
            if (!phoneEnabled)
            {
                _phonePanel.SetActive(false);
                return;
            }

            _host.PlayerJoined += OnPlayerJoined;
            _host.PlayerRejoined += OnPlayerJoined;
            _host.PlayerDisconnected += OnPlayerGone;
            _host.PlayerLeft += OnPlayerLeft;
            _host.MessageReceived += OnPhoneMessage;
            _host.JoinUrlChanged += OnJoinUrlChanged;

            _host.Port = port;
            _host.ControllerDir = controllerDir;
            int err = _host.Running ? 0 : _host.StartHost();
            if (err != 0)
            {
                Debug.LogWarning("[Le Duel] Le serveur téléphone n'a pas pu démarrer (code " + err + "). " +
                                 "Le jeu reste jouable à la souris et au clavier.");
                _urlText.text = "";
                _phoneStatus.text = "Téléphone indisponible (réseau)";
                _phoneStatus.color = BAD;
                return;
            }
            _phoneRunning = true;
            _phonePanel.SetActive(showPhonePanel);
            RefreshJoinInfo();
            RefreshPhoneStatus();
            Debug.Log("[Le Duel] Manette téléphone : ouvrez " + _host.JoinUrl() + " sur un téléphone connecté au même Wi-Fi.");
        }

        private void OnJoinUrlChanged(string url) { RefreshJoinInfo(); }

        private void OnPlayerJoined(PmcPlayer p)
        {
            PlayEffect(_sndConnexion);   // le téléphone vient de scanner / de se reconnecter
            _host.Host.Send(p, StateJson());
            RefreshPhoneStatus();
        }

        private void OnPlayerGone(PmcPlayer p) { RefreshPhoneStatus(); }
        private void OnPlayerLeft(PmcPlayer p, string reason) { RefreshPhoneStatus(); }

        /// <summary>
        /// Messages envoyés par la page manette (controller.js) :
        ///   {type:"select",  choice:"attaque"|"parade"|"feinte"}  — le joueur touche une carte
        ///   {type:"confirm", choice:"…"}                           — le joueur appuie sur Confirmer
        ///   {type:"replay"}                                        — le joueur appuie sur Rejouer
        ///   {type:"hello"}                                         — la page demande l'état actuel
        /// </summary>
        private void OnPhoneMessage(PmcPlayer p, object data)
        {
            var d = data as JObject;
            if (d == null) return;
            Choice c;
            switch (d.Value<string>("type"))
            {
                case "select":
                    if (DuelRules.TryParse(d.Value<string>("choice"), out c)) Select(c);
                    break;
                case "confirm":
                    if (_phase != Phase.Choose) break;
                    // (re)sélectionne seulement si le choix diffère, pour éviter un double son
                    if (DuelRules.TryParse(d.Value<string>("choice"), out c) && (!_hasSelection || _selected != c)) Select(c);
                    Confirm();
                    break;
                case "replay":
                    Replay();
                    break;
                case "hello":
                    _host.Host.Send(p, StateJson());
                    break;
            }
        }

        /// <summary>État envoyé à tous les téléphones : {type:"state", phase, selected, player, cpu, result, explain, you, computer}.</summary>
        private JObject StateJson()
        {
            string phase = _phase == Phase.Choose ? "choose" : (_phase == Phase.Reveal ? "reveal" : "result");
            bool result = _phase == Phase.Result;
            return new JObject
            {
                ["type"] = "state",
                ["phase"] = phase,
                ["selected"] = _hasSelection && _phase == Phase.Choose ? DuelRules.Id(_selected) : "",
                ["player"] = _phase != Phase.Choose ? DuelRules.Id(_playerChoice) : "",
                ["cpu"] = result ? DuelRules.Id(_cpuChoice) : "",
                ["result"] = result ? DuelRules.Id(_outcome) : "",
                ["explain"] = result ? DuelRules.Explain(_playerChoice, _cpuChoice) : "",
                ["you"] = _scoreYou,
                ["computer"] = _scoreCpu,
            };
        }

        private void BroadcastState()
        {
            if (_phoneRunning && _host != null && _host.Running)
                _host.Host.Broadcast(StateJson());
        }

        private void RefreshJoinInfo()
        {
            if (!_host.Running) return;
            string url = _host.JoinUrl();
            _urlText.text = url.Replace("http://", "");
            Texture old = _qr.texture;
            Texture2D tex = _host.QrTexture(8);
            if (tex != null) tex.filterMode = FilterMode.Point;
            _qr.texture = tex;
            if (old != null && old != tex) Destroy(old);
        }

        private void RefreshPhoneStatus()
        {
            if (!_phoneRunning) return;
            int n = _host.Host.Players(false).Count;
            if (n > 0)
            {
                _phoneStatus.text = n == 1 ? "Téléphone connecté" : n + " téléphones connectés";
                _phoneStatus.color = GOOD;
            }
            else
            {
                _phoneStatus.text = "Aucun téléphone connecté";
                _phoneStatus.color = DIM;
            }
        }

        // ================================================================== sons

        private void SetupAudio()
        {
            _sndAmbiance = LoadSound("ambiance");
            _sndConnexion = LoadSound("connexion_telephone");
            _sndSelection = LoadSound("selection");
            _sndTambour = LoadSound("tambour_revelation");
            _sndVictoire = LoadSound("victoire");
            _sndDefaite = LoadSound("defaite");

            if (DuelBootstrap.FindAny<AudioListener>() == null)
                Camera.main.gameObject.AddComponent<AudioListener>();

            _ambianceSrc = NewSource();
            _sfxSrc = NewSource();
            _stingSrc = NewSource();
        }

        private AudioSource NewSource()
        {
            var src = gameObject.AddComponent<AudioSource>();
            src.playOnAwake = false;
            src.spatialBlend = 0f; // son 2D
            return src;
        }

        private static AudioClip LoadSound(string name)
        {
            var clip = Resources.Load<AudioClip>("Sounds/" + name);
            if (clip == null) Debug.LogWarning("[Le Duel] Son introuvable : Resources/Sounds/" + name);
            return clip;
        }

        /// <summary>Effet court, peut se superposer (sélection, connexion du téléphone).</summary>
        private void PlayEffect(AudioClip clip)
        {
            if (clip != null) _sfxSrc.PlayOneShot(clip, effectsVolume);
        }

        /// <summary>Tambour ou fanfare : remplace celui qui joue déjà.</summary>
        private void PlaySting(AudioClip clip)
        {
            _stingSrc.Stop();
            if (clip == null) return;
            _stingSrc.clip = clip;
            _stingSrc.volume = effectsVolume;
            _stingSrc.Play();
        }

        /// <summary>Baisse doucement l'ambiance pendant le tambour et les fanfares, puis la remonte.</summary>
        private void UpdateAmbianceVolume()
        {
            if (_ambianceSrc == null || !_ambianceSrc.isPlaying) return;
            if (_ducked && _phase == Phase.Result && !_stingSrc.isPlaying) _ducked = false; // fanfare terminée
            float target = _ducked ? ambianceVolume * ambianceDuck : ambianceVolume;
            _ambianceSrc.volume = Mathf.MoveTowards(_ambianceSrc.volume, target, Time.unscaledDeltaTime * 0.8f);
        }

        // ================================================================== affichage

        private void ShowPhase()
        {
            _chooseGroup.SetActive(_phase == Phase.Choose);
            _revealGroup.SetActive(_phase == Phase.Reveal);
            _resultGroup.SetActive(_phase == Phase.Result);
            _bannerText.transform.parent.gameObject.SetActive(_phase != Phase.Result);

            // la maquette du résultat place le titre un peu plus bas
            _header.anchoredPosition = D(962, _phase == Phase.Result ? 183 : 118);

            if (_phase == Phase.Choose)
            {
                _bannerText.text = "Choisissez votre action";
                RefreshChooseVisuals();
            }
            else if (_phase == Phase.Result)
            {
                _plate.sprite = _outcome == Outcome.Victoire ? _sprVictoire : (_outcome == Outcome.Defaite ? _sprDefaite : _sprEgalite);
                _explain.text = DuelRules.Explain(_playerChoice, _cpuChoice);
            }
            _score.text = "Vous  " + _scoreYou + "   –   " + _scoreCpu + "  Ordinateur";
        }

        private void RefreshChooseVisuals()
        {
            for (int i = 0; i < 3; i++)
            {
                bool sel = _hasSelection && (int)_selected == i;
                _cardGlows[i].SetActive(sel);
                _cardSlots[i].BaseScale = sel ? 1.07f : 1f;
                _cardImages[i].color = (_hasSelection && !sel) ? new Color(0.62f, 0.62f, 0.62f, 1f) : Color.white;
            }
            _confirm.Interactable = _hasSelection;
            _confirmImage.color = _hasSelection ? Color.white : new Color(1f, 1f, 1f, 0.35f);
        }

        // ================================================================== construction de l'UI

        private void LoadResources()
        {
            _font = Resources.Load<Font>("Fonts/Lato-Regular");
            _fontBold = Resources.Load<Font>("Fonts/Lato-Bold");
            if (_font == null) _font = BuiltinFont();
            if (_fontBold == null) _fontBold = _font;

            _cardSprites[(int)Choice.Attaque] = LoadSprite("attaque");
            _cardSprites[(int)Choice.Parade] = LoadSprite("parade");
            _cardSprites[(int)Choice.Feinte] = LoadSprite("feinte");
            _sprVictoire = LoadSprite("victoire");
            _sprDefaite = LoadSprite("defaite");
            _sprEgalite = LoadSprite("egalite");
        }

        private static Font BuiltinFont()
        {
#if UNITY_2022_1_OR_NEWER
            return Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
#else
            return Resources.GetBuiltinResource<Font>("Arial.ttf");
#endif
        }

        private static Sprite LoadSprite(string name)
        {
            Sprite sp = Resources.Load<Sprite>("Sprites/" + name);
            if (sp != null) return sp;
            // filet de sécurité : si l'image n'est pas importée en « Sprite »
            Texture2D tex = Resources.Load<Texture2D>("Sprites/" + name);
            if (tex != null) return Sprite.Create(tex, new Rect(0, 0, tex.width, tex.height), new Vector2(0.5f, 0.5f), 100f);
            Debug.LogWarning("[Le Duel] Image introuvable : Resources/Sprites/" + name);
            return null;
        }

        private void EnsureCameraAndEventSystem()
        {
            Camera cam = Camera.main;
            if (cam == null)
            {
                var go = new GameObject("Main Camera", typeof(Camera));
                go.tag = "MainCamera";
                go.transform.position = new Vector3(0f, 0f, -10f);
                cam = go.GetComponent<Camera>();
                cam.orthographic = true;
            }
            cam.clearFlags = CameraClearFlags.SolidColor;
            cam.backgroundColor = BG;

            if (DuelBootstrap.FindAny<EventSystem>() == null)
                new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule));
        }

        /// <summary>Convertit une position de la maquette 1920×1080 (depuis le coin haut-gauche) en position centrée.</summary>
        private static Vector2 D(float x, float y) { return new Vector2(x - 960f, 540f - y); }

        private static readonly Vector2 Center = new Vector2(0.5f, 0.5f);

        private void BuildUi()
        {
            var canvasGo = new GameObject("Canvas", typeof(RectTransform), typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
            canvasGo.layer = 5;
            canvasGo.transform.SetParent(transform, false);
            var canvas = canvasGo.GetComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            var scaler = canvasGo.GetComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;
            Transform root = canvasGo.transform;

            // fond plein écran (au cas où la caméra serait différente)
            var bg = NewRect("Fond", root, Vector2.zero, Vector2.zero, Vector2.zero, Vector2.zero);
            bg.anchorMin = Vector2.zero; bg.anchorMax = Vector2.one;
            var bgImg = bg.gameObject.AddComponent<Image>();
            bgImg.color = BG;
            bgImg.raycastTarget = false;

            // ---- titre (couronne + LE DUEL) et bannière
            _header = Img("Titre", root, LoadSprite("header"), 962, 118, 536, 220).rectTransform;
            var banner = Img("Banniere", root, LoadSprite("banniere"), 960, 302, 616, 98);
            _bannerText = Txt("Texte", banner.transform, "Choisissez votre action", _font, 40, Color.white, Vector2.zero, new Vector2(560, 80));

            // ---- écran de choix : 3 cartes + Confirmer
            _chooseGroup = Group("Choix", root);
            float[] cardX = { 537f, 959f, 1381f };
            for (int i = 0; i < 3; i++)
            {
                int idx = i;
                var slotRt = NewRect("Carte " + DuelRules.Label((Choice)i), _chooseGroup.transform, Center, Center, D(cardX[i], 612), new Vector2(297, 404));
                // surbrillance de la carte sélectionnée : un halo doux + un cadre doré, derrière la carte
                var glow = NewRect("Surbrillance", slotRt, Center, Center, Vector2.zero, new Vector2(297, 404));
                var halo = NewRect("Halo", glow, Center, Center, Vector2.zero, new Vector2(297 + 56, 404 + 56));
                var haloImg = halo.gameObject.AddComponent<Image>();
                haloImg.color = new Color(GOLD.r, GOLD.g, GOLD.b, 0.15f);
                haloImg.raycastTarget = false;
                var frame = NewRect("Cadre", glow, Center, Center, Vector2.zero, new Vector2(297 + 22, 404 + 22));
                var frameImg = frame.gameObject.AddComponent<Image>();
                frameImg.color = new Color(GOLD.r, GOLD.g, GOLD.b, 0.9f);
                frameImg.raycastTarget = false;
                _cardGlows[i] = glow.gameObject;

                var card = Img("Image", slotRt, _cardSprites[i], 0, 0, 297, 404, true);
                card.raycastTarget = true;
                _cardImages[i] = card;

                var click = slotRt.gameObject.AddComponent<DuelClickable>();
                click.OnClick = () => Select((Choice)idx);
                _cardSlots[i] = click;
            }

            _confirmImage = Img("Confirmer", _chooseGroup.transform, LoadSprite("confirmer"), 961, 945, 459, 112);
            _confirmImage.raycastTarget = true;
            _confirm = _confirmImage.gameObject.AddComponent<DuelClickable>();
            _confirm.OnClick = Confirm;

            // ---- écran de révélation : carte du joueur vs carte de l'ordinateur
            _revealGroup = Group("Revelation", root);
            _revealPlayer = Img("Carte joueur", _revealGroup.transform, _cardSprites[0], 620, 612, 297, 404);
            _revealCpu = Img("Carte ordinateur", _revealGroup.transform, _cardSprites[0], 1300, 612, 297, 404);
            Txt("VS", _revealGroup.transform, "VS", _fontBold, 96, GOLD, D(960, 612), new Vector2(240, 140));
            Txt("Vous", _revealGroup.transform, "Vous", _font, 44, Color.white, D(620, 868), new Vector2(400, 70));
            Txt("Ordinateur", _revealGroup.transform, "Ordinateur", _font, 44, Color.white, D(1300, 868), new Vector2(400, 70));

            // ---- écran de résultat : plaque + explication + Rejouer
            _resultGroup = Group("Resultat", root);
            _plate = Img("Plaque", _resultGroup.transform, _sprVictoire, 960, 527, 734, 256);
            _explain = Txt("Explication", _resultGroup.transform, "", _font, 36, GOLD, D(960, 728), new Vector2(1400, 60));
            var rejouer = Img("Rejouer", _resultGroup.transform, LoadSprite("rejouer"), 960, 862, 461, 117);
            rejouer.raycastTarget = true;
            rejouer.gameObject.AddComponent<DuelClickable>().OnClick = Replay;

            // ---- score (haut gauche)
            _score = Txt("Score", root, "", _font, 30, DIM, Vector2.zero, new Vector2(600, 50), TextAnchor.UpperLeft);
            SetCorner(_score.rectTransform, new Vector2(0, 1), new Vector2(48, -40));

            // ---- aide clavier (bas gauche)
            var help = Txt("Aide clavier", root,
                "Clavier : 1 Attaque · 2 Parade · 3 Feinte · Entrée Confirmer · R Rejouer · T QR code",
                _font, 22, new Color(DIM.r, DIM.g, DIM.b, 0.75f), Vector2.zero, new Vector2(1200, 40), TextAnchor.LowerLeft);
            SetCorner(help.rectTransform, new Vector2(0, 0), new Vector2(48, 30));

            // ---- panneau téléphone (haut droite)
            var panel = NewRect("Panneau telephone", root, new Vector2(1, 1), new Vector2(1, 1), new Vector2(-40, -36), new Vector2(300, 362));
            var panelImg = panel.gameObject.AddComponent<Image>();
            panelImg.color = PANEL;
            panelImg.raycastTarget = false;
            var outline = panel.gameObject.AddComponent<Outline>();
            outline.effectColor = new Color(GOLD.r, GOLD.g, GOLD.b, 0.8f);
            outline.effectDistance = new Vector2(2, 2);
            _phonePanel = panel.gameObject;

            var top = new Vector2(0.5f, 1f);
            var t1 = Txt("Titre", panel, "Jouer avec votre téléphone", _fontBold, 22, GOLD, Vector2.zero, new Vector2(280, 34));
            Place(t1.rectTransform, top, new Vector2(0, -30));
            var qrRt = NewRect("QR code", panel, top, Center, new Vector2(0, -152), new Vector2(200, 200));
            _qr = qrRt.gameObject.AddComponent<RawImage>();
            _qr.raycastTarget = false;
            _urlText = Txt("Adresse", panel, "", _font, 20, Color.white, Vector2.zero, new Vector2(290, 30));
            Place(_urlText.rectTransform, top, new Vector2(0, -272));
            _phoneStatus = Txt("Statut", panel, "Démarrage…", _font, 22, DIM, Vector2.zero, new Vector2(290, 32));
            Place(_phoneStatus.rectTransform, top, new Vector2(0, -305));
            var hint = Txt("Astuce", panel, "Même Wi-Fi que l'ordinateur", _font, 17, new Color(DIM.r, DIM.g, DIM.b, 0.8f), Vector2.zero, new Vector2(290, 28));
            Place(hint.rectTransform, top, new Vector2(0, -338));
            _phonePanel.SetActive(false);
        }

        // ------------------------------------------------------------------ petits utilitaires d'UI

        private static RectTransform NewRect(string name, Transform parent, Vector2 anchor, Vector2 pivot, Vector2 pos, Vector2 size)
        {
            var go = new GameObject(name, typeof(RectTransform));
            go.layer = 5;
            var rt = (RectTransform)go.transform;
            rt.SetParent(parent, false);
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = pivot;
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;
            return rt;
        }

        private static GameObject Group(string name, Transform parent)
        {
            var rt = NewRect(name, parent, Center, Center, Vector2.zero, Vector2.zero);
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            return rt.gameObject;
        }

        /// <summary>Image placée en coordonnées de maquette (centre x,y). Si local = true, x,y sont relatifs au parent.</summary>
        private static Image Img(string name, Transform parent, Sprite sprite, float x, float y, float w, float h, bool local = false)
        {
            var rt = NewRect(name, parent, Center, Center, local ? new Vector2(x, y) : D(x, y), new Vector2(w, h));
            var img = rt.gameObject.AddComponent<Image>();
            img.sprite = sprite;
            img.raycastTarget = false;
            if (sprite == null) img.color = new Color(1, 1, 1, 0.1f);
            return img;
        }

        private static Text Txt(string name, Transform parent, string s, Font font, int size, Color color, Vector2 pos, Vector2 box,
                                TextAnchor align = TextAnchor.MiddleCenter)
        {
            var rt = NewRect(name, parent, Center, Center, pos, box);
            var t = rt.gameObject.AddComponent<Text>();
            t.font = font;
            t.fontSize = size;
            t.color = color;
            t.alignment = align;
            t.text = s;
            t.horizontalOverflow = HorizontalWrapMode.Overflow;
            t.verticalOverflow = VerticalWrapMode.Overflow;
            t.raycastTarget = false;
            return t;
        }

        private static void SetCorner(RectTransform rt, Vector2 corner, Vector2 offset)
        {
            rt.anchorMin = corner;
            rt.anchorMax = corner;
            rt.pivot = corner;
            rt.anchoredPosition = offset;
        }

        private static void Place(RectTransform rt, Vector2 anchor, Vector2 pos)
        {
            rt.anchorMin = anchor;
            rt.anchorMax = anchor;
            rt.pivot = Center;
            rt.anchoredPosition = pos;
        }
    }
}
