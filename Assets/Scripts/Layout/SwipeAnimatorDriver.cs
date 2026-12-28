using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public class SwipeAnimatorDriver : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform controlsViewport;
    [SerializeField] private RectTransform controlsTrack;

    [Header("Animation")]
    [SerializeField, Range(0f, 1f)] private float progress;

    private RectTransform track;

    private void Awake()
    {
        track = GetComponent<RectTransform>();
    }

    private void LateUpdate()
    {
        UpdatePosition();
    }

    private void UpdatePosition()
    {
        if (controlsViewport == null || track == null)
            return;

        float targetX = -progress * controlsViewport.rect.width;

        Vector2 position = track.anchoredPosition;
        position.x = targetX;

        track.anchoredPosition = position;
    }
}