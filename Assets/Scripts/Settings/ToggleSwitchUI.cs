using System.Collections;
using UnityEngine;
using UnityEngine.UI;

public class ToggleSwitchUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Toggle toggle;
    [SerializeField] private Image background;
    [SerializeField] private RectTransform handle;
    [SerializeField] private Image handleImage;

    [Header("Handle Positions")]
    [SerializeField] private float offPositionX = 22f;
    [SerializeField] private float onPositionX = 68f;

    [Header("Colors")]
    [SerializeField] private Color offbackgroundColor = new Color32(66, 70, 80, 255);

    [SerializeField] private Color offHandleColor = new Color32(163, 163, 163, 255);
    [SerializeField] private Color onHandleColor = new Color32(240, 240, 240, 255);

    [Header("Animation")]
    [SerializeField] private float animationDuration = 0.15f;

    private Coroutine animationCoroutine;

    private void Awake()
    {
        if (handleImage == null && handle != null)
            handleImage = handle.GetComponent<Image>();
    }

    private void OnEnable()
    {
        if (toggle != null)
            toggle.onValueChanged.AddListener(RefreshVisuals);

        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged += RefreshTheme;

        RefreshVisuals(toggle != null && toggle.isOn, true);
    }

    private void OnDisable()
    {
        if (toggle != null)
            toggle.onValueChanged.RemoveListener(RefreshVisuals);

        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged -= RefreshTheme;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }
    }

    private void RefreshTheme()
    {
        RefreshVisuals(toggle != null && toggle.isOn, true);
    }

    private void RefreshVisuals(bool isOn)
    {
        RefreshVisuals(isOn, false);
    }

    private void RefreshVisuals(bool isOn, bool instant)
    {
        if (background == null || handle == null || handleImage == null)
            return;

        if (animationCoroutine != null)
        {
            StopCoroutine(animationCoroutine);
            animationCoroutine = null;
        }

        float targetX = isOn ? onPositionX : offPositionX;

        Color onbackgroundColor = ThemeManager.Instance != null && ThemeManager.Instance.ActivePalette != null
            ? ThemeManager.Instance.ActivePalette.blueAccent : new Color32(77, 163, 255, 255);

        Color targetBackground = isOn ? onbackgroundColor : offbackgroundColor;

        Color targetHandle = isOn ? onHandleColor : offHandleColor;

        if (instant || animationDuration <= 0f)
        {
            SetVisuals(targetX, targetBackground, targetHandle);
            return;
        }

        animationCoroutine = StartCoroutine(AnimateSwitch(targetX, targetBackground, targetHandle));
    }

    private IEnumerator AnimateSwitch(float targetX, Color targetBackground, Color targetHandle)
    {
        Vector2 startPosition = handle.anchoredPosition;
        Color startBackground = background.color;
        Color startHandle = handle.GetComponent<Image>().color;

        float elapsed = 0f;

        while (elapsed < animationDuration)
        {
            elapsed += Time.unscaledDeltaTime;

            float target = Mathf.Clamp01(elapsed / animationDuration);
            target = Mathf.SmoothStep(0f, 1f, target);

            Vector2 position = handle.anchoredPosition;
            position.x = Mathf.Lerp(startPosition.x, targetX, target);
            handle.anchoredPosition = position;

            background.color = Color.Lerp(startBackground, targetBackground, target);
            handle.GetComponent<Image>().color = Color.Lerp(startHandle, targetHandle, target);

            yield return null;
        }

        SetVisuals(targetX, targetBackground, targetHandle);
        animationCoroutine = null;
    }

    private void SetVisuals(float x, Color backgroundColor, Color handleColor)
    {
        Vector2 position = handle.anchoredPosition;
        position.x = x;
        handle.anchoredPosition = position;

        background.color = backgroundColor;
        handle.GetComponent<Image>().color = handleColor;
    }

    public void RefreshInitialState()
    {
        if (toggle == null)
            return;

        RefreshVisuals(toggle.isOn, true);
    }
}