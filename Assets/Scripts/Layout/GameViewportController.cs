using UnityEngine;

[ExecuteAlways]
[RequireComponent(typeof(RectTransform))]
public class GameViewportController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform viewport;

    [Header("Layout Settings")]
    [SerializeField, Range(0.1f, 1f)] private float portraitWidthToHeightRatio = 9f / 16f;

    [SerializeField, Range(0.1f, 1f)] private float landscapeWidthToHeightRatio = 1f;

    private RectTransform parentRect;
    private Vector2 previousParentSize;

    private void Awake()
    {
        if (viewport == null)
            viewport = GetComponent<RectTransform>();

        parentRect = viewport.parent as RectTransform;

        if (parentRect == null)
        {
            Debug.LogError("GameViewportController: the parent of GameViewport must have a RectTransform.", this);

            enabled = false;
            return;
        }

        ConfigureAnchors();
    }

    private void OnEnable()
    {
        UpdateViewportSize();
    }

    private void Update()
    {
        if (parentRect == null)
            return;

        Vector2 currentParentSize = parentRect.rect.size;

        if (currentParentSize != previousParentSize)
            UpdateViewportSize();
    }

    private void ConfigureAnchors()
    {
        viewport.anchorMin = new Vector2(0.5f, 0.5f);
        viewport.anchorMax = new Vector2(0.5f, 0.5f);
        viewport.pivot = new Vector2(0.5f, 0.5f);
        viewport.anchoredPosition = Vector2.zero;
    }

    private void UpdateViewportSize()
    {
        if (parentRect == null || viewport == null)
            return;

        Vector2 availableSize = parentRect.rect.size;

        if (availableSize.x <= 0f || availableSize.y <= 0f)
            return;

        float targetRatio = availableSize.x > availableSize.y ? landscapeWidthToHeightRatio : portraitWidthToHeightRatio;

        float availableRatio = availableSize.x / availableSize.y;

        float viewportWidth;
        float viewportHeight;

        if (availableRatio > targetRatio)
        {
            viewportHeight = availableSize.y;
            viewportWidth = viewportHeight * targetRatio;
        }
        else
        {
            viewportWidth = availableSize.x;
            viewportHeight = viewportWidth / targetRatio;
        }

        viewport.sizeDelta = new Vector2(viewportWidth, viewportHeight);

        previousParentSize = availableSize;
    }
}