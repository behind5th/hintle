using UnityEngine;

[RequireComponent(typeof(Canvas))]
[DisallowMultipleComponent]
public class CanvasUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform gameViewport;
    [SerializeField] private RectTransform leftSide;
    [SerializeField] private RectTransform rightSide;

    private RectTransform canvasRect;

    private float lastCanvasWidth = -1f;
    private float lastCanvasHeight = -1f;
    private float lastViewportWidth = -1f;

    private void Awake()
    {
        canvasRect = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        if (canvasRect == null)
            return;

        float canvasWidth = canvasRect.rect.width;
        float canvasHeight = canvasRect.rect.height;
        float viewportWidth = gameViewport.rect.width;

        bool dimensionsChanged = !Mathf.Approximately(canvasWidth, lastCanvasWidth) ||
            !Mathf.Approximately(canvasHeight, lastCanvasHeight) ||
            !Mathf.Approximately(viewportWidth, lastViewportWidth);

        if (dimensionsChanged)
            UpdateSideAreas();
    }

    private void UpdateSideAreas()
    {
        if (canvasRect == null || gameViewport == null || leftSide == null || rightSide == null)
            return;

        float canvasWidth = canvasRect.rect.width;
        float viewportWidth = gameViewport.rect.width;

        if (canvasWidth <= 0f || viewportWidth <= 0f)
            return;

        float sideWidth = (canvasWidth - viewportWidth) / 2f;

        sideWidth = Mathf.Max(0f, sideWidth);

        ConfigureSide(leftSide, 0f, sideWidth);
        ConfigureSide(rightSide, canvasWidth - sideWidth, canvasWidth);

        lastCanvasWidth = canvasWidth;
        lastCanvasHeight = canvasRect.rect.height;
        lastViewportWidth = viewportWidth;
    }

    private void ConfigureSide(RectTransform side, float minX, float maxX)
    {
        side.anchorMin = new Vector2(0f, 0f);
        side.anchorMax = new Vector2(0f, 1f);
        side.pivot = new Vector2(0f, 0.5f);

        side.offsetMin = new Vector2(minX, 0f);
        side.offsetMax = new Vector2(maxX, 0f);
    }
}