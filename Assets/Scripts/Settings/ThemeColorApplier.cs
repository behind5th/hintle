using UnityEngine;
using UnityEngine.UI;

public class ThemeColorApplier : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Graphic targetGraphic;

    [Header("Theme Settings")]
    [SerializeField] private ThemeColorRole colorRole;

    private void OnEnable()
    {
        if (ThemeManager.Instance == null)
            return;

        ThemeManager.Instance.ThemeChanged += RefreshColor;

        RefreshColor();
    }

    private void OnDisable()
    {
        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged -= RefreshColor;
    }

    private void RefreshColor()
    {
        if (targetGraphic == null || ThemeManager.Instance == null)
            return;

        ThemePalette palette = ThemeManager.Instance.ActivePalette;

        if (palette == null)
            return;

        targetGraphic.color = GetColorFromPalette(palette);
    }

    private Color GetColorFromPalette(ThemePalette palette)
    {
        return colorRole switch
        {
            ThemeColorRole.Background => palette.background,
            ThemeColorRole.Panel => palette.panel,
            ThemeColorRole.SecondaryPanel => palette.secondaryPanel,
            ThemeColorRole.SecondaryControl => palette.secondaryControl,
            ThemeColorRole.Border => palette.border,
            ThemeColorRole.PrimaryText => palette.primaryText,
            ThemeColorRole.SecondaryText => palette.secondaryText,
            ThemeColorRole.BlueAccent => palette.blueAccent,
            ThemeColorRole.OrangeAccent => palette.orangeAccent,
            _ => Color.white
        };
    }
}