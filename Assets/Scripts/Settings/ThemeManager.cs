using System;
using UnityEngine;

[Serializable]
public class ThemePalette
{
    [Header("Backgrounds")]
    public Color background;
    public Color panel;
    public Color secondaryPanel;
    public Color secondaryControl;

    [Header("Borders")]
    public Color border;

    [Header("Text")]
    public Color primaryText;
    public Color secondaryText;

    [Header("Accents")]
    public Color blueAccent;
    public Color orangeAccent;
}

public class ThemeManager : MonoBehaviour
{
    [Header("Theme Palettes")]
    [SerializeField] private ThemePalette darkPalette;
    [SerializeField] private ThemePalette lightPalette;

    public static ThemeManager Instance { get; private set; }

    public ThemePalette ActivePalette { get; private set; }
    public string CurrentTheme { get; private set; }

    public event Action ThemeChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (SettingsManager.Instance != null)
            ApplyTheme(SettingsManager.Instance.Theme);
        else
        {
            Debug.LogWarning("SettingsManager not found. Using Dark Theme.", this);
            ApplyTheme("dark");
        }
    }

    private void ApplyTheme(string theme)
    {
        CurrentTheme = theme;

        ActivePalette = theme == "light" ? lightPalette : darkPalette;

        ThemeChanged?.Invoke();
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

        if (CurrentTheme == theme)
            return;

        ApplyTheme(theme);
    }
}

public enum ThemeColorRole
{
    Background, Panel, SecondaryPanel, SecondaryControl,
    Border,
    PrimaryText, SecondaryText,
    BlueAccent, OrangeAccent
}