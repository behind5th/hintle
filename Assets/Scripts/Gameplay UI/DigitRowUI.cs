using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

public class DigitRowUI : MonoBehaviour
{
    [Header("Cells")]
    [SerializeField] private TextMeshProUGUI[] cellsText;
    [SerializeField] private GameObject[] cells;
    [SerializeField] private GameObject[] cellOutlines;

    [Header("Cell Buttons")]
    [SerializeField] private Button[] cellButtons;

    [Header("Reset Button")]
    [SerializeField] private Button resetColorsButton;
    [SerializeField] private CanvasGroup resetButtonCanvasGroup;

    [Header("Input")]
    [SerializeField] private InputController inputController;
    [SerializeField] private int rowIndex;

    [Header("Digit Text Material")]
    [SerializeField] private Material attemptDigitMaterial;

    [Header("Cell Appearance")]
    [SerializeField, Range(0f, 1f)] private float currentCellAlpha = 0.6f;
    [SerializeField, Range(0f, 1f)] private float inactiveCellAlpha = 0.3f;

    [SerializeField] private Color darkThemeCellOutline = new Color32(145, 151, 162, 255);
    [SerializeField] private Color lightThemeCellOutline = new Color32(105, 111, 122, 255);

    private Material runtimeDigitMaterial;
    private UnityAction[] cellClickActions;

    private enum CellColorState
    {
        Original, Circle, Triangle
    }

    private CellColorState[] colorStates = new CellColorState[5];
    private int activeCellIndex = -1;
    private bool isInvalidFirstDigitFeedbackActive;
    private Coroutine invalidCodeCoroutine;
    private bool isPreviousRow;
    private bool isCurrentRow;

    private void Awake()
    {
        if (attemptDigitMaterial != null)
        {
            runtimeDigitMaterial = new Material(attemptDigitMaterial);

            foreach (TextMeshProUGUI digitText in cellsText)
            {
                if (digitText != null)
                    digitText.fontMaterial = runtimeDigitMaterial;
            }
        }

        if (resetColorsButton != null)
            resetColorsButton.onClick.AddListener(ResetCellColors);

        cellClickActions = new UnityAction[cellButtons.Length];

        for (int i = 0; i < cellButtons.Length; i++)
        {
            if (cellButtons[i] == null)
                continue;

            int cellIndex = i;

            cellClickActions[i] = () => OnCellClicked(cellIndex);
            cellButtons[i].onClick.AddListener(cellClickActions[i]);
        }

        SetActiveCell(-1);
        ResetCellColors();
        ShowResetButton(false);
    }

    private void OnEnable()
    {
        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged += RefreshCellColors;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.PaletteChanged += RefreshCellColors;

        RefreshCellColors();
    }

    private void OnDisable()
    {
        if (ThemeManager.Instance != null)
            ThemeManager.Instance.ThemeChanged -= RefreshCellColors;

        if (FeedbackPaletteManager.Instance != null)
            FeedbackPaletteManager.Instance.PaletteChanged -= RefreshCellColors;
    }

    private void OnDestroy()
    {
        if (resetColorsButton != null)
            resetColorsButton.onClick.RemoveListener(ResetCellColors);

        if (cellButtons != null && cellClickActions != null)
        {
            for (int i = 0; i < cellButtons.Length; i++)
            {
                if (cellButtons[i] != null && cellClickActions[i] != null)
                    cellButtons[i].onClick.RemoveListener(cellClickActions[i]);
            }
        }

        if (runtimeDigitMaterial != null)
            Destroy(runtimeDigitMaterial);
    }

    public void SetDigit(int index, int value)
    {
        cellsText[index].text = value.ToString();
        RefreshCellAppearance();
    }

    public void Clear()
    {
        foreach (var digit in cellsText)
            digit.text = "";

        RefreshCellAppearance();
    }

    public void ClearDigit(int index)
    {
        cellsText[index].text = "";
        RefreshCellAppearance();
    }

    public void SetActiveCell(int index)
    {
        activeCellIndex = index;
        RefreshCellAppearance();
    }

    private void RefreshCellAppearance()
    {
        if (ThemeManager.Instance == null || ThemeManager.Instance.ActivePalette == null)
            return;

        bool isDarkTheme = ThemeManager.Instance.CurrentTheme == "dark";

        Color normalOutlineColor = isDarkTheme ? darkThemeCellOutline : lightThemeCellOutline;

        for (int i = 0; i < cells.Length; i++)
        {
            if (cells[i] == null)
                continue;

            Image cellImage = cells[i].GetComponent<Image>();
            Image outlineImage = cellOutlines[i] != null ? cellOutlines[i].GetComponent<Image>() : null;

            bool isFilled = !string.IsNullOrEmpty(cellsText[i].text);
            bool isSelected = isCurrentRow && i == activeCellIndex;

            float alpha = isPreviousRow ? 1f : isSelected || (isCurrentRow && isFilled) ? currentCellAlpha : inactiveCellAlpha;

            if (cellImage != null)
            {
                Color fillColor = GetCellBaseColor(i);
                fillColor.a = alpha;
                cellImage.color = fillColor;
            }

            if (outlineImage != null)
            {
                Color outlineColor;

                if (isInvalidFirstDigitFeedbackActive && i == 0)
                    outlineColor = new Color32(255, 65, 65, 255);
                else if (isSelected)
                    outlineColor = ThemeManager.Instance.ActivePalette.primaryText;
                else
                {
                    outlineColor = normalOutlineColor;

                    if (!isPreviousRow && !isCurrentRow)
                        outlineColor.a *= inactiveCellAlpha;
                }

                outlineImage.color = outlineColor;
                cellOutlines[i].SetActive(!isPreviousRow);
            }
        }
    }

    private Color GetCellBaseColor(int index)
    {
        switch (colorStates[index])
        {
            case CellColorState.Circle:
                if (FeedbackPaletteManager.Instance != null)
                    return FeedbackPaletteManager.Instance.CircleColor;
                break;
            case CellColorState.Triangle:
                if (FeedbackPaletteManager.Instance != null)
                    return FeedbackPaletteManager.Instance.TriangleColor;
                break;
        }

        return ThemeManager.Instance.ActivePalette.secondaryControl;
    }

    public void SetRowVisualState(bool previous, bool current)
    {
        isPreviousRow = previous;
        isCurrentRow = current;

        RefreshCellAppearance();
    }

    public void ResetRow()
    {
        CancelInvalidFirstDigitFeedback();
        Clear();
        SetActiveCell(-1);

        foreach (GameObject cell in cells)
        {
            CanvasGroup group = cell.GetComponent<CanvasGroup>();

            if (group != null)
            {
                group.interactable = true;
                group.blocksRaycasts = true;
            }
        }

        ResetCellColors();
        ShowResetButton(false);
    }

    public void CycleCellColor(int index)
    {
        if (index < 0 || index >= cells.Length)
            return;

        colorStates[index] = colorStates[index] switch
        {
            CellColorState.Original => CellColorState.Circle,
            CellColorState.Circle => CellColorState.Triangle,
            CellColorState.Triangle => CellColorState.Original,
            _ => CellColorState.Original
        };

        RefreshCellAppearance();
        RefreshResetButtonVisibility();
    }

    private void RefreshResetButtonVisibility()
    {
        bool hasMarkedCells = false;

        foreach (CellColorState state in colorStates)
        {
            if (state != CellColorState.Original)
            {
                hasMarkedCells = true;
                break;
            }
        }

        ShowResetButton(hasMarkedCells);
    }

    public void ResetCellColors()
    {
        for (int i = 0; i < colorStates.Length; i++)
            colorStates[i] = CellColorState.Original;

        RefreshCellColors();
        ShowResetButton(false);
    }

    private void RefreshCellColors()
    {
        RefreshDigitTextOutlines();
        RefreshCellAppearance();
    }

    private void RefreshDigitTextOutlines()
    {
        if (runtimeDigitMaterial == null || ThemeManager.Instance == null || ThemeManager.Instance.ActivePalette == null)
            return;

        Color outlineColor = ThemeManager.Instance.ActivePalette.background;

        runtimeDigitMaterial.SetColor(ShaderUtilities.ID_OutlineColor, outlineColor);
    }

    public void ShowResetButton(bool visible)
    {
        if (resetButtonCanvasGroup == null)
            return;

        resetButtonCanvasGroup.alpha = visible ? 1f : 0f;
        resetButtonCanvasGroup.interactable = visible;
        resetButtonCanvasGroup.blocksRaycasts = visible;
    }

    public void OnCellClicked(int cellIndex)
    {
        if (inputController == null)
            return;

        inputController.OnAttemptCellClicked(rowIndex, cellIndex);
    }

    public void SetCellsInteractable(bool interactable)
    {
        foreach (GameObject cell in cells)
        {
            CanvasGroup group = cell.GetComponent<CanvasGroup>();

            if (group == null)
                continue;

            group.interactable = interactable;
            group.blocksRaycasts = interactable;
        }
    }

    public void SetRowInteraction(bool cellsInteractable)
    {
        SetCellsInteractable(cellsInteractable);
        RefreshResetButtonVisibility();
    }

    public void ShowInvalidFirstDigitFeedback()
    {
        if (cellOutlines[0] == null)
            return;

        if (invalidCodeCoroutine != null)
            StopCoroutine(invalidCodeCoroutine);

        invalidCodeCoroutine = StartCoroutine(InvalidFirstDigitFeedback());
    }

    private IEnumerator InvalidFirstDigitFeedback()
    {
        isInvalidFirstDigitFeedbackActive = true;
        RefreshCellAppearance();

        yield return new WaitForSecondsRealtime(0.7f);

        isInvalidFirstDigitFeedbackActive = false;
        invalidCodeCoroutine = null;

        RefreshCellAppearance();
    }

    public void CancelInvalidFirstDigitFeedback()
    {
        if (invalidCodeCoroutine != null)
        {
            StopCoroutine(invalidCodeCoroutine);
            invalidCodeCoroutine = null;
        }

        isInvalidFirstDigitFeedbackActive = false;
        RefreshCellAppearance();
    }
}