using UnityEngine;
using UnityEngine.UI;

public class ThemedButtonUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Button targetButton;

    [Header("Theme Preset")]
    [SerializeField] private ButtonThemePreset themePreset;

    [Header("Color Settings")]
    [SerializeField] private bool preserveOriginalAlpha = true;

    private ColorBlock originalColorBlock;

    private void Awake()
    {
        if (targetButton == null)
            targetButton = GetComponent<Button>();

        if (targetButton == null)
        {
            Debug.LogError("ThemedButtonUI: Button not assigned.", this);

            enabled = false;
            return;
        }

        originalColorBlock = targetButton.colors;
    }

    private void OnEnable()
    {
        if (ThemeManager.Instance == null)
            return;

        ThemeManager.Instance.ThemeChanged += RefreshColors;
        RefreshColors();
    }

    private void OnDisable()
    {
        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged -= RefreshColors;
    }

    private void RefreshColors()
    {
        if (targetButton == null || themePreset == null || ThemeManager.Instance == null)
            return;

        ButtonThemeColors colors = ThemeManager.Instance.CurrentTheme == "light" ? themePreset.lightColors : themePreset.darkColors;

        ColorBlock colorBlock = targetButton.colors;

        colorBlock.normalColor = ApplyAlpha(colors.normal, originalColorBlock.normalColor);
        colorBlock.highlightedColor = ApplyAlpha(colors.highlighted, originalColorBlock.highlightedColor);
        colorBlock.pressedColor = ApplyAlpha(colors.pressed, originalColorBlock.pressedColor);
        colorBlock.selectedColor = ApplyAlpha(colors.selected, originalColorBlock.selectedColor);
        colorBlock.disabledColor = ApplyAlpha(colors.disabled, originalColorBlock.disabledColor);

        targetButton.colors = colorBlock;
    }

    private Color ApplyAlpha(Color presetColor, Color originalColor)
    {
        if (preserveOriginalAlpha)
            presetColor.a = originalColor.a;

        return presetColor;
    }
}