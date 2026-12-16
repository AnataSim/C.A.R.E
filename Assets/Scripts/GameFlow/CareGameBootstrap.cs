using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using CARE.Story;
using CARE.UI;
using CARE.Gameplay;
using CARE.Audio;
using CARE.Data;

namespace CARE.Core
{
    /// <summary>
    /// Master program bootstrapper for C.A.R.E.
    /// Automatically initializes, builds, and connects all game systems,
    /// audio managers, UI screens, and interactive gameplay at runtime.
    /// </summary>
    public class CareGameBootstrap : MonoBehaviour
    {
        public static CareGameBootstrap Instance { get; private set; }

        private Canvas mainCanvas;
        [SerializeField] private Font customFont;
        private Font gameFont;

        // UI Panels
        private GameObject titlePanel;
        private GameObject storyPanel;
        private GameObject lobbyPanel;
        private GameObject stageMapPanel;
        private GameObject hiddenObjectPanel;
        private GameObject bossPanel;
        private GameObject endingPanel;
        private GameObject encyclopediaModal;
        private GameObject settingsModal;
        private GameObject misiTuntasModal;
        private Image misiTuntasAnimalImg;

        // Title Screen Interactive Buttons
        private Button titleLobbyButton;
        private Text titleLobbyButtonText;
        private Image titleLobbyButtonImage;
        private Button titlePlayButton;
        private Text titlePlayButtonText;

        // Lobby dynamic UI
        private Image lobbyBgImage;
        private Image harimauBtnImage;
        private Image orangutanBtnImage;
        private Image gajahBtnImage;
        private Button harimauBtn;
        private Button orangutanBtn;
        private Button gajahBtn;
        private Button lobbyStartBtn;
        private Text lobbyProgressText;
        private Image rusaCardImage;
        private Text rusaCardStatus;
        private Image orangutanCardImage;
        private Text orangutanCardStatus;
        private Image gajahCardImage;
        private Text gajahCardStatus;

        // Boss fight dynamic UI
        private Text bossQuoteText;
        private Button bossEvidenceBtn1;
        private Button bossEvidenceBtn2;
        private Image bossArtImage;

        // Figma "Pilih Levelmu!" References
        private GameObject level1CardObj;
        private GameObject level2CardObj;
        private GameObject level3CardObj;
        private Image level1CardImg;
        private Image level2CardImg;
        private Image level3CardImg;
        private Button level1CardBtn;
        private Button level2CardBtn;
        private Button level3CardBtn;
        private Button stageMapBackBtn;
        private GameObject level2LockOverlay;
        private GameObject level3LockOverlay;
        private Button level2StartBtn;
        private Button level3StartBtn;
        private Text level2BtnText;
        private Text level3BtnText;

        // Figma Animal Dossier Modal References
        private GameObject dossierModal;
        private Text dossierCommonNameText;
        private Image dossierPreviewImage;
        private GameObject dossierDescViewObj;
        private Text dossierDescText;
        private GameObject dossierTaxoViewObj;
        private Text dossierTaxoDetailsText;
        private Text dossierMakananDetailsText;
        private Text dossierHabitatDetailsText;
        private Image dossierTabInfoImg;
        private Image dossierTabGridImg;
        private Button dossierStartBtn;
        private int dossierSelectedLevel = 1;
        private string dossierSelectedAnimal = "orangutan";
        private int dossierSelectedTab = 0; // 0 = Narasi / Info, 1 = Taksonomi / Grid

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void AutoInitializeGame()
        {
            if (FindObjectOfType<CareGameBootstrap>() == null)
            {
                GameObject bootObj = new GameObject("CareGameBootstrap");
                bootObj.AddComponent<CareGameBootstrap>();
                DontDestroyOnLoad(bootObj);
            }
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            // Load built-in font safely
            gameFont = GetDefaultFont();

            // Ensure Save Manager (Local Storage)
            EnsureSaveManager();

            // Ensure Audio Manager
            EnsureAudioManager();

            // Ensure Core Managers
            EnsureGameFlowManager();
            EnsureDialogueManager();
            EnsureEncyclopediaManager();
            EnsureMatch3CombatManager();
            EnsureHiddenObjectManager();

            // Setup Canvas & UI Hierarchy
            SetupCanvasAndUI();

            // Ensure Screen Fader
            EnsureScreenFader();
        }

        private Font GetDefaultFont()
        {
            if (customFont != null) return customFont;
            return Match3CombatManager.GetGameFont();
        }

        private void Start()
        {
            // Connect Panels to GameFlowManager
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.SetupPanels(
                    titlePanel,
                    storyPanel,
                    lobbyPanel,
                    stageMapPanel,
                    hiddenObjectPanel,
                    bossPanel,
                    endingPanel
                );

                GameFlowManager.Instance.ShowTitleScreen();
            }

            UpdateLobbyUI();
            UpdateStageMapUI();
            UpdateTitleScreenLobbyButton();
        }

        private void Update()
        {
            // Keyboard shortcuts for smooth testing & accessibility
            if (Input.GetKeyDown(KeyCode.Escape))
            {
                if (IsSettingsOpen())
                {
                    CloseSettingsModal();
                }
                else if (hiddenObjectPanel != null && hiddenObjectPanel.activeSelf)
                {
                    // Match3CombatManager handles Escape internally during active combat
                }
                else if (storyPanel != null && storyPanel.activeSelf)
                {
                    // DialogueManager handles Escape internally during story
                }
                else if (dossierModal != null && dossierModal.activeSelf)
                {
                    CloseDossierModal();
                }
                else if (encyclopediaModal != null && encyclopediaModal.activeSelf)
                {
                    EncyclopediaManager.Instance.ClosePanel();
                }
                else if (GameFlowManager.Instance != null && GameFlowManager.Instance.currentState != GameState.TitleScreen)
                {
                    GameFlowManager.Instance.OpenStageMap();
                }
            }
            else if (Input.GetKeyDown(KeyCode.R))
            {
                // Instant Save Data Reset Shortcut (Kunci ulang Stage 2 & 3)
                if (CareSaveManager.Instance != null)
                {
                    CareSaveManager.Instance.ResetSaveData();
                    UpdateStageMapUI();
                    UpdateLobbyUI();
                    UpdateTitleScreenLobbyButton();
                    Debug.Log("[C.A.R.E] Save data di-reset! Stage 2 dan 3 kembali terkunci.");
                }
            }
            else if (Input.GetKeyDown(KeyCode.L))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.OpenStageMap();
            }
            else if (Input.GetKeyDown(KeyCode.M))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.OpenStageMap();
            }
            else if (Input.GetKeyDown(KeyCode.Alpha1))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.StartStage(1);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha2))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.StartStage(2);
            }
            else if (Input.GetKeyDown(KeyCode.Alpha3))
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.StartStage(3);
            }
            else if (Input.GetKeyDown(KeyCode.E))
            {
                if (EncyclopediaManager.Instance != null) EncyclopediaManager.Instance.OpenEncyclopedia("rusa_timor");
            }
        }

        #region Core Managers Setup

        private void EnsureSaveManager()
        {
            if (CareSaveManager.Instance == null)
            {
                GameObject saveObj = new GameObject("CareSaveManager");
                saveObj.AddComponent<CareSaveManager>();
            }
        }

        private void EnsureAudioManager()
        {
            if (CareAudioManager.Instance == null)
            {
                GameObject audioObj = new GameObject("CareAudioManager");
                audioObj.AddComponent<CareAudioManager>();
            }
        }

        private void EnsureGameFlowManager()
        {
            if (GameFlowManager.Instance == null)
            {
                GameObject flowObj = new GameObject("GameFlowManager");
                flowObj.AddComponent<GameFlowManager>();
            }
        }

        private void EnsureDialogueManager()
        {
            if (DialogueManager.Instance == null)
            {
                GameObject diagObj = new GameObject("DialogueManager");
                diagObj.AddComponent<DialogueManager>();
            }
        }

        private void EnsureEncyclopediaManager()
        {
            if (EncyclopediaManager.Instance == null)
            {
                GameObject encObj = new GameObject("EncyclopediaManager");
                encObj.AddComponent<EncyclopediaManager>();
            }
        }

        private void EnsureMatch3CombatManager()
        {
            if (Match3CombatManager.Instance == null)
            {
                GameObject m3Obj = new GameObject("Match3CombatManager");
                m3Obj.AddComponent<Match3CombatManager>();
            }
        }

        private void EnsureHiddenObjectManager()
        {
            if (HiddenObjectManager.Instance == null)
            {
                GameObject hoObj = new GameObject("HiddenObjectManager");
                hoObj.AddComponent<HiddenObjectManager>();
            }
        }

        #endregion

        #region UI Construction

        private void SetupCanvasAndUI()
        {
            mainCanvas = FindObjectOfType<Canvas>();
            if (mainCanvas == null)
            {
                GameObject canvasObj = new GameObject("Canvas");
                mainCanvas = canvasObj.AddComponent<Canvas>();
                mainCanvas.renderMode = RenderMode.ScreenSpaceOverlay;
                canvasObj.AddComponent<GraphicRaycaster>();
            }

            // Pastikan CanvasScaler selalu terpasang dengan mode skala proporsional (1920x1080)
            CanvasScaler scaler = mainCanvas.GetComponent<CanvasScaler>();
            if (scaler == null) scaler = mainCanvas.gameObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920, 1080);
            scaler.screenMatchMode = CanvasScaler.ScreenMatchMode.MatchWidthOrHeight;
            scaler.matchWidthOrHeight = 0.5f;

            // Ensure EventSystem
            if (FindObjectOfType<UnityEngine.EventSystems.EventSystem>() == null)
            {
                GameObject es = new GameObject("EventSystem");
                es.AddComponent<UnityEngine.EventSystems.EventSystem>();
                es.AddComponent<UnityEngine.EventSystems.StandaloneInputModule>();
            }

            // 1. Title Screen (use existing MainPanel if available)
            Transform existingMainPanel = mainCanvas.transform.Find("MainPanel");
            if (existingMainPanel != null)
            {
                titlePanel = existingMainPanel.gameObject;
                WireExistingTitlePanel(existingMainPanel);
            }
            else
            {
                titlePanel = BuildTitlePanel(mainCanvas.transform);
            }

            // 2. Opening Story / Dialogue Panel
            storyPanel = BuildDialoguePanel(mainCanvas.transform);

            // 3. Lobby Restorasi Panel
            lobbyPanel = BuildLobbyPanel(mainCanvas.transform);

            // 4. Stage Map Panel
            stageMapPanel = BuildStageMapPanel(mainCanvas.transform);

            // 5. Hidden Object Panel
            hiddenObjectPanel = BuildHiddenObjectPanel(mainCanvas.transform);

            // 6. Boss Fight Panel
            bossPanel = BuildBossPanel(mainCanvas.transform);

            // 7. Ending Panel
            endingPanel = BuildEndingPanel(mainCanvas.transform);

            // 8. Encyclopedia Modal
            encyclopediaModal = BuildEncyclopediaModal(mainCanvas.transform);

            // 9. Animal Dossier Modal (Figma Frame 143:2010 & 143:2768)
            dossierModal = BuildDossierModal(mainCanvas.transform);

            // 9b. Misi Tuntas Claim Reward Modal (Concept/frameTuntas.png)
            misiTuntasModal = BuildMisiTuntasModal(mainCanvas.transform);
            settingsModal = BuildSettingsModal(mainCanvas.transform);

            // 10. Screen Fader Overlay (Fade-In / Fade-Out Transition)
            BuildScreenFader(mainCanvas.transform);
        }

        private void BuildScreenFader(Transform parent)
        {
            if (ScreenFader.Instance != null) return;
            GameObject faderObj = CreateFullScreenPanel("ScreenFaderOverlay", parent, Color.black);
            faderObj.transform.SetAsLastSibling();
            faderObj.AddComponent<ScreenFader>();
        }

        private void EnsureScreenFader()
        {
            if (ScreenFader.Instance == null)
            {
                Canvas cv = mainCanvas != null ? mainCanvas : FindObjectOfType<Canvas>();
                if (cv != null)
                {
                    BuildScreenFader(cv.transform);
                }
            }
        }

        private void WireExistingTitlePanel(Transform panel)
        {
            // Background wildfire forest
            Image mainPanelImg = panel.GetComponent<Image>();
            if (mainPanelImg != null)
            {
                mainPanelImg.sprite = null;
                mainPanelImg.color = new Color(0.35f, 0.12f, 0.07f, 1f);
                mainPanelImg.enabled = true;
            }

            Transform env = panel.Find("Environment");
            if (env != null)
            {
                RectTransform envRT = env.GetComponent<RectTransform>();
                if (envRT != null)
                {
                    envRT.anchorMin = Vector2.zero;
                    envRT.anchorMax = Vector2.one;
                    envRT.offsetMin = Vector2.zero;
                    envRT.offsetMax = Vector2.zero;
                    envRT.anchoredPosition = Vector2.zero;
                }
                Image envImg = env.GetComponent<Image>();
                if (envImg != null)
                {
                    envImg.preserveAspect = false;
                    envImg.color = Color.white;
                    Sprite cleanBg = Resources.Load<Sprite>("FigmaUI/Background Opening");
                    if (cleanBg == null) cleanBg = Resources.Load<Sprite>("Environtment/BackgroundOpening");
                    if (cleanBg != null) envImg.sprite = cleanBg;
                }
            }

            // Logo C.A.R.E.
            Transform groupBtn = panel.Find("Button_Group");
            if (groupBtn != null)
            {
                groupBtn.SetAsLastSibling();
                RectTransform grpRT = groupBtn.GetComponent<RectTransform>();
                if (grpRT != null)
                {
                    grpRT.anchorMin = new Vector2(0.5f, 0.56f);
                    grpRT.anchorMax = new Vector2(0.5f, 0.56f);
                    grpRT.pivot = new Vector2(0.5f, 0.5f);
                    grpRT.anchoredPosition = Vector2.zero;
                    grpRT.sizeDelta = new Vector2(1450f, 710f);
                }
                Image grpImg = groupBtn.GetComponent<Image>();
                if (grpImg != null)
                {
                    grpImg.preserveAspect = true;
                    Sprite logoCare = Resources.Load<Sprite>("FigmaUI/Logo CARE");
                    if (logoCare == null) logoCare = Resources.Load<Sprite>("UI/Logo_CARE");
                    if (logoCare != null) grpImg.sprite = logoCare;
                }
            }

            // Tombol Mulai (KLIK UNTUK MULAI)
            Transform playBtn = panel.Find("Button_Play");
            if (playBtn != null)
            {
                playBtn.SetAsLastSibling();
                RectTransform playRT = playBtn.GetComponent<RectTransform>();
                if (playRT != null)
                {
                    playRT.anchorMin = new Vector2(0.5f, 0.22f);
                    playRT.anchorMax = new Vector2(0.5f, 0.22f);
                    playRT.pivot = new Vector2(0.5f, 0.5f);
                    playRT.anchoredPosition = Vector2.zero;
                    playRT.sizeDelta = new Vector2(560f, 80f);
                }
                Image playImg = playBtn.GetComponent<Image>();
                if (playImg != null)
                {
                    playImg.preserveAspect = true;
                    Sprite playSprite = Resources.Load<Sprite>("FigmaUI/KLIK UNTUK MULAI");
                    if (playSprite == null) playSprite = Resources.Load<Sprite>("Buttons/KLIK_UNTUK_MULAI");
                    if (playSprite != null)
                    {
                        playImg.sprite = playSprite;
                        Text playText = playBtn.GetComponentInChildren<Text>();
                        if (playText != null) playText.enabled = false;
                    }
                }
                Button btn = playBtn.GetComponent<Button>();
                if (btn == null) btn = playBtn.gameObject.AddComponent<Button>();
                btn.onClick.RemoveAllListeners();
                btn.onClick.AddListener(() =>
                {
                    Debug.Log("[C.A.R.E.] KLIK UNTUK MULAI diklik!");
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                    if (GameFlowManager.Instance != null)
                    {
                        if (CareSaveManager.Instance != null && !CareSaveManager.Instance.IsPrologueCompleted)
                        {
                            GameFlowManager.Instance.StartOpeningStory();
                        }
                        else
                        {
                            GameFlowManager.Instance.ShowLobbyRestorasi();
                        }
                    }
                });

                titlePlayButton = btn;
                titlePlayButtonText = playBtn.GetComponentInChildren<Text>();
            }

            // Hapus procedural green lobby button jika ada di Title Screen
            Transform oldLobby1 = panel.Find("BtnNavLobby");
            if (oldLobby1 != null) Destroy(oldLobby1.gameObject);
            Transform oldLobby2 = panel.Find("BtnLobby");
            if (oldLobby2 != null) Destroy(oldLobby2.gameObject);
        }

        private GameObject BuildTitlePanel(Transform parent)
        {
            GameObject panel = CreateFullScreenPanel("TitlePanel", parent, new Color(0.08f, 0.14f, 0.1f, 1f));
            Image bgImg = panel.GetComponent<Image>();
            Sprite titleBg = Resources.Load<Sprite>("FigmaUI/Background Opening");
            if (titleBg == null) titleBg = Resources.Load<Sprite>("Environtment/BackgroundOpening");
            if (titleBg != null)
            {
                bgImg.sprite = titleBg;
                bgImg.color = Color.white;
            }

            Sprite logoCare = Resources.Load<Sprite>("FigmaUI/Logo CARE");
            if (logoCare == null) logoCare = Resources.Load<Sprite>("UI/Logo_CARE");
            if (logoCare != null)
            {
                GameObject logoObj = new GameObject("LogoCARE");
                logoObj.transform.SetParent(panel.transform, false);
                Image logoImg = logoObj.AddComponent<Image>();
                logoImg.sprite = logoCare;
                logoImg.preserveAspect = true;
                RectTransform logoRT = logoObj.GetComponent<RectTransform>();
                logoRT.anchorMin = new Vector2(0.5f, 0.56f);
                logoRT.anchorMax = new Vector2(0.5f, 0.56f);
                logoRT.pivot = new Vector2(0.5f, 0.5f);
                logoRT.anchoredPosition = Vector2.zero;
                logoRT.sizeDelta = new Vector2(1450f, 710f);
            }

            // KLIK UNTUK MULAI (Figma Sprite)
            GameObject startBtnObj = new GameObject("BtnStartStory", typeof(RectTransform));
            startBtnObj.transform.SetParent(panel.transform, false);
            RectTransform sRT = startBtnObj.GetComponent<RectTransform>();
            sRT.anchorMin = new Vector2(0.5f, 0.22f);
            sRT.anchorMax = new Vector2(0.5f, 0.22f);
            sRT.pivot = new Vector2(0.5f, 0.5f);
            sRT.anchoredPosition = Vector2.zero;
            sRT.sizeDelta = new Vector2(560f, 80f);

            Image sImg = startBtnObj.AddComponent<Image>();
            Sprite startSprite = Resources.Load<Sprite>("FigmaUI/KLIK UNTUK MULAI");
            if (startSprite != null)
            {
                sImg.sprite = startSprite;
                sImg.preserveAspect = true;
                sImg.color = Color.white;
            }

            Button startBtn = startBtnObj.AddComponent<Button>();
            startBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (GameFlowManager.Instance != null)
                {
                    if (CareSaveManager.Instance != null && !CareSaveManager.Instance.IsPrologueCompleted)
                    {
                        GameFlowManager.Instance.StartOpeningStory();
                    }
                    else
                    {
                        GameFlowManager.Instance.ShowLobbyRestorasi();
                    }
                }
            });

            // Transparent overlay button across whole screen so click anywhere also starts
            Button screenClick = panel.AddComponent<Button>();
            screenClick.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (GameFlowManager.Instance != null)
                {
                    if (CareSaveManager.Instance != null && !CareSaveManager.Instance.IsPrologueCompleted)
                    {
                        GameFlowManager.Instance.StartOpeningStory();
                    }
                    else
                    {
                        GameFlowManager.Instance.ShowLobbyRestorasi();
                    }
                }
            });

            return panel;
        }

        private void OnTitleLobbyButtonClicked()
        {
            if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowLobbyRestorasi();
        }

        public void UpdateTitleScreenLobbyButton()
        {
            // Procedural title lobby button is deprecated in favor of clean 1:1 Figma title screen
        }

        private GameObject BuildDialoguePanel(Transform parent)
        {
            GameObject panel = CreateFullScreenPanel("DialoguePanel", parent, new Color(0.05f, 0.08f, 0.06f, 0.96f));

            Image bgImg = panel.GetComponent<Image>();
            Sprite forestBg = Resources.Load<Sprite>("FigmaUI/Concept/background-story");
            if (forestBg == null) forestBg = Resources.Load<Sprite>("FigmaUI/Background Opening");
            if (forestBg == null) forestBg = Resources.Load<Sprite>("Environtment/BackgroundOpening");
            if (forestBg != null)
            {
                bgImg.sprite = forestBg;
                bgImg.color = Color.white;
            }

            // SKIP Button right above the right edge of Dialog Box (exampleStoryPrototype.png)
            GameObject skipObj = new GameObject("BtnSkipStory", typeof(RectTransform));
            skipObj.transform.SetParent(panel.transform, false);
            RectTransform skipRT = skipObj.GetComponent<RectTransform>();
            skipRT.anchorMin = new Vector2(0.95f, 0.37f);
            skipRT.anchorMax = new Vector2(0.95f, 0.37f);
            skipRT.pivot = new Vector2(1f, 0f);
            skipRT.anchoredPosition = new Vector2(-15f, 18f);
            skipRT.sizeDelta = new Vector2(180f, 80f);

            Image skipImg = skipObj.AddComponent<Image>();
            Sprite skipSprite = Resources.Load<Sprite>("FigmaUI/Tombol Skip");
            if (skipSprite != null)
            {
                skipImg.sprite = skipSprite;
                skipImg.preserveAspect = true;
                skipImg.color = Color.white;
            }
            else
            {
                skipImg.color = new Color(0.14f, 0.12f, 0.12f, 0.94f);
            }
            skipImg.raycastTarget = true;

            Button skipBtn = skipObj.AddComponent<Button>();
            skipBtn.targetGraphic = skipImg;

            // Stage Actor: Chibi MC Penjelajah di tengah panggung cerita
            GameObject actorMCObj = new GameObject("StageActorMC", typeof(RectTransform));
            actorMCObj.transform.SetParent(panel.transform, false);
            RectTransform actorMCRT = actorMCObj.GetComponent<RectTransform>();
            actorMCRT.anchorMin = new Vector2(0.5f, 0.40f);
            actorMCRT.anchorMax = new Vector2(0.5f, 0.40f);
            actorMCRT.pivot = new Vector2(0.5f, 0.5f);
            actorMCRT.anchoredPosition = Vector2.zero;
            actorMCRT.sizeDelta = new Vector2(340f, 460f);
            Image actorMCImg = actorMCObj.AddComponent<Image>();
            Sprite mcArt = Resources.Load<Sprite>("FigmaUI/Karakter UTama");
            if (mcArt == null) mcArt = Resources.Load<Sprite>("Character/Karakter_Utama");
            actorMCImg.sprite = mcArt;
            actorMCImg.preserveAspect = true;
            actorMCImg.raycastTarget = false;
            actorMCObj.SetActive(false);

            // Stage Actor: Harimau Sumatera Kesakitan di kanan bawah
            GameObject actorAnimalObj = new GameObject("StageActorAnimal", typeof(RectTransform));
            actorAnimalObj.transform.SetParent(panel.transform, false);
            RectTransform actorAnimalRT = actorAnimalObj.GetComponent<RectTransform>();
            actorAnimalRT.anchorMin = new Vector2(0.72f, 0.23f);
            actorAnimalRT.anchorMax = new Vector2(0.72f, 0.23f);
            actorAnimalRT.pivot = new Vector2(0.5f, 0.5f);
            actorAnimalRT.anchoredPosition = Vector2.zero;
            actorAnimalRT.sizeDelta = new Vector2(460f, 300f);
            Image actorAnimalImg = actorAnimalObj.AddComponent<Image>();
            Sprite tigerArt = Resources.Load<Sprite>("FigmaUI/Harimau Sumatera Kesakitan");
            if (tigerArt == null) tigerArt = Resources.Load<Sprite>("Animalia/HarimauSumateraKesakitan");
            actorAnimalImg.sprite = tigerArt;
            actorAnimalImg.preserveAspect = true;
            actorAnimalImg.raycastTarget = false;
            actorAnimalObj.SetActive(false);

            // Stage Actor 2: Monyet Kesakitan di kiri bawah
            GameObject actorAnimal2Obj = new GameObject("StageActorAnimal2", typeof(RectTransform));
            actorAnimal2Obj.transform.SetParent(panel.transform, false);
            RectTransform actorAnimal2RT = actorAnimal2Obj.GetComponent<RectTransform>();
            actorAnimal2RT.anchorMin = new Vector2(0.28f, 0.24f);
            actorAnimal2RT.anchorMax = new Vector2(0.28f, 0.24f);
            actorAnimal2RT.pivot = new Vector2(0.5f, 0.5f);
            actorAnimal2RT.anchoredPosition = Vector2.zero;
            actorAnimal2RT.sizeDelta = new Vector2(300f, 360f);
            Image actorAnimal2Img = actorAnimal2Obj.AddComponent<Image>();
            Sprite monyetArt = Resources.Load<Sprite>("FigmaUI/Monyet Kesakitan");
            if (monyetArt == null) monyetArt = Resources.Load<Sprite>("Animalia/MonyetKesakitan");
            actorAnimal2Img.sprite = monyetArt;
            actorAnimal2Img.preserveAspect = true;
            actorAnimal2Img.raycastTarget = false;
            actorAnimal2Obj.SetActive(false);

            // Head Avatar Karakter di samping balon dialog
            GameObject headObj = new GameObject("HeadAvatar", typeof(RectTransform));
            headObj.transform.SetParent(panel.transform, false);
            RectTransform headRT = headObj.GetComponent<RectTransform>();
            headRT.anchorMin = new Vector2(0.04f, 0.06f);
            headRT.anchorMax = new Vector2(0.20f, 0.37f);
            headRT.offsetMin = Vector2.zero;
            headRT.offsetMax = Vector2.zero;
            Image headImg = headObj.AddComponent<Image>();
            Sprite headArt = Resources.Load<Sprite>("FigmaUI/Kepala Karakter");
            if (headArt == null) headArt = Resources.Load<Sprite>("Character/mc_head");
            headImg.sprite = headArt;
            headImg.preserveAspect = true;
            headImg.raycastTarget = false;
            headObj.SetActive(false);

            // Large Portrait fallback
            GameObject portraitObj = new GameObject("PortraitImage", typeof(RectTransform));
            portraitObj.transform.SetParent(panel.transform, false);
            RectTransform portraitRT = portraitObj.GetComponent<RectTransform>();
            portraitRT.anchorMin = new Vector2(0.07f, 0.38f);
            portraitRT.anchorMax = new Vector2(0.32f, 0.90f);
            portraitRT.offsetMin = Vector2.zero;
            portraitRT.offsetMax = Vector2.zero;
            Image portraitImg = portraitObj.AddComponent<Image>();
            portraitImg.preserveAspect = true;
            portraitImg.raycastTarget = false;
            portraitObj.SetActive(false);

            // Dialogue Card Border / Box (exampleStoryPrototype.png: FigmaUI/Box)
            GameObject cardBorderObj = new GameObject("DialogueCardBorder", typeof(RectTransform));
            cardBorderObj.transform.SetParent(panel.transform, false);
            RectTransform cardBorderRT = cardBorderObj.GetComponent<RectTransform>();
            cardBorderRT.anchorMin = new Vector2(0.05f, 0.06f);
            cardBorderRT.anchorMax = new Vector2(0.95f, 0.37f);
            cardBorderRT.offsetMin = Vector2.zero;
            cardBorderRT.offsetMax = Vector2.zero;

            Image cardBorderImg = cardBorderObj.AddComponent<Image>();
            Sprite boxSprite = Resources.Load<Sprite>("FigmaUI/Box");
            if (boxSprite == null) boxSprite = Resources.Load<Sprite>("FigmaUI/Box Karakter Ngomong");
            if (boxSprite != null)
            {
                cardBorderImg.sprite = boxSprite;
                cardBorderImg.type = Image.Type.Simple;
                cardBorderImg.color = Color.white;
            }
            else
            {
                cardBorderImg.color = new Color(0.88f, 0.48f, 0.48f, 1f);
            }

            // Dialogue Card Fill
            GameObject cardFillObj = new GameObject("DialogueCardFill", typeof(RectTransform));
            cardFillObj.transform.SetParent(cardBorderObj.transform, false);
            RectTransform cardFillRT = cardFillObj.GetComponent<RectTransform>();
            cardFillRT.anchorMin = Vector2.zero;
            cardFillRT.anchorMax = Vector2.one;
            cardFillRT.offsetMin = new Vector2(10f, 10f);
            cardFillRT.offsetMax = new Vector2(-10f, -10f);
            Image cardFillImg = cardFillObj.AddComponent<Image>();
            cardFillImg.color = Color.clear;
            cardFillImg.raycastTarget = true;

            // Speaker Badge
            GameObject speakerBadgeObj = CreateUIBox("SpeakerBadge", cardBorderObj.transform, new Color(0.28f, 0.10f, 0.10f, 0.95f));
            RectTransform spkBadgeRT = speakerBadgeObj.GetComponent<RectTransform>();
            spkBadgeRT.anchorMin = new Vector2(0f, 1f);
            spkBadgeRT.anchorMax = new Vector2(0f, 1f);
            spkBadgeRT.pivot = new Vector2(0f, 0f);
            spkBadgeRT.anchoredPosition = new Vector2(25f, 8f);
            spkBadgeRT.sizeDelta = new Vector2(240f, 40f);
            Text speakerText = CreateUIText("SpeakerName", speakerBadgeObj.transform, "NARATOR", 20, new Color(0.98f, 0.85f, 0.35f, 1f), FontStyle.Bold, Vector2.zero, new Vector2(240, 40));
            speakerText.alignment = TextAnchor.MiddleCenter;
            speakerBadgeObj.SetActive(false);

            // Dialogue Body Text
            GameObject bodyObj = new GameObject("DialogueBody", typeof(RectTransform));
            bodyObj.transform.SetParent(cardFillObj.transform, false);
            RectTransform bodyRT = bodyObj.GetComponent<RectTransform>();
            bodyRT.anchorMin = Vector2.zero;
            bodyRT.anchorMax = Vector2.one;
            bodyRT.pivot = new Vector2(0.5f, 0.5f);
            bodyRT.offsetMin = new Vector2(55f, 25f);
            bodyRT.offsetMax = new Vector2(-130f, -25f);

            Text bodyText = bodyObj.AddComponent<Text>();
            bodyText.text = "Menyiapkan narasi...";
            bodyText.font = gameFont;
            bodyText.fontSize = 32;
            bodyText.fontStyle = FontStyle.Bold;
            bodyText.color = new Color(0.36f, 0.04f, 0.04f, 1f);
            bodyText.alignment = TextAnchor.MiddleLeft;
            bodyText.horizontalOverflow = HorizontalWrapMode.Wrap;
            bodyText.verticalOverflow = VerticalWrapMode.Overflow;
            bodyText.lineSpacing = 1.15f;
            bodyText.raycastTarget = false;

            DialogueLetterSpacing letterSpacing = bodyObj.AddComponent<DialogueLetterSpacing>();
            letterSpacing.Spacing = 2.0f;

            // Continue Indicator (â–¶)
            GameObject indObj = new GameObject("ContinueIndicator", typeof(RectTransform));
            indObj.transform.SetParent(cardFillObj.transform, false);
            RectTransform indRT = indObj.GetComponent<RectTransform>();
            indRT.anchorMin = new Vector2(1f, 0f);
            indRT.anchorMax = new Vector2(1f, 0f);
            indRT.pivot = new Vector2(1f, 0f);
            indRT.anchoredPosition = new Vector2(-40f, 30f);
            indRT.sizeDelta = new Vector2(45f, 45f);

            Text continueIndicator = indObj.AddComponent<Text>();
            continueIndicator.text = "â–¶";
            continueIndicator.font = gameFont;
            continueIndicator.fontSize = 32;
            continueIndicator.fontStyle = FontStyle.Bold;
            continueIndicator.color = new Color(0.88f, 0.20f, 0.20f, 1f);
            continueIndicator.alignment = TextAnchor.MiddleCenter;
            continueIndicator.raycastTarget = false;

            Button continueBtn = cardFillObj.AddComponent<Button>();
            continueBtn.targetGraphic = cardFillImg;

            // Tombol Pause di Pojok Kanan Atas pada Story (Opening & Stage 1/2/3 Intro)
            GameObject storyPauseBtnObj = new GameObject("BtnPauseStory", typeof(RectTransform));
            storyPauseBtnObj.transform.SetParent(panel.transform, false);
            RectTransform spbRT = storyPauseBtnObj.GetComponent<RectTransform>();
            spbRT.anchorMin = new Vector2(1f, 1f);
            spbRT.anchorMax = new Vector2(1f, 1f);
            spbRT.pivot = new Vector2(1f, 1f);
            spbRT.anchoredPosition = new Vector2(-30f, -25f);
            spbRT.sizeDelta = new Vector2(85f, 85f);

            Image spbImg = storyPauseBtnObj.AddComponent<Image>();
            Sprite spbSprite = Resources.Load<Sprite>("FigmaUI/Tombol Pause");
            if (spbSprite != null)
            {
                spbImg.sprite = spbSprite;
                spbImg.preserveAspect = true;
                spbImg.color = Color.white;
            }
            else
            {
                spbImg.color = new Color(0.14f, 0.12f, 0.12f, 0.90f);
                CreateUIText("PauseIcon", storyPauseBtnObj.transform, "||", 34, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(85f, 85f));
            }
            spbImg.raycastTarget = true;
            Button storyPauseBtn = storyPauseBtnObj.AddComponent<Button>();
            storyPauseBtn.targetGraphic = spbImg;
            storyPauseBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (DialogueManager.Instance != null) DialogueManager.Instance.TogglePause();
            });

            // Story Pause Modal (Pengaturan, Lanjutkan, Keluar)
            GameObject storyPauseModal = CreateFullScreenPanel("StoryPauseModal", panel.transform, new Color(0f, 0f, 0f, 0.72f));
            Text spTitle = CreateUIText("StoryPauseTitle", storyPauseModal.transform, "PAUSE", 68, Color.white, FontStyle.Bold, new Vector2(0f, 220f), new Vector2(500f, 95f));
            Outline spOutline = spTitle.gameObject.AddComponent<Outline>();
            spOutline.effectColor = Color.black;
            spOutline.effectDistance = new Vector2(3f, -3f);

            Button spBtnSettings = CreatePauseSpriteButton(storyPauseModal.transform, "BtnStoryPauseSettings", "FigmaUI/Tombol Pengaturan", "SET", "Pengaturan", new Vector2(-320f, -20f), new Color(0.08f, 0.42f, 0.82f, 1f), out _);
            spBtnSettings.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                OpenSettingsModal();
            });

            Button spBtnResume = CreatePauseSpriteButton(storyPauseModal.transform, "BtnStoryPauseResume", "FigmaUI/Tombol Lanjutkan", ">", "Lanjutkan", new Vector2(0f, -20f), new Color(0.08f, 0.42f, 0.82f, 1f), out _);
            spBtnResume.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (DialogueManager.Instance != null) DialogueManager.Instance.SetPaused(false);
            });

            Button spBtnQuit = CreatePauseSpriteButton(storyPauseModal.transform, "BtnStoryPauseQuit", "FigmaUI/Tombol Menyerah", "X", "Keluar", new Vector2(320f, -20f), new Color(0.85f, 0.22f, 0.22f, 1f), out _);
            spBtnQuit.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (DialogueManager.Instance != null) DialogueManager.Instance.CancelDialogue();
                if (GameFlowManager.Instance != null)
                {
                    if (GameFlowManager.Instance.currentState == GameState.OpeningStory)
                    {
                        GameFlowManager.Instance.ShowTitleScreen();
                    }
                    else
                    {
                        GameFlowManager.Instance.OpenStageMap();
                    }
                }
            });
            storyPauseModal.SetActive(false);

            if (DialogueManager.Instance != null)
            {
                DialogueManager.Instance.SetupUI(panel, speakerText, bodyText, portraitImg, continueBtn, continueIndicator.gameObject, bgImg, skipBtn);
                DialogueManager.Instance.SetupSpeechBubbleUI(cardBorderRT, cardBorderImg, cardFillImg, headImg, null, actorMCImg, actorAnimalImg, actorAnimal2Img);
                DialogueManager.Instance.SetupPauseModal(storyPauseModal);
            }

            panel.SetActive(false);
            return panel;
        }

        private Button CreatePauseConceptButton(Transform parent, string name, string iconSymbol, string label, Vector2 pos, Color bgColor, out Text labelText)
        {
            return CreatePauseSpriteButton(parent, name, "", iconSymbol, label, pos, bgColor, out labelText);
        }

        private Button CreatePauseSpriteButton(Transform parent, string name, string spritePath, string fallbackSymbol, string label, Vector2 pos, Color fallbackColor, out Text labelText)
        {
            GameObject btnObj = new GameObject(name, typeof(RectTransform));
            btnObj.transform.SetParent(parent, false);
            RectTransform rt = btnObj.GetComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = new Vector2(160f, 160f);

            Image bg = btnObj.AddComponent<Image>();
            Sprite sp = string.IsNullOrEmpty(spritePath) ? null : Resources.Load<Sprite>(spritePath);
            if (sp != null)
            {
                bg.sprite = sp;
                bg.preserveAspect = true;
                bg.color = Color.white;
            }
            else
            {
                bg.color = fallbackColor;
                Outline ol = btnObj.AddComponent<Outline>();
                ol.effectColor = Color.black;
                ol.effectDistance = new Vector2(3f, -3f);

                Text iconTxt = CreateUIText("Icon", btnObj.transform, fallbackSymbol, 64, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(140f, 140f));
                Outline iconOl = iconTxt.gameObject.AddComponent<Outline>();
                iconOl.effectColor = Color.black;
                iconOl.effectDistance = new Vector2(2f, -2f);
            }

            Button btn = btnObj.AddComponent<Button>();
            btn.targetGraphic = bg;

            labelText = CreateUIText("Label", btnObj.transform, label, 30, new Color(0.75f, 0.90f, 1f, 1f), FontStyle.Bold, new Vector2(0f, -120f), new Vector2(260f, 50f));
            Outline lblOl = labelText.gameObject.AddComponent<Outline>();
            lblOl.effectColor = Color.black;
            lblOl.effectDistance = new Vector2(2f, -2f);

            return btn;
        }

        private GameObject BuildMisiTuntasModal(Transform parent)
        {
            GameObject modal = CreateFullScreenPanel("MisiTuntasModal", parent, new Color(0.02f, 0.16f, 0.30f, 1f));
            Image bgImg = modal.GetComponent<Image>();
            Sprite lvlBg = Resources.Load<Sprite>("FigmaUI/Background Level");
            if (lvlBg != null)
            {
                bgImg.sprite = lvlBg;
                bgImg.color = Color.white;
            }

            // Banner: placeholder-misi-tuntas.png
            GameObject bannerObj = new GameObject("BannerMisiTuntas", typeof(RectTransform));
            bannerObj.transform.SetParent(modal.transform, false);
            RectTransform bRT = bannerObj.GetComponent<RectTransform>();
            bRT.anchoredPosition = new Vector2(0f, 160f);
            bRT.sizeDelta = new Vector2(950f, 150f);
            Image bImg = bannerObj.AddComponent<Image>();
            Sprite bannerSp = Resources.Load<Sprite>("FigmaUI/placeholder-misi-tuntas");
            if (bannerSp != null)
            {
                bImg.sprite = bannerSp;
                bImg.preserveAspect = true;
                bImg.color = Color.white;
            }

            Text bannerTxt = CreateUIText("BannerTitle", bannerObj.transform, "MISI TUNTAS!", 64, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(880f, 120f));
            Outline bannerOl = bannerTxt.gameObject.AddComponent<Outline>();
            bannerOl.effectColor = Color.black;
            bannerOl.effectDistance = new Vector2(3f, -3f);

            // Subtitle: "Kamu mendapatkan"
            Text subTxt = CreateUIText("SubTitle", modal.transform, "Kamu mendapatkan", 44, Color.white, FontStyle.Bold, new Vector2(0f, 10f), new Vector2(700f, 65f));
            Outline subOl = subTxt.gameObject.AddComponent<Outline>();
            subOl.effectColor = Color.black;
            subOl.effectDistance = new Vector2(2f, -2f);

            // Reward Animal Icon
            GameObject animalObj = new GameObject("RewardAnimalIcon", typeof(RectTransform));
            animalObj.transform.SetParent(modal.transform, false);
            RectTransform aRT = animalObj.GetComponent<RectTransform>();
            aRT.anchoredPosition = new Vector2(0f, -140f);
            aRT.sizeDelta = new Vector2(180f, 180f);
            misiTuntasAnimalImg = animalObj.AddComponent<Image>();
            misiTuntasAnimalImg.preserveAspect = true;

            // Bottom-Right: btnSimpan.png
            GameObject saveBtnObj = new GameObject("BtnSimpanReward", typeof(RectTransform));
            saveBtnObj.transform.SetParent(modal.transform, false);
            RectTransform sRT = saveBtnObj.GetComponent<RectTransform>();
            sRT.anchorMin = new Vector2(1f, 0f);
            sRT.anchorMax = new Vector2(1f, 0f);
            sRT.pivot = new Vector2(1f, 0f);
            sRT.anchoredPosition = new Vector2(-55f, 45f);
            sRT.sizeDelta = new Vector2(280f, 125f);
            Image sImg = saveBtnObj.AddComponent<Image>();
            Sprite saveSp = Resources.Load<Sprite>("FigmaUI/btnSimpan");
            if (saveSp != null)
            {
                sImg.sprite = saveSp;
                sImg.preserveAspect = true;
                sImg.color = Color.white;
            }
            Button saveBtn = saveBtnObj.AddComponent<Button>();
            saveBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                modal.SetActive(false);
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowLobbyRestorasi();
            });

            modal.SetActive(false);
            return modal;
        }

        public void OpenSettingsModal()
        {
            if (settingsModal == null) return;
            settingsModal.transform.SetAsLastSibling();
            if (ScreenFader.Instance != null)
            {
                ScreenFader.Instance.transform.SetAsLastSibling();
            }
            settingsModal.SetActive(true);
        }

        public void CloseSettingsModal()
        {
            if (settingsModal != null) settingsModal.SetActive(false);
        }

        public bool IsSettingsOpen()
        {
            return settingsModal != null && settingsModal.activeSelf;
        }

        private GameObject BuildSettingsModal(Transform parent)
        {
            GameObject modal = CreateFullScreenPanel("SettingsModal", parent, new Color(0.02f, 0.16f, 0.30f, 1f));
            Image bgImg = modal.GetComponent<Image>();
            Sprite lvlBg = Resources.Load<Sprite>("FigmaUI/Background Level");
            if (lvlBg != null) { bgImg.sprite = lvlBg; bgImg.color = Color.white; }

            GameObject backObj = new GameObject("BtnBackSettings", typeof(RectTransform));
            backObj.transform.SetParent(modal.transform, false);
            RectTransform backRT = backObj.GetComponent<RectTransform>();
            backRT.anchorMin = new Vector2(0f, 1f);
            backRT.anchorMax = new Vector2(0f, 1f);
            backRT.pivot = new Vector2(0f, 1f);
            backRT.anchoredPosition = new Vector2(40f, -30f);
            backRT.sizeDelta = new Vector2(130f, 72f);
            Image backImg = backObj.AddComponent<Image>();
            Sprite backSp = Resources.Load<Sprite>("FigmaUI/Tombol Back");
            if (backSp != null) { backImg.sprite = backSp; backImg.preserveAspect = true; backImg.color = Color.white; }
            Button backBtn = backObj.AddComponent<Button>();
            backBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                modal.SetActive(false);
            });

            Text headerTxt = CreateUIText("HeaderTitle", modal.transform, "Pengaturan", 48, Color.white, FontStyle.Bold, new Vector2(200f, -38f), new Vector2(400f, 65f));
            RectTransform hRT = headerTxt.GetComponent<RectTransform>();
            hRT.anchorMin = new Vector2(0f, 1f);
            hRT.anchorMax = new Vector2(0f, 1f);
            hRT.pivot = new Vector2(0f, 1f);
            headerTxt.alignment = TextAnchor.MiddleLeft;
            Outline hOl = headerTxt.gameObject.AddComponent<Outline>();
            hOl.effectColor = Color.black;
            hOl.effectDistance = new Vector2(2f, -2f);

            float initMaster = CareAudioManager.Instance != null ? CareAudioManager.Instance.MasterVolume : 1f;
            float initBgm = CareAudioManager.Instance != null ? CareAudioManager.Instance.BgmVolume : 1f;
            float initVoice = CareAudioManager.Instance != null ? CareAudioManager.Instance.VoiceVolume : 1f;

            CreateSettingsSliderRow(modal.transform, "Master Volume", new Vector2(0f, 140f), 0f, 1f, initMaster, false, val =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.SetMasterVolume(val);
            });

            CreateSettingsSliderRow(modal.transform, "BGM", new Vector2(0f, 0f), 0f, 2f, initBgm, true, val =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.SetBgmVolume(val);
            });

            CreateSettingsSliderRow(modal.transform, "SFX", new Vector2(0f, -140f), 0f, 2f, initVoice, true, val =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.SetVoiceVolume(val);
            });

            // Credit Pop-up Modal (muncul saat tombol CREDITS ditekan)
            GameObject creditsPopup = CreateFullScreenPanel("CreditsPopupModal", modal.transform, new Color(0f, 0f, 0f, 0.78f));
            GameObject cpCard = CreateUIBox("CreditsCard", creditsPopup.transform, new Color(0.03f, 0.14f, 0.27f, 0.98f));
            RectTransform cpRT = cpCard.GetComponent<RectTransform>();
            cpRT.sizeDelta = new Vector2(900f, 440f);
            cpRT.anchoredPosition = Vector2.zero;
            Outline cpOl = cpCard.AddComponent<Outline>();
            cpOl.effectColor = Color.white;
            cpOl.effectDistance = new Vector2(3f, -3f);

            CreateUIText("CreditsPopupTitle", cpCard.transform, "CREDITS", 38, new Color(0.95f, 0.85f, 0.30f), FontStyle.Bold, new Vector2(0f, 165f), new Vector2(700f, 52f));
            CreateUIButton("BtnCloseCreditsX", cpCard.transform, "X", new Vector2(405f, 175f), new Vector2(48f, 48f), new Color(0.75f, 0.22f, 0.22f), () =>
            {
                creditsPopup.SetActive(false);
            });

            GameObject cpBox = CreateUIBox("CreditsListBox", cpCard.transform, new Color(0.02f, 0.09f, 0.18f, 0.95f));
            RectTransform cpbRT = cpBox.GetComponent<RectTransform>();
            cpbRT.sizeDelta = new Vector2(820f, 280f);
            cpbRT.anchoredPosition = new Vector2(0f, -25f);

            // Credit 1: SFX Voice Note Doctor Sawit
            Text cr1Title = CreateUIText("Credit1Title", cpBox.transform, "1. SFX Voice Note Doctor Sawit", 22, Color.white, FontStyle.Bold, new Vector2(-95f, 92f), new Vector2(590f, 32f));
            cr1Title.alignment = TextAnchor.MiddleLeft;
            Text cr1Url = CreateUIText("Credit1Url", cpBox.transform, "https://youtu.be/UOkkgJQ5LAk?si=bvcBM2YDvA2sRpyG", 16, new Color(0.65f, 0.88f, 1f), FontStyle.Normal, new Vector2(-95f, 64f), new Vector2(590f, 26f));
            cr1Url.alignment = TextAnchor.MiddleLeft;
            CreateUIButton("BtnOpenCredit1", cpBox.transform, "BUKA", new Vector2(320f, 78f), new Vector2(110f, 42f), new Color(0.18f, 0.52f, 0.78f), () =>
            {
                Application.OpenURL("https://youtu.be/UOkkgJQ5LAk?si=bvcBM2YDvA2sRpyG");
            });

            // Credit 2: Sound MC Text
            Text cr2Title = CreateUIText("Credit2Title", cpBox.transform, "2. Sound MC Text (Voice Tone)", 22, Color.white, FontStyle.Bold, new Vector2(-95f, 12f), new Vector2(590f, 32f));
            cr2Title.alignment = TextAnchor.MiddleLeft;
            Text cr2Url = CreateUIText("Credit2Url", cpBox.transform, "https://youtu.be/zKRndga-ooo?si=VGJSyUkRu3-OdIE-", 16, new Color(0.65f, 0.88f, 1f), FontStyle.Normal, new Vector2(-95f, -16f), new Vector2(590f, 26f));
            cr2Url.alignment = TextAnchor.MiddleLeft;
            CreateUIButton("BtnOpenCredit2", cpBox.transform, "BUKA", new Vector2(320f, -2f), new Vector2(110f, 42f), new Color(0.18f, 0.52f, 0.78f), () =>
            {
                Application.OpenURL("https://youtu.be/zKRndga-ooo?si=VGJSyUkRu3-OdIE-");
            });

            // Credit 3: BGM & SFX Pixabay
            Text cr3Title = CreateUIText("Credit3Title", cpBox.transform, "3. BGM & SFX (Musik & Efek Suara)", 22, Color.white, FontStyle.Bold, new Vector2(-95f, -68f), new Vector2(590f, 32f));
            cr3Title.alignment = TextAnchor.MiddleLeft;
            Text cr3Url = CreateUIText("Credit3Url", cpBox.transform, "https://pixabay.com/", 16, new Color(0.65f, 0.88f, 1f), FontStyle.Normal, new Vector2(-95f, -96f), new Vector2(590f, 26f));
            cr3Url.alignment = TextAnchor.MiddleLeft;
            CreateUIButton("BtnOpenCredit3", cpBox.transform, "BUKA", new Vector2(320f, -82f), new Vector2(110f, 42f), new Color(0.18f, 0.52f, 0.78f), () =>
            {
                Application.OpenURL("https://pixabay.com/");
            });

            creditsPopup.SetActive(false);

            // Tombol CREDIT di bawah slider Pengaturan
            Button creditBtn = CreateUIButton("BtnCredits", modal.transform, "CREDITS", new Vector2(0f, -290f), new Vector2(280f, 68f), new Color(0.90f, 0.65f, 0.12f), () =>
            {
                creditsPopup.SetActive(true);
                creditsPopup.transform.SetAsLastSibling();
            });
            Outline cbOl = creditBtn.gameObject.AddComponent<Outline>();
            cbOl.effectColor = Color.black;
            cbOl.effectDistance = new Vector2(2f, -2f);

            backBtn.onClick.AddListener(() =>
            {
                creditsPopup.SetActive(false);
            });

            modal.SetActive(false);
            return modal;
        }

        private void CreateSettingsSliderRow(Transform parent, string label, Vector2 pos, float minVal, float maxVal, float initialVal, bool magnetCenter, UnityEngine.Events.UnityAction<float> onChanged)
        {
            GameObject row = new GameObject($"Row_{label}", typeof(RectTransform));
            row.transform.SetParent(parent, false);
            RectTransform rRT = row.GetComponent<RectTransform>();
            rRT.anchoredPosition = pos;
            rRT.sizeDelta = new Vector2(1300f, 90f);

            GameObject iconObj = new GameObject("VolumeIcon", typeof(RectTransform));
            iconObj.transform.SetParent(row.transform, false);
            RectTransform iRT = iconObj.GetComponent<RectTransform>();
            iRT.anchoredPosition = new Vector2(-560f, 0f);
            iRT.sizeDelta = new Vector2(68f, 68f);
            Image iImg = iconObj.AddComponent<Image>();
            Sprite volSp = Resources.Load<Sprite>("FigmaUI/Logo Volume");
            if (volSp != null) { iImg.sprite = volSp; iImg.preserveAspect = true; iImg.color = Color.white; }

            Text lbl = CreateUIText("Label", row.transform, label, 38, Color.white, FontStyle.Bold, new Vector2(-310f, 0f), new Vector2(390f, 60f));
            lbl.alignment = TextAnchor.MiddleLeft;
            Outline lblOl = lbl.gameObject.AddComponent<Outline>();
            lblOl.effectColor = Color.black;
            lblOl.effectDistance = new Vector2(2f, -2f);

            GameObject sliderObj = new GameObject("Slider", typeof(RectTransform));
            sliderObj.transform.SetParent(row.transform, false);
            RectTransform sRT = sliderObj.GetComponent<RectTransform>();
            sRT.anchoredPosition = new Vector2(240f, 0f);
            sRT.sizeDelta = new Vector2(680f, 44f);

            GameObject bgObj = new GameObject("Background", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bgObj.transform.SetParent(sliderObj.transform, false);
            RectTransform bgRT = bgObj.GetComponent<RectTransform>();
            bgRT.anchorMin = new Vector2(0f, 0.5f);
            bgRT.anchorMax = new Vector2(1f, 0.5f);
            bgRT.sizeDelta = new Vector2(0f, 16f);
            bgObj.GetComponent<Image>().color = new Color(0.82f, 0.86f, 0.90f, 1f);

            GameObject fillArea = new GameObject("Fill Area", typeof(RectTransform));
            fillArea.transform.SetParent(sliderObj.transform, false);
            RectTransform faRT = fillArea.GetComponent<RectTransform>();
            faRT.anchorMin = new Vector2(0f, 0.5f);
            faRT.anchorMax = new Vector2(1f, 0.5f);
            faRT.sizeDelta = new Vector2(0f, 16f);

            GameObject fillObj = new GameObject("Fill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            fillObj.transform.SetParent(fillArea.transform, false);
            RectTransform fRT = fillObj.GetComponent<RectTransform>();
            fRT.sizeDelta = Vector2.zero;
            fillObj.GetComponent<Image>().color = new Color(0.96f, 0.68f, 0.08f, 1f);

            GameObject handleArea = new GameObject("Handle Slide Area", typeof(RectTransform));
            handleArea.transform.SetParent(sliderObj.transform, false);
            RectTransform haRT = handleArea.GetComponent<RectTransform>();
            haRT.anchorMin = Vector2.zero;
            haRT.anchorMax = Vector2.one;
            haRT.sizeDelta = Vector2.zero;

            GameObject handleObj = new GameObject("Handle", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            handleObj.transform.SetParent(handleArea.transform, false);
            RectTransform hndRT = handleObj.GetComponent<RectTransform>();
            hndRT.sizeDelta = new Vector2(44f, 44f);
            Image hndImg = handleObj.GetComponent<Image>();
            Sprite dotSp = Resources.Load<Sprite>("FigmaUI/buletan");
            if (dotSp != null)
            {
                hndImg.sprite = dotSp;
                hndImg.preserveAspect = true;
                hndImg.color = Color.white;
            }
            else
            {
                hndImg.color = Color.white;
                Outline hndOl = handleObj.AddComponent<Outline>();
                hndOl.effectColor = new Color(0.10f, 0.16f, 0.30f, 1f);
                hndOl.effectDistance = new Vector2(2f, -2f);
            }

            Slider slider = sliderObj.AddComponent<Slider>();
            slider.fillRect = fRT;
            slider.handleRect = hndRT;
            slider.targetGraphic = hndImg;
            slider.minValue = minVal;
            slider.maxValue = maxVal;
            slider.value = initialVal;

            slider.onValueChanged.AddListener(v =>
            {
                if (magnetCenter && Mathf.Abs(v - 1f) < 0.08f && v != 1f)
                {
                    slider.SetValueWithoutNotify(1f);
                    v = 1f;
                }
                onChanged?.Invoke(v);
            });
        }

                public void PlayConceptFinaleSequence()
        {
            StartCoroutine(ConceptFinaleRoutine());
        }

        private System.Collections.IEnumerator ConceptFinaleRoutine()
        {
            // 1. Fade out 2 detik ke hitam
            GameObject fadeOverlay = CreateFullScreenPanel("FinaleFadeOverlay", mainCanvas.transform, Color.black);
            fadeOverlay.transform.SetAsLastSibling();
            Image fadeImg = fadeOverlay.GetComponent<Image>();
            fadeImg.color = new Color(0f, 0f, 0f, 0f);
            float t = 0f;
            while (t < 2f)
            {
                t += Time.deltaTime;
                fadeImg.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 2f));
                yield return null;
            }

            // 2. Container Panel 1..6
            GameObject slideRoot = CreateFullScreenPanel("ConceptFinaleSlides", mainCanvas.transform, Color.black);
            slideRoot.transform.SetSiblingIndex(fadeOverlay.transform.GetSiblingIndex());

            GameObject currentImgObj = new GameObject("PanelCurrent", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            currentImgObj.transform.SetParent(slideRoot.transform, false);
            RectTransform curRT = currentImgObj.GetComponent<RectTransform>();
            curRT.anchorMin = Vector2.zero; curRT.anchorMax = Vector2.one;
            curRT.offsetMin = Vector2.zero; curRT.offsetMax = Vector2.zero;
            Image curImg = currentImgObj.GetComponent<Image>();
            curImg.sprite = Resources.Load<Sprite>("FigmaUI/Ending/Panel 1");
            curImg.preserveAspect = false;

            // Fade in ke Panel 1
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime;
                fadeImg.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(t / 1f));
                yield return null;
            }
            yield return new WaitForSeconds(2.2f);

            // Slide Panel 2..6 dari kanan ke kiri
            for (int p = 2; p <= 6; p++)
            {
                GameObject nextObj = new GameObject($"Panel_{p}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                nextObj.transform.SetParent(slideRoot.transform, false);
                RectTransform nRT = nextObj.GetComponent<RectTransform>();
                nRT.anchorMin = Vector2.zero; nRT.anchorMax = Vector2.one;
                nRT.offsetMin = Vector2.zero; nRT.offsetMax = Vector2.zero;
                nRT.anchoredPosition = new Vector2(1920f, 0f);
                Image nImg = nextObj.GetComponent<Image>();
                nImg.sprite = Resources.Load<Sprite>($"FigmaUI/Ending/Panel {p}");
                nImg.preserveAspect = false;

                float st = 0f;
                while (st < 0.65f)
                {
                    st += Time.deltaTime;
                    float ease = Mathf.SmoothStep(0f, 1f, st / 0.65f);
                    nRT.anchoredPosition = new Vector2(Mathf.Lerp(1920f, 0f, ease), 0f);
                    yield return null;
                }
                nRT.anchoredPosition = Vector2.zero;
                yield return new WaitForSeconds(2.2f);
            }

            // Fade out ke Frame Tuntas Finale
            t = 0f;
            while (t < 1.2f)
            {
                t += Time.deltaTime;
                fadeImg.color = new Color(0f, 0f, 0f, Mathf.Clamp01(t / 1.2f));
                yield return null;
            }

            Destroy(slideRoot);

            // 3. Tampilkan Frame Tuntas Finale
            GameObject finaleModal = CreateFullScreenPanel("FinaleTuntasModal", mainCanvas.transform, new Color(0.02f, 0.16f, 0.30f, 1f));
            finaleModal.transform.SetSiblingIndex(fadeOverlay.transform.GetSiblingIndex());
            Image fBg = finaleModal.GetComponent<Image>();
            Sprite lvlBg = Resources.Load<Sprite>("FigmaUI/Background Level");
            if (lvlBg != null) { fBg.sprite = lvlBg; fBg.color = Color.white; }

            GameObject bannerObj = new GameObject("BannerFinale", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            bannerObj.transform.SetParent(finaleModal.transform, false);
            RectTransform bRT = bannerObj.GetComponent<RectTransform>();
            bRT.anchoredPosition = new Vector2(0f, 190f);
            bRT.sizeDelta = new Vector2(950f, 150f);
            Image bImg = bannerObj.GetComponent<Image>();
            Sprite bSp = Resources.Load<Sprite>("FigmaUI/placeholder-misi-tuntas");
            if (bSp != null) { bImg.sprite = bSp; bImg.preserveAspect = true; }
            Text bTxt = CreateUIText("BannerTitle", bannerObj.transform, "MISI TUNTAS!", 64, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(880f, 120f));
            bTxt.gameObject.AddComponent<Outline>().effectColor = Color.black;

            Text congratsTxt = CreateUIText("CongratsText", finaleModal.transform, "Selamat kamu telah mengalahkan Dr. Sawit Man dan Menyelamatkan Hutan!", 40, Color.white, FontStyle.Bold, new Vector2(0f, 20f), new Vector2(1400f, 120f));
            congratsTxt.gameObject.AddComponent<Outline>().effectColor = Color.black;

            Text teaserTxt = CreateUIText("TeaserText", finaleModal.transform, "", 32, new Color(1f, 0.82f, 0.25f, 1f), FontStyle.Bold, new Vector2(0f, -120f), new Vector2(1200f, 70f));
            teaserTxt.gameObject.AddComponent<Outline>().effectColor = Color.black;

            GameObject saveBtnObj = new GameObject("BtnSimpanFinale", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            saveBtnObj.transform.SetParent(finaleModal.transform, false);
            RectTransform sRT = saveBtnObj.GetComponent<RectTransform>();
            sRT.anchorMin = new Vector2(1f, 0f); sRT.anchorMax = new Vector2(1f, 0f); sRT.pivot = new Vector2(1f, 0f);
            sRT.anchoredPosition = new Vector2(-55f, 45f);
            sRT.sizeDelta = new Vector2(280f, 125f);
            Image sImg = saveBtnObj.GetComponent<Image>();
            Sprite sSp = Resources.Load<Sprite>("FigmaUI/btnSimpan");
            if (sSp != null) { sImg.sprite = sSp; sImg.preserveAspect = true; }
            Button saveBtn = saveBtnObj.AddComponent<Button>();
            saveBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                Destroy(finaleModal);
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowLobbyRestorasi();
            });

            // Fade in Finale Tuntas
            t = 0f;
            while (t < 1f)
            {
                t += Time.deltaTime;
                fadeImg.color = new Color(0f, 0f, 0f, 1f - Mathf.Clamp01(t / 1f));
                yield return null;
            }
            Destroy(fadeOverlay);

            // Tunggu 5 detik, lalu typing "Lihat saja. Aku akan Kembali Nanti"
            yield return new WaitForSeconds(5f);
            string teaserMsg = "Lihat saja. Aku akan Kembali Nanti";
            for (int i = 0; i <= teaserMsg.Length; i++)
            {
                teaserTxt.text = teaserMsg.Substring(0, i);
                yield return new WaitForSeconds(0.055f);
            }
        }

        public void ShowMisiTuntasModal(string animalKey)
        {
            if (misiTuntasModal == null) return;
            if (misiTuntasAnimalImg != null)
            {
                string path = animalKey == "gajah_asia" ? "FigmaUI/Tombol Gajah Asia" : "FigmaUI/Tombol Orangutan";
                Sprite sp = Resources.Load<Sprite>(path);
                if (sp != null) misiTuntasAnimalImg.sprite = sp;
            }
            misiTuntasModal.transform.SetAsLastSibling();
            misiTuntasModal.SetActive(true);
        }

        private GameObject BuildLobbyPanel(Transform parent)
        {
            // Figma Lobby: Interactive Ecosystem Map (Map Awal / Map Setelah Lvl 1 / Map Setelah Lvl 2)
            GameObject panel = CreateFullScreenPanel("LobbyRestorasiPanel", parent, Color.black);
            lobbyBgImage = panel.GetComponent<Image>();
            Sprite mapBg = Resources.Load<Sprite>("FigmaUI/Map Awal");
            if (mapBg != null)
            {
                lobbyBgImage.sprite = mapBg;
                lobbyBgImage.color = Color.white;
            }

            // Top Left: Back to Title
            GameObject backObj = new GameObject("BtnBackTitle", typeof(RectTransform));
            backObj.transform.SetParent(panel.transform, false);
            RectTransform backRT = backObj.GetComponent<RectTransform>();
            backRT.anchorMin = new Vector2(0f, 1f);
            backRT.anchorMax = new Vector2(0f, 1f);
            backRT.pivot = new Vector2(0f, 1f);
            backRT.anchoredPosition = new Vector2(40f, -30f);
            backRT.sizeDelta = new Vector2(120f, 68f);

            Image backImg = backObj.AddComponent<Image>();
            Sprite backSprite = Resources.Load<Sprite>("FigmaUI/Tombol Back");
            if (backSprite != null)
            {
                backImg.sprite = backSprite;
                backImg.preserveAspect = true;
                backImg.color = Color.white;
            }
            Button backBtn = backObj.AddComponent<Button>();
            backBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowTitleScreen();
            });

            // Dark-blue Bottom Bar (Concept/Level 1.png)
            GameObject bottomBar = CreateUIBox("LobbyBottomBar", panel.transform, new Color(0.02f, 0.16f, 0.30f, 1f));
            RectTransform bbRT = bottomBar.GetComponent<RectTransform>();
            bbRT.anchorMin = new Vector2(0f, 0f);
            bbRT.anchorMax = new Vector2(1f, 0f);
            bbRT.pivot = new Vector2(0.5f, 0f);
            bbRT.anchoredPosition = Vector2.zero;
            bbRT.sizeDelta = new Vector2(0f, 108f);

            // Bottom Right: Settings Button (left of MULAI, matching Concept/Level 1.png)
            GameObject setObj = new GameObject("BtnSettings", typeof(RectTransform));
            setObj.transform.SetParent(panel.transform, false);
            RectTransform setRT = setObj.GetComponent<RectTransform>();
            setRT.anchorMin = new Vector2(1f, 0f);
            setRT.anchorMax = new Vector2(1f, 0f);
            setRT.pivot = new Vector2(1f, 0f);
            setRT.anchoredPosition = new Vector2(-330f, 16f);
            setRT.sizeDelta = new Vector2(105f, 105f);

            Image setImg = setObj.AddComponent<Image>();
            Sprite setSprite = Resources.Load<Sprite>("FigmaUI/Tombol Settings");
            if (setSprite != null)
            {
                setImg.sprite = setSprite;
                setImg.preserveAspect = true;
                setImg.color = Color.white;
            }
            Button setBtn = setObj.AddComponent<Button>();
            setBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                OpenSettingsModal();
            });

            // Interactive Animal Buttons Container placed on the 3 Map Zones
            GameObject animalBtnContainer = new GameObject("AnimalButtonsContainer", typeof(RectTransform));
            animalBtnContainer.transform.SetParent(panel.transform, false);
            RectTransform abcRT = animalBtnContainer.GetComponent<RectTransform>();
            abcRT.anchorMin = new Vector2(0.5f, 0.5f);
            abcRT.anchorMax = new Vector2(0.5f, 0.5f);
            abcRT.pivot = new Vector2(0.5f, 0.5f);
            abcRT.anchoredPosition = new Vector2(0f, 25f);
            abcRT.sizeDelta = new Vector2(1800f, 300f);

            // 1. Tombol Harimau Sumatera (Left Zone)
            GameObject harimauObj = new GameObject("BtnHarimau", typeof(RectTransform));
            harimauObj.transform.SetParent(animalBtnContainer.transform, false);
            RectTransform hRT = harimauObj.GetComponent<RectTransform>();
            hRT.anchoredPosition = new Vector2(-695f, 0f);
            hRT.sizeDelta = new Vector2(226f, 226f);
            harimauBtnImage = harimauObj.AddComponent<Image>();
            harimauBtnImage.sprite = Resources.Load<Sprite>("FigmaUI/Tombol Harimau");
            harimauBtnImage.preserveAspect = true;
            harimauBtn = harimauObj.AddComponent<Button>();
            harimauBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                OpenDossierModal(1, "harimau", false);
            });

            // 2. Tombol Orangutan (Center Zone)
            GameObject orangutanObj = new GameObject("BtnOrangutan", typeof(RectTransform));
            orangutanObj.transform.SetParent(animalBtnContainer.transform, false);
            RectTransform oRT = orangutanObj.GetComponent<RectTransform>();
            oRT.anchoredPosition = new Vector2(0f, 0f);
            oRT.sizeDelta = new Vector2(226f, 226f);
            orangutanBtnImage = orangutanObj.AddComponent<Image>();
            orangutanBtnImage.sprite = Resources.Load<Sprite>("FigmaUI/(LOCKED) Orangutan");
            orangutanBtnImage.preserveAspect = true;
            orangutanBtn = orangutanObj.AddComponent<Button>();
            orangutanBtn.onClick.AddListener(() =>
            {
                bool isUnlocked = CareSaveManager.Instance != null &&
                    (CareSaveManager.Instance.IsAnimalUnlocked("orangutan") || CareSaveManager.Instance.IsLevelCompleted(1));
                if (isUnlocked)
                {
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                    OpenDossierModal(1, "orangutan", false);
                }
                else
                {
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayWrongClickSFX();
                    Debug.Log("[C.A.R.E.] Orangutan belum diselamatkan! Selesaikan Stage 1.");
                }
            });

            // 3. Tombol Gajah Asia (Right Zone)
            GameObject gajahObj = new GameObject("BtnGajahAsia", typeof(RectTransform));
            gajahObj.transform.SetParent(animalBtnContainer.transform, false);
            RectTransform gRT = gajahObj.GetComponent<RectTransform>();
            gRT.anchoredPosition = new Vector2(695f, 0f);
            gRT.sizeDelta = new Vector2(226f, 226f);
            gajahBtnImage = gajahObj.AddComponent<Image>();
            gajahBtnImage.sprite = Resources.Load<Sprite>("FigmaUI/(LOCKED) Gajah Asia");
            gajahBtnImage.preserveAspect = true;
            gajahBtn = gajahObj.AddComponent<Button>();
            gajahBtn.onClick.AddListener(() =>
            {
                bool isUnlocked = CareSaveManager.Instance != null &&
                    (CareSaveManager.Instance.IsAnimalUnlocked("gajah_asia") || CareSaveManager.Instance.IsLevelCompleted(2));
                if (isUnlocked)
                {
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                    OpenDossierModal(2, "gajah_asia", false);
                }
                else
                {
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayWrongClickSFX();
                    Debug.Log("[C.A.R.E.] Gajah Asia belum diselamatkan! Selesaikan Stage 2.");
                }
            });

            // Bottom Right: MULAI Button (Tombol Mulai.png, matching Concept/Level 1.png)
            GameObject mulaiObj = new GameObject("BtnMulaiLobby", typeof(RectTransform));
            mulaiObj.transform.SetParent(panel.transform, false);
            RectTransform mRT = mulaiObj.GetComponent<RectTransform>();
            mRT.anchorMin = new Vector2(1f, 0f);
            mRT.anchorMax = new Vector2(1f, 0f);
            mRT.pivot = new Vector2(1f, 0f);
            mRT.anchoredPosition = new Vector2(-40f, 14f);
            mRT.sizeDelta = new Vector2(270f, 118f);

            Image mImg = mulaiObj.AddComponent<Image>();
            Sprite mSprite = Resources.Load<Sprite>("FigmaUI/Tombol Mulai");
            if (mSprite != null)
            {
                mImg.sprite = mSprite;
                mImg.preserveAspect = true;
                mImg.color = Color.white;
            }
            lobbyStartBtn = mulaiObj.AddComponent<Button>();
            lobbyStartBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.OpenStageMap();
            });

            panel.SetActive(false);
            return panel;
        }


        private void BuildAnimalCard(Transform container, float posX, string animalKey, string animalName, string stageTag, out Image cardImg, out Text statusTxt)
        {
            cardImg = null;
            statusTxt = null;
        }

        public void UpdateLobbyUI()
        {
            if (lobbyBgImage != null)
            {
                bool l1Done = CareSaveManager.Instance != null &&
                    (CareSaveManager.Instance.IsAnimalUnlocked("orangutan") || CareSaveManager.Instance.IsLevelCompleted(1));
                bool l2Done = CareSaveManager.Instance != null &&
                    (CareSaveManager.Instance.IsAnimalUnlocked("gajah_asia") || CareSaveManager.Instance.IsLevelCompleted(2));

                Sprite activeMap = null;
                if (l2Done) activeMap = Resources.Load<Sprite>("FigmaUI/Map Setelah Lvl 2");
                else if (l1Done) activeMap = Resources.Load<Sprite>("FigmaUI/Map Setelah Lvl 1");
                else activeMap = Resources.Load<Sprite>("FigmaUI/Map Awal");

                if (activeMap != null) lobbyBgImage.sprite = activeMap;
            }

            // Update Orangutan Button
            if (orangutanBtnImage != null)
            {
                bool orangutanUnlocked = CareSaveManager.Instance != null &&
                    CareSaveManager.Instance.IsAnimalUnlocked("orangutan");
                Sprite oSprite = Resources.Load<Sprite>(orangutanUnlocked ? "FigmaUI/Tombol Orangutan" : "FigmaUI/(LOCKED) Orangutan");
                if (oSprite != null) orangutanBtnImage.sprite = oSprite;
            }

            // Update Gajah Asia Button
            if (gajahBtnImage != null)
            {
                bool gajahUnlocked = CareSaveManager.Instance != null &&
                    CareSaveManager.Instance.IsAnimalUnlocked("gajah_asia");
                Sprite gSprite = Resources.Load<Sprite>(gajahUnlocked ? "FigmaUI/Tombol Gajah Asia" : "FigmaUI/(LOCKED) Gajah Asia");
                if (gSprite != null) gajahBtnImage.sprite = gSprite;
            }
        }

        private GameObject BuildStageMapPanel(Transform parent)
        {
            // Figma "Pilih Levelmu!" (Frame 1000007219): Background Level.png
            GameObject panel = CreateFullScreenPanel("StageMapPanel", parent, Color.black);
            Image bgImg = panel.GetComponent<Image>();
            Sprite lvlBg = Resources.Load<Sprite>("FigmaUI/Background Level");
            if (lvlBg != null)
            {
                bgImg.sprite = lvlBg;
                bgImg.color = Color.white;
            }

            // Back button top-left (Tombol Back.png)
            GameObject backObj = new GameObject("BtnBackLobby", typeof(RectTransform));
            backObj.transform.SetParent(panel.transform, false);
            RectTransform backRT = backObj.GetComponent<RectTransform>();
            backRT.anchorMin = new Vector2(0f, 1f);
            backRT.anchorMax = new Vector2(0f, 1f);
            backRT.pivot = new Vector2(0f, 1f);
            backRT.anchoredPosition = new Vector2(40f, -30f);
            backRT.sizeDelta = new Vector2(120f, 68f);

            Image backImg = backObj.AddComponent<Image>();
            Sprite bSprite = Resources.Load<Sprite>("FigmaUI/Tombol Back");
            if (bSprite != null)
            {
                backImg.sprite = bSprite;
                backImg.preserveAspect = true;
                backImg.color = Color.white;
            }
            stageMapBackBtn = backObj.AddComponent<Button>();
            stageMapBackBtn.onClick.AddListener(() =>
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowLobbyRestorasi();
            });

            // Title: "Pilih Levelmu!"
            GameObject titleObj = new GameObject("PilihLevelmuTitle", typeof(RectTransform));
            titleObj.transform.SetParent(panel.transform, false);
            RectTransform titleRT = titleObj.GetComponent<RectTransform>();
            titleRT.anchorMin = new Vector2(0.5f, 1f);
            titleRT.anchorMax = new Vector2(0.5f, 1f);
            titleRT.pivot = new Vector2(0.5f, 1f);
            titleRT.anchoredPosition = new Vector2(0, -40);
            titleRT.sizeDelta = new Vector2(900, 85);

            Text titleText = titleObj.AddComponent<Text>();
            titleText.text = "Pilih Levelmu!";
            titleText.font = gameFont ?? Match3CombatManager.GetGameFont();
            titleText.fontSize = 62;
            titleText.fontStyle = FontStyle.Bold;
            titleText.alignment = TextAnchor.MiddleCenter;
            titleText.color = Color.white;
            titleText.raycastTarget = false;

            Shadow shadow = titleObj.AddComponent<Shadow>();
            shadow.effectColor = new Color(0f, 0.12f, 0.28f, 0.95f);
            shadow.effectDistance = new Vector2(3f, -4f);

            // Cards Container
            GameObject cardsContainer = new GameObject("CardsContainer", typeof(RectTransform));
            cardsContainer.transform.SetParent(panel.transform, false);
            RectTransform ccRT = cardsContainer.GetComponent<RectTransform>();
            ccRT.anchorMin = new Vector2(0.5f, 0.5f);
            ccRT.anchorMax = new Vector2(0.5f, 0.5f);
            ccRT.pivot = new Vector2(0.5f, 0.5f);
            ccRT.anchoredPosition = new Vector2(0, -35);
            ccRT.sizeDelta = new Vector2(1650, 720);

            // 3 Level Cards from Figma exports (Level 1.png, (LOCKED) Level 2.png, (LOCKED) Level 3.png)
            // Card 1: Level 1 - "Selamatkan Orangutan!" (Unlocked by default)
            level1CardObj = new GameObject("LevelCard_1", typeof(RectTransform));
            level1CardObj.transform.SetParent(cardsContainer.transform, false);
            RectTransform c1RT = level1CardObj.GetComponent<RectTransform>();
            c1RT.anchoredPosition = new Vector2(-530f, 0f);
            c1RT.sizeDelta = new Vector2(470f, 644f);
            level1CardImg = level1CardObj.AddComponent<Image>();
            level1CardImg.sprite = Resources.Load<Sprite>("FigmaUI/Level 1");
            level1CardImg.preserveAspect = true;
            level1CardBtn = level1CardObj.AddComponent<Button>();
            level1CardBtn.onClick.AddListener(() => OnLevelCardClicked(1, "orangutan"));

            // Card 2: Level 2 - "Selamatkan Gajah Asia!" (Locked until Level 1 completed)
            level2CardObj = new GameObject("LevelCard_2", typeof(RectTransform));
            level2CardObj.transform.SetParent(cardsContainer.transform, false);
            RectTransform c2RT = level2CardObj.GetComponent<RectTransform>();
            c2RT.anchoredPosition = new Vector2(0f, 0f);
            c2RT.sizeDelta = new Vector2(470f, 644f);
            level2CardImg = level2CardObj.AddComponent<Image>();
            level2CardImg.sprite = Resources.Load<Sprite>("FigmaUI/(LOCKED) Level 2");
            level2CardImg.preserveAspect = true;
            level2CardBtn = level2CardObj.AddComponent<Button>();
            level2CardBtn.onClick.AddListener(() => OnLevelCardClicked(2, "gajah_asia"));

            // Card 3: Level 3 - "Kalahkan Dr. Sawit Man!" (Locked until Level 2 completed)
            level3CardObj = new GameObject("LevelCard_3", typeof(RectTransform));
            level3CardObj.transform.SetParent(cardsContainer.transform, false);
            RectTransform c3RT = level3CardObj.GetComponent<RectTransform>();
            c3RT.anchoredPosition = new Vector2(530f, 0f);
            c3RT.sizeDelta = new Vector2(470f, 644f);
            level3CardImg = level3CardObj.AddComponent<Image>();
            level3CardImg.sprite = Resources.Load<Sprite>("FigmaUI/(LOCKED) Level 3");
            level3CardImg.preserveAspect = true;
            level3CardBtn = level3CardObj.AddComponent<Button>();
            level3CardBtn.onClick.AddListener(() => OnLevelCardClicked(3, "doctor_sawit_man"));

            UpdateStageMapUI();

            panel.SetActive(false);
            return panel;
        }


        private GameObject BuildFigmaLevelCard(
            Transform container,
            float posX,
            int levelNum,
            string badgeText,
            string titleText,
            string spritePath,
            Color cardFillColor,
            Color badgeBgColor,
            Color borderColor,
            out GameObject lockOverlay,
            out Button startButton,
            out Text startBtnText)
        {
            lockOverlay = null;
            startButton = null;
            startBtnText = null;
            return null;
        }

        private void OnLevelCardClicked(int levelNum, string animalKey)
        {
            bool isUnlocked = true;
            if (CareSaveManager.Instance != null)
            {
                isUnlocked = CareSaveManager.Instance.IsStageUnlocked(levelNum);
            }
            else
            {
                isUnlocked = (levelNum == 1);
            }

            if (!isUnlocked)
            {
                if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayWrongClickSFX();
                Debug.Log($"[C.A.R.E.] Level {levelNum} masih terkunci! Selesaikan level sebelumnya.");
                return;
            }

            if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.StartStage(levelNum);
            }
        }

        public void UpdateStageMapUI()
        {
            bool l2Unlocked = CareSaveManager.Instance != null && CareSaveManager.Instance.IsStageUnlocked(2);
            bool l3Unlocked = CareSaveManager.Instance != null && CareSaveManager.Instance.IsStageUnlocked(3);

            if (level2CardImg != null)
            {
                Sprite s2 = Resources.Load<Sprite>(l2Unlocked ? "FigmaUI/Level 2" : "FigmaUI/(LOCKED) Level 2");
                if (s2 != null) level2CardImg.sprite = s2;
                level2CardImg.color = l2Unlocked ? Color.white : new Color(0.65f, 0.65f, 0.65f, 1f);
            }

            if (level3CardImg != null)
            {
                Sprite s3 = Resources.Load<Sprite>(l3Unlocked ? "FigmaUI/Level 3" : "FigmaUI/(LOCKED) Level 3");
                if (s3 != null) level3CardImg.sprite = s3;
                level3CardImg.color = l3Unlocked ? Color.white : new Color(0.65f, 0.65f, 0.65f, 1f);
            }
        }

        #region Animal Dossier Modal (Figma Frame 1000007224 & 1000007225)

        private GameObject BuildDossierModal(Transform parent)
        {
            // Fullscreen Dark Backdrop
            GameObject modal = CreateFullScreenPanel("DossierModal", parent, new Color(0f, 0f, 0f, 0.75f));

            // Main Card Window using Figma "Box Info.png" (Frame 1000007224 / 1000007225)
            GameObject cardObj = new GameObject("ModalCard", typeof(RectTransform));
            cardObj.transform.SetParent(modal.transform, false);
            RectTransform cardRT = cardObj.GetComponent<RectTransform>();
            cardRT.sizeDelta = new Vector2(1400f, 795f);
            cardRT.anchoredPosition = new Vector2(0f, 15f);

            Image cardImg = cardObj.AddComponent<Image>();
            Sprite boxSprite = Resources.Load<Sprite>("FigmaUI/Box Info");
            if (boxSprite != null)
            {
                cardImg.sprite = boxSprite;
                cardImg.preserveAspect = true;
                cardImg.color = Color.white;
            }
            else
            {
                cardImg.color = new Color(0.04f, 0.22f, 0.45f, 0.98f);
            }

            // Close button (Tombol X.png) at top-right corner of Box Info
            GameObject closeObj = new GameObject("BtnCloseDossier", typeof(RectTransform));
            closeObj.transform.SetParent(cardObj.transform, false);
            RectTransform closeRT = closeObj.GetComponent<RectTransform>();
            closeRT.anchorMin = new Vector2(1f, 1f);
            closeRT.anchorMax = new Vector2(1f, 1f);
            closeRT.pivot = new Vector2(1f, 1f);
            closeRT.anchoredPosition = new Vector2(-30f, -25f);
            closeRT.sizeDelta = new Vector2(48f, 48f);

            Image closeImg = closeObj.AddComponent<Image>();
            Sprite xSprite = Resources.Load<Sprite>("FigmaUI/Tombol X");
            if (xSprite != null)
            {
                closeImg.sprite = xSprite;
                closeImg.preserveAspect = true;
                closeImg.color = Color.white;
            }
            Button closeBtn = closeObj.AddComponent<Button>();
            closeBtn.onClick.AddListener(() => CloseDossierModal());

            // Header Title: Clean bold white text
            dossierCommonNameText = CreateUIText("CommonName", cardObj.transform, "Orangutan", 48, Color.white, FontStyle.Bold, new Vector2(0f, 310f), new Vector2(800f, 65f));
            dossierCommonNameText.alignment = TextAnchor.MiddleCenter;

            // Left Side: Animal Artwork (Large transparent illustration)
            GameObject previewObj = new GameObject("AnimalPreviewImage", typeof(RectTransform));
            previewObj.transform.SetParent(cardObj.transform, false);
            RectTransform prRT = previewObj.GetComponent<RectTransform>();
            prRT.sizeDelta = new Vector2(480f, 480f);
            prRT.anchoredPosition = new Vector2(-365f, -20f);
            dossierPreviewImage = previewObj.AddComponent<Image>();
            dossierPreviewImage.preserveAspect = true;

            // Right Side Content Container
            GameObject rightContainer = new GameObject("RightContentContainer", typeof(RectTransform));
            rightContainer.transform.SetParent(cardObj.transform, false);
            RectTransform rcRT = rightContainer.GetComponent<RectTransform>();
            rcRT.sizeDelta = new Vector2(720f, 470f);
            rcRT.anchoredPosition = new Vector2(245f, -5f);

            // TAB 0: Description / Narasi View (Figma Frame 1000007224)
            dossierDescViewObj = new GameObject("Tab0_DescView", typeof(RectTransform));
            dossierDescViewObj.transform.SetParent(rightContainer.transform, false);
            RectTransform dvRT = dossierDescViewObj.GetComponent<RectTransform>();
            dvRT.sizeDelta = new Vector2(720f, 470f);
            dvRT.anchoredPosition = Vector2.zero;

            dossierDescText = CreateUIText("DescBody", dossierDescViewObj.transform, "", 24, Color.white, FontStyle.Normal, new Vector2(0f, 10f), new Vector2(700f, 440f));
            dossierDescText.alignment = TextAnchor.UpperLeft;
            dossierDescText.lineSpacing = 1.25f;
            dossierDescText.horizontalOverflow = HorizontalWrapMode.Wrap;
            dossierDescText.verticalOverflow = VerticalWrapMode.Overflow;

            // TAB 1: Taxonomy / Habitat Grid View (Figma Frame 1000007225)
            dossierTaxoViewObj = new GameObject("Tab1_TaxoView", typeof(RectTransform));
            dossierTaxoViewObj.transform.SetParent(rightContainer.transform, false);
            RectTransform tvRT = dossierTaxoViewObj.GetComponent<RectTransform>();
            tvRT.sizeDelta = new Vector2(720f, 470f);
            tvRT.anchoredPosition = Vector2.zero;

            // Row 1 Left: Taksonomi (Taksonomi.png paw icon)
            BuildDossierInfoBlock(dossierTaxoViewObj.transform, "TaksonomiBlock",
                "FigmaUI/Taksonomi", "Taksonomi",
                new Vector2(-175f, 115f), new Vector2(340f, 195f),
                out dossierTaxoDetailsText);

            // Row 1 Right: Makanan (Makanan.png food icon)
            BuildDossierInfoBlock(dossierTaxoViewObj.transform, "MakananBlock",
                "FigmaUI/Makanan", "Makanan",
                new Vector2(175f, 115f), new Vector2(340f, 195f),
                out dossierMakananDetailsText);

            // Row 2: Habitat (Habitat.png tree icon)
            BuildDossierInfoBlock(dossierTaxoViewObj.transform, "HabitatBlock",
                "FigmaUI/Habitat", "Habitat",
                new Vector2(0f, -95f), new Vector2(690f, 180f),
                out dossierHabitatDetailsText);

            // Bottom-Right Toggle Icons inside Box Info (Info.png and Grid.png)
            GameObject togglesObj = new GameObject("DossierToggles", typeof(RectTransform));
            togglesObj.transform.SetParent(cardObj.transform, false);
            RectTransform tgRT = togglesObj.GetComponent<RectTransform>();
            tgRT.anchoredPosition = new Vector2(245f, -300f);
            tgRT.sizeDelta = new Vector2(140f, 52f);

            // Button 1: Info / Document Toggle
            GameObject btnInfoObj = new GameObject("BtnTabInfo", typeof(RectTransform));
            btnInfoObj.transform.SetParent(togglesObj.transform, false);
            RectTransform biRT = btnInfoObj.GetComponent<RectTransform>();
            biRT.anchoredPosition = new Vector2(-22f, 0f);
            biRT.sizeDelta = new Vector2(36f, 32f);
            dossierTabInfoImg = btnInfoObj.AddComponent<Image>();
            Sprite infoSp = Resources.Load<Sprite>("FigmaUI/Info");
            if (infoSp != null) { dossierTabInfoImg.sprite = infoSp; dossierTabInfoImg.preserveAspect = true; }
            Button bInfo = btnInfoObj.AddComponent<Button>();
            bInfo.onClick.AddListener(() => SetDossierTab(0));

            // Button 2: Grid / Taxonomy Toggle
            GameObject btnGridObj = new GameObject("BtnTabGrid", typeof(RectTransform));
            btnGridObj.transform.SetParent(togglesObj.transform, false);
            RectTransform bgRT = btnGridObj.GetComponent<RectTransform>();
            bgRT.anchoredPosition = new Vector2(22f, 0f);
            bgRT.sizeDelta = new Vector2(32f, 33f);
            dossierTabGridImg = btnGridObj.AddComponent<Image>();
            Sprite gridSp = Resources.Load<Sprite>("FigmaUI/Grid");
            if (gridSp != null) { dossierTabGridImg.sprite = gridSp; dossierTabGridImg.preserveAspect = true; }
            Button bGrid = btnGridObj.AddComponent<Button>();
            bGrid.onClick.AddListener(() => SetDossierTab(1));

            // Bottom Right Start Mission Button (Tombol Mulai.png)
            GameObject startObj = new GameObject("BtnStartMission", typeof(RectTransform));
            startObj.transform.SetParent(cardObj.transform, false);
            RectTransform stRT = startObj.GetComponent<RectTransform>();
            stRT.anchoredPosition = new Vector2(430f, -315f);
            stRT.sizeDelta = new Vector2(210f, 102f);
            Image stImg = startObj.AddComponent<Image>();
            Sprite stSprite = Resources.Load<Sprite>("FigmaUI/Tombol Mulai");
            if (stSprite != null)
            {
                stImg.sprite = stSprite;
                stImg.preserveAspect = true;
                stImg.color = Color.white;
            }
            dossierStartBtn = startObj.AddComponent<Button>();
            dossierStartBtn.onClick.AddListener(OnDossierStartClicked);

            modal.SetActive(false);
            return modal;
        }

        private void BuildDossierInfoBlock(Transform parent, string name, string iconPath, string title, Vector2 pos, Vector2 size, out Text detailsText)
        {
            GameObject blockObj = new GameObject(name, typeof(RectTransform));
            blockObj.transform.SetParent(parent, false);
            RectTransform bRT = blockObj.GetComponent<RectTransform>();
            bRT.anchoredPosition = pos;
            bRT.sizeDelta = size;

            // Subtle dark-blue card backing (Unlocked-button2-Animal-Harimau.png)
            Image cardBg = blockObj.AddComponent<Image>();
            cardBg.color = new Color(0.02f, 0.14f, 0.34f, 0.65f);
            cardBg.raycastTarget = false;

            // Icon top-left
            GameObject iconObj = new GameObject("Icon", typeof(RectTransform));
            iconObj.transform.SetParent(blockObj.transform, false);
            RectTransform icRT = iconObj.GetComponent<RectTransform>();
            icRT.anchorMin = new Vector2(0f, 1f);
            icRT.anchorMax = new Vector2(0f, 1f);
            icRT.pivot = new Vector2(0f, 1f);
            icRT.anchoredPosition = new Vector2(0f, 0f);
            icRT.sizeDelta = new Vector2(34f, 34f);

            Image icImg = iconObj.AddComponent<Image>();
            Sprite sp = Resources.Load<Sprite>(iconPath);
            if (sp != null)
            {
                icImg.sprite = sp;
                icImg.preserveAspect = true;
                icImg.color = Color.white;
            }

            // Title
            GameObject titleObj = new GameObject("Title", typeof(RectTransform));
            titleObj.transform.SetParent(blockObj.transform, false);
            RectTransform tRT = titleObj.GetComponent<RectTransform>();
            tRT.anchorMin = new Vector2(0f, 1f);
            tRT.anchorMax = new Vector2(1f, 1f);
            tRT.pivot = new Vector2(0f, 1f);
            tRT.anchoredPosition = new Vector2(44f, 0f);
            tRT.sizeDelta = new Vector2(size.x - 44f, 30f);

            Text tText = titleObj.AddComponent<Text>();
            tText.text = title;
            tText.font = gameFont;
            tText.fontSize = 34;
            tText.fontStyle = FontStyle.Bold;
            tText.color = Color.white;
            tText.alignment = TextAnchor.MiddleLeft;

            // Body Details
            GameObject bodyObj = new GameObject("Details", typeof(RectTransform));
            bodyObj.transform.SetParent(blockObj.transform, false);
            RectTransform bodyRT = bodyObj.GetComponent<RectTransform>();
            bodyRT.anchorMin = new Vector2(0f, 0f);
            bodyRT.anchorMax = new Vector2(1f, 1f);
            bodyRT.offsetMin = new Vector2(48f, 10f);
            bodyRT.offsetMax = new Vector2(-10f, -42f);

            detailsText = bodyObj.AddComponent<Text>();
            detailsText.text = "";
            detailsText.font = gameFont;
            detailsText.fontSize = 25;
            detailsText.fontStyle = FontStyle.Normal;
            detailsText.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            detailsText.color = Color.white;
            detailsText.alignment = TextAnchor.UpperLeft;
            detailsText.lineSpacing = 1.2f;
            detailsText.horizontalOverflow = HorizontalWrapMode.Wrap;
            detailsText.verticalOverflow = VerticalWrapMode.Truncate;
        }

        public void OpenDossierModal(int stageNum, string animalKey, bool showStartButton = true)
        {
            dossierSelectedLevel = stageNum;
            if (dossierStartBtn != null)
                dossierStartBtn.gameObject.SetActive(showStartButton);
            dossierSelectedAnimal = animalKey;
            dossierSelectedTab = 0;

            if (animalKey == "harimau")
            {
                if (dossierCommonNameText != null) dossierCommonNameText.text = "Harimau Sumatera";
                if (dossierDescText != null) dossierDescText.text = "Harimau sumatera (Panthera tigris sumatrae) adalah subspesies harimau terkecil di dunia sekaligus satu-satunya yang tersisa di Indonesia, yang kini berstatus kritis terancam punah. Sebagai predator puncak yang membutuhkan hutan luas untuk bertahan hidup, keberadaan satwa endemik ini sangat terancam oleh kebakaran hutan dan lahan (karhutla).";
                if (dossierPreviewImage != null)
                {
                    Sprite s = Resources.Load<Sprite>("FigmaUI/Gambar Harimau Sumatera");
                    if (s == null) s = Resources.Load<Sprite>("TemporaryAssets/Animals/harimau");
                    dossierPreviewImage.sprite = s;
                    dossierPreviewImage.color = Color.white;
                }
            }
            else if (animalKey == "orangutan" || stageNum == 1)
            {
                if (dossierCommonNameText != null) dossierCommonNameText.text = "Orangutan";
                if (dossierPreviewImage != null)
                {
                    Sprite s = Resources.Load<Sprite>("FigmaUI/Gambar Orangutan");
                    if (s == null) s = Resources.Load<Sprite>("TemporaryAssets/Animals/orangutan");
                    dossierPreviewImage.sprite = s;
                    dossierPreviewImage.color = Color.white;
                }
            }
            else if (animalKey == "gajah_asia" || stageNum == 2)
            {
                if (dossierCommonNameText != null) dossierCommonNameText.text = "Gajah Asia";
                if (dossierPreviewImage != null)
                {
                    Sprite s = Resources.Load<Sprite>("FigmaUI/Gambar Gajah Asia");
                    if (s == null) s = Resources.Load<Sprite>("TemporaryAssets/Animals/gajah_asia");
                    dossierPreviewImage.sprite = s;
                    dossierPreviewImage.color = Color.white;
                }
            }
            else if (animalKey == "doctor_sawit_man" || stageNum == 3)
            {
                if (dossierCommonNameText != null) dossierCommonNameText.text = "Dr. Sawit Man";
                if (dossierPreviewImage != null)
                {
                    Sprite s = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_throw");
                    if (s == null) s = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");
                    dossierPreviewImage.sprite = s;
                    dossierPreviewImage.color = Color.white;
                }
            }

            SetDossierTab(0);

            if (dossierModal != null)
            {
                dossierModal.SetActive(true);
                dossierModal.transform.SetAsLastSibling();
            }
        }

        public void CloseDossierModal()
        {
            if (dossierModal != null) dossierModal.SetActive(false);
        }

        private void SetDossierTab(int tabIndex)
        {
            dossierSelectedTab = tabIndex;

            if (dossierDescViewObj != null) dossierDescViewObj.SetActive(tabIndex == 0);
            if (dossierTaxoViewObj != null) dossierTaxoViewObj.SetActive(tabIndex == 1);

            if (dossierTabInfoImg != null)
                dossierTabInfoImg.color = tabIndex == 0 ? Color.white : new Color(1f, 1f, 1f, 0.45f);

            if (dossierTabGridImg != null)
                dossierTabGridImg.color = tabIndex == 1 ? Color.white : new Color(1f, 1f, 1f, 0.45f);

            RefreshDossierTabContent();
        }

        private void RefreshDossierTabContent()
        {
            if (dossierSelectedAnimal == "harimau")
            {
                if (dossierDescText != null)
                {
                    dossierDescText.text =
                        "Harimau Sumatera (Panthera tigris sumatrae) merupakan predator puncak endemik Pulau Sumatera yang berperan penting menjaga keseimbangan populasi satwa rimba, dan kini berstatus sangat terancam punah (Critically Endangered).\n\n" +
                        "Kebakaran hutan dan pembukaan lahan secara masif menghancurkan hutan berkanopi lebat tempatnya berlindung dan berburu, sekaligus memicu konflik satwa dengan manusia.";
                }

                if (dossierTaxoDetailsText != null)
                    dossierTaxoDetailsText.text = "Famili: Felidae\nGenus: Panthera\nSpesies: Panthera tigris sumatrae";

                if (dossierMakananDetailsText != null)
                    dossierMakananDetailsText.text = "Karnivora: Rusa timor, babi hutan, kancil, dan tapir.";

                if (dossierHabitatDetailsText != null)
                    dossierHabitatDetailsText.text = "Hutan hujan tropis dataran rendah hingga pegunungan dengan tutupan vegetasi lebat di Pulau Sumatera.";
            }
            else if (dossierSelectedAnimal == "orangutan" || dossierSelectedLevel == 1)
            {
                if (dossierDescText != null)
                {
                    dossierDescText.text =
                        "Orangutan (Pongo sp.) adalah kera besar endemik Indonesia yang hidup arboreal atau menghabiskan sebagian besar waktunya di atas pepohonan hutan hujan tropis Kalimantan dan Sumatera, serta kini berstatus sangat terancam punah. Sebagai satwa yang sangat bergantung pada kanopi hutan untuk mencari buah-buahan, bersarang, dan berpindah tempat, kehidupannya sangat rentan terhadap kebakaran...\n\n" +
                        "Kebakaran secara masif menghancurkan pohon pakan dan tempat bersarang. Kabut asap pekat menyebabkan infeksi pernapasan akut serta memutus koridor gerak alami.";
                }

                if (dossierTaxoDetailsText != null)
                    dossierTaxoDetailsText.text = "Famili: Hominidae\nGenus: Pongo\nSpesies: Pongo pygmaeus";

                if (dossierMakananDetailsText != null)
                    dossierMakananDetailsText.text = "Omnivora: Buah-buahan, daun muda, madu, dan serangga.";

                if (dossierHabitatDetailsText != null)
                    dossierHabitatDetailsText.text = "Kanopi hutan hujan tropis (arboreal) di Pulau Kalimantan dan Sumatera.";
            }
            else if (dossierSelectedLevel == 2 || dossierSelectedAnimal == "gajah_asia")
            {
                if (dossierDescText != null)
                {
                    dossierDescText.text =
                        "Gajah asia (Elephas maximus sumatranus) adalah mamalia darat terbesar di Asia yang membutuhkan daya jelajah luas dan koridor hutan utuh untuk mencari makan dan minum.\n\n" +
                        "Karhutla menghancurkan vegetasi pakan melimpah serta mencemari kubangan air bersih. Rusaknya jalur lintasan alami memaksa kawanan gajah memasuki pemukiman dan lahan pertanian warga, menimbulkan konflik yang mengancam kepunahan spesies ini.";
                }

                if (dossierTaxoDetailsText != null)
                    dossierTaxoDetailsText.text = "Famili: Elephantidae\nGenus: Elephas\nSpesies: Elephas maximus";

                if (dossierMakananDetailsText != null)
                    dossierMakananDetailsText.text = "Herbivora: Rerumputan, batang bambu, dedaunan, kulit pohon, dan akar.";

                if (dossierHabitatDetailsText != null)
                    dossierHabitatDetailsText.text = "Hutan dataran rendah, savana, dan lembah berair di Sumatera dan Asia.";
            }
            else if (dossierSelectedLevel == 3 || dossierSelectedAnimal == "doctor_sawit_man")
            {
                if (dossierDescText != null)
                {
                    dossierDescText.text =
                        "Doctor Sawit Man melakukan pembukaan lahan secara agresif melalui pembakaran massal demi memperluas area perkebunan monokultur secara ilegal.\n\n" +
                        "Kobaran api raksasa mengepung suaka terakhir bagi satwa liar yang kini terjebak dan terluka. Penjelajah C.A.R.E harus berhadapan langsung dengan Doctor Sawit Man, memadamkan api menggunakan kombo balok forensik, dan memulihkan kembali ekosistem rimba!";
                }

                if (dossierTaxoDetailsText != null)
                    dossierTaxoDetailsText.text = "Target: Doctor Sawit Man\nStatus: Dalang Karhutla\nTipe: Konfrontasi Terakhir";

                if (dossierMakananDetailsText != null)
                    dossierMakananDetailsText.text = "Senjata: Reagen Pembakar, Balok Api, & Meriam Sawit";

                if (dossierHabitatDetailsText != null)
                    dossierHabitatDetailsText.text = "Area Rimba & Perkebunan Terbakar Koridor Tahap 3.";
            }
        }

        private void OnDossierStartClicked()
        {
            if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
            CloseDossierModal();
            if (GameFlowManager.Instance != null)
            {
                GameFlowManager.Instance.StartStage(dossierSelectedLevel);
            }
        }

        #endregion

        private GameObject BuildHiddenObjectPanel(Transform parent)
        {
            // Match-3 RPG Combat Panel (Ganti mekanik lama menjadi Match-3 Combat seperti Candy Crush & Dungeon Puzzles)
            GameObject panel = CreateFullScreenPanel("Match3CombatPanel", parent, new Color(0.08f, 0.12f, 0.1f, 1f));

            // Background
            Image bgImg = panel.GetComponent<Image>();
            Sprite forestBg = Resources.Load<Sprite>("Environtment/image 2614");
            if (forestBg != null) { bgImg.sprite = forestBg; bgImg.color = new Color(0.35f, 0.38f, 0.35f, 1f); }

            // 1. Top Area (Location Title & Boss HP Bar)
            Text titleText = CreateUIText("LocationTitle", panel.transform, "âš”ï¸ AREA INVESTIGASI: TEPI HUTAN", 20, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(30, -25), new Vector2(460, 40));
            RectTransform ttRT = titleText.GetComponent<RectTransform>();
            ttRT.anchorMin = new Vector2(0f, 1f);
            ttRT.anchorMax = new Vector2(0f, 1f);
            ttRT.pivot = new Vector2(0f, 1f);
            titleText.alignment = TextAnchor.MiddleLeft;

            // Pause Button (Tombol Pause dari Figma-ed di pojok kanan atas)
            GameObject pauseBtnObj = new GameObject("BtnPauseCombat", typeof(RectTransform));
            pauseBtnObj.transform.SetParent(panel.transform, false);
            RectTransform pbtnRT = pauseBtnObj.GetComponent<RectTransform>();
            pbtnRT.anchorMin = new Vector2(1f, 1f);
            pbtnRT.anchorMax = new Vector2(1f, 1f);
            pbtnRT.pivot = new Vector2(1f, 1f);
            pbtnRT.anchoredPosition = new Vector2(0f, -12f);
            pbtnRT.sizeDelta = new Vector2(190f, 88f);

            Image pauseBtnImg = pauseBtnObj.AddComponent<Image>();
            pauseBtnImg.color = Color.clear;
            pauseBtnImg.raycastTarget = true;
            Button pauseButton = pauseBtnObj.AddComponent<Button>();
            pauseButton.onClick.AddListener(() =>
            {
                if (Match3CombatManager.Instance != null) Match3CombatManager.Instance.TogglePause();
            });

            // Enemy Name Tag (Top Center)
            Text enemyNameText = CreateUIText("EnemyName", panel.transform, "DOCTOR SAWIT MAN", 18, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(0, -15), new Vector2(700, 30));
            RectTransform entRT = enemyNameText.GetComponent<RectTransform>();
            entRT.anchorMin = new Vector2(0.5f, 1f);
            entRT.anchorMax = new Vector2(0.5f, 1f);
            entRT.pivot = new Vector2(0.5f, 1f);

            // Enemy HP Bar Container (Top Center, below Name)
            GameObject hpBarObj = CreateUIBox("HPBarContainer", panel.transform, new Color(0.12f, 0.05f, 0.05f, 0.95f));
            RectTransform hpBarRT = hpBarObj.GetComponent<RectTransform>();
            hpBarRT.anchorMin = new Vector2(0.5f, 1f);
            hpBarRT.anchorMax = new Vector2(0.5f, 1f);
            hpBarRT.pivot = new Vector2(0.5f, 1f);
            hpBarRT.anchoredPosition = new Vector2(0, -45);
            hpBarRT.sizeDelta = new Vector2(780, 26);

            // HP Red Background Bar (Revealed when HP decreases!)
            GameObject hpBgObj = new GameObject("HPBg", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hpBgObj.transform.SetParent(hpBarObj.transform, false);
            RectTransform hpBgRT = hpBgObj.GetComponent<RectTransform>();
            hpBgRT.anchorMin = Vector2.zero;
            hpBgRT.anchorMax = Vector2.one;
            hpBgRT.offsetMin = new Vector2(2, 2);
            hpBgRT.offsetMax = new Vector2(-2, -2);
            Image hpBgImg = hpBgObj.GetComponent<Image>();
            hpBgImg.sprite = Match3CombatManager.GetWhiteSprite();
            hpBgImg.color = new Color(0.45f, 0.12f, 0.12f, 1f);
            hpBgImg.raycastTarget = false;

            // HP Fill (Front Health Bar that shrinks dynamically)
            GameObject hpFillObj = new GameObject("HPFill", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
            hpFillObj.transform.SetParent(hpBarObj.transform, false);
            RectTransform hpFillRT = hpFillObj.GetComponent<RectTransform>();
            hpFillRT.anchorMin = Vector2.zero;
            hpFillRT.anchorMax = Vector2.one;
            hpFillRT.offsetMin = new Vector2(2, 2);
            hpFillRT.offsetMax = new Vector2(-2, -2);
            Image hpFillImg = hpFillObj.GetComponent<Image>();
            hpFillImg.sprite = Match3CombatManager.GetWhiteSprite();
            hpFillImg.type = Image.Type.Filled;
            hpFillImg.fillMethod = Image.FillMethod.Horizontal;
            hpFillImg.fillAmount = 1f;
            hpFillImg.color = new Color(0.2f, 0.88f, 0.38f);
            hpFillImg.raycastTarget = false;

            // HP Text
            Text hpText = CreateUIText("HPText", hpBarObj.transform, "HP: 500 / 500 (100%)", 16, Color.white, FontStyle.Bold, Vector2.zero, new Vector2(500, 24));

            // 2. Right Side Live Combat HUD (Real-time Live Stats)
            GameObject rightHud = CreateUIBox("RightCombatHUD", panel.transform, new Color(0.04f, 0.08f, 0.06f, 0.94f));
            rightHud.SetActive(false);
            RectTransform hudRT = rightHud.GetComponent<RectTransform>();
            hudRT.anchorMin = new Vector2(1f, 0.5f);
            hudRT.anchorMax = new Vector2(1f, 0.5f);
            hudRT.pivot = new Vector2(1f, 0.5f);
            hudRT.sizeDelta = new Vector2(275, 545);
            hudRT.anchoredPosition = new Vector2(-20, -30);

            // Sidebar Header Banner
            GameObject hudHeader = CreateUIBox("HudHeader", rightHud.transform, new Color(0.08f, 0.18f, 0.12f, 0.98f));
            RectTransform hhRT = hudHeader.GetComponent<RectTransform>();
            hhRT.anchorMin = new Vector2(0.5f, 1f);
            hhRT.anchorMax = new Vector2(0.5f, 1f);
            hhRT.pivot = new Vector2(0.5f, 1f);
            hhRT.anchoredPosition = new Vector2(0, -8);
            hhRT.sizeDelta = new Vector2(255, 38);
            CreateUIText("HudTitle", hudHeader.transform, "ðŸ“Š STATUS MISI", 17, new Color(1f, 0.88f, 0.25f), FontStyle.Bold, Vector2.zero, new Vector2(250, 32));

            // Stat 1: Countdown Timer tepat di bawah HP Bar (Top-Center)
            Text timerText = CreateUIText("TimerText", panel.transform, "00:30", 32, Color.white, FontStyle.Bold, new Vector2(0f, -88f), new Vector2(240f, 40f));
            RectTransform tTextRT = timerText.GetComponent<RectTransform>();
            tTextRT.anchorMin = new Vector2(0.5f, 1f);
            tTextRT.anchorMax = new Vector2(0.5f, 1f);
            tTextRT.pivot = new Vector2(0.5f, 1f);
            Outline timerOl = timerText.gameObject.AddComponent<Outline>();
            timerOl.effectColor = Color.black;
            timerOl.effectDistance = new Vector2(2f, -2f);

            // Stat 2: ðŸŽ¯ TURNS COUNTER
            GameObject turnsBox = CreateUIBox("TurnsBox", rightHud.transform, new Color(0.07f, 0.14f, 0.11f, 0.95f));
            RectTransform turnRT = turnsBox.GetComponent<RectTransform>();
            turnRT.anchorMin = new Vector2(0.5f, 1f);
            turnRT.anchorMax = new Vector2(0.5f, 1f);
            turnRT.pivot = new Vector2(0.5f, 1f);
            turnRT.anchoredPosition = new Vector2(0, -132);
            turnRT.sizeDelta = new Vector2(255, 68);
            CreateUIText("TurnsLbl", turnsBox.transform, "ðŸŽ¯ SISA LANGKAH", 13, new Color(0.85f, 0.85f, 0.85f), FontStyle.Bold, new Vector2(0, 15), new Vector2(240, 22));
            Text turnsText = CreateUIText("TurnsText", turnsBox.transform, "24 / 24", 24, Color.white, FontStyle.Bold, new Vector2(0, -11), new Vector2(240, 30));

            // Stat 3: ðŸ’¥ TOTAL DAMAGE ACCUMULATED
            GameObject dmgBox = CreateUIBox("DmgBox", rightHud.transform, new Color(0.18f, 0.08f, 0.08f, 0.95f));
            RectTransform dmgRT = dmgBox.GetComponent<RectTransform>();
            dmgRT.anchorMin = new Vector2(0.5f, 1f);
            dmgRT.anchorMax = new Vector2(0.5f, 1f);
            dmgRT.pivot = new Vector2(0.5f, 1f);
            dmgRT.anchoredPosition = new Vector2(0, -208);
            dmgRT.sizeDelta = new Vector2(255, 68);
            CreateUIText("DmgLbl", dmgBox.transform, "ðŸ’¥ TOTAL DAMAGE", 13, new Color(1f, 0.65f, 0.65f), FontStyle.Bold, new Vector2(0, 15), new Vector2(240, 22));
            Text totalDmgText = CreateUIText("TotalDmgText", dmgBox.transform, "0 DMG", 24, new Color(1f, 0.38f, 0.38f), FontStyle.Bold, new Vector2(0, -11), new Vector2(240, 30));

            // Stat 4: âš¡ PATROL SPEED
            GameObject speedBox = CreateUIBox("SpeedBox", rightHud.transform, new Color(0.16f, 0.13f, 0.05f, 0.95f));
            RectTransform speedRT = speedBox.GetComponent<RectTransform>();
            speedRT.anchorMin = new Vector2(0.5f, 1f);
            speedRT.anchorMax = new Vector2(0.5f, 1f);
            speedRT.pivot = new Vector2(0.5f, 1f);
            speedRT.anchoredPosition = new Vector2(0, -284);
            speedRT.sizeDelta = new Vector2(255, 68);
            CreateUIText("SpeedLbl", speedBox.transform, "âš¡ PATROL SPEED", 13, new Color(1f, 0.88f, 0.5f), FontStyle.Bold, new Vector2(0, 15), new Vector2(240, 22));
            Text patrolSpeedText = CreateUIText("PatrolSpeedText", speedBox.transform, "220 px/s", 22, new Color(1f, 0.82f, 0.2f), FontStyle.Bold, new Vector2(0, -11), new Vector2(240, 30));

            // Stat 5: ðŸŒŸ EXP GAINED
            GameObject expBox = CreateUIBox("ExpBox", rightHud.transform, new Color(0.07f, 0.15f, 0.09f, 0.95f));
            RectTransform expRT = expBox.GetComponent<RectTransform>();
            expRT.anchorMin = new Vector2(0.5f, 1f);
            expRT.anchorMax = new Vector2(0.5f, 1f);
            expRT.pivot = new Vector2(0.5f, 1f);
            expRT.anchoredPosition = new Vector2(0, -360);
            expRT.sizeDelta = new Vector2(255, 68);
            CreateUIText("ExpLbl", expBox.transform, "ðŸŒŸ EXP TERKUMPUL", 13, new Color(0.65f, 1f, 0.65f), FontStyle.Bold, new Vector2(0, 15), new Vector2(240, 22));
            Text scoreText = CreateUIText("ScoreText", expBox.transform, "+0 EXP", 22, new Color(0.4f, 1f, 0.45f), FontStyle.Bold, new Vector2(0, -11), new Vector2(240, 30));

            // Exit Mission Button at the bottom of the Right Sidebar
            Button exitMissionBtn = CreateUIButton("BtnExitMission", rightHud.transform, "KELUAR MISI", new Vector2(0, -450), new Vector2(255, 44), new Color(0.48f, 0.2f, 0.2f), () =>
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.OpenStageMap();
            });
            RectTransform exitRT = exitMissionBtn.GetComponent<RectTransform>();
            exitRT.anchorMin = new Vector2(0.5f, 1f);
            exitRT.anchorMax = new Vector2(0.5f, 1f);
            exitRT.pivot = new Vector2(0.5f, 1f);

            Text comboText = CreateUIText("ComboBanner", panel.transform, "âš¡ COMBO x2!", 32, new Color(1f, 0.92f, 0.2f), FontStyle.Bold, new Vector2(0, 480), new Vector2(500, 50));
            comboText.gameObject.SetActive(false);

            // 3. Enemy Character Sprite (Moving Boss with Hitbox)
            GameObject bossArtObj = new GameObject("BossTargetArt");
            bossArtObj.transform.SetParent(panel.transform, false);
            RectTransform artRT = bossArtObj.AddComponent<RectTransform>();
            artRT.sizeDelta = new Vector2(240, 240);
            artRT.anchoredPosition = new Vector2(0, 220);
            artRT.localScale = Vector3.one;
            artRT.localEulerAngles = Vector3.zero;
            Image enemyImg = bossArtObj.AddComponent<Image>();
            enemyImg.sprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_idle");
            if (enemyImg.sprite == null) enemyImg.sprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");
            enemyImg.preserveAspect = true;
            enemyImg.raycastTarget = false;

            // 3. Lower Match-3 Board Area (15x6 Grid)
            GameObject boardFrameObj = CreateUIBox("BoardFrame", panel.transform, new Color(0.06f, 0.12f, 0.09f, 0.96f));
            RectTransform boardFrameRT = boardFrameObj.GetComponent<RectTransform>();
            boardFrameRT.anchoredPosition = new Vector2(0, -250);
            boardFrameRT.sizeDelta = new Vector2(1260, 520);

            // Grid Container (Inside Board Frame: 15 columns x 76px + 14 * 6px = 1224px width, 6 rows * 76px + 5 * 6px = 486px height)
            GameObject gridContainerObj = new GameObject("GridContainer", typeof(RectTransform));
            gridContainerObj.transform.SetParent(boardFrameObj.transform, false);
            RectTransform gridRT = gridContainerObj.GetComponent<RectTransform>();
            gridRT.sizeDelta = new Vector2(1224, 486);
            gridRT.anchoredPosition = Vector2.zero;

            // Pre-spawn cell slot backings for clear visual grid layout
            for (int x = 0; x < Match3CombatManager.COLUMNS; x++)
            {
                for (int y = 0; y < Match3CombatManager.ROWS; y++)
                {
                    GameObject slotObj = new GameObject($"SlotBg_{x}_{y}", typeof(RectTransform), typeof(CanvasRenderer), typeof(Image));
                    slotObj.transform.SetParent(gridRT, false);
                    RectTransform sRT = slotObj.GetComponent<RectTransform>();
                    sRT.sizeDelta = new Vector2(Match3CombatManager.TILE_SIZE, Match3CombatManager.TILE_SIZE);
                    sRT.anchoredPosition = Match3CombatManager.Instance != null ?
                        Match3CombatManager.Instance.CalculateTilePosition(x, y) :
                        new Vector2(-574f + x * 82f, -205f + y * 82f);
                    Image slotImg = slotObj.GetComponent<Image>();
                    slotImg.color = new Color(0.12f, 0.2f, 0.16f, 0.72f);
                    slotImg.raycastTarget = false;
                }
            }

            // 4. Transparent Projectile & Damage Text Layers
            GameObject projLayerObj = new GameObject("ProjectileLayer", typeof(RectTransform));
            projLayerObj.transform.SetParent(panel.transform, false);
            RectTransform projLayerRT = projLayerObj.GetComponent<RectTransform>();
            projLayerRT.anchorMin = Vector2.zero;
            projLayerRT.anchorMax = Vector2.one;
            projLayerRT.offsetMin = Vector2.zero;
            projLayerRT.offsetMax = Vector2.zero;

            GameObject dmgLayerObj = new GameObject("DamageTextLayer", typeof(RectTransform));
            dmgLayerObj.transform.SetParent(panel.transform, false);
            RectTransform dmgLayerRT = dmgLayerObj.GetComponent<RectTransform>();
            dmgLayerRT.anchorMin = Vector2.zero;
            dmgLayerRT.anchorMax = Vector2.one;
            dmgLayerRT.offsetMin = Vector2.zero;
            dmgLayerRT.offsetMax = Vector2.zero;

            // 5. Victory Modal
            GameObject winModal = CreateFullScreenPanel("VictoryModal", panel.transform, new Color(0f, 0f, 0f, 0.82f));
            GameObject winCard = CreateUIBox("WinCard", winModal.transform, new Color(0.08f, 0.18f, 0.12f, 0.98f));
            RectTransform winCardRT = winCard.GetComponent<RectTransform>();
            winCardRT.sizeDelta = new Vector2(760, 520);
            winCardRT.anchoredPosition = Vector2.zero;

            CreateUIText("WinTitle", winCard.transform, "ðŸŽ¯ TARGET BERHASIL DIKALAHKAN!", 32, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(0, 190), new Vector2(700, 50));
            Text winStatsText = CreateUIText("WinStats", winCard.transform, "Hasil kombinasimu berhasil memukul mundur lawan!", 20, Color.white, FontStyle.Normal, new Vector2(0, 10), new Vector2(660, 220));
            Button winContinueBtn = CreateUIButton("BtnWinContinue", winCard.transform, "LANJUTKAN MISI", new Vector2(0, -180), new Vector2(360, 65), new Color(0.18f, 0.65f, 0.32f), null);
            winModal.SetActive(false);

            // 6. Defeat Modal
            GameObject loseModal = CreateFullScreenPanel("DefeatModal", panel.transform, new Color(0f, 0f, 0f, 0.82f));
            GameObject loseCard = CreateUIBox("LoseCard", loseModal.transform, new Color(0.18f, 0.08f, 0.08f, 0.98f));
            RectTransform loseCardRT = loseCard.GetComponent<RectTransform>();
            loseCardRT.sizeDelta = new Vector2(760, 480);
            loseCardRT.anchoredPosition = Vector2.zero;

            Text loseTitleText = CreateUIText("LoseTitle", loseCard.transform, "LANGKAH HABIS!", 34, new Color(0.95f, 0.3f, 0.3f), FontStyle.Bold, new Vector2(0, 160), new Vector2(700, 50));
            Text loseDescText = CreateUIText("LoseDesc", loseCard.transform, "Doctor Sawit Man belum berhasil dipukul mundur.\nAtur kombinasi puzzle dan strategi yang lebih efektif untuk menumbangkannya!", 20, Color.white, FontStyle.Normal, new Vector2(0, 40), new Vector2(660, 120));
            Button loseRetryBtn = CreateUIButton("BtnLoseRetry", loseCard.transform, "COBA LAGI", new Vector2(-160, -140), new Vector2(280, 60), new Color(0.72f, 0.22f, 0.22f), null);
            Button loseExitBtn = CreateUIButton("BtnLoseExit", loseCard.transform, "PETA MISI", new Vector2(160, -140), new Vector2(260, 60), new Color(0.3f, 0.35f, 0.4f), null);
            loseModal.SetActive(false);

            // 7. Pause Modal (Concept/Pause.png: tanpa background card, hanya overlay gelap + PAUSE + 3 tombol)
            GameObject pauseModal = CreateFullScreenPanel("PauseModal", panel.transform, new Color(0f, 0f, 0f, 0.72f));

            Text pauseTitle = CreateUIText("PauseTitle", pauseModal.transform, "PAUSE", 68, Color.white, FontStyle.Bold, new Vector2(0f, 220f), new Vector2(500f, 95f));
            Outline ptOutline = pauseTitle.gameObject.AddComponent<Outline>();
            ptOutline.effectColor = Color.black;
            ptOutline.effectDistance = new Vector2(3f, -3f);

            // 1. Pengaturan (Left - Tombol Pengaturan.png)
            Button btnMute = CreatePauseSpriteButton(pauseModal.transform, "BtnPauseMute", "FigmaUI/Tombol Pengaturan", "SFX", "Pengaturan", new Vector2(-320f, -20f), new Color(0.08f, 0.42f, 0.82f, 1f), out Text muteTxt);
            btnMute.onClick.AddListener(() => { if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX(); OpenSettingsModal(); });

            // 2. Lanjutkan (Center - Tombol Lanjutkan.png)
            Button btnResume = CreatePauseSpriteButton(pauseModal.transform, "BtnPauseResume", "FigmaUI/Tombol Lanjutkan", ">", "Lanjutkan", new Vector2(0f, -20f), new Color(0.08f, 0.42f, 0.82f, 1f), out _);

            // 3. Menyerah (Right - Tombol Menyerah.png)
            Button btnStageMap = CreatePauseSpriteButton(pauseModal.transform, "BtnPauseStageMap", "FigmaUI/Tombol Menyerah", "X", "Menyerah", new Vector2(320f, -20f), new Color(0.85f, 0.22f, 0.22f, 1f), out _);

            pauseModal.SetActive(false);

            // Register with Match3CombatManager
            if (Match3CombatManager.Instance != null)
            {
                Match3CombatManager.Instance.SetupUI(
                    panel,
                    gridRT,
                    projLayerRT,
                    dmgLayerRT,
                    titleText,
                    totalDmgText,
                    turnsText,
                    timerText,
                    patrolSpeedText,
                    scoreText,
                    comboText,
                    exitMissionBtn,
                    enemyImg,
                    hpFillImg,
                    hpText,
                    enemyNameText,
                    winModal,
                    winStatsText,
                    winContinueBtn,
                    loseModal,
                    loseTitleText,
                    loseDescText,
                    loseRetryBtn,
                    loseExitBtn
                );

                Match3CombatManager.Instance.SetupPauseUI(pauseModal, btnResume, null, btnStageMap, null, null, null);
            }

            panel.SetActive(false);
            return panel;
        }


        private GameObject BuildBossPanel(Transform parent)
        {
            GameObject panel = CreateFullScreenPanel("BossFightPanel", parent, new Color(0.18f, 0.08f, 0.08f, 1f));
            Image bgImg = panel.GetComponent<Image>();
            Sprite bossBg = Resources.Load<Sprite>("Environtment/scene_sawit_man");
            if (bossBg != null) { bgImg.sprite = bossBg; bgImg.color = Color.white; }
            bgImg.raycastTarget = false;

            CreateUIText("BossTitle", panel.transform, "KONFRONTASI: DOCTOR SAWIT MAN", 44, new Color(0.95f, 0.3f, 0.3f), FontStyle.Bold, new Vector2(0, 440), new Vector2(1200, 60));

            // Doctor Sawit Man Character Artwork
            GameObject bossArtObj = new GameObject("BossArt");
            bossArtObj.transform.SetParent(panel.transform, false);
            RectTransform artRT = bossArtObj.AddComponent<RectTransform>();
            artRT.sizeDelta = new Vector2(480, 600);
            artRT.anchoredPosition = new Vector2(0, 70);
            bossArtImage = bossArtObj.AddComponent<Image>();
            bossArtImage.sprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");
            bossArtImage.preserveAspect = true;
            bossArtImage.raycastTarget = false;

            // Confrontation Dialogue Box
            GameObject cardObj = CreateUIBox("BossBox", panel.transform, new Color(0.1f, 0.05f, 0.05f, 0.95f));
            RectTransform cardRT = cardObj.GetComponent<RectTransform>();
            cardRT.sizeDelta = new Vector2(1200, 240);
            cardRT.anchoredPosition = new Vector2(0, -320);

            bossQuoteText = CreateUIText("BossQuote", cardObj.transform, "\"Hutan ini hanya lahan kosong! Industri kami adalah masa depan kemajuan!\"", 24, Color.white, FontStyle.Italic, new Vector2(0, 40), new Vector2(1100, 80));

            bossEvidenceBtn1 = CreateUIButton("BtnEvidence1", cardObj.transform, "âš–ï¸ Sodorkan Sampel Tanah & Drum Forensik!", new Vector2(-280, -45), new Vector2(520, 65), new Color(0.75f, 0.22f, 0.22f), () =>
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.SubmitBossEvidence(1);
            });

            bossEvidenceBtn2 = CreateUIButton("BtnEvidence2", cardObj.transform, "ðŸ“œ Paparkan Data Kepunahan Satwa & Karbon!", new Vector2(280, -45), new Vector2(520, 65), new Color(0.18f, 0.45f, 0.65f), () =>
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.SubmitBossEvidence(2);
            });

            panel.SetActive(false);
            return panel;
        }


        public void SetupBossFight(int stage)
        {
            if (bossPanel == null) return;
            bossPanel.SetActive(true);

            if (bossArtImage != null)
            {
                bossArtImage.color = Color.white;
            }

            if (bossQuoteText != null)
            {
                if (stage == 1)
                {
                    bossQuoteText.text = "\"Kalian sudah mengumpulkan cukup banyak catatan. Hutan ini hanya lahan kosong untuk kemajuan industri kami!\"";
                }
                else if (stage == 2)
                {
                    bossQuoteText.text = "\"Kalian masih mengikuti jejak itu? Satu kawasan rusak bukan berarti kalian bisa menghentikan rencana kami!\"";
                }
                else
                {
                    bossQuoteText.text = "\"Kalian berhasil sampai sejauh ini... Tapi kalian tidak tahu kekuatan apa yang kalian hadapi di perkebunan ini!\"";
                }
            }

            if (bossEvidenceBtn1 != null)
            {
                bossEvidenceBtn1.interactable = true;
                bossEvidenceBtn1.gameObject.SetActive(true);
            }
            if (bossEvidenceBtn2 != null)
            {
                bossEvidenceBtn2.interactable = true;
                bossEvidenceBtn2.gameObject.SetActive(true);
            }
        }

        public void ShowBossDefeatedResponse(int stage, Action onComplete)
        {
            if (bossEvidenceBtn1 != null) bossEvidenceBtn1.interactable = false;
            if (bossEvidenceBtn2 != null) bossEvidenceBtn2.interactable = false;

            if (bossArtImage != null)
            {
                bossArtImage.color = new Color(0.85f, 0.7f, 0.7f, 1f);
            }

            if (bossQuoteText != null)
            {
                if (stage == 1)
                {
                    bossQuoteText.text = "ðŸ’¥ DOCTOR SAWIT MAN TERPOJOK!\n\"Kalian belum memahami seluruh ceritanya... Tapi bukti ini tidak bisa kusangkal!\"";
                }
                else if (stage == 2)
                {
                    bossQuoteText.text = "ðŸ’¥ BUKTI PERUSAKAN HAKIKI DIBONGKAR!\n\"Kalian semakin dekat... Aku harus mundur untuk saat ini!\"";
                }
                else
                {
                    bossQuoteText.text = "ðŸ† DOCTOR SAWIT MAN MENYERAH!\n\"Aku mengakui tindakanku telah menyebabkan kehancuran... Aku bersedia bertanggung jawab.\"";
                }
            }

            StartCoroutine(BossDefeatDelayCoroutine(onComplete));
        }

        private System.Collections.IEnumerator BossDefeatDelayCoroutine(Action onComplete)
        {
            yield return new WaitForSeconds(2.0f);
            if (bossPanel != null) bossPanel.SetActive(false);
            onComplete?.Invoke();
        }

        private GameObject BuildEndingPanel(Transform parent)
        {
            GameObject panel = CreateFullScreenPanel("EndingPanel", parent, new Color(0.06f, 0.15f, 0.1f, 1f));
            Image bgImg = panel.GetComponent<Image>();
            Sprite victoryBg = Resources.Load<Sprite>("Environtment/scene_victory");
            if (victoryBg != null) { bgImg.sprite = victoryBg; bgImg.color = Color.white; }

            CreateUIText("VictoryTitle", panel.transform, "MISI SELESAI!", 60, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(0, 380), new Vector2(1000, 80));
            CreateUIText("VictorySubtitle", panel.transform, "EKOSISTEM NUSANTARA BERHASIL DISELAMATKAN", 28, Color.white, FontStyle.Bold, new Vector2(0, 310), new Vector2(1200, 50));

            // Certificate Box
            GameObject certObj = CreateUIBox("CertificateBox", panel.transform, new Color(0.12f, 0.22f, 0.16f, 0.95f));
            RectTransform certRT = certObj.GetComponent<RectTransform>();
            certRT.sizeDelta = new Vector2(1000, 380);
            certRT.anchoredPosition = new Vector2(0, 30);

            CreateUIText("CertHeading", certObj.transform, "PIAGAM PENJAGA RIMBA KEHORMATAN C.A.R.E.", 28, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(0, 130), new Vector2(900, 50));
            string certText = "Diberikan kepada Penjelajah Konservasi atas dedikasi dan keberanian dalam memadamkan kebakaran, mengungkap perusakan ilegal oleh Doctor Sawit Man, serta merehabilitasi Rusa Timor, Orangutan, dan Gajah Asia kembali ke habitat aslinya.";
            CreateUIText("CertBody", certObj.transform, certText, 22, Color.white, FontStyle.Normal, new Vector2(0, 10), new Vector2(900, 160));

            CreateUIButton("BtnEndingLobby", panel.transform, "ðŸ¾ KEMBALI KE LOBBY RESTORASI", new Vector2(-240, -320), new Vector2(420, 70), new Color(0.18f, 0.65f, 0.32f), () =>
            {
                UpdateLobbyUI();
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowLobbyRestorasi();
            });

            CreateUIButton("BtnEndingTitle", panel.transform, "ðŸ  MENU UTAMA", new Vector2(240, -320), new Vector2(360, 70), new Color(0.25f, 0.35f, 0.45f), () =>
            {
                if (GameFlowManager.Instance != null) GameFlowManager.Instance.ShowTitleScreen();
            });

            panel.SetActive(false);
            return panel;
        }


        private GameObject BuildEncyclopediaModal(Transform parent)
        {
            GameObject modal = CreateFullScreenPanel("EncyclopediaModal", parent, new Color(0f, 0f, 0f, 0.85f));

            // Content Card
            GameObject cardObj = CreateUIBox("ModalCard", modal.transform, new Color(0.1f, 0.16f, 0.12f, 0.98f));
            RectTransform cardRT = cardObj.GetComponent<RectTransform>();
            cardRT.sizeDelta = new Vector2(1200, 780);
            cardRT.anchoredPosition = Vector2.zero;

            // Names
            Text commonNameText = CreateUIText("CommonName", cardObj.transform, "NAMA SATWA", 38, new Color(0.95f, 0.85f, 0.3f), FontStyle.Bold, new Vector2(-200, 320), new Vector2(700, 50));
            Text scientificNameText = CreateUIText("ScientificName", cardObj.transform, "Scientific Name", 24, new Color(0.7f, 0.9f, 0.7f), FontStyle.Italic, new Vector2(-200, 270), new Vector2(700, 40));

            // Close button (X)
            Button closeBtn = CreateUIButton("BtnClose", cardObj.transform, "âœ• TUTUP", new Vector2(480, 320), new Vector2(160, 50), new Color(0.6f, 0.2f, 0.2f), null);

            // Left Image Preview
            GameObject previewObj = new GameObject("AnimalPreviewImage");
            previewObj.transform.SetParent(cardObj.transform, false);
            RectTransform prRT = previewObj.AddComponent<RectTransform>();
            prRT.sizeDelta = new Vector2(360, 360);
            prRT.anchoredPosition = new Vector2(-360, 40);
            Image previewImg = previewObj.AddComponent<Image>();
            previewImg.preserveAspect = true;

            // Locked Overlay (on image)
            GameObject lockedObj = CreateFullScreenPanel("LockedOverlay", previewObj.transform, new Color(0f, 0f, 0f, 0.7f));
            CreateUIText("LockText", lockedObj.transform, "ðŸ”’\nBELUM DISELEMATKAN", 26, new Color(0.95f, 0.4f, 0.4f), FontStyle.Bold, Vector2.zero, new Vector2(300, 100));

            // Quote Text
            Text quoteText = CreateUIText("OpeningQuote", cardObj.transform, "\"Penjaga rimba...\"", 22, new Color(0.85f, 0.95f, 0.85f), FontStyle.Italic, new Vector2(160, 160), new Vector2(640, 60));

            // 3 Tabs
            Button tabTax = CreateUIButton("TabTaxonomy", cardObj.transform, "ðŸ·ï¸ Taksonomi", new Vector2(-40, 80), new Vector2(200, 45), new Color(0.2f, 0.45f, 0.35f), null);
            Button tabHab = CreateUIButton("TabHabitat", cardObj.transform, "ðŸŒ² Habitat", new Vector2(170, 80), new Vector2(200, 45), new Color(0.2f, 0.45f, 0.35f), null);
            Button tabDiet = CreateUIButton("TabDiet", cardObj.transform, "ðŸŒ¿ Pakan", new Vector2(380, 80), new Vector2(200, 45), new Color(0.2f, 0.45f, 0.35f), null);

            // Content Body Box
            GameObject contentBox = CreateUIBox("ContentBox", cardObj.transform, new Color(0.06f, 0.1f, 0.08f, 0.95f));
            RectTransform cboxRT = contentBox.GetComponent<RectTransform>();
            cboxRT.sizeDelta = new Vector2(660, 320);
            cboxRT.anchoredPosition = new Vector2(170, -110);

            Text bodyText = CreateUIText("ContentBody", contentBox.transform, "Memuat data ensiklopedia...", 22, Color.white, FontStyle.Normal, Vector2.zero, new Vector2(600, 280));
            bodyText.alignment = TextAnchor.UpperLeft;

            // Register with EncyclopediaManager
            if (EncyclopediaManager.Instance != null)
            {
                EncyclopediaManager.Instance.SetupUI(
                    modal,
                    commonNameText,
                    scientificNameText,
                    quoteText,
                    bodyText,
                    previewImg,
                    lockedObj,
                    tabTax,
                    tabHab,
                    tabDiet,
                    closeBtn
                );
            }

            modal.SetActive(false);
            return modal;
        }

        #endregion

        #region UI Factory Helpers

        private GameObject CreateFullScreenPanel(string name, Transform parent, Color bgColor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);

            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchorMin = Vector2.zero;
            rt.anchorMax = Vector2.one;
            rt.offsetMin = Vector2.zero;
            rt.offsetMax = Vector2.zero;

            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            return obj;
        }

        private GameObject CreateUIBox(string name, Transform parent, Color bgColor)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);

            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.sizeDelta = new Vector2(100, 100);

            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = false;
            return obj;
        }

        private Text CreateUIText(string name, Transform parent, string content, int fontSize, Color color, FontStyle style, Vector2 pos, Vector2 size)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Text txt = obj.AddComponent<Text>();
            txt.text = content;
            txt.font = gameFont;
            txt.fontSize = fontSize;
            txt.fontStyle = style;
            txt.color = color;
            txt.alignment = TextAnchor.MiddleCenter;
            txt.raycastTarget = false;
            return txt;
        }

        private Button CreateUIButton(string name, Transform parent, string label, Vector2 pos, Vector2 size, Color bgColor, Action onClick)
        {
            GameObject obj = new GameObject(name);
            obj.transform.SetParent(parent, false);
            RectTransform rt = obj.AddComponent<RectTransform>();
            rt.anchoredPosition = pos;
            rt.sizeDelta = size;

            Image img = obj.AddComponent<Image>();
            img.color = bgColor;
            img.raycastTarget = true;

            Button btn = obj.AddComponent<Button>();
            btn.targetGraphic = img;
            ColorBlock cb = btn.colors;
            cb.normalColor = bgColor;
            cb.highlightedColor = new Color(Mathf.Min(1f, bgColor.r * 1.35f), Mathf.Min(1f, bgColor.g * 1.35f), Mathf.Min(1f, bgColor.b * 1.35f), 1f);
            cb.pressedColor = new Color(bgColor.r * 0.7f, bgColor.g * 0.7f, bgColor.b * 0.7f, 1f);
            cb.selectedColor = bgColor;
            cb.disabledColor = new Color(0.4f, 0.4f, 0.4f, 0.5f);
            btn.colors = cb;

            Text txt = CreateUIText("Label", obj.transform, label, (int)(size.y * 0.38f), Color.white, FontStyle.Bold, Vector2.zero, size);
            txt.raycastTarget = false;

            if (onClick != null)
            {
                btn.onClick.AddListener(() =>
                {
                    Debug.Log($"[C.A.R.E. UI] Tombol '{name}' berhasil diklik!");
                    if (CareAudioManager.Instance != null) CareAudioManager.Instance.PlayTransitionSFX();
                    onClick.Invoke();
                });
            }

            return btn;
        }

        #endregion
    }

    /// <summary>
    /// Mengatur jarak antar huruf (letter spacing) pada komponen UnityEngine.UI.Text.
    /// </summary>
    public class DialogueLetterSpacing : BaseMeshEffect
    {
        [SerializeField] private float spacing = 3.5f;

        public float Spacing
        {
            get => spacing;
            set
            {
                if (Mathf.Approximately(spacing, value)) return;
                spacing = value;
                if (graphic != null) graphic.SetVerticesDirty();
            }
        }

        public override void ModifyMesh(VertexHelper vh)
        {
            if (!IsActive() || vh.currentVertCount == 0 || Mathf.Approximately(spacing, 0f))
                return;

            Text uiText = GetComponent<Text>();
            if (uiText == null) return;

            var verts = new List<UIVertex>();
            vh.GetUIVertexStream(verts);
            int quadCount = verts.Count / 6;
            if (quadCount <= 1) return;

            float lineTolerance = Mathf.Max(6f, uiText.fontSize * 0.45f);
            List<List<int>> lines = new List<List<int>>();
            List<float> lineYs = new List<float>();

            for (int q = 0; q < quadCount; q++)
            {
                int baseIdx = q * 6;
                float cy = (verts[baseIdx].position.y + verts[baseIdx + 2].position.y) * 0.5f;

                int matchedLine = -1;
                for (int l = 0; l < lineYs.Count; l++)
                {
                    if (Mathf.Abs(cy - lineYs[l]) <= lineTolerance)
                    {
                        matchedLine = l;
                        break;
                    }
                }
                if (matchedLine < 0)
                {
                    matchedLine = lines.Count;
                    lines.Add(new List<int>());
                    lineYs.Add(cy);
                }
                lines[matchedLine].Add(q);
            }

            bool isCenter = uiText.alignment == TextAnchor.UpperCenter ||
                            uiText.alignment == TextAnchor.MiddleCenter ||
                            uiText.alignment == TextAnchor.LowerCenter;
            bool isRight = uiText.alignment == TextAnchor.UpperRight ||
                           uiText.alignment == TextAnchor.MiddleRight ||
                           uiText.alignment == TextAnchor.LowerRight;

            foreach (var lineQuads in lines)
            {
                if (lineQuads.Count <= 1) continue;

                lineQuads.Sort((a, b) => verts[a * 6].position.x.CompareTo(verts[b * 6].position.x));

                float effectiveSpacing = spacing;
                Rect r = uiText.rectTransform.rect;
                if (!isCenter && !isRight)
                {
                    float maxRight = float.MinValue;
                    for (int i = 0; i < lineQuads.Count; i++)
                    {
                        float rx = verts[lineQuads[i] * 6 + 2].position.x;
                        if (rx > maxRight) maxRight = rx;
                    }
                    float availableExtra = Mathf.Max(0f, r.xMax - maxRight);
                    effectiveSpacing = Mathf.Min(spacing, availableExtra / (lineQuads.Count - 1));
                }
                else if (isCenter)
                {
                    float minLeft = float.MaxValue;
                    float maxRight = float.MinValue;
                    for (int i = 0; i < lineQuads.Count; i++)
                    {
                        float lx = verts[lineQuads[i] * 6].position.x;
                        float rx = verts[lineQuads[i] * 6 + 2].position.x;
                        if (lx < minLeft) minLeft = lx;
                        if (rx > maxRight) maxRight = rx;
                    }
                    float availableExtra = Mathf.Max(0f, Mathf.Min(minLeft - r.xMin, r.xMax - maxRight) * 2f);
                    effectiveSpacing = Mathf.Min(spacing, availableExtra / (lineQuads.Count - 1));
                }

                float totalExtra = (lineQuads.Count - 1) * effectiveSpacing;
                float alignOffset = isCenter ? -totalExtra * 0.5f : (isRight ? -totalExtra : 0f);

                for (int i = 0; i < lineQuads.Count; i++)
                {
                    float shiftX = i * effectiveSpacing + alignOffset;
                    int baseIdx = lineQuads[i] * 6;
                    for (int v = 0; v < 6; v++)
                    {
                        UIVertex vt = verts[baseIdx + v];
                        vt.position.x += shiftX;
                        verts[baseIdx + v] = vt;
                    }
                }
            }

            vh.Clear();
            vh.AddUIVertexTriangleStream(verts);
        }
    }
}
