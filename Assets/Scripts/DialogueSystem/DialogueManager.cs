using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using CARE.Story;
using CARE.Core;
using CARE.Gameplay;

namespace CARE.UI
{
    public class DialogueManager : MonoBehaviour
    {
        public static DialogueManager Instance { get; private set; }

        [Header("UI References")]
        [SerializeField] private GameObject dialoguePanel;
        [SerializeField] private Image backgroundImage;
        [SerializeField] private Text speakerNameText;
        [SerializeField] private Text dialogueBodyText;
        [SerializeField] private Image portraitImage;
        [SerializeField] private GameObject continueIndicator;
        [SerializeField] private Button continueButton;
        [SerializeField] private Button skipButton;

        [Header("Portraits")]
        [SerializeField] private Sprite penjelajahPortrait;
        [SerializeField] private Sprite sawitManPortrait;
        [SerializeField] private Sprite monyetPortrait;
        [SerializeField] private Sprite harimauPortrait;
        [SerializeField] private Sprite harimauWoundedSprite;
        [SerializeField] private Sprite harimauSadSprite;

        [Header("Speech Bubble & Avatar Layout")]
        [SerializeField] private RectTransform cardBorderRT;
        [SerializeField] private Image cardBorderImage;
        [SerializeField] private Image cardFillImage;
        [SerializeField] private Image headAvatarImage;
        [SerializeField] private Image speechTailImage;

        [Header("Scene Stage Actors")]
        [SerializeField] private Image stageActorMC;
        [SerializeField] private Image stageActorAnimal;
        [SerializeField] private Image stageActorAnimal2;

        [Header("Avatar Heads")]
        [SerializeField] private Sprite penjelajahHead;
        [SerializeField] private Sprite sawitManHead;
        [SerializeField] private Sprite monyetHead;
        [SerializeField] private Sprite harimauHead;

        [Header("Penjelajah Emotion Sprites")]
        [SerializeField] private Sprite penjelajahHeadAngry;
        [SerializeField] private Sprite penjelajahHeadShocked;
        [SerializeField] private Sprite penjelajahHeadHappy;
        [SerializeField] private Sprite penjelajahHeadNeutral;

        [SerializeField] private Sprite penjelajahBodyAngry;
        [SerializeField] private Sprite penjelajahBodyShocked;
        [SerializeField] private Sprite penjelajahBodyHappy;
        [SerializeField] private Sprite penjelajahBodyNeutral;

        [Header("Dr. Sawit Man Stage Story Sprites")]
        [SerializeField] private Sprite sawitManThrowSprite;   // doctor_sawit_man_throw (Stage 1 Intro)
        [SerializeField] private Sprite sawitManSpellSprite;   // doctor_sawit_man_spell (Stage 1 Defeat)
        [SerializeField] private Sprite sawitManFlaskUpSprite; // doctor_sawit_man_flask_up (Stage 2 Intro)
        [SerializeField] private Sprite sawitManDefaultSprite; // doctor_sawit_man (Stage 2 Defeat)
        [SerializeField] private Sprite sawitManCannonSprite;  // doctor_sawit_man_cannon (Stage 3 Intro)
        [SerializeField] private Sprite sawitManCrossedSprite; // doctor_sawit_man_crossed (Stage 3 Defeat)

        [Header("Settings")]
        [SerializeField] private float typingSpeed = 0.020f; // Dipercepat agar dialog lebih responsif & dinamis
        [SerializeField] private float agotiVoicePitch = 1.35f; // Kecepatan pitch Agoti dipercepat (dicepetin)
        [SerializeField] private float agotiVoiceVolume = 0.95f; // Volume voice Agoti diperjelas (dibanyakin)
        [SerializeField] private AudioClip typewriterSFX;
        [SerializeField] private AudioSource audioSource;

        [Header("Character Voice / Speech Tones")]
        [SerializeField] private AudioClip narratorMcTone;
        [SerializeField] private AudioClip drSawitNormalTone;
        [SerializeField] private AudioClip drSawitAngryTone;

        [Header("Agoti Boss Tones (Per Stage)")]
        [SerializeField] private AudioClip agotiStage1Tone;       // agotiText.ogg (Stage 1)
        [SerializeField] private AudioClip agotiStage2Tone;       // agotiScaredText.ogg (Stage 2)
        [SerializeField] private AudioClip agotiStage3Tone;       // agotiAngryText.ogg (Stage 3)
        [SerializeField] private AudioClip boyfriendTone;         // boyfriendText.ogg (Penjelajah / MC)
        [SerializeField] private AudioClip skipDialogSFX;         // skipDialog.ogg

        [SerializeField] private AudioSource voiceAudioSource;

        private List<DialogueLine> currentDialogueLines = new List<DialogueLine>();
        private int currentLineIndex = 0;
        private bool isTyping = false;
        private string fullCurrentText = "";
        private Action onCompleteCallback;
        private Coroutine typingCoroutine;
        private GameObject pauseModal;
        private Image pauseButtonImage;
        private Sprite boxNormalSprite;
        private Sprite boxCharacterSprite;

        public bool IsPaused { get; private set; } = false;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            if (narratorMcTone == null) narratorMcTone = Resources.Load<AudioClip>("Audio/tone/boyfriendText");

            // Audio source for clicks / SFX
            if (audioSource == null)
            {
                audioSource = GetComponent<AudioSource>();
                if (audioSource == null) audioSource = gameObject.AddComponent<AudioSource>();
                audioSource.playOnAwake = false;
                audioSource.spatialBlend = 0f;
            }

            // Audio source dedicated to character voice tones
            if (voiceAudioSource == null)
            {
                AudioSource[] sources = GetComponents<AudioSource>();
                if (sources.Length > 1)
                {
                    voiceAudioSource = sources[1];
                }
                else
                {
                    voiceAudioSource = gameObject.AddComponent<AudioSource>();
                }
                voiceAudioSource.playOnAwake = false;
                voiceAudioSource.spatialBlend = 0f;
                voiceAudioSource.loop = true;
            }

            // Auto-load portraits if not assigned
            if (penjelajahPortrait == null) penjelajahPortrait = Resources.Load<Sprite>("Character/Karakter_Utama");
            if (penjelajahPortrait == null) penjelajahPortrait = Resources.Load<Sprite>("Character/penjelajah");
            if (penjelajahPortrait == null) penjelajahPortrait = Resources.Load<Sprite>("TemporaryAssets/Characters/penjelajah_portrait");

            if (sawitManPortrait == null) sawitManPortrait = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_portrait");

            if (monyetPortrait == null) monyetPortrait = Resources.Load<Sprite>("Animalia/MonyetKesakitan");
            if (monyetPortrait == null) monyetPortrait = Resources.Load<Sprite>("TemporaryAssets/Characters/monyet_terdampak");

            if (harimauPortrait == null) harimauPortrait = Resources.Load<Sprite>("Animalia/HarimauSumateraKesakitan");
            if (harimauPortrait == null) harimauPortrait = Resources.Load<Sprite>("TemporaryAssets/Characters/harimau_terdampak");
            if (harimauWoundedSprite == null) harimauWoundedSprite = Resources.Load<Sprite>("FigmaUI/Harimau Sumatera Kesakitan") ?? Resources.Load<Sprite>("Animalia/HarimauSumateraKesakitan");
            if (harimauSadSprite == null) harimauSadSprite = Resources.Load<Sprite>("FigmaUI/Harimau Sumatera Sedih") ?? Resources.Load<Sprite>("Animalia/HarimauSumateraSedih");

            // Auto-load avatar head sprites ("ada kepala gitu")
            if (penjelajahHead == null) penjelajahHead = Resources.Load<Sprite>("FigmaUI/Kepala Karakter_neutral") ?? Resources.Load<Sprite>("FigmaUI/Kepala Karakter") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_neutral");
            if (penjelajahHeadAngry == null) penjelajahHeadAngry = Resources.Load<Sprite>("FigmaUI/Kepala Karakter_angry") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_angry");
            if (penjelajahHeadShocked == null) penjelajahHeadShocked = Resources.Load<Sprite>("FigmaUI/Kepala Karakter_shocked") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_shocked");
            if (penjelajahHeadHappy == null) penjelajahHeadHappy = Resources.Load<Sprite>("FigmaUI/Kepala Karakter_happy") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_happy");
            if (penjelajahHeadNeutral == null) penjelajahHeadNeutral = penjelajahHead;

            if (penjelajahBodyAngry == null) penjelajahBodyAngry = Resources.Load<Sprite>("Character/penjelajah_angry");
            if (penjelajahBodyShocked == null) penjelajahBodyShocked = Resources.Load<Sprite>("Character/penjelajah_shocked");
            if (penjelajahBodyHappy == null) penjelajahBodyHappy = Resources.Load<Sprite>("Character/penjelajah_happy");
            if (penjelajahBodyNeutral == null) penjelajahBodyNeutral = Resources.Load<Sprite>("Character/penjelajah_neutral") ?? Resources.Load<Sprite>("Character/penjelajah");

            if (sawitManHead == null) sawitManHead = Resources.Load<Sprite>("TemporaryAssets/Characters/sawit_man_head");
            if (monyetHead == null) monyetHead = Resources.Load<Sprite>("Animalia/monyet_head");
            if (harimauHead == null) harimauHead = Resources.Load<Sprite>("Animalia/harimau_head");
            if (typewriterSFX == null) typewriterSFX = Resources.Load<AudioClip>("Audio/sfx_click");

            // Auto-load Dr. Sawit Man dynamic stage story poses
            if (sawitManThrowSprite == null) sawitManThrowSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_throw");
            if (sawitManSpellSprite == null) sawitManSpellSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_spell");
            if (sawitManFlaskUpSprite == null) sawitManFlaskUpSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_flask_up");
            if (sawitManDefaultSprite == null) sawitManDefaultSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");
            if (sawitManCannonSprite == null) sawitManCannonSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_cannon");
            if (sawitManCrossedSprite == null) sawitManCrossedSprite = Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_crossed");

            // Auto-load Agoti Boss speech tone clips for each stage
            if (agotiStage1Tone == null)
            {
                agotiStage1Tone = Resources.Load<AudioClip>("Audio/tone/agotiText")
                               ?? Resources.Load<AudioClip>("Audio/tone/agotitext");
            }
            if (agotiStage2Tone == null)
            {
                agotiStage2Tone = Resources.Load<AudioClip>("Audio/tone/agotiScaredText")
                               ?? Resources.Load<AudioClip>("Audio/tone/agotiscaredtext");
            }
            if (agotiStage3Tone == null)
            {
                agotiStage3Tone = Resources.Load<AudioClip>("Audio/tone/agotiAngryText")
                               ?? Resources.Load<AudioClip>("Audio/tone/agotiangrytext");
            }
            if (boyfriendTone == null)
            {
                boyfriendTone = Resources.Load<AudioClip>("Audio/tone/boyfriendText")
                             ?? Resources.Load<AudioClip>("Audio/tone/boyfriendtext");
            }
            if (skipDialogSFX == null)
            {
                skipDialogSFX = Resources.Load<AudioClip>("Audio/tone/skipDialog")
                             ?? Resources.Load<AudioClip>("Audio/tone/skipdialog");
            }

            if (continueButton != null)
            {
                continueButton.onClick.AddListener(OnContinuePressed);
            }

            // Hide on start
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        public void SetupUI(GameObject panel, Text speaker, Text body, Image portrait, Button btn, GameObject indicator = null, Image bg = null, Button skipBtn = null)
        {
            dialoguePanel = panel;
            speakerNameText = speaker;
            dialogueBodyText = body;
            portraitImage = portrait;
            continueButton = btn;
            continueIndicator = indicator;
            skipButton = skipBtn;
            if (bg != null) backgroundImage = bg;
            else if (panel != null) backgroundImage = panel.GetComponent<Image>();

            // Terapkan font Lilita One
            Font f = Match3CombatManager.GetGameFont();
            if (f != null)
            {
                if (speakerNameText != null) speakerNameText.font = f;
                if (dialogueBodyText != null) dialogueBodyText.font = f;
            }

            if (continueButton != null)
            {
                continueButton.onClick.RemoveAllListeners();
                continueButton.onClick.AddListener(OnContinuePressed);
            }
            if (skipButton != null)
            {
                skipButton.onClick.RemoveAllListeners();
                skipButton.onClick.AddListener(SkipDialogue);
            }
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        public void SkipDialogue()
        {
            Debug.Log("[DialogueManager] SkipDialogue dipanggil oleh pemain. Mengakhiri seluruh narasi.");
            IsPaused = false;
            if (pauseModal != null) pauseModal.SetActive(false);
            StopVoiceTone(); // Hentikan tone suara saat ini seketika
            if (skipDialogSFX != null && audioSource != null)
            {
                float sfxVol = CARE.Audio.CareAudioManager.Instance != null ? CARE.Audio.CareAudioManager.Instance.VoiceVolume : 1f;
                audioSource.PlayOneShot(skipDialogSFX, 0.75f * sfxVol);
            }
            EndDialogue();
        }

        public void SetupPauseModal(GameObject modal, Image pauseBtnImg = null)
        {
            pauseModal = modal;
            pauseButtonImage = pauseBtnImg;
            if (pauseModal != null) pauseModal.SetActive(false);
        }

        public void TogglePause()
        {
            SetPaused(!IsPaused);
        }

        public void SetPaused(bool paused)
        {
            if (dialoguePanel == null || !dialoguePanel.activeSelf) return;
            IsPaused = paused;
            if (pauseModal != null) pauseModal.SetActive(IsPaused);

            if (IsPaused)
            {
                if (voiceAudioSource != null && voiceAudioSource.isPlaying)
                {
                    voiceAudioSource.Pause();
                }
            }
            else
            {
                if (isTyping && voiceAudioSource != null && voiceAudioSource.clip != null)
                {
                    voiceAudioSource.UnPause();
                }
            }
        }

        public void CancelDialogue()
        {
            IsPaused = false;
            if (pauseModal != null) pauseModal.SetActive(false);
            StopVoiceTone();
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
            isTyping = false;
            onCompleteCallback = null;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
        }

        public void SetupSpeechBubbleUI(
            RectTransform cardRT,
            Image cardBorder,
            Image cardFill,
            Image headImg,
            Image tailImg,
            Image actorMC,
            Image actorAnimal,
            Image actorAnimal2)
        {
            cardBorderRT = cardRT;
            cardBorderImage = cardBorder;
            cardFillImage = cardFill;
            headAvatarImage = headImg;
            speechTailImage = tailImg;
            stageActorMC = actorMC;
            stageActorAnimal = actorAnimal;
            stageActorAnimal2 = actorAnimal2;
        }

        public void SetBackground(Sprite bg)
        {
            if (backgroundImage != null && bg != null)
            {
                backgroundImage.sprite = bg;
                backgroundImage.color = Color.white;
            }
        }

        /// <summary>
        /// Memulai urutan dialog berdasarkan list DialogueLine.
        /// </summary>
        public void StartDialogue(List<DialogueLine> lines, Action onComplete = null)
        {
            if (lines == null || lines.Count == 0) return;

            StopVoiceTone();
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
            isTyping = false;

            currentDialogueLines = new List<DialogueLine>(lines);
            currentLineIndex = 0;
            onCompleteCallback = onComplete;

            if (dialoguePanel != null) dialoguePanel.SetActive(true);
            DisplayCurrentLine();
        }

        private void DisplayCurrentLine()
        {
            StopVoiceTone(); // Hentikan sisa tone audio baris sebelumnya agar tidak tabrakan

            if (currentLineIndex >= currentDialogueLines.Count)
            {
                EndDialogue();
                return;
            }

            DialogueLine line = currentDialogueLines[currentLineIndex];
            fullCurrentText = line.text;

            // Set Speaker Name
            if (speakerNameText != null)
            {
                speakerNameText.text = line.speaker;
                if (speakerNameText.transform.parent != null && speakerNameText.transform.parent.name == "SpeakerBadge")
                {
                    bool showBadge = !string.IsNullOrEmpty(line.speaker) && line.speaker != "NARATOR" && line.backgroundKey != "color_maroon";
                    speakerNameText.transform.parent.gameObject.SetActive(showBadge);
                }
            }

            bool isMaroon = (line.backgroundKey == "color_maroon");

            if (skipButton != null)
            {
                skipButton.gameObject.SetActive(!isMaroon);
            }

            // Jika background sudah memiliki gambar Tombol Pause bawaan (hanya background-fight-dr-sawit),
            // buat overlay BtnPauseStory transparan agar tidak menumpuk ganda.
            if (pauseButtonImage != null)
            {
                bool hasBakedPause = !string.IsNullOrEmpty(line.backgroundKey) && line.backgroundKey.Contains("background-fight-dr-sawit");
                pauseButtonImage.color = hasBakedPause ? Color.clear : Color.white;
            }

            // Background handling
            if (isMaroon)
            {
                if (backgroundImage != null)
                {
                    backgroundImage.sprite = null;
                    backgroundImage.color = new Color(0.13f, 0.04f, 0.04f, 1f); // #210909 dark maroon
                }
            }
            else if (!string.IsNullOrEmpty(line.backgroundKey))
            {
                string bgKey = line.backgroundKey;
                if (bgKey.EndsWith(".png") || bgKey.EndsWith(".jpg") || bgKey.EndsWith(".jpeg"))
                {
                    bgKey = System.IO.Path.ChangeExtension(bgKey, null);
                }
                Sprite bgSprite = null;
                if (bgKey.Contains("BackgroundOpening") || bgKey.Contains("Background Opening"))
                {
                    bgSprite = Resources.Load<Sprite>("FigmaUI/Concept/background-story");
                }
                if (bgSprite == null) bgSprite = Resources.Load<Sprite>(bgKey);
                if (bgSprite != null)
                {
                    if (backgroundImage == null && dialoguePanel != null)
                    {
                        backgroundImage = dialoguePanel.GetComponent<Image>();
                    }
                    if (backgroundImage != null)
                    {
                        backgroundImage.sprite = bgSprite;
                        backgroundImage.color = Color.white;
                    }
                }
            }

            // Head Avatar handling ("ada kepala gitu", khusus Dr. Sawit Man gunakan pose penuh dinamis)
            bool hasHead = !isMaroon && !string.IsNullOrEmpty(line.portraitKey) && line.portraitKey != "none" && line.speaker != "NARATOR";
            if (headAvatarImage != null)
            {
                if (hasHead)
                {
                    headAvatarImage.gameObject.SetActive(true);
                    headAvatarImage.preserveAspect = true;
                    if (line.portraitKey.StartsWith("penjelajah") || line.speaker.Contains("PENJELAJAH")) headAvatarImage.sprite = GetPenjelajahHeadSprite(line);
                    else if (line.portraitKey == "sawit_man") headAvatarImage.sprite = GetSawitManStorySprite(line);
                    else if (line.portraitKey == "monyet") headAvatarImage.sprite = monyetHead != null ? monyetHead : monyetPortrait;
                    else if (line.portraitKey == "harimau") headAvatarImage.sprite = harimauHead != null ? harimauHead : harimauPortrait;
                    else headAvatarImage.sprite = GetPenjelajahHeadSprite(line);
                }
                else
                {
                    headAvatarImage.gameObject.SetActive(false);
                }
            }

            // Speech Bubble Pointer Tail
            if (speechTailImage != null)
            {
                speechTailImage.gameObject.SetActive(hasHead);
            }

            // Positioning of Speech Card and Head Avatar (Top vs Bottom vs Center)
            if (cardBorderRT != null)
            {
                if (isMaroon)
                {
                    // Center Card: Borderless, centered text on dark maroon
                    cardBorderRT.anchorMin = new Vector2(0.10f, 0.30f);
                    cardBorderRT.anchorMax = new Vector2(0.90f, 0.70f);
                    cardBorderRT.offsetMin = Vector2.zero;
                    cardBorderRT.offsetMax = Vector2.zero;

                    if (cardBorderImage != null) cardBorderImage.color = Color.clear;
                    if (cardFillImage != null) cardFillImage.color = Color.clear;

                    if (dialogueBodyText != null)
                    {
                        dialogueBodyText.color = Color.white;
                        dialogueBodyText.alignment = TextAnchor.MiddleCenter;
                        dialogueBodyText.fontSize = (line.text == "PERJALANAN DIMULAI!") ? 54 : 36;
                    }
                }
                else
                {
                    if (cardBorderImage != null)
                    {
                        if (boxNormalSprite == null) boxNormalSprite = Resources.Load<Sprite>("FigmaUI/Box");
                        if (boxCharacterSprite == null) boxCharacterSprite = Resources.Load<Sprite>("FigmaUI/Box Karakter Ngomong");
                        Sprite targetBox = hasHead ? (boxCharacterSprite ?? boxNormalSprite) : (boxNormalSprite ?? boxCharacterSprite);
                        if (targetBox != null) cardBorderImage.sprite = targetBox;
                        cardBorderImage.color = (cardBorderImage.sprite != null) ? Color.white : new Color(0.88f, 0.48f, 0.48f, 1f);
                    }
                    if (cardFillImage != null)
                        cardFillImage.color = (cardBorderImage != null && cardBorderImage.sprite != null) ? Color.clear : Color.white;

                    if (dialogueBodyText != null)
                    {
                        dialogueBodyText.color = new Color(0.36f, 0.04f, 0.04f, 1f); // #5C0A0A dark maroon
                        dialogueBodyText.alignment = TextAnchor.MiddleLeft;
                        dialogueBodyText.fontSize = 34;
                    }

                    if (line.cardPosition == "top")
                    {
                        // Speech Bubble at TOP (so it doesn't cover animals on the ground)
                        cardBorderRT.anchorMin = new Vector2(hasHead ? 0.22f : 0.05f, 0.63f);
                        cardBorderRT.anchorMax = new Vector2(0.95f, 0.94f);
                        cardBorderRT.offsetMin = Vector2.zero;
                        cardBorderRT.offsetMax = Vector2.zero;

                        if (headAvatarImage != null)
                        {
                            headAvatarImage.preserveAspect = true;
                            RectTransform hRT = headAvatarImage.rectTransform;
                            if (line.portraitKey == "sawit_man")
                            {
                                hRT.anchorMin = new Vector2(0.02f, 0.60f);
                                hRT.anchorMax = new Vector2(0.21f, 0.96f);
                            }
                            else
                            {
                                hRT.anchorMin = new Vector2(0.04f, 0.63f);
                                hRT.anchorMax = new Vector2(0.20f, 0.94f);
                            }
                            hRT.offsetMin = Vector2.zero;
                            hRT.offsetMax = Vector2.zero;
                        }
                    }
                    else
                    {
                        // Speech Bubble at BOTTOM (Scene 01, Scene 03)
                        cardBorderRT.anchorMin = new Vector2(hasHead ? 0.22f : 0.05f, 0.06f);
                        cardBorderRT.anchorMax = new Vector2(0.95f, 0.37f);
                        cardBorderRT.offsetMin = Vector2.zero;
                        cardBorderRT.offsetMax = Vector2.zero;

                        if (headAvatarImage != null)
                        {
                            headAvatarImage.preserveAspect = true;
                            RectTransform hRT = headAvatarImage.rectTransform;
                            if (line.portraitKey == "sawit_man")
                            {
                                hRT.anchorMin = new Vector2(0.02f, 0.05f);
                                hRT.anchorMax = new Vector2(0.21f, 0.42f);
                            }
                            else
                            {
                                hRT.anchorMin = new Vector2(0.04f, 0.06f);
                                hRT.anchorMax = new Vector2(0.20f, 0.37f);
                            }
                            hRT.offsetMin = Vector2.zero;
                            hRT.offsetMax = Vector2.zero;
                        }
                    }
                }
            }

            // Stage Actors (Chibi MC, Harimau, Monyet/Orangutan in scene)
            if (stageActorMC != null)
            {
                stageActorMC.gameObject.SetActive(!isMaroon && (line.stageActor == "mc" || line.stageActor == "both"));
                if (stageActorMC.gameObject.activeSelf)
                {
                    Sprite s = GetPenjelajahBodySprite(line);
                    if (s != null) stageActorMC.sprite = s;
                }
            }
            if (stageActorAnimal != null)
            {
                stageActorAnimal.gameObject.SetActive(!isMaroon && (line.stageActor == "animal" || line.stageActor == "both"));
                if (stageActorAnimal.gameObject.activeSelf)
                {
                    string lowerTxt = (line.text ?? "").ToLowerInvariant();
                    bool useSad = lowerTxt.Contains("terganggu") || lowerTxt.Contains("berlindung") || lowerTxt.Contains("menjauh") || lowerTxt.Contains("pertolongan");
                    Sprite tigerSp = useSad ? (harimauSadSprite ?? harimauWoundedSprite) : (harimauWoundedSprite ?? harimauSadSprite);
                    if (tigerSp != null) stageActorAnimal.sprite = tigerSp;
                }
            }
            if (stageActorAnimal2 != null) stageActorAnimal2.gameObject.SetActive(!isMaroon && (line.stageActor == "both"));

            // Classic Full Portrait fallback if head avatar is not used
            if (portraitImage != null && headAvatarImage == null)
            {
                if (line.portraitKey.StartsWith("penjelajah") || line.speaker.Contains("PENJELAJAH"))
                {
                    portraitImage.gameObject.SetActive(true);
                    portraitImage.sprite = GetPenjelajahHeadSprite(line);
                }
                else if (line.portraitKey == "sawit_man")
                {
                    portraitImage.gameObject.SetActive(true);
                    portraitImage.sprite = GetSawitManStorySprite(line);
                }
                else if (line.portraitKey == "monyet" && monyetPortrait != null)
                {
                    portraitImage.gameObject.SetActive(true);
                    portraitImage.sprite = monyetPortrait;
                }
                else if (line.portraitKey == "harimau" && harimauPortrait != null)
                {
                    portraitImage.gameObject.SetActive(true);
                    portraitImage.sprite = harimauPortrait;
                }
                else
                {
                    portraitImage.gameObject.SetActive(false);
                }
            }

            // SFX Cue handling
            if (!string.IsNullOrEmpty(line.sfxCue) && CARE.Audio.CareAudioManager.Instance != null)
            {
                if (line.sfxCue.Contains("fire")) CARE.Audio.CareAudioManager.Instance.PlayFireAmbience();
                else if (line.sfxCue.Contains("nature") || line.sfxCue.Contains("morning")) CARE.Audio.CareAudioManager.Instance.PlayMorningAmbience();
                else if (line.sfxCue.Contains("bell") || line.sfxCue.Contains("item")) CARE.Audio.CareAudioManager.Instance.PlayItemFoundSFX();
            }

            if (continueIndicator != null) continueIndicator.SetActive(false);

            if (typingCoroutine != null) StopCoroutine(typingCoroutine);
            typingCoroutine = StartCoroutine(TypeText(line));
        }

        /// <summary>
        /// Mendapatkan Sprite Dr. Sawit Man sesuai alur cerita (tanpa avatar kepala terpotong):
        /// - Masuk story gameplay 1: doctor_sawit_man_throw
        /// - Selesai gameplay 1: doctor_sawit_man_spell
        /// - Sebelum gameplay 2: doctor_sawit_man_flask_up
        /// - Selesai gameplay 2: doctor_sawit_man
        /// - Sebelum gameplay 3: doctor_sawit_man_cannon
        /// - Selesai gameplay 3: doctor_sawit_man_crossed
        /// </summary>
        public Sprite GetSawitManStorySprite(DialogueLine line = null)
        {
            // 1. Cek dari daftar baris dialog aktif
            if (currentDialogueLines != null && currentDialogueLines.Count > 0)
            {
                var first = currentDialogueLines[0];
                if (CareStoryDatabase.BossStage1_Intro != null && CareStoryDatabase.BossStage1_Intro.Count > 0 && first == CareStoryDatabase.BossStage1_Intro[0])
                    return sawitManThrowSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_throw");
                if (CareStoryDatabase.BossStage1_Defeat != null && CareStoryDatabase.BossStage1_Defeat.Count > 0 && first == CareStoryDatabase.BossStage1_Defeat[0])
                    return sawitManSpellSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_spell");

                if (CareStoryDatabase.BossStage2_Intro != null && CareStoryDatabase.BossStage2_Intro.Count > 0 && first == CareStoryDatabase.BossStage2_Intro[0])
                    return sawitManFlaskUpSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_flask_up");
                if (CareStoryDatabase.BossStage2_Defeat != null && CareStoryDatabase.BossStage2_Defeat.Count > 0 && first == CareStoryDatabase.BossStage2_Defeat[0])
                    return sawitManDefaultSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");

                if (CareStoryDatabase.BossStage3_Intro != null && CareStoryDatabase.BossStage3_Intro.Count > 0 && first == CareStoryDatabase.BossStage3_Intro[0])
                    return sawitManCannonSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_cannon");
                if (CareStoryDatabase.BossStage3_Defeat != null && CareStoryDatabase.BossStage3_Defeat.Count > 0 && first == CareStoryDatabase.BossStage3_Defeat[0])
                    return sawitManCrossedSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_crossed");
            }

            // 2. Fallback cek dari teks kalimat dialog spesifik
            if (line != null && !string.IsNullOrEmpty(line.text))
            {
                string t = line.text;
                if (t.Contains("mengumpulkan cukup banyak catatan") || t.Contains("sebagian kecil dari persoalan"))
                    return sawitManThrowSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_throw");
                if (t.Contains("belum memahami seluruh ceritanya"))
                    return sawitManSpellSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_spell");

                if (t.Contains("masih mengikuti jejak itu") || t.Contains("Satu kawasan yang rusak"))
                    return sawitManFlaskUpSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_flask_up");
                if (t.Contains("semakin dekat, tetapi masih ada satu bagian"))
                    return sawitManDefaultSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man");

                if (t.Contains("sampai sejauh ini") || t.Contains("pembukaan lahan akan memberi keuntungan") || t.Contains("tidak bisa menyangkal catatan"))
                    return sawitManCannonSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_cannon");
                if (t.Contains("mengakui bahwa tindakanku") || t.Contains("bersedia menyerahkan informasi"))
                    return sawitManCrossedSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_crossed");
            }

            // 3. Fallback berdasarkan stage number
            int stage = GetCurrentStageNumber(line);
            if (stage == 1) return sawitManThrowSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_throw");
            if (stage == 2) return sawitManFlaskUpSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_flask_up");
            return sawitManCannonSprite ?? Resources.Load<Sprite>("TemporaryAssets/Characters/doctor_sawit_man_cannon");
        }

        /// <summary>
        /// Mendapatkan Sprite Kepala Avatar Penjelajah sesuai emosi kontekstual percakapan:
        /// - angry: Konfrontasi dengan Dr. Sawit Man / protes perusakan hutan
        /// - shocked: Melihat hutan hangus terbakar dan satwa menderita
        /// - happy: Satwa berhasil diselamatkan / kemenangan stage / semangat restorasi
        /// - neutral: Menenangkan satwa, pengamatan tenang, dan analisis bukti
        /// </summary>
        public Sprite GetPenjelajahHeadSprite(DialogueLine line = null)
        {
            string emotion = DeterminePenjelajahEmotion(line);
            switch (emotion)
            {
                case "angry":
                    return penjelajahHeadAngry ?? Resources.Load<Sprite>("FigmaUI/Kepala Karakter_angry") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_angry");
                case "shocked":
                    return penjelajahHeadShocked ?? Resources.Load<Sprite>("FigmaUI/Kepala Karakter_shocked") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_shocked");
                case "happy":
                    return penjelajahHeadHappy ?? Resources.Load<Sprite>("FigmaUI/Kepala Karakter_happy") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_happy");
                default:
                    return penjelajahHeadNeutral ?? penjelajahHead ?? Resources.Load<Sprite>("FigmaUI/Kepala Karakter_neutral") ?? Resources.Load<Sprite>("Character/penjelajah_portrait_neutral");
            }
        }

        /// <summary>
        /// Mendapatkan Sprite Tubuh Penuh Penjelajah (Chibi/Stage Actor) sesuai emosi kontekstual.
        /// </summary>
        public Sprite GetPenjelajahBodySprite(DialogueLine line = null)
        {
            string emotion = DeterminePenjelajahEmotion(line);
            switch (emotion)
            {
                case "angry":
                    return penjelajahBodyAngry ?? Resources.Load<Sprite>("Character/penjelajah_angry");
                case "shocked":
                    return penjelajahBodyShocked ?? Resources.Load<Sprite>("Character/penjelajah_shocked");
                case "happy":
                    return penjelajahBodyHappy ?? Resources.Load<Sprite>("Character/penjelajah_happy");
                default:
                    return penjelajahBodyNeutral ?? Resources.Load<Sprite>("Character/penjelajah_neutral") ?? Resources.Load<Sprite>("Character/penjelajah");
            }
        }

        /// <summary>
        /// Menganalisis skrip percakapan dan menentukan ekspresi emosi yang paling tepat bagi Penjelajah.
        /// </summary>
        public string DeterminePenjelajahEmotion(DialogueLine line)
        {
            if (line == null) return "neutral";

            // 1. Cek langsung portraitKey jika ada spesifikasi emosi eksplisit
            string key = (line.portraitKey ?? "").ToLowerInvariant();
            if (key.Contains("angry") || key.Contains("marah")) return "angry";
            if (key.Contains("shock") || key.Contains("kaget") || key.Contains("sedih") || key.Contains("cemas")) return "shocked";
            if (key.Contains("happy") || key.Contains("senang") || key.Contains("semangat")) return "happy";
            if (key.Contains("neutral") || key.Contains("serius")) return "neutral";

            // 2. Analisis berbasis teks naratif percakapan
            string text = (line.text ?? "").ToLowerInvariant();
            if (text.Contains("parah dari yang kubayangkan") || text.Contains("terbakar") || text.Contains("asap") || text.Contains("hancur") || text.Contains("terluka"))
                return "shocked";
            if (text.Contains("pembukaan lahan secara paksa") || text.Contains("tidak bisa dianggap sebagai hal biasa") || 
                text.Contains("tidak akan mengabaikan") || text.Contains("tidak datang tanpa bukti") || 
                text.Contains("tidak bertanggung jawab") || text.Contains("merusak") || text.Contains("siapa yang bertanggung jawab"))
                return "angry";
            if (text.Contains("memutuskan untuk membantu") || text.Contains("terus menelusuri") || 
                text.Contains("mencari bagian yang belum") || text.Contains("berhasil") || 
                text.Contains("menjaga lingkungan memiliki arti") || text.Contains("mulailah dengan peduli") || text.Contains("aman bersama kami"))
                return "happy";
            if (text.Contains("tenang") || text.Contains("tidak akan menyakitimu") || text.Contains("mengakui kesalahan") || text.Contains("pulih"))
                return "neutral";

            // 3. Fallback berdasarkan Scene atau posisi dialog aktif
            if (currentDialogueLines != null && currentDialogueLines.Count > 0)
            {
                var first = currentDialogueLines[0];
                if (CareStoryDatabase.Scene03_PenjelajahTiba != null && CareStoryDatabase.Scene03_PenjelajahTiba.Count > 0 && first == CareStoryDatabase.Scene03_PenjelajahTiba[0]) return "shocked";
                if (CareStoryDatabase.Scene04_SatwaTerluka != null && CareStoryDatabase.Scene04_SatwaTerluka.Count > 0 && first == CareStoryDatabase.Scene04_SatwaTerluka[0]) return "neutral";
                if (CareStoryDatabase.Scene05_MisiDimulai != null && CareStoryDatabase.Scene05_MisiDimulai.Count > 0 && first == CareStoryDatabase.Scene05_MisiDimulai[0]) return "happy";
                if (CareStoryDatabase.BossStage1_Intro != null && CareStoryDatabase.BossStage1_Intro.Count > 0 && first == CareStoryDatabase.BossStage1_Intro[0]) return "angry";
                if (CareStoryDatabase.BossStage1_Defeat != null && CareStoryDatabase.BossStage1_Defeat.Count > 0 && first == CareStoryDatabase.BossStage1_Defeat[0]) return "happy";
                if (CareStoryDatabase.BossStage2_Intro != null && CareStoryDatabase.BossStage2_Intro.Count > 0 && first == CareStoryDatabase.BossStage2_Intro[0]) return "angry";
                if (CareStoryDatabase.BossStage2_Defeat != null && CareStoryDatabase.BossStage2_Defeat.Count > 0 && first == CareStoryDatabase.BossStage2_Defeat[0]) return "happy";
                if (CareStoryDatabase.BossStage3_Intro != null && CareStoryDatabase.BossStage3_Intro.Count > 0 && first == CareStoryDatabase.BossStage3_Intro[0]) return "angry";
                if (CareStoryDatabase.BossStage3_Defeat != null && CareStoryDatabase.BossStage3_Defeat.Count > 0 && first == CareStoryDatabase.BossStage3_Defeat[0]) return "neutral";
                if (CareStoryDatabase.Ending_Scene != null && CareStoryDatabase.Ending_Scene.Count > 0 && first == CareStoryDatabase.Ending_Scene[0]) return "happy";
            }

            return "neutral";
        }

        /// <summary>
        /// Menentukan AudioClip voice tone yang cocok untuk baris percakapan saat ini.
        /// Khusus Boss (Dr. Sawit Man):
        /// - Stage 1: agotiText (nada Agoti normal)
        /// - Stage 2: agotiScaredText (nada Agoti cemas/terancam)
        /// - Stage 3: agotiAngryText (nada Agoti marah/konfrontasi puncak)
        /// Penjelajah (MC), Narator, dan UI Petunjuk: null (hanya typewriterSFX agar hening & tidak ada suara gumaman di background)
        /// </summary>
        private AudioClip GetToneForLine(DialogueLine line)
        {
            if (line == null) return null;

            string speaker = (line.speaker ?? "").ToUpperInvariant();
            string portrait = (line.portraitKey ?? "").ToLowerInvariant();

            bool isSawitMan = speaker.Contains("SAWIT") || speaker.Contains("DOCTOR") || portrait == "sawit_man";

            if (isSawitMan)
            {
                int stage = GetCurrentStageNumber(line);
                if (stage == 1)
                {
                    return agotiStage1Tone;
                }
                else if (stage == 2)
                {
                    return agotiStage2Tone;
                }
                else // Stage 3
                {
                    return agotiStage3Tone;
                }
            }

            if (line.backgroundKey == "color_maroon")
            {
                return null; // Black/maroon cutscene menggunakan typing keyboard SFX
            }

            bool isMC = speaker.Contains("PENJELAJAH") || portrait.StartsWith("penjelajah");
            if (isMC)
            {
                return narratorMcTone;
            }

            return null;
        }

        /// <summary>
        /// Mendapatkan nomor stage saat ini untuk penyesuaian suara tone Boss.
        /// </summary>
        public int GetCurrentStageNumber(DialogueLine line = null)
        {
            // 1. Cek isi teks dialog spesifik jika ada
            if (line != null && !string.IsNullOrEmpty(line.text))
            {
                string t = line.text;
                if (t.Contains("mengumpulkan cukup banyak catatan") || t.Contains("belum memahami seluruh ceritanya")) return 1;
                if (t.Contains("masih mengikuti jejak itu") || t.Contains("semakin dekat, tetapi masih ada satu bagian")) return 2;
                if (t.Contains("sampai sejauh ini. Apa lagi") || t.Contains("mengakui bahwa tindakanku") || t.Contains("bersedia menyerahkan informasi")) return 3;
            }

            // 2. Cek alur GameFlowManager
            if (GameFlowManager.Instance != null && GameFlowManager.Instance.currentStage > 0)
            {
                return GameFlowManager.Instance.currentStage;
            }

            // 3. Cek local storage progress
            if (CARE.Data.CareSaveManager.Instance != null && CARE.Data.CareSaveManager.Instance.CurrentStage > 0)
            {
                return CARE.Data.CareSaveManager.Instance.CurrentStage;
            }

            // 4. Cek referensi daftar dialog boss yang sedang berjalan
            if (currentDialogueLines != null && currentDialogueLines.Count > 0)
            {
                var first = currentDialogueLines[0];
                if (CareStoryDatabase.BossStage1_Intro != null && CareStoryDatabase.BossStage1_Intro.Count > 0 && first == CareStoryDatabase.BossStage1_Intro[0]) return 1;
                if (CareStoryDatabase.BossStage1_Defeat != null && CareStoryDatabase.BossStage1_Defeat.Count > 0 && first == CareStoryDatabase.BossStage1_Defeat[0]) return 1;

                if (CareStoryDatabase.BossStage2_Intro != null && CareStoryDatabase.BossStage2_Intro.Count > 0 && first == CareStoryDatabase.BossStage2_Intro[0]) return 2;
                if (CareStoryDatabase.BossStage2_Defeat != null && CareStoryDatabase.BossStage2_Defeat.Count > 0 && first == CareStoryDatabase.BossStage2_Defeat[0]) return 2;

                if (CareStoryDatabase.BossStage3_Intro != null && CareStoryDatabase.BossStage3_Intro.Count > 0 && first == CareStoryDatabase.BossStage3_Intro[0]) return 3;
                if (CareStoryDatabase.BossStage3_Defeat != null && CareStoryDatabase.BossStage3_Defeat.Count > 0 && first == CareStoryDatabase.BossStage3_Defeat[0]) return 3;
            }

            return 1;
        }

        private void StartVoiceTone(AudioClip toneClip, bool isAgoti = false)
        {
            if (voiceAudioSource == null) return;

            // Jika tidak ada toneClip (misal Narator), hentikan total voice source agar hening
            if (toneClip == null)
            {
                StopVoiceTone();
                return;
            }

            // Hentikan suara sebelumnya sebelum berganti ke klip baru
            StopVoiceTone();

            float sfxScale = CARE.Audio.CareAudioManager.Instance != null ? CARE.Audio.CareAudioManager.Instance.VoiceVolume : 1f;
            voiceAudioSource.clip = toneClip;
            voiceAudioSource.time = 0f;
            voiceAudioSource.volume = (isAgoti ? agotiVoiceVolume : 0.85f) * sfxScale;
            voiceAudioSource.pitch = isAgoti ? agotiVoicePitch : 1.0f; // Dicepetin pitch-nya saat Agoti berbicara
            voiceAudioSource.loop = true;
            voiceAudioSource.Play();
        }

        private void StopVoiceTone()
        {
            if (voiceAudioSource != null)
            {
                if (voiceAudioSource.isPlaying)
                {
                    voiceAudioSource.Stop();
                }
                voiceAudioSource.loop = false;
                voiceAudioSource.clip = null; // Kosongkan agar buffer audio tidak bocor ke baris dialog berikutnya
                voiceAudioSource.time = 0f;
                voiceAudioSource.pitch = 1.0f; // Reset pitch kembali normal
            }
        }

        private IEnumerator TypeText(DialogueLine line)
        {
            isTyping = true;
            if (dialogueBodyText != null) dialogueBodyText.text = "";

            AudioClip toneClip = GetToneForLine(line);
            string speaker = (line != null && line.speaker != null) ? line.speaker.ToUpperInvariant() : "";
            string portrait = (line != null && line.portraitKey != null) ? line.portraitKey.ToLowerInvariant() : "";
            bool isBoss = speaker.Contains("SAWIT") || speaker.Contains("DOCTOR") || portrait == "sawit_man";

            StartVoiceTone(toneClip, isBoss);

            string text = line != null ? line.text : "";
            for (int i = 0; i < text.Length; i++)
            {
                while (IsPaused)
                {
                    yield return null;
                }

                char c = text[i];
                if (dialogueBodyText != null)
                {
                    dialogueBodyText.text += c;
                }

                // Jeda alami percakapan saat bertemu tanda baca (dipercepat agar looping tidak terlalu lama terhenti)
                if (c == '.' || c == ',' || c == '!' || c == '?' || c == ':')
                {
                    if (voiceAudioSource != null && voiceAudioSource.isPlaying)
                    {
                        voiceAudioSource.Pause();
                    }
                    yield return new WaitForSecondsRealtime(typingSpeed * 1.4f);
                    if (isTyping && voiceAudioSource != null && voiceAudioSource.clip != null)
                    {
                        voiceAudioSource.UnPause();
                    }
                }
                else
                {
                    // Fallback SFX ketikan halus jika tone audio belum tersedia
                    if (toneClip == null && i % 2 == 0 && typewriterSFX != null && audioSource != null)
                    {
                        float sfxVol = CARE.Audio.CareAudioManager.Instance != null ? CARE.Audio.CareAudioManager.Instance.VoiceVolume : 1f;
                        audioSource.PlayOneShot(typewriterSFX, 0.4f * sfxVol);
                    }
                    yield return new WaitForSecondsRealtime(typingSpeed);
                }
            }

            isTyping = false;
            StopVoiceTone();
            if (continueIndicator != null) continueIndicator.SetActive(true);
        }

        public void OnContinuePressed()
        {
            if (IsPaused) return;
            if (isTyping)
            {
                // Jika sedang mengetik, tampilkan seluruh teks sekaligus dan hentikan tone suara
                if (typingCoroutine != null) StopCoroutine(typingCoroutine);
                if (dialogueBodyText != null) dialogueBodyText.text = fullCurrentText;
                isTyping = false;
                StopVoiceTone();
                if (continueIndicator != null) continueIndicator.SetActive(true);
            }
            else
            {
                // Pindah ke kalimat dialog berikutnya
                StopVoiceTone();
                currentLineIndex++;
                DisplayCurrentLine();
            }
        }

        private void EndDialogue()
        {
            IsPaused = false;
            if (pauseModal != null) pauseModal.SetActive(false);
            StopVoiceTone();
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
            isTyping = false;
            if (dialoguePanel != null) dialoguePanel.SetActive(false);
            onCompleteCallback?.Invoke();
        }

        private void OnDisable()
        {
            IsPaused = false;
            if (pauseModal != null) pauseModal.SetActive(false);
            StopVoiceTone();
            if (typingCoroutine != null)
            {
                StopCoroutine(typingCoroutine);
                typingCoroutine = null;
            }
            isTyping = false;
        }

        private void Update()
        {
            // Aksesibilitas keyboard (Spasi / Enter untuk lanjut, Escape untuk Pause/Resume)
            if (dialoguePanel != null && dialoguePanel.activeSelf)
            {
                if (CARE.Core.CareGameBootstrap.Instance != null && CARE.Core.CareGameBootstrap.Instance.IsSettingsOpen())
                {
                    return;
                }

                if (Input.GetKeyDown(KeyCode.Escape))
                {
                    TogglePause();
                    return;
                }

                if (!IsPaused && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return)))
                {
                    OnContinuePressed();
                }
            }
        }
    }
}
