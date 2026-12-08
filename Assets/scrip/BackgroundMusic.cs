
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

public class BackgroundMusic : MonoBehaviour
{
    public static BackgroundMusic Instance;

    [Header("AUDIO")]
    public AudioSource audioSource;
    public AudioMixer audioMixer;

    [Header("VOLUME SLIDER")]
    public Slider volumeSlider;

    private const string VOLUME_KEY = "MusicVolumeSetting";
    private const string MIXER_PARAMETER = "MusicVolume";

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);

        if (audioSource == null)
            audioSource = GetComponent<AudioSource>();

        float savedVolume = PlayerPrefs.GetFloat(VOLUME_KEY, 0.7f);
        SetMusicVolume(savedVolume);

        if (audioSource != null && !audioSource.isPlaying)
            audioSource.Play();
    }

    void Start()
    {
        if (volumeSlider != null)
        {
            volumeSlider.minValue = 0.0001f;
            volumeSlider.maxValue = 1f;
            volumeSlider.SetValueWithoutNotify(
                PlayerPrefs.GetFloat(VOLUME_KEY, 0.7f)
            );

            volumeSlider.onValueChanged.AddListener(SetMusicVolume);
        }
    }

    public void SetMusicVolume(float volume)
    {
        float decibels = Mathf.Log10(Mathf.Max(volume, 0.0001f)) * 20f;

        if (audioMixer != null)
            audioMixer.SetFloat(MIXER_PARAMETER, decibels);

        PlayerPrefs.SetFloat(VOLUME_KEY, volume);
        PlayerPrefs.Save();
    }

    void OnDestroy()
    {
        if (volumeSlider != null)
            volumeSlider.onValueChanged.RemoveListener(SetMusicVolume);
    }
}
