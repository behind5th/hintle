using UnityEngine;

public class SettingsManager : MonoBehaviour
{
    public static SettingsManager Instance { get; private set; }

    private LocalizationManager localizationManager;

    private const string LanguageKey = "Settings_Language";
    private const string ThemeKey = "Settings_Theme";
    private const string HintFormatKey = "Settings_HintFormat";
    private const string AlternativePaletteKey = "Settings_AlternativePalette";
    private const string PaletteModeKey = "Settings_PaletteMode";
    private const string CircleColorKey = "Settings_CircleColor";
    private const string TriangleColorKey = "Settings_TriangleColor";
    private const string SoundKey = "Settings_Sound";
    private const string SoundVolumeKey = "Settings_SoundVolume";
    private const string VibrationKey = "Settings_Vibration";

    public string Language { get; private set; }
    public string Theme { get; private set; }
    public string HintFormat { get; private set; }

    public bool AlternativePaletteEnabled { get; private set; }
    public FeedbackPaletteMode PaletteMode { get; private set; }

    public Color CircleColor { get; private set; }
    public Color TriangleColor { get; private set; }

    public bool SoundEnabled { get; private set; }
    public float SoundVolume { get; private set; }
    public bool VibrationEnabled { get; private set; }

    private const string DefaultLanguage = "en";
    private const string DefaultTheme = "dark";
    private const string DefaultHintFormat = "classic";

    private const bool DefaultAlternativePalette = false;
    private const FeedbackPaletteMode DefaultPaletteMode = FeedbackPaletteMode.Manual;
    private const bool DefaultSound = true;
    private const float DefaultSoundVolume = 0.7f;
    private const bool DefaultVibration = true;

    private static readonly Color DefaultCircleColor = new Color32(77, 163, 255, 255);

    private static readonly Color DefaultTriangleColor = new Color32(255, 181, 71, 255);

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadSettings();

        localizationManager = FindAnyObjectByType<LocalizationManager>();

        if (localizationManager == null)
            Debug.LogError("LocalizationManager not found!", this);
    }

    private void LoadSettings()
    {
        Language = PlayerPrefs.GetString(LanguageKey, DefaultLanguage);
        Theme = PlayerPrefs.GetString(ThemeKey, DefaultTheme);
        HintFormat = PlayerPrefs.GetString(HintFormatKey, DefaultHintFormat);

        AlternativePaletteEnabled = PlayerPrefs.GetInt(AlternativePaletteKey, DefaultAlternativePalette ? 1 : 0) == 1;
        PaletteMode = (FeedbackPaletteMode)PlayerPrefs.GetInt(PaletteModeKey, (int)DefaultPaletteMode);

        CircleColor = LoadColor(CircleColorKey, DefaultCircleColor);
        TriangleColor = LoadColor(TriangleColorKey, DefaultTriangleColor);

        SoundEnabled = PlayerPrefs.GetInt(SoundKey, DefaultSound ? 1 : 0) == 1;
        SoundVolume = PlayerPrefs.GetFloat(SoundVolumeKey, DefaultSoundVolume);

        VibrationEnabled = PlayerPrefs.GetInt(VibrationKey, DefaultVibration ? 1 : 0) == 1;
    }

    private Color LoadColor(string key, Color defaultColor)
    {
        string defaultHex = ColorUtility.ToHtmlStringRGBA(defaultColor);

        string savedHex = PlayerPrefs.GetString(key, defaultHex);

        if (ColorUtility.TryParseHtmlString("#" + savedHex, out Color color))
            return color;

        Debug.LogWarning($"Invalid saved color for key: {key}");

        return defaultColor;
    }

    private void SaveSettings()
    {
        PlayerPrefs.SetString(LanguageKey, Language);
        PlayerPrefs.SetString(ThemeKey, Theme);
        PlayerPrefs.SetString(HintFormatKey, HintFormat);

        PlayerPrefs.SetInt(AlternativePaletteKey, AlternativePaletteEnabled ? 1 : 0);
        PlayerPrefs.SetInt(PaletteModeKey, (int)PaletteMode);

        PlayerPrefs.SetString(CircleColorKey, ColorUtility.ToHtmlStringRGBA(CircleColor));
        PlayerPrefs.SetString(TriangleColorKey, ColorUtility.ToHtmlStringRGBA(TriangleColor));

        PlayerPrefs.SetInt(SoundKey, SoundEnabled ? 1 : 0);
        PlayerPrefs.SetFloat(SoundVolumeKey, SoundVolume);
        PlayerPrefs.SetInt(VibrationKey, VibrationEnabled ? 1 : 0);

        PlayerPrefs.Save();
    }

    public void SetLanguage(string language)
    {
        if (string.IsNullOrWhiteSpace(language))
        {
            Debug.LogWarning("Invalid language code.", this);
            return;
        }

        if (Language == language)
            return;

        Language = language;

        localizationManager.SetLanguage(language);

        SaveSettings();
    }

    public void SetTheme(string theme)
    {
        if (string.IsNullOrWhiteSpace(theme))
            return;

        if (theme != "dark" && theme != "light")
        {
            Debug.LogWarning($"Unknown theme: {theme}", this);
            return;
        }

        if (Theme == theme)
            return;

        Theme = theme;

        if (ThemeManager.Instance != null)
            ThemeManager.Instance.SetTheme(theme);

        SaveSettings();
    }

    public void SetHintFormat(string hintFormat)
    {
        if (string.IsNullOrWhiteSpace(hintFormat))
            return;

        if (hintFormat != "classic" && hintFormat != "math")
        {
            Debug.LogWarning($"Unknown hint format: {hintFormat}", this);
            return;
        }

        if (HintFormat == hintFormat)
            return;

        HintFormat = hintFormat;
        SaveSettings();
    }

    public void SetAlternativePaletteEnabled(bool enabled)
    {
        if (AlternativePaletteEnabled == enabled)
            return;

        AlternativePaletteEnabled = enabled;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.RefreshPalette();

        SaveSettings();
    }

    public void SetPaletteMode(FeedbackPaletteMode mode)
    {
        if (PaletteMode == mode)
            return;

        PaletteMode = mode;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.RefreshPalette();

        SaveSettings();
    }

    public void SetCircleColor(Color color)
    {
        if (CircleColor == color)
            return;

        CircleColor = color;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.RefreshPalette();

        SaveSettings();
    }

    public void SetTriangleColor(Color color)
    {
        if (TriangleColor == color)
            return;

        TriangleColor = color;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.RefreshPalette();

        SaveSettings();
    }

    public void SetSoundEnabled(bool enabled)
    {
        if (SoundEnabled == enabled)
            return;

        SoundEnabled = enabled;

        if (AudioManager.Instance != null)
            AudioManager.Instance.RefreshAudioState();

        SaveSettings();
    }

    public void SetSoundVolume(float volume)
    {
        volume = Mathf.Clamp01(volume);

        if (Mathf.Approximately(SoundVolume, volume))
            return;

        SoundVolume = volume;

        if (AudioManager.Instance != null)
            AudioManager.Instance.RefreshAudioState();

        SaveSettings();
    }

    public void SetVibrationEnabled(bool enabled)
    {
        if (VibrationEnabled == enabled)
            return;

        VibrationEnabled = enabled;
        SaveSettings();
    }

    public void ResetSettings()
    {
        Language = DefaultLanguage;
        Theme = DefaultTheme;
        HintFormat = DefaultHintFormat;

        AlternativePaletteEnabled = DefaultAlternativePalette;
        PaletteMode = DefaultPaletteMode;

        CircleColor = DefaultCircleColor;
        TriangleColor = DefaultTriangleColor;

        SoundEnabled = DefaultSound;
        SoundVolume = DefaultSoundVolume;
        VibrationEnabled = DefaultVibration;

        if (localizationManager != null)
            localizationManager.SetLanguage(Language);

        if (ThemeManager.Instance != null)
            ThemeManager.Instance.SetTheme(Theme);

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.RefreshPalette();

        if (AudioManager.Instance != null)
            AudioManager.Instance.RefreshAudioState();

        SaveSettings();
    }
}