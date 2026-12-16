using UnityEngine;

namespace CARE.Audio
{
    public class CareAudioManager : MonoBehaviour
    {
        public static CareAudioManager Instance { get; private set; }

        [Header("Audio Sources")]
        [SerializeField] private AudioSource bgmSource;
        [SerializeField] private AudioSource ambienceSource;
        [SerializeField] private AudioSource sfxSource;

        [Header("Music Tracks (BGM)")]
        [SerializeField] private AudioClip bgmMainMenu;
        [SerializeField] private AudioClip bgmStorySad;
        [SerializeField] private AudioClip bgmRestorationHub;
        [SerializeField] private AudioClip bgmInvestigation;
        [SerializeField] private AudioClip bgmBossSawitMan;
        [SerializeField] private AudioClip bgmEnding;
        [SerializeField] private AudioClip bgmCombat26s;
        [SerializeField] private AudioClip bgmBattle60s;
        [SerializeField] private AudioClip bgmBattle120s;

        [Header("Ambience Loops")]
        [SerializeField] private AudioClip ambForestFire;
        [SerializeField] private AudioClip ambTropicalMorning;

        [Header("Sound Effects (SFX)")]
        [SerializeField] private AudioClip sfxTypewriter;
        [SerializeField] private AudioClip sfxItemFound;
        [SerializeField] private AudioClip sfxWrongClick;
        [SerializeField] private AudioClip sfxTransition;
        [SerializeField] private AudioClip sfxLevelClear;
        [SerializeField] private AudioClip sfxStageClear;
        [SerializeField] private AudioClip sfxAnimalUnlock;
        [SerializeField] private AudioClip sfxHit;
        [SerializeField] private AudioClip sfxBossDefeat;

        public float MasterVolume { get; private set; } = 1f;
        public float BgmVolume { get; private set; } = 1f;
        public float VoiceVolume { get; private set; } = 1f;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            DontDestroyOnLoad(gameObject);

            // Auto-setup AudioSources if missing
            if (bgmSource == null)
            {
                bgmSource = gameObject.AddComponent<AudioSource>();
                bgmSource.loop = true;
                bgmSource.spatialBlend = 0f;
            }
            if (ambienceSource == null)
            {
                ambienceSource = gameObject.AddComponent<AudioSource>();
                ambienceSource.loop = true;
                ambienceSource.spatialBlend = 0f;
            }
            if (sfxSource == null)
            {
                sfxSource = gameObject.AddComponent<AudioSource>();
                sfxSource.loop = false;
                sfxSource.spatialBlend = 0f;
            }

            // Auto-load audio resources if not assigned
            if (bgmMainMenu == null) bgmMainMenu = Resources.Load<AudioClip>("Audio/bgm_soft_piano");
            if (bgmStorySad == null) bgmStorySad = Resources.Load<AudioClip>("Audio/bgm_soft_piano");
            if (bgmRestorationHub == null) bgmRestorationHub = Resources.Load<AudioClip>("Audio/bgm_nature_hub");
            if (bgmInvestigation == null) bgmInvestigation = Resources.Load<AudioClip>("Audio/bgm_danger");
            if (bgmBossSawitMan == null) bgmBossSawitMan = Resources.Load<AudioClip>("Audio/bgm_boss") ?? Resources.Load<AudioClip>("Audio/bgm_battle_60s");
            if (bgmEnding == null) bgmEnding = Resources.Load<AudioClip>("Audio/bgm_nature_hub");
            if (bgmCombat26s == null) bgmCombat26s = Resources.Load<AudioClip>("Audio/bgm_combat_26s");
            if (bgmBattle60s == null) bgmBattle60s = Resources.Load<AudioClip>("Audio/bgm_battle_60s");
            if (bgmBattle120s == null) bgmBattle120s = Resources.Load<AudioClip>("Audio/bgm_battle_120s");

            MasterVolume = PlayerPrefs.GetFloat("CARE_MASTER_VOL", 1f);
            BgmVolume = PlayerPrefs.GetFloat("CARE_BGM_VOL", 1f);
            VoiceVolume = PlayerPrefs.GetFloat("CARE_VOICE_VOL", 1f);
            ApplyVolumes();

            if (ambForestFire == null) ambForestFire = Resources.Load<AudioClip>("Audio/amb_fire");
            if (ambTropicalMorning == null) ambTropicalMorning = Resources.Load<AudioClip>("Audio/amb_rain_birds");

            if (sfxTypewriter == null) sfxTypewriter = Resources.Load<AudioClip>("Audio/sfx_click");
            if (sfxItemFound == null) sfxItemFound = Resources.Load<AudioClip>("Audio/sfx_bell");
            if (sfxWrongClick == null) sfxWrongClick = Resources.Load<AudioClip>("Audio/sfx_click");
            if (sfxTransition == null) sfxTransition = Resources.Load<AudioClip>("Audio/sfx_whoosh");
            if (sfxLevelClear == null) sfxLevelClear = Resources.Load<AudioClip>("Audio/sfx_bonus");
            if (sfxStageClear == null) sfxStageClear = Resources.Load<AudioClip>("Audio/sfx_bonus");
            if (sfxAnimalUnlock == null) sfxAnimalUnlock = Resources.Load<AudioClip>("Audio/sfx_badge");
            if (sfxHit == null) sfxHit = Resources.Load<AudioClip>("Audio/sfx_hit");
            if (sfxBossDefeat == null) sfxBossDefeat = Resources.Load<AudioClip>("Audio/sfx_badge");
        }

        public void SetMasterVolume(float val)
        {
            MasterVolume = Mathf.Clamp01(val);
            PlayerPrefs.SetFloat("CARE_MASTER_VOL", MasterVolume);
            ApplyVolumes();
        }

        public void SetBgmVolume(float val)
        {
            BgmVolume = Mathf.Clamp(val, 0f, 2f);
            PlayerPrefs.SetFloat("CARE_BGM_VOL", BgmVolume);
            ApplyVolumes();
        }

        public void SetVoiceVolume(float val)
        {
            VoiceVolume = Mathf.Clamp(val, 0f, 2f);
            PlayerPrefs.SetFloat("CARE_VOICE_VOL", VoiceVolume);
            ApplyVolumes();
        }

        private void ApplyVolumes()
        {
            AudioListener.volume = MasterVolume;
            if (bgmSource != null) bgmSource.volume = 0.45f * BgmVolume;
            if (ambienceSource != null) ambienceSource.volume = 0.35f * BgmVolume;
            if (sfxSource != null) sfxSource.volume = Mathf.Clamp01(VoiceVolume);
        }

        public void PlayBGM(AudioClip clip, float volume = 0.45f)
        {
            if (clip == null || bgmSource == null) return;
            if (bgmSource.clip == clip && bgmSource.isPlaying) return;

            bgmSource.clip = clip;
            bgmSource.volume = volume * BgmVolume;
            bgmSource.Play();
        }

        public void PlayAmbience(AudioClip clip, float volume = 0.35f)
        {
            if (clip == null || ambienceSource == null) return;
            if (ambienceSource.clip == clip && ambienceSource.isPlaying) return;

            ambienceSource.clip = clip;
            ambienceSource.volume = volume * BgmVolume;
            ambienceSource.Play();
        }

        public void StopAmbience()
        {
            if (ambienceSource != null) ambienceSource.Stop();
        }

        public void PlaySFX(AudioClip clip, float volume = 1f)
        {
            if (clip != null && sfxSource != null)
            {
                sfxSource.PlayOneShot(clip, Mathf.Clamp(volume * VoiceVolume, 0f, 2f));
            }
        }

        // Convenience methods based on Audio Cue Sheet
        public void PlayStorySadBGM() => PlayBGM(bgmStorySad);
        public void PlayRestorationHubBGM() => PlayBGM(bgmRestorationHub);
        public void PlayInvestigationBGM() => PlayBGM(bgmInvestigation);
        public void PlayBossBGM() => PlayBGM(bgmBossSawitMan);
        public void PlayCombatBGM() => PlayBGM(bgmCombat26s != null ? bgmCombat26s : bgmBossSawitMan);
        public void PlayCombat26sBGM() => PlayBGM(bgmCombat26s);
        public void PlayBattle60sBGM() => PlayBGM(bgmBattle60s);
        public void PlayBattle120sBGM() => PlayBGM(bgmBattle120s);
        public void PlayFireAmbience() => PlayAmbience(ambForestFire);
        public void PlayMorningAmbience() => PlayAmbience(ambTropicalMorning);
        public void PlayItemFoundSFX() => PlaySFX(sfxItemFound);
        public void PlayWrongClickSFX() => PlaySFX(sfxWrongClick);
        public void PlayTransitionSFX() => PlaySFX(sfxTransition);
        public void PlayLevelClearSFX() => PlaySFX(sfxLevelClear);
        public void PlayStageClearSFX() => PlaySFX(sfxStageClear);
        public void PlayAnimalUnlockSFX() => PlaySFX(sfxAnimalUnlock);

        public bool IsMuted { get; private set; } = false;

        public void ToggleMute()
        {
            SetMute(!IsMuted);
        }

        public void SetMute(bool mute)
        {
            IsMuted = mute;
            if (bgmSource != null) bgmSource.mute = IsMuted;
            if (ambienceSource != null) ambienceSource.mute = IsMuted;
            if (sfxSource != null) sfxSource.mute = IsMuted;
            AudioListener.pause = IsMuted;
        }
    }
}

