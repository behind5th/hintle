using System;
using UnityEngine;

[CreateAssetMenu(
    fileName = "ButtonThemePreset",
    menuName = "Hintle/Button Theme Preset"
)]

public class ButtonThemePreset : ScriptableObject
{
    [Header("Dark Theme")]
    public ButtonThemeColors darkColors = new ButtonThemeColors();

    [Header("Light Theme")]
    public ButtonThemeColors lightColors = new ButtonThemeColors();
}

[Serializable]
public class ButtonThemeColors
{
    [Header("Normal")]
    public Color normal;

    [Header("Highlighted")]
    public Color highlighted;

    [Header("Pressed")]
    public Color pressed;

    [Header("Selected")]
    public Color selected;

    [Header("Disabled")]
    public Color disabled;
}