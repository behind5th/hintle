using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HintUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private HintRowUI[] hintRows;
    [SerializeField] private LocalizationManager localizationManager;
    [SerializeField] private ScrollRect hintScrollRect;

    [Header("Display Settings")]
    [SerializeField] private HintDisplayMode displayMode = HintDisplayMode.Classic;

    private List<Hint> hints;
    private int revealedCount = 0;

    private Coroutine scrollCoroutine;

    private void OnEnable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged += RefreshHints;
    }

    private void OnDisable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged -= RefreshHints;

        if (scrollCoroutine != null)
        {
            StopCoroutine(scrollCoroutine);
            scrollCoroutine = null;
        }
    }

    public void Setup(List<Hint> generatedHints)
    {
        if (generatedHints == null)
            throw new ArgumentNullException(nameof(generatedHints));

        hints = generatedHints;
        revealedCount = 0;

        if (SettingsManager.Instance != null)
            displayMode = SettingsManager.Instance.HintFormat == "math" ? HintDisplayMode.Mathematical : HintDisplayMode.Classic;

        RefreshHints();
    }

    private void RefreshHints()
    {
        if (hints == null)
            return;

        for (int i = 0; i < hintRows.Length; i++)
        {
            if (i >= hints.Count)
            {
                hintRows[i].gameObject.SetActive(false);
                continue;
            }

            string formattedHint = HintFormatter.Format(hints[i], displayMode,
                localizationManager != null ? localizationManager.LocalizeHint : null);

            hintRows[i].Setup(formattedHint, i);

            if (i < revealedCount)
            {
                hintRows[i].gameObject.SetActive(true);
                hintRows[i].SetVisible();
            }
            else
                hintRows[i].gameObject.SetActive(false);
        }

        if (revealedCount > 0)
            StartScrollToLatestHint();
    }

    public void SetDisplayMode(HintDisplayMode mode)
    {
        displayMode = mode;
        RefreshHints();
    }

    public void RevealNextHint()
    {
        if (hints == null || revealedCount >= hints.Count)
            return;

        hintRows[revealedCount].gameObject.SetActive(true);
        hintRows[revealedCount].Reveal();

        revealedCount++;

        StartScrollToLatestHint();
    }

    public void ResetHints()
    {
        revealedCount = 0;

        if (scrollCoroutine != null)
        {
            StopCoroutine(scrollCoroutine);
            scrollCoroutine = null;
        }

        foreach (HintRowUI row in hintRows)
            row.gameObject.SetActive(false);

        if (hintScrollRect != null)
            hintScrollRect.verticalNormalizedPosition = 1f;
    }

    private void StartScrollToLatestHint()
    {
        if (hintScrollRect == null || hintScrollRect.content == null)
            return;

        if (scrollCoroutine != null)
            StopCoroutine(scrollCoroutine);

        scrollCoroutine = StartCoroutine(ScrollToLatestHint());
    }

    private IEnumerator ScrollToLatestHint()
    {
        yield return new WaitForEndOfFrame();

        Canvas.ForceUpdateCanvases();

        LayoutRebuilder.ForceRebuildLayoutImmediate(hintScrollRect.content);

        Canvas.ForceUpdateCanvases();

        hintScrollRect.StopMovement();

        hintScrollRect.verticalNormalizedPosition = 0f;

        scrollCoroutine = null;
    }
}