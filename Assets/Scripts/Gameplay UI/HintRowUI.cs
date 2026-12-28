using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class HintRowUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private CanvasGroup canvasGroup;
    [SerializeField] private TextMeshProUGUI hintText;
    [SerializeField] private TextMeshProUGUI indexText;
    [SerializeField] private LayoutElement layoutElement;

    [Header("Layout")]
    [SerializeField] private float minimumHeight = 48f;
    [SerializeField] private float verticalPadding = 8f;

    [Header("Animation")]
    [SerializeField] private float revealDuration = 0.35f;

    [Header("Responsive Font")]
    [SerializeField] private float mobileFontSize = 34f;
    [SerializeField] private float desktopFontSize = 22f;

    [SerializeField] private float landscapeAspectRatio = 1f;
    [SerializeField] private float potraitAspectRatio = 0.75f;

    private Coroutine revealCorotoutine;

    private float previousTextWidth = -1f;
    private float previousPreferredHeight = -1f;
    private float previousAspectRatio = -1f;

    private void Awake()
    {
        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;

        UpdateFontSize();
    }

    private void LateUpdate()
    {
        UpdateFontSize();
        UpdatePreferredHeight();
    }

    public void Setup(string text, int index)
    {
        hintText.text = text;
        indexText.text = (index + 1).ToString();

        previousTextWidth = -1f;
        previousPreferredHeight = -1f;

        StopReveal();

        canvasGroup.alpha = 0;
        canvasGroup.blocksRaycasts = false;

        UpdatePreferredHeight();
    }

    private void UpdatePreferredHeight()
    {
        if (hintText == null || layoutElement == null)
            return;

        float textWidth = hintText.rectTransform.rect.width;

        if (textWidth <= 0f)
            return;

        if (Mathf.Approximately(textWidth, previousTextWidth))
            return;

        Vector2 preferredSize = hintText.GetPreferredValues(hintText.text, textWidth, Mathf.Infinity);

        float requirredHeight = Mathf.Max(minimumHeight, preferredSize.y + verticalPadding);

        if (!Mathf.Approximately(requirredHeight, previousPreferredHeight))
        {
            layoutElement.preferredHeight = requirredHeight;

            previousPreferredHeight = requirredHeight;

            LayoutRebuilder.MarkLayoutForRebuild((RectTransform)transform);
        }

        previousTextWidth = textWidth;
    }

    private void UpdateFontSize()
    {
        if (hintText == null || Screen.height <= 0f)
            return;

        float aspectRatio = (float)Screen.width / Screen.height;

        if (Mathf.Approximately(aspectRatio, previousAspectRatio))
            return;

        float target = Mathf.InverseLerp(landscapeAspectRatio, potraitAspectRatio, aspectRatio);

        float targetFontSize = Mathf.Lerp(desktopFontSize, mobileFontSize, target);

        hintText.fontSize = targetFontSize;

        previousAspectRatio = aspectRatio;

        previousTextWidth = -1f;
        previousPreferredHeight = -1f;
    }

    public void Reveal(float delay = 0f)
    {
        StopReveal();
        revealCorotoutine = StartCoroutine(RevealCoroutine(delay));
    }

    private IEnumerator RevealCoroutine(float delay)
    {
        if (delay > 0f)
            yield return new WaitForSeconds(delay);

        float time = 0f;

        while (time < 1f)
        {
            time += Time.deltaTime / revealDuration;

            canvasGroup.alpha = Mathf.Lerp(0f, 1f, time);

            yield return null;
        }

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;

        revealCorotoutine = null;
    }

    private void StopReveal()
    {
        if (revealCorotoutine == null)
            return;

        StopCoroutine(revealCorotoutine);
        revealCorotoutine = null;
    }

    public void SetVisible()
    {
        StopReveal();

        canvasGroup.alpha = 1f;
        canvasGroup.blocksRaycasts = true;
    }
}