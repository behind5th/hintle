using Behind5th;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class FeedbackUI : MonoBehaviour
{
    [Header("Containers")]
    [SerializeField] private Transform greenDotsContainer;
    [SerializeField] private Transform yellowTrianglesContainer;

    [Header("Prefabs")]
    [SerializeField] private GameObject greenDotPrefab;
    [SerializeField] private GameObject yellowTrianglePrefab;

    [SerializeField] private CanvasGroup canvasGroup;

    private readonly List<GameObject> greenDots = new();
    private readonly List<GameObject> yellowTriangles = new();

    private const int MaxIndicators = 5;

    private void OnEnable()
    {
        if (FeedbackPaletteManager.Instance != null)
        {
            FeedbackPaletteManager.Instance.PaletteChanged += RefreshIndicatorColors;
            RefreshIndicatorColors();
        }
    }

    private void OnDisable()
    {
        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.PaletteChanged -= RefreshIndicatorColors;
    }


    public void SetFeedback(DotFeedback feedback)
    {
        int greenCount = Maths.Clamp(feedback.GreenDots, 0, MaxIndicators);

        int yellowCount = Maths.Clamp(feedback.YellowDots, 0, MaxIndicators - greenCount);

        Color circleColor = FeedbackPaletteManager.Instance.CircleColor;
        Color triangleColor = FeedbackPaletteManager.Instance.TriangleColor;

        UpdateIndicators(greenDots, greenDotsContainer, greenDotPrefab, greenCount, circleColor);

        UpdateIndicators(yellowTriangles, yellowTrianglesContainer, yellowTrianglePrefab, yellowCount, triangleColor);
    }

    private void UpdateIndicators(List<GameObject> indicators, Transform container, GameObject prefab, int requiredCount, Color indicatorColor)
    {
        if (container == null || prefab == null)
        {
            Debug.LogError("FeedbackUI: container or prefab not assigned.", this);
            return;
        }

        while (indicators.Count < requiredCount)
        {
            GameObject indicator = Instantiate(prefab, container);
            indicators.Add(indicator);
        }

        foreach (GameObject indicator in indicators)
        {
            Image image = indicator.GetComponentInChildren<Image>(true);

            if (image != null)
                image.color = indicatorColor;
            else
                Debug.LogWarning($"No Image found in prefab instance: {indicator.name}", indicator);
        }

        for (int i = 0; i < indicators.Count; i++)
            indicators[i].SetActive(i < requiredCount);
    }

    private void RefreshIndicatorColors()
    {
        if (FeedbackPaletteManager.Instance == null)
            return;

        Color circleColor = FeedbackPaletteManager.Instance.CircleColor;
        Color triangleColor = FeedbackPaletteManager.Instance.TriangleColor;

        foreach (GameObject dot in greenDots)
        {
            Image image = dot.GetComponentInChildren<Image>(true);

            if (image != null)
                image.color = circleColor;
        }

        foreach (GameObject triangle in yellowTriangles)
        {
            Image image = triangle.GetComponentInChildren<Image>(true);

            if (image != null)
                image.color = triangleColor;
        }
    }

    public void Show()
    {
        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Hide()
    {
        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        foreach (GameObject dot in greenDots)
            dot.SetActive(false);
        foreach (GameObject triangle in yellowTriangles)
            triangle.SetActive(false);
    }
}