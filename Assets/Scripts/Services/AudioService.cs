using System.Collections;
using UnityEngine;

public enum SoundEffects
{
    Correct,
    Button,
    Hint
}

public class AudioService : MonoBehaviour
{
    private const string MusicOnPlayerPrefs = "music_on";

    public static AudioService Instance { get; private set; }

    [Header("Fuentes Audio")]
    [SerializeField] private AudioSource musicSource;
    [SerializeField] private AudioSource soundEffectsSource;
    [SerializeField] private AudioSource buttonsSource;

    [Header("Clips Efectos")]
    [SerializeField] private AudioClip correctClip;
    [SerializeField] private AudioClip buttonClip;
    [SerializeField] private AudioClip hintClip;

    [Header("Musica")]
    [SerializeField] private AudioClip musicClip;
    [SerializeField, Range(0f, 1f)] private float musicVolume = 0.25f;

    [Header("Botones")]
    [SerializeField, Range(0.5f, 1.5f)] private float minPitch = 0.90f;
    [SerializeField, Range(0.5f, 1.5f)] private float maxPitch = 1.10f;

    [Header("Fade In y Fade Out al sonar la palabra")]
    [SerializeField, Range(0f, 1f)] private float whenTalkVolume = 0.05f;
    [SerializeField] private float fadeOutSeconds = 0.3f;
    [SerializeField] private float fadeInSeconds = 1.5f;

    private float whenTalkTimer;
    private Coroutine downMusicVolumeWhenTalkRoutine;

    private void Awake()
    {
        if(Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        musicSource.clip = musicClip;
        musicSource.loop = true;
        musicSource.volume = musicVolume;

        if (IsMusicEnabled())
            musicSource.Play();
    }

    private void Update()
    {
        float targetVolume = musicVolume;
        float fadeSeconds = fadeInSeconds;

        if(whenTalkTimer > 0f)
        {
            whenTalkTimer -= Time.deltaTime;
            targetVolume = whenTalkVolume;
            fadeSeconds = fadeOutSeconds;
        }

        float speed = (musicVolume - whenTalkVolume) / fadeSeconds;
        musicSource.volume = Mathf.MoveTowards(musicSource.volume, targetVolume, speed * Time.deltaTime);
    }

    public bool IsMusicEnabled()
    {
        return PlayerPrefs.GetInt(MusicOnPlayerPrefs, 1) == 1;
    }

    public void SetMusicEnabled(bool enabled)
    {
        PlayerPrefs.SetInt(MusicOnPlayerPrefs, enabled ? 1 : 0);
        PlayerPrefs.Save();

        if (enabled && !musicSource.isPlaying)
            musicSource.Play();
        else if (!enabled)
            musicSource.Stop();

    }

    public void Play(SoundEffects soundEffect)
    {
        AudioClip clip = GetClip(soundEffect);

        if (clip == null)
            return;

        if(soundEffect == SoundEffects.Button)
        {
            buttonsSource.pitch = Random.Range(minPitch, maxPitch);
            buttonsSource.PlayOneShot(clip);
            return;
        }

        soundEffectsSource.PlayOneShot(clip);
    }

    private AudioClip GetClip(SoundEffects soundEffect)
    {
        switch (soundEffect)
        {
            case SoundEffects.Correct:
                return correctClip;
            case SoundEffects.Button:
                return buttonClip;
            case SoundEffects.Hint:
                return hintClip;
            default:
                return null;
        }
    }

    public void DownMusicVolumeWhenTalk(float seconds)
    {
        whenTalkTimer = seconds;
    }
}
