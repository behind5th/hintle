using UnityEngine;

public enum ColorPickerTarget
{
    Circle, Triangle
}

public class ColorPickerSession : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HSVColorPicker colorPicker;
    [SerializeField] private GameObject colorPickerOverlay;
    [SerializeField] private GameObject unsavedChangesPopup;

    public ColorPickerTarget CurrentTarget { get; private set; }

    public Color OriginalColor { get; private set; }
    public Color TemponaryColor { get; private set; }

    private static readonly Color DefaultCircleColor = new Color32(77, 163, 255, 255);
    private static readonly Color DefaultTriangleColor = new Color32(255, 181, 71, 255);

    private void OnEnable()
    {
        if (colorPicker != null)
            colorPicker.ColorChanged += OnColorChanged;
    }

    private void OnDisable()
    {
        if (colorPicker != null)
            colorPicker.ColorChanged -= OnColorChanged;
    }

    public void OpenCircle()
    {
        Open(ColorPickerTarget.Circle);
    }

    public void OpenTriangle()
    {
        Open(ColorPickerTarget.Triangle);
    }

    private void Open(ColorPickerTarget target)
    {
        if (SettingsManager.Instance == null || colorPicker == null)
            return;

        CurrentTarget = target;

        OriginalColor = target == ColorPickerTarget.Circle ? SettingsManager.Instance.CircleColor : SettingsManager.Instance.TriangleColor;

        TemponaryColor = OriginalColor;

        if (unsavedChangesPopup != null)
            unsavedChangesPopup.SetActive(false);

        if (colorPickerOverlay != null)
            colorPickerOverlay.SetActive(true);

        gameObject.SetActive(true);

        colorPicker.SetColor(TemponaryColor);
    }

    private void OnColorChanged(Color color)
    {
        TemponaryColor = color;
    }

    public void Close()
    {
        if (TemponaryColor != OriginalColor)
        {
            if (unsavedChangesPopup != null)
                unsavedChangesPopup.SetActive(true);

            return;
        }

        gameObject.SetActive(false);
    }

    public void KeepEditing()
    {
        if (unsavedChangesPopup != null)
            unsavedChangesPopup.SetActive(false);
    }

    public void Discard()
    {
        TemponaryColor = OriginalColor;

        if (unsavedChangesPopup != null)
            unsavedChangesPopup.SetActive(false);

        gameObject.SetActive(false);
    }

    public void Reset()
    {
        Color defaultColor = CurrentTarget == ColorPickerTarget.Circle ? DefaultCircleColor : DefaultTriangleColor;

        TemponaryColor = defaultColor;

        if (colorPicker != null)
            colorPicker.SetColor(TemponaryColor);
    }

    public void Cancel()
    {
        TemponaryColor = OriginalColor;

        if (colorPicker != null)
            colorPicker.SetColor(OriginalColor);
    }

    public void Apply()
    {
        if (SettingsManager.Instance == null)
            return;

        if (CurrentTarget == ColorPickerTarget.Circle)
            SettingsManager.Instance.SetCircleColor(TemponaryColor);
        else
            SettingsManager.Instance.SetTriangleColor(TemponaryColor);

        OriginalColor = TemponaryColor;

        gameObject.SetActive(false);
    }
}