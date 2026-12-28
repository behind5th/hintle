using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackSettingsController : MonoBehaviour
{
    [Header("Sound Effects")]
    [SerializeField] private Toggle soundToggle;
    [SerializeField] private GameObject soundVolumeEditor;

    [Header("Volume")]
    [SerializeField] private Slider soundSlider;
    [SerializeField] private TMP_Text volumePercentage;

    [Header("Haptic Feedback")]
    [SerializeField] private GameObject vibrationSetting;
    [SerializeField] private Toggle vibrationToggle;

    [Header("Feedback Section Layout")]
    [SerializeField] private LayoutElement feedbackSectionLayout;
    [SerializeField] private VerticalLayoutGroup feedbackVerticalLayout;
    [SerializeField] private LayoutElement vibrationSettingLayout;

    [Header("Section Heights")]
    [SerializeField] private float expandedHeight = 366f;
    [SerializeField] private float collapsedHeight = 228f;

    private SettingsManager settingsManager;
    private bool isMobile;

    private void Awake()
    {
        settingsManager = SettingsManager.Instance;

        if (settingsManager == null)
        {
            Debug.LogError("SettingsManager not found.", this);
            return;
        }

        isMobile = Application.isMobilePlatform;

        soundSlider.minValue = 0f;
        soundSlider.maxValue = 1f;
        soundSlider.wholeNumbers = false;

        vibrationSetting.SetActive(isMobile);

        RefreshUI();

        soundToggle.onValueChanged.AddListener(OnSoundToggleChanged);
        soundSlider.onValueChanged.AddListener(OnSoundVolumeChanged);

        if (isMobile)
            vibrationToggle.onValueChanged.AddListener(OnVibrationToggleChanged);
    }

    private void OnDestroy()
    {
        if (soundToggle != null)
            soundToggle.onValueChanged.RemoveListener(OnSoundToggleChanged);

        if (soundSlider != null)
            soundSlider.onValueChanged.RemoveListener(OnSoundVolumeChanged);

        if (vibrationToggle != null)
            vibrationToggle.onValueChanged.RemoveListener(OnVibrationToggleChanged);
    }

    private void OnSoundToggleChanged(bool enabled)
    {
        settingsManager.SetSoundEnabled(enabled);
        soundVolumeEditor.SetActive(enabled);

        RefreshSectionHeight();
    }

    private void OnSoundVolumeChanged(float value)
    {
        float steppedValue = Mathf.Round(value * 20f) / 20f;

        soundSlider.SetValueWithoutNotify(steppedValue);
        settingsManager.SetSoundVolume(steppedValue);

        RefreshVolumePercentage();
    }

    private void OnVibrationToggleChanged(bool enabled)
    {
        settingsManager.SetVibrationEnabled(enabled);
    }

    private void RefreshVolumePercentage()
    {
        int percentage = Mathf.RoundToInt(soundSlider.value * 100f);

        volumePercentage.text = $"{percentage}%";
    }

    private void RefreshSectionHeight()
    {
        float targetHeight = soundToggle.isOn ? expandedHeight : collapsedHeight;

        if (!isMobile)
        {
            targetHeight -= vibrationSettingLayout.preferredHeight;
            targetHeight -= feedbackVerticalLayout.spacing;
        }

        feedbackSectionLayout.preferredHeight = targetHeight;
    }

    public void RefreshUI()
    {
        if (settingsManager == null)
            return;

        soundToggle.SetIsOnWithoutNotify(settingsManager.SoundEnabled);
        soundSlider.SetValueWithoutNotify(settingsManager.SoundVolume);
        vibrationToggle.SetIsOnWithoutNotify(settingsManager.VibrationEnabled);

        soundToggle.GetComponent<ToggleSwitchUI>()?.RefreshInitialState();
        vibrationToggle.GetComponent<ToggleSwitchUI>()?.RefreshInitialState();

        soundVolumeEditor.SetActive(settingsManager.SoundEnabled);

        RefreshVolumePercentage();
        RefreshSectionHeight();
    }
}