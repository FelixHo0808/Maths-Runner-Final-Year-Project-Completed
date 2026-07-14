using UnityEngine;
using UnityEngine.UI;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    public static AudioManager instance;

    private void Awake()
    {
        instance = this;
    }

    [Header("----------- Audio Source -----------")]
    [SerializeField] AudioSource musicSource;
    [SerializeField] AudioSource SFXSource;
    
    // 用于制造“沉闷”效果的低通滤波器
    private AudioLowPassFilter musicFilter;

    [Header("----------- UI Sliders -----------")]
    [SerializeField] Slider musicSlider;
    [SerializeField] Slider sfxSlider;

    [Header("----------- UI Toggles -----------")]
    [SerializeField] Toggle musicToggle;   
    [SerializeField] Toggle sfxToggle;     

    [Header("----------- BGM Clips -----------")]
    public AudioClip bgmMainTheme;
    public AudioClip bgmStreetRunSunny;
    public AudioClip bgmQuestionTime;
    public AudioClip bgmVictory;
    public AudioClip bgmGameOver;

    [Header("----------- SFX Clips -----------")]
    public AudioClip uiClick;
    public AudioClip correctAnswer;
    public AudioClip wrongAnswer;
    public AudioClip levelComplete;
    public AudioClip questionAppear;
    public AudioClip jump;
    public AudioClip crouch;
    public AudioClip footstep;
    public AudioClip obstacleHit; 

    [Header("----------- Audio Ducking -----------")]
    public float duckMultiplier = 0f;
    public float duckFadeSpeed = 25f;
    public float duckDuration = 0.6f;

    private Coroutine duckingCoroutine;

    private float lastMusicVolume = 1f;
    private float lastSFXVolume = 1f;

    private const string MUSIC_VOL_KEY  = "MusicVolume";
    private const string SFX_VOL_KEY    = "SFXVolume";
    private const string MUSIC_MUTE_KEY = "MusicMuted";
    private const string SFX_MUTE_KEY   = "SFXMuted";

    private void Start()
    {
        // 自动获取或添加滤波器
        if (musicSource != null)
        {
            musicFilter = musicSource.gameObject.GetComponent<AudioLowPassFilter>();
            if (musicFilter == null)
            {
                musicFilter = musicSource.gameObject.AddComponent<AudioLowPassFilter>();
            }
            musicFilter.cutoffFrequency = 22000f; 
        }

        float savedMusicVol = PlayerPrefs.GetFloat(MUSIC_VOL_KEY, 1f);
        float savedSFXVol   = PlayerPrefs.GetFloat(SFX_VOL_KEY, 1f);
        bool  savedMusicOn  = PlayerPrefs.GetInt(MUSIC_MUTE_KEY, 1) == 1; 
        bool  savedSFXOn    = PlayerPrefs.GetInt(SFX_MUTE_KEY, 1) == 1;

        lastMusicVolume = savedMusicVol;
        lastSFXVolume   = savedSFXVol;

        if (musicSlider != null) { musicSlider.value = savedMusicVol; musicSlider.onValueChanged.AddListener(OnMusicSliderChanged); }
        if (sfxSlider != null) { sfxSlider.value = savedSFXVol; sfxSlider.onValueChanged.AddListener(OnSFXSliderChanged); }
        if (musicToggle != null) { musicToggle.isOn = savedMusicOn; musicToggle.onValueChanged.AddListener(OnMusicToggleChanged); }
        if (sfxToggle != null) { sfxToggle.isOn = savedSFXOn; sfxToggle.onValueChanged.AddListener(OnSFXToggleChanged); }

        ApplyMusicVolume();
        ApplySFXVolume();

        if (bgmMainTheme != null) { 
            musicSource.clip = bgmMainTheme; 
            musicSource.loop = true; 
            musicSource.Play(); 
        }
    }

    private void Update()
    {
        if (musicSource != null)
        {
            float targetPitch = 1f;

            if (Time.timeScale > 0f)
            {
                if (Time.timeScale < 1.0f) 
                {
                    targetPitch = 0.75f;
                }
                else if (Time.timeScale > 2.0f) 
                {
                    targetPitch = 1.15f; 
                }
            }

            musicSource.pitch = Mathf.Lerp(musicSource.pitch, targetPitch, Time.unscaledDeltaTime * 8f);
        }
    }
    // -------------------------------------------------------------------------

    private void OnMusicToggleChanged(bool isOn) { ApplyMusicVolume(); PlayerPrefs.SetInt(MUSIC_MUTE_KEY, isOn ? 1 : 0); }
    private void OnSFXToggleChanged(bool isOn) { ApplySFXVolume(); PlayerPrefs.SetInt(SFX_MUTE_KEY, isOn ? 1 : 0); }
    private void OnMusicSliderChanged(float value) { lastMusicVolume = value; ApplyMusicVolume(); PlayerPrefs.SetFloat(MUSIC_VOL_KEY, value); }
    private void OnSFXSliderChanged(float value) { lastSFXVolume = value; ApplySFXVolume(); PlayerPrefs.SetFloat(SFX_VOL_KEY, value); }

    private void ApplyMusicVolume() { bool isOn = musicToggle == null || musicToggle.isOn; musicSource.volume = isOn ? lastMusicVolume : 0f; }
    private void ApplySFXVolume() { bool isOn = sfxToggle == null || sfxToggle.isOn; SFXSource.volume = isOn ? lastSFXVolume : 0f; }

    public void PlaySFX(AudioClip clip, float pitch = 1f)
    {
        if (clip != null && SFXSource != null)
        {
            SFXSource.pitch = pitch;
            SFXSource.PlayOneShot(clip);
            SFXSource.pitch = 1f; 
        }
    }

    public void PlayBGM(AudioClip clip, bool loop = true)
    {
        if (clip != null && musicSource != null)
        {
            musicSource.Stop();
            musicSource.clip = clip;
            musicSource.loop = loop; 
            musicSource.Play();
        }
    }

    public void PlayUIClick() { if (uiClick != null) PlaySFX(uiClick); }

    public void SetMusicMuffled(bool isMuffled)
    {
        if (musicFilter != null)
        {
            musicFilter.cutoffFrequency = isMuffled ? 1500f : 22000f;
        }
    }

    public void TriggerAudioDucking() { if (duckingCoroutine != null) StopCoroutine(duckingCoroutine); duckingCoroutine = StartCoroutine(DuckBGM()); }

    private IEnumerator DuckBGM()
    {
        bool isOn = musicToggle == null || musicToggle.isOn;
        float normalVol = isOn ? lastMusicVolume : 0f;
        float targetDuckVol = normalVol * duckMultiplier;

        if (normalVol > 0 && musicSource != null)
        {
            while (musicSource.volume > targetDuckVol + 0.01f) { musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetDuckVol, Time.unscaledDeltaTime * duckFadeSpeed); yield return null; }
            musicSource.volume = targetDuckVol; 
            yield return new WaitForSecondsRealtime(duckDuration);
            isOn = musicToggle == null || musicToggle.isOn; normalVol = isOn ? lastMusicVolume : 0f;
            while (musicSource.volume < normalVol - 0.01f) { musicSource.volume = Mathf.MoveTowards(musicSource.volume, normalVol, Time.unscaledDeltaTime * duckFadeSpeed); yield return null; }
            musicSource.volume = normalVol; 
        }
    }
}