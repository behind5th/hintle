using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class ControlsAreaController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform controlsArea;
    [SerializeField] private RectTransform controlsViewport;
    [SerializeField] private RectTransform controlsTrack;
    [SerializeField] private RectTransform keyboardPanel;
    [SerializeField] private RectTransform calculatorPanel;
    [SerializeField] private RectTransform swipeInfo;

    [Header("Layout Settings")]
    [SerializeField] private float swipeInfoHeight = 46f;
    [SerializeField] private float controlsSpacing = 8f;

    private Vector2 previousAreaSize;

    private void Awake()
    {
        if (controlsArea == null)
            controlsArea = GetComponent<RectTransform>();

        if (controlsViewport == null || controlsTrack == null || keyboardPanel == null || calculatorPanel == null || swipeInfo == null)
        {
            Debug.LogError("ControlsAreaController: one or more UI references are not assigned.", this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        UpdateLayout();
    }

    private void Update()
    {
        if (controlsArea.rect.size != previousAreaSize)
            UpdateLayout();
    }

    private void UpdateLayout()
    {
        if (controlsArea == null || controlsViewport == null || swipeInfo == null)
            return;

        float availableHeight = controlsArea.rect.height;

        float viewportHeight = Mathf.Max(0f, availableHeight - swipeInfoHeight - controlsSpacing);

        swipeInfo.anchorMin = new Vector2(0f, 0f);
        swipeInfo.anchorMax = new Vector2(1f, 0f);
        swipeInfo.pivot = new Vector2(0.5f, 0f);
        swipeInfo.sizeDelta = new Vector2(0f, swipeInfoHeight);
        swipeInfo.anchoredPosition = Vector2.zero;

        controlsViewport.anchorMin = new Vector2(0f, 1f);
        controlsViewport.anchorMax = new Vector2(1f, 1f);
        controlsViewport.pivot = new Vector2(0.5f, 1f);
        controlsViewport.sizeDelta = new Vector2(0f, viewportHeight);
        controlsViewport.anchoredPosition = Vector2.zero;

        float viewportWidth = controlsViewport.rect.width;

        controlsTrack.anchorMin = new Vector2(0f, 0f);
        controlsTrack.anchorMax = new Vector2(0f, 1f);
        controlsTrack.pivot = new Vector2(0f, 0.5f);
        controlsTrack.sizeDelta = new Vector2(viewportWidth * 2, 0f);
        controlsTrack.anchoredPosition = Vector2.zero;

        float panelWidth = viewportWidth;

        keyboardPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, panelWidth);

        calculatorPanel.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, panelWidth);

        previousAreaSize = controlsArea.rect.size;
    }
}