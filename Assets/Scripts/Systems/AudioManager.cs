using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;
using UnityEngine.Audio;

public class AudioManager : MonoBehaviour
{
    // ===== VARIABLES =====

    private const string GameSceneName = "witnessBounce";

    [SerializeField] private Slider MusicvolumeSlider;
    [SerializeField] private Slider SFXvolumeSlider;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] public AudioClip whiteNoise;

    public static AudioManager instance;
    [Header("Audio sources")]
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource sfxSource;
    // audio source related vars
    [SerializeField] public AudioMixerGroup sfxGroup;
    [SerializeField] private AudioMixer audioMixer;

    [Header("Audio SFX:")]
    public AudioClip[] pointPickups;
    public AudioClip bell;
    public AudioClip gameOverBell;
    public AudioClip diedSFX;
    public AudioClip rain;
    public AudioClip clockSlowdown;
    public AudioClip clockSpeedUp;
    public AudioClip clockAlarm;
    public AudioClip skullChase;
    public AudioClip skullTension;
    public AudioClip catPurr;
    public AudioClip catMeow;
    public AudioClip catHiss;
    public AudioClip catHit;
    public AudioClip miniShunChorus;
    public AudioClip miniSunAmbiance;
    public AudioClip miniSunBurn;
    public AudioClip beachBallBounce;
    public AudioClip respawningEntity;
    public AudioClip respawnDone;
    public AudioClip respawnInterrupted;


    // ===== CUSTOM METHODS =====

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        PlayMusicForScene(scene.name);
    }

    // Used on the sliders themselves:
    // pass the resposibility of registering and applying volume change to the sliders themselves (they are the ones who apply this method)
    // instead of AudioManager agressivelly searching for a slider in every game scene
    public void RegisterVolumeSlider(Slider slider, string id)
    {
        if(id == "music")
        {
            MusicvolumeSlider = slider; // define slider
            MusicvolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("musicVolume", 1)); // set it's value
            MusicvolumeSlider.onValueChanged.AddListener(OnVolumeMusicSliderChanged); // real time change
        }
        else if (id == "sfx")
        {
            SFXvolumeSlider = slider;
            SFXvolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("sfxVolume", 1)); // set it's value, default to 1
            SFXvolumeSlider.onValueChanged.AddListener(OnVolumeSfxSliderChanged);
        }
    }

    public void UnregisterVolumeSlider(string id)
    {
        if(id == "music")
        {
            if (MusicvolumeSlider != null)  // if there is a registered music slider:
                MusicvolumeSlider.onValueChanged.RemoveListener(OnVolumeMusicSliderChanged); // remove it's listener
            MusicvolumeSlider = null; // set the music slider variable as null (unregister the slider, haza)
        }
        else if(id == "sfx")
        {
            if(SFXvolumeSlider != null)
                SFXvolumeSlider.onValueChanged.RemoveListener(OnVolumeSfxSliderChanged);
            SFXvolumeSlider = null;
        }
    }

    private void PlayMusicForScene(string sceneName)
    {
        AudioClip clip = sceneName == GameSceneName ? gameMusic : menuMusic;
        if (clip == null)
        {
            Debug.LogError("No music clip is assigned for scene: " + sceneName, this);
            return;
        }

        if (musicSource.clip == clip && musicSource.isPlaying)
        {
            return;
        }

        musicSource.Stop();
        musicSource.clip = clip;
        musicSource.Play();
    }

    private void OnVolumeMusicSliderChanged(float volume)
    {
        SetMusicVolume(volume);
    }

    private void OnVolumeSfxSliderChanged(float volume)
    {
        SetSfxVolume(volume);
    }

    private void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        musicSource.volume = volume;
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    private void SetSfxVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        sfxSource.volume = volume;
        audioMixer.SetFloat("SFXVolume", Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20);
        PlayerPrefs.SetFloat("sfxVolume", volume);
    }

    private void Load()
    {
        float volume = Mathf.Clamp01(PlayerPrefs.GetFloat("musicVolume"));
        musicSource.volume = volume;
        if (MusicvolumeSlider != null)
        {
            MusicvolumeSlider.SetValueWithoutNotify(volume);
        }
        float sfxVolume = Mathf.Clamp01(PlayerPrefs.GetFloat("sfxVolume"));
        SetSfxVolume(sfxVolume);
        if (SFXvolumeSlider != null)
            SFXvolumeSlider.SetValueWithoutNotify(sfxVolume);
    }

    // SFX METHODS
    // one shot
    public void playSFX(AudioClip clip, AudioSource source)
    {
        if(source == null) source = sfxSource;
        if(clip == null || source == null) return;
        source.PlayOneShot(clip);
    }

    public void stopSFX(AudioSource source){
        source.Stop();
    }

    // loop
    public Coroutine playSFXLoop(AudioClip clip, AudioSource source) // to start a loop
    {
        return StartCoroutine(LoopSFX(clip, source));
    }

    public void stopSFXLoop(Coroutine loop, AudioSource source) // to stop a designated loop
    {
        if(loop != null) StopCoroutine(loop);
        source.Stop();
        //Debug.Log("stopSFXLoop called, loop null? " + (loop == null)); // CLAUDE: check this fires
    }

    private IEnumerator LoopSFX(AudioClip clip, AudioSource source) // execute the loop
    {
        while (true)
        {
            source.PlayOneShot(clip); // play the audio
            yield return new WaitForSeconds(clip.length); // do nothing for the same amount of time the clip takes to end
        }
    }


    // ===== DEFAULT (UNITY) METHODS =====

    private void Awake()
    {
        if (instance != null && instance != this)
        {
            enabled = false;
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);

        musicSource = GetComponent<AudioSource>();
        if (musicSource == null)
        {
            musicSource = gameObject.AddComponent<AudioSource>();
        }

        if (sfxSource == null)
        {
            sfxSource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        // define player's preference in music volume if not yet set
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
        }
        // define player's preference in sfx volume if not yet set
        if(!PlayerPrefs.HasKey("sfxVolume"))
        {
            PlayerPrefs.SetFloat("sfxVolume", 1);
        }
        Load();
        PlayMusicForScene(SceneManager.GetActiveScene().name);
    }

    private void OnDestroy()
    {
        if (instance == this)
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
            instance = null;
        }
    }
}