using System;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class HSVColorPicker : MonoBehaviour, IPointerDownHandler, IDragHandler
{
    [Header("References")]
    [SerializeField] private Image colorBackground;
    [SerializeField] private RectTransform selectionHandle;
    [SerializeField] private Slider hueSlider;

    private RectTransform areaRect;

    private float hue;
    private float saturation = 1f;
    private float brightness = 1f;

    public Color CurrentColor { get; private set; }

    public event Action<Color> ColorChanged;

    private void Awake()
    {
        areaRect = GetComponent<RectTransform>();
    }

    private void OnEnable()
    {
        if (hueSlider != null)
            hueSlider.onValueChanged.AddListener(OnHueChanged);

        UpdateColor();
        UpdateHandle();
    }

    private void OnDisable()
    {
        if (hueSlider != null)
            hueSlider.onValueChanged.RemoveListener(OnHueChanged);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        UpdateSelection(eventData);
    }

    public void OnDrag(PointerEventData eventData)
    {
        UpdateSelection(eventData);
    }

    private void UpdateSelection(PointerEventData eventData)
    {
        if (!RectTransformUtility.ScreenPointToLocalPointInRectangle(areaRect, eventData.position, eventData.pressEventCamera, out Vector2 localPoint))
            return;

        saturation = Mathf.Clamp01(Mathf.InverseLerp(areaRect.rect.xMin, areaRect.rect.xMax, localPoint.x));
        brightness = Mathf.Clamp01(Mathf.InverseLerp(areaRect.rect.yMin, areaRect.rect.yMax, localPoint.y));

        UpdateHandle();
        UpdateColor();
    }

    private void OnHueChanged(float value)
    {
        hue = value;
        UpdateColor();
    }

    private void UpdateHandle()
    {
        float x = Mathf.Lerp(areaRect.rect.xMin, areaRect.rect.xMax, saturation);
        float y = Mathf.Lerp(areaRect.rect.yMin, areaRect.rect.yMax, brightness);

        selectionHandle.anchoredPosition = new Vector2(x, y);
    }

    private void UpdateColor()
    {
        if (colorBackground == null)
            return;

        colorBackground.color = Color.HSVToRGB(hue, 1f, 1f);

        CurrentColor = Color.HSVToRGB(hue, saturation, brightness);

        ColorChanged?.Invoke(CurrentColor);
    }

    public void SetColor(Color color)
    {
        Color.RGBToHSV(color, out hue, out saturation, out brightness);

        if (hueSlider != null)
            hueSlider.SetValueWithoutNotify(hue);

        UpdateHandle();
        UpdateColor();
    }
}