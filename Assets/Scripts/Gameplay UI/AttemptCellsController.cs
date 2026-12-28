using UnityEngine;
using UnityEngine.UI;

public class AttemptCellsController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private RectTransform attemptRow;
    [SerializeField] private LayoutElement[] cells;
    [SerializeField] private LayoutElement resetButton;

    [Header("Cell Layout")]
    [SerializeField, Range(0.5f, 1f)] private float cellHeightRatio = 0.8f;

    [Header("Reset Button Layout")]
    [SerializeField, Range(0.3f, 1f)] private float resetButtonRatio = 0.55f;

    private float previousRowHeight = -1f;

    private void Awake()
    {
        if (attemptRow == null)
            attemptRow = GetComponent<RectTransform>();

        if (cells == null || cells.Length != 5)
        {
            Debug.LogError("AttemptCellsController: exactly 5 cells must be assigned.", this);

            enabled = false;
            return;
        }

        if (resetButton == null)
        {
            Debug.LogError("AttemptCellsController: Reset Button not assigned.", this);

            enabled = false;
        }
    }

    private void OnEnable()
    {
        UpdateCellSizes(true);
    }

    private void LateUpdate()
    {
        UpdateCellSizes(false);
    }

    private void UpdateCellSizes(bool force)
    {
        if (attemptRow == null || cells == null || resetButton == null)
            return;

        float rowHeight = attemptRow.rect.height;

        if (float.IsNaN(rowHeight) || float.IsInfinity(rowHeight) || rowHeight <= 0f)
            return;

        if (!force && Mathf.Approximately(rowHeight, previousRowHeight))
            return;

        float cellSize = rowHeight * cellHeightRatio;
        float buttonSize = rowHeight * resetButtonRatio;

        if (cellSize <= 0f || buttonSize <= 0f)
            return;

        foreach (LayoutElement cell in cells)
        {
            if (cell == null)
                continue;

            cell.minWidth = 0f;
            cell.minHeight = 0f;

            cell.preferredWidth = cellSize;
            cell.preferredHeight = cellSize;

            cell.flexibleWidth = 0f;
            cell.flexibleHeight = 0f;
        }

        resetButton.minWidth = 0f;
        resetButton.minHeight = 0f;

        resetButton.preferredWidth = buttonSize;
        resetButton.preferredHeight = buttonSize;

        resetButton.flexibleWidth = 0f;
        resetButton.flexibleHeight = 0f;

        previousRowHeight = rowHeight;

        LayoutRebuilder.MarkLayoutForRebuild(attemptRow);
    }
}