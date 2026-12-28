using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public static AudioManager Instance { get; private set; }

    [Header("Audio Sources")]
    [SerializeField] private AudioSource UIAudioSource;
    [SerializeField] private AudioSource gameAudioSource;

    [Header("UI Sounds")]
    [SerializeField] private AudioClip uiClick;

    [Header("Game Sounds")]
    [SerializeField] private AudioClip inputTap;
    [SerializeField] private AudioClip hintReveal;
    [SerializeField] private AudioClip gameWon;
    [SerializeField] private AudioClip gameLost;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        RefreshAudioState();
    }

    public void RefreshAudioState()
    {
        bool enabled = SettingsManager.Instance != null && SettingsManager.Instance.SoundEnabled;

        float volume = SettingsManager.Instance != null ? SettingsManager.Instance.SoundVolume : 0f;

        if (UIAudioSource != null)
        {
            UIAudioSource.mute = !enabled;
            UIAudioSource.volume = volume;
        }

        if (gameAudioSource != null)
        {
            gameAudioSource.mute = !enabled;
            gameAudioSource.volume = volume;
        }
    }

    public void PlayUIClick()
    {
        PlaySound(UIAudioSource, uiClick);
    }

    public void PlayInputTap()
    {
        PlaySound(gameAudioSource, inputTap);
    }

    public void PlayHintReveal()
    {
        PlaySound(gameAudioSource, hintReveal);
    }

    public void PlayGameWon()
    {
        PlaySound(gameAudioSource, gameWon);
    }

    public void PlayGameLost()
    {
        PlaySound(gameAudioSource, gameLost);
    }

    private void PlaySound(AudioSource source, AudioClip clip)
    {
        if (source == null || clip == null)
            return;

        if (SettingsManager.Instance == null || !SettingsManager.Instance.SoundEnabled)
            return;

        source.PlayOneShot(clip);
    }
}