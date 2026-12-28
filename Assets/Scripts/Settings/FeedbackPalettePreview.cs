using UnityEngine;
using UnityEngine.UI;

public class FeedbackPalettePreview : MonoBehaviour
{
    [Header("Preview References")]
    [SerializeField] private Image circlePreview;
    [SerializeField] private Image trianglePreview;

    private void OnEnable()
    {
        if (FeedbackPaletteManager.Instance == null)
            return;

        FeedbackPaletteManager.Instance.PaletteChanged += RefreshPreview;

        RefreshPreview();
    }

    private void OnDisable()
    {
        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.PaletteChanged -= RefreshPreview;
    }

    private void RefreshPreview()
    {
        if (FeedbackPaletteManager.Instance == null)
            return;

        circlePreview.color = FeedbackPaletteManager.Instance.CircleColor;
        trianglePreview.color = FeedbackPaletteManager.Instance.TriangleColor;
    }
}