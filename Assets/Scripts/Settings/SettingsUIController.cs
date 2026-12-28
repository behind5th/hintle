using UnityEngine;
using UnityEngine.UI;

public class SettingsUIController : MonoBehaviour
{
    [Header("Accessibility")]
    [SerializeField] private Toggle alternativePaletteToggle;
    [SerializeField] private GameObject paletteEditor;
    [SerializeField] private LayoutElement accessibilitySectionLayout;

    [Header("Accessibility Heights")]
    [SerializeField] private float fullHeight = 687f;
    [SerializeField] private float colorblindHeight = 430f;
    [SerializeField] private float collapsedHeight = 148f;

    [Header("Managers")]
    [SerializeField] private LanguageSelectorController languageSelector;
    [SerializeField] private ThemeSelectorController themeSelector;
    [SerializeField] private HintFormatSelectorController hintFormatSelector;
    [SerializeField] private AlternativePaletteController alternatePaletteController;
    [SerializeField] private PaletteModeSelectorController paletteModeSelector;
    [SerializeField] private FeedbackSettingsController feedbackSettingsController;

    private SettingsManager settingsManager;

    private void Awake()
    {
        settingsManager = SettingsManager.Instance;

        if (settingsManager == null)
        {
            Debug.LogError("SettingsManager not found.", this);
            return;
        }

        alternativePaletteToggle.SetIsOnWithoutNotify(settingsManager.AlternativePaletteEnabled);
        alternativePaletteToggle.GetComponent<ToggleSwitchUI>()?.RefreshInitialState();

        alternativePaletteToggle.onValueChanged.AddListener(OnAlternativePaletteChanged);
        paletteModeSelector.ModeChanged += OnPaletteModeChanged;

        RefreshAccessibilitySection();
    }

    private void OnDestroy()
    {
        if (alternativePaletteToggle != null)
            alternativePaletteToggle.onValueChanged.RemoveListener(OnAlternativePaletteChanged);

        if (paletteModeSelector != null)
            paletteModeSelector.ModeChanged -= OnPaletteModeChanged;
    }

    private void OnAlternativePaletteChanged(bool enabled)
    {
        settingsManager.SetAlternativePaletteEnabled(enabled);
        RefreshAccessibilitySection();
    }

    private void RefreshAccessibilitySection()
    {
        bool enabled = alternativePaletteToggle.isOn;

        paletteEditor.SetActive(enabled);

        accessibilitySectionLayout.preferredHeight = !enabled ? collapsedHeight :
            settingsManager.PaletteMode == FeedbackPaletteMode.Colorblind ? colorblindHeight : fullHeight;
    }

    private void OnPaletteModeChanged(FeedbackPaletteMode mode)
    {
        RefreshAccessibilitySection();
    }

    public void RefreshUI()
    {
        if (settingsManager == null)
            return;

        languageSelector?.RefreshSelection();
        themeSelector?.RefreshSelection();
        hintFormatSelector?.RefreshUI();

        alternativePaletteToggle.SetIsOnWithoutNotify(settingsManager.AlternativePaletteEnabled);
        alternativePaletteToggle.GetComponent<ToggleSwitchUI>()?.RefreshInitialState();

        alternatePaletteController?.RefreshUI();
        paletteModeSelector?.RefreshUI();

        feedbackSettingsController?.RefreshUI();

        RefreshAccessibilitySection();
    }

    public void ResetAllSettings()
    {
        if (settingsManager == null)
            return;

        settingsManager.ResetSettings();
        RefreshUI();
    }
}