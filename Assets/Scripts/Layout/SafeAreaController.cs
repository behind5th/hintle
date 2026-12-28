using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SafeAreaController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform safeArea;

    private RectTransform parentRect;

    private Rect previousSafeArea;
    private Rect previousParentScreenRect;

    private void Awake()
    {
        if (safeArea == null)
            safeArea = GetComponent<RectTransform>();

        parentRect = safeArea.parent as RectTransform;

        if (parentRect == null)
        {
            Debug.LogError("SafeAreaController: SafeArea must have a parent with a RectTransform.", this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        UpdateSafeArea();
    }

    private void Update()
    {
        Rect currentSafeArea = Screen.safeArea;
        Rect currentParentScreenRect = GetParentScreenRect();

        if (currentSafeArea != previousSafeArea || currentParentScreenRect != previousParentScreenRect)
            UpdateSafeArea();
    }

    private Rect GetParentScreenRect()
    {
        Vector3[] corners = new Vector3[4];
        parentRect.GetWorldCorners(corners);

        Vector2 bottomLeft = RectTransformUtility.WorldToScreenPoint(null, corners[0]);

        Vector2 topRight = RectTransformUtility.WorldToScreenPoint(null, corners[2]);

        return Rect.MinMaxRect(bottomLeft.x, bottomLeft.y, topRight.x, topRight.y);
    }

    private void UpdateSafeArea()
    {
        if (safeArea == null || parentRect == null)
            return;

        Rect screenSafeArea = Screen.safeArea;
        Rect parentScreenRect = GetParentScreenRect();

        float xMin = Mathf.Max(screenSafeArea.xMin, parentScreenRect.xMin);
        float yMin = Mathf.Max(screenSafeArea.yMin, parentScreenRect.yMin);
        float xMax = Mathf.Min(screenSafeArea.xMax, parentScreenRect.xMax);
        float yMax = Mathf.Min(screenSafeArea.yMax, parentScreenRect.yMax);

        Rect intersection = Rect.MinMaxRect(xMin, yMin, xMax, yMax);

        if (intersection.width <= 0f || intersection.height <= 0f)
            return;

        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, intersection.min, null, out Vector2 localBottomLeft);
        RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRect, intersection.max, null, out Vector2 localTopRight);

        Vector2 parentSize = parentRect.rect.size;

        Vector2 anchorMin = new Vector2(localBottomLeft.x / parentSize.x + parentRect.pivot.x, localBottomLeft.y / parentSize.y + parentRect.pivot.y);

        Vector2 anchorMax = new Vector2(localTopRight.x / parentSize.x + parentRect.pivot.x, localTopRight.y / parentSize.y + parentRect.pivot.y);

        safeArea.anchorMin = anchorMin;
        safeArea.anchorMax = anchorMax;

        safeArea.offsetMin = Vector2.zero;
        safeArea.offsetMax = Vector2.zero;

        previousSafeArea = screenSafeArea;
        previousParentScreenRect = parentScreenRect;
    }
}