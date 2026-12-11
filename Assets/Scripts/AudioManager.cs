using UnityEngine;
using UnityEngine.UI;
using UnityEngine.SceneManagement;
using System.Collections;

public class AudioManager : MonoBehaviour
{
    private const string GameSceneName = "witnessBounce";

    [SerializeField] private Slider MusicvolumeSlider;
    [SerializeField] private Slider SFXvolumeSlider;
    [SerializeField] private AudioClip menuMusic;
    [SerializeField] private AudioClip gameMusic;
    [SerializeField] public AudioClip whiteNoise;

    public static AudioManager instance;
    [Header("Audio sources")]
    [SerializeField] public AudioSource musicSource;
    [SerializeField] public AudioSource SFXsource;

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

        if (SFXsource == null)
        {
            SFXsource = gameObject.AddComponent<AudioSource>();
        }

        musicSource.loop = true;
        musicSource.playOnAwake = false;
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void Start()
    {
        if (!PlayerPrefs.HasKey("musicVolume"))
        {
            PlayerPrefs.SetFloat("musicVolume", 1);
        }

        AttachVolumeSlider();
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

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        AttachVolumeSlider();
        PlayMusicForScene(scene.name);
    }

    private void AttachVolumeSlider()
    {
        if (MusicvolumeSlider != null)
        {
            MusicvolumeSlider.onValueChanged.RemoveListener(OnVolumeSliderChanged);
        }

        MusicvolumeSlider = FindAnyObjectByType<Slider>();
        if (MusicvolumeSlider != null)
        {
            MusicvolumeSlider.SetValueWithoutNotify(PlayerPrefs.GetFloat("musicVolume", 1));
            MusicvolumeSlider.onValueChanged.AddListener(OnVolumeSliderChanged);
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

    public void ChangeVolume()
    {
        if (MusicvolumeSlider == null)
        {
            Debug.LogError("AudioManager requires a volume slider to change the music volume.", this);
            return;
        }

        SetMusicVolume(MusicvolumeSlider.value);
    }

    private void OnVolumeSliderChanged(float volume)
    {
        SetMusicVolume(volume);
    }

    private void SetMusicVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);
        musicSource.volume = volume;
        PlayerPrefs.SetFloat("musicVolume", volume);
    }

    private void Load()
    {
        float volume = Mathf.Clamp01(PlayerPrefs.GetFloat("musicVolume"));
        musicSource.volume = volume;
        if (MusicvolumeSlider != null)
        {
            MusicvolumeSlider.SetValueWithoutNotify(volume);
        }
    }

    // SFX METHODS
    // one shot
    public void playSFX(AudioClip clip, AudioSource source)
    {
        if(source == null) source = SFXsource;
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


}
