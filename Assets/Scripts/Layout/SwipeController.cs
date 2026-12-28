using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(RectTransform))]
public class SwipeController : MonoBehaviour, IBeginDragHandler, IDragHandler, IEndDragHandler
{
    [Header("References")]
    [SerializeField] private RectTransform controlsViewport;
    [SerializeField] private RectTransform controlsTrack;
    [SerializeField] private Animator animator;
    [SerializeField] private RectTransform activeIndicator;

    [Header("Swipe Settings")]
    [SerializeField] private float minimumSwipeDistance = 80f;
    [SerializeField] private float maximumVerticalDeviation = 80f;

    private static readonly int ShowCalculatorHash = Animator.StringToHash("ShowCalculator");

    private bool isDragging;
    private Vector2 dragStartPosition;
    private bool isTransitioning => animator.IsInTransition(0);

    private void Awake()
    {
        if (controlsViewport == null || controlsTrack == null || animator == null)
        {
            Debug.LogError("SwipeController: one or more references are missing.", this);

            enabled = false;
        }

        if (activeIndicator == null)
        {
            Debug.LogError("SwipeController: ActiveIndicator reference is missing", this);

            enabled = false;
            return;
        }
    }

    private void LateUpdate()
    {
        UpdateIndicator();
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        if (eventData.button != PointerEventData.InputButton.Left)
            return;

        if (isTransitioning)
            return;

        isDragging = true;
        dragStartPosition = eventData.position;
    }

    public void OnDrag(PointerEventData eventData)
    {

    }

    public void OnEndDrag(PointerEventData eventData)
    {
        if (!isDragging)
            return;

        isDragging = false;

        if (isTransitioning)
            return;

        Vector2 dragDelta = eventData.position - dragStartPosition;

        if (Mathf.Abs(dragDelta.x) < minimumSwipeDistance)
            return;

        if (Mathf.Abs(dragDelta.y) > maximumVerticalDeviation)
            return;

        if (Mathf.Abs(dragDelta.x) <= Mathf.Abs(dragDelta.y))
            return;

        bool showCalculator = dragDelta.x < 0f;

        SetPanel(showCalculator);
    }

    public void ShowCalculator()
    {
        SetPanel(true);
    }

    public void ShowKeyboard()
    {
        SetPanel(false);
    }

    private void SetPanel(bool showCalculator)
    {
        if (animator == null || animator.IsInTransition(0))
            return;

        animator.SetBool(ShowCalculatorHash, showCalculator);
    }

    private void UpdateIndicator()
    {
        if (activeIndicator == null || animator == null)
            return;

        RectTransform parent = activeIndicator.parent as RectTransform;

        if (parent == null)
            return;

        float halfWidth = parent.rect.width * 0.5f;

        activeIndicator.SetSizeWithCurrentAnchors(RectTransform.Axis.Horizontal, halfWidth - 8f);

        activeIndicator.SetSizeWithCurrentAnchors(RectTransform.Axis.Vertical, parent.rect.height - 8f);

        float targetX = animator.GetBool(ShowCalculatorHash) ? halfWidth * 0.5f : -halfWidth * 0.5f;

        Vector2 position = activeIndicator.anchoredPosition;

        position.x = Mathf.Lerp(position.x, targetX, Time.deltaTime * 12f);

        activeIndicator.anchoredPosition = position;
    }
}