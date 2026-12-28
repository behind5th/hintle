using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class ColorPickerPreview : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HSVColorPicker colorPicker;
    [SerializeField] private Image previewSwatch;
    [SerializeField] private TMP_Text previewHex;
    [SerializeField] private TMP_InputField hexInput;

    private void OnEnable()
    {
        if (colorPicker != null)
        {
            colorPicker.ColorChanged += UpdatePreview;
            UpdatePreview(colorPicker.CurrentColor);
        }

        if (hexInput != null)
            hexInput.onEndEdit.AddListener(OnHexSubmitted);
    }

    private void OnDisable()
    {
        if (colorPicker != null)
            colorPicker.ColorChanged -= UpdatePreview;

        if (hexInput != null)
            hexInput.onEndEdit.RemoveListener(OnHexSubmitted);
    }

    private void UpdatePreview(Color color)
    {
        previewSwatch.color = color;

        string hex = ColorUtility.ToHtmlStringRGB(color);
        previewHex.text = $"#{hex}";

        if (hexInput != null)
            hexInput.SetTextWithoutNotify(hex);
    }

    private void OnHexSubmitted(string input)
    {
        if (colorPicker == null)
            return;

        input = input.Trim();



        if (input.Length > 6)
        {
            if (input.StartsWith("#"))
                input = input[1..];
            else
                input = input[..6];
        }

        if (input.Length != 6 || !ColorUtility.TryParseHtmlString($"#{input}", out Color color))
        {
            UpdatePreview(colorPicker.CurrentColor);
            return;
        }

        colorPicker.SetColor(color);
    }
}