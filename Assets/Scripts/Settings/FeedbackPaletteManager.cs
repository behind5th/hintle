using System;
using UnityEngine;

public class FeedbackPaletteManager : MonoBehaviour
{
    public static FeedbackPaletteManager Instance { get; private set; }

    [Header("Standard Palette")]
    [SerializeField] private Color standardCircleColor = new Color32(76, 175, 80, 255);
    [SerializeField] private Color standardTriangleColor = new Color32(255, 213, 79, 255);

    [Header("Colorblind Palette")]
    [SerializeField] private Color colorblindCircleColor = new Color32(57, 136, 214, 255);
    [SerializeField] private Color colorblindTriangleColor = new Color32(230, 184, 74, 255);

    public Color CircleColor { get; private set; }
    public Color TriangleColor { get; private set; }

    public event Action PaletteChanged;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        RefreshPalette();
    }

    public void RefreshPalette()
    {
        if (SettingsManager.Instance == null)
            return;

        if (!SettingsManager.Instance.AlternativePaletteEnabled)
        {
            ApplyPalette(standardCircleColor, standardTriangleColor);
            return;
        }

        switch (SettingsManager.Instance.PaletteMode)
        {
            case FeedbackPaletteMode.Manual:
                ApplyPalette(SettingsManager.Instance.CircleColor, SettingsManager.Instance.TriangleColor);
                break;
            case FeedbackPaletteMode.Colorblind:
                ApplyPalette(colorblindCircleColor, colorblindTriangleColor);
                break;
        }
    }

    private void ApplyPalette(Color circle, Color triangle)
    {
        CircleColor = circle;
        TriangleColor = triangle;

        PaletteChanged?.Invoke();
    }
}

public enum FeedbackPaletteMode
{
    Manual, Colorblind
}