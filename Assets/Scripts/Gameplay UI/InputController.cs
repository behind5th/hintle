using Behind5th;
using UnityEngine;
using UnityEngine.InputSystem;

public class InputController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject gamePanel;
    [SerializeField] private GameController gameController;
    [SerializeField] private DigitRowUI[] rows;

    [Header("Number Keypad")]
    [SerializeField] private NumberKeypadUIController numberKeypadUI;

    private int[] currentInput = new int[5];
    private int currentIndex = 0;
    private int currentRow = 0;

    private const int EMPTY = -1;

    private void OnEnable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput += OnTextInput;
    }

    private void OnDisable()
    {
        if (Keyboard.current != null)
            Keyboard.current.onTextInput -= OnTextInput;
    }

    private void Start()
    {
        InitializeInput();
        UpdateRowVisuals();
    }

    private void Update()
    {
        HandleSpecialKeys();
    }

    #region Keyboard Input

    private void OnTextInput(char c)
    {
        AudioManager.Instance?.PlayInputTap();

        if (!CanReceiveKeyboardInput())
            return;

        if (char.IsDigit(c))
            SetDigit(c - '0');
    }

    private void HandleSpecialKeys()
    {
        if (!CanReceiveKeyboardInput())
            return;

        if (Keyboard.current == null)
            return;

        if (Keyboard.current.backspaceKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayInputTap();
            DeleteDigit();
        }

        if (Keyboard.current.enterKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayInputTap();
            Submit();
        }

        if (Keyboard.current.leftArrowKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayInputTap();
            MoveCursor(-1);
        }

        if (Keyboard.current.rightArrowKey.wasPressedThisFrame)
        {
            AudioManager.Instance?.PlayInputTap();
            MoveCursor(1);
        }
    }

    #endregion
    #region Input Logic

    public void SetDigit(int digit)
    {
        if (currentRow >= rows.Length)
            return;

        currentInput[currentIndex] = digit;
        rows[currentRow].SetDigit(currentIndex, digit);

        if (currentIndex == 0)
            rows[currentRow].CancelInvalidFirstDigitFeedback();

        if (currentIndex < currentInput.Length - 1)
            currentIndex++;

        UpdateCursorVisual();
    }

    public void DeleteDigit()
    {
        if (currentRow >= rows.Length)
            return;

        int deleteIndex = currentIndex;

        if (currentInput[deleteIndex] == EMPTY)
        {
            if (deleteIndex == 0)
                return;

            deleteIndex--;
        }

        currentInput[deleteIndex] = EMPTY;
        rows[currentRow].ClearDigit(deleteIndex);

        currentIndex = deleteIndex;

        UpdateCursorVisual();
    }

    public void MoveCursor(int direction)
    {
        currentIndex += direction;

        currentIndex = Maths.Clamp(currentIndex, 0, currentInput.Length - 1);
        UpdateCursorVisual(); ;
    }

    public void Submit()
    {
        if (!gameController.IsPlaying)
            return;

        string guess = GetInputAsString();

        if (guess.Contains("-"))
            return;

        if (guess[0] == '0')
        {
            rows[currentRow].ShowInvalidFirstDigitFeedback();
            return;
        }

        gameController.SubmitAttempt(guess);

        for (int i = 0; i < guess.Length; i++)
        {
            int digit = guess[i] - '0';
            numberKeypadUI?.MarkNumberAsUsed(digit);
        }

        if (!gameController.IsPlaying)
            return;

        ResetInput();
        UpdateRowVisuals();
    }

    public void SetCell(int cell)
    {
        if (cell < 0 || cell >= currentInput.Length)
            return;

        currentIndex = cell;
        UpdateCursorVisual();
    }

    #endregion
    #region Helpers

    private void InitializeInput()
    {
        for (int i = 0; i < currentInput.Length; i++)
            currentInput[i] = EMPTY;

        currentRow = 0;
        currentIndex = 0;

        UpdateRowVisuals();
        UpdateCursorVisual(); ;
    }

    private void ResetInput()
    {
        for (int i = 0; i < currentInput.Length; i++)
            currentInput[i] = EMPTY;

        currentRow++;
        currentIndex = 0;
    }

    private string GetInputAsString()
    {
        string result = "";

        for (int i = 0; i < currentInput.Length; i++)
        {
            if (currentInput[i] == EMPTY)
                result += "-";
            else
                result += currentInput[i].ToString();
        }

        return result;
    }

    private void UpdateRowVisuals()
    {
        for (int i = 0; i < rows.Length; i++)
        {
            if (i < currentRow)
            {
                rows[i].SetRowVisualState(true, false);
                rows[i].SetRowInteraction(true);
            }
            else if (i == currentRow)
            {
                rows[i].SetRowVisualState(false, true);
                rows[i].SetRowInteraction(true);
            }
            else
            {
                rows[i].SetRowVisualState(false, false);
                rows[i].SetRowInteraction(false);
            }
        }
    }

    private void UpdateCursorVisual()
    {
        if (currentRow >= rows.Length)
            return;

        rows[currentRow].SetActiveCell(currentIndex);
    }

    private bool CanReceiveKeyboardInput()
    {
        return gamePanel != null && gamePanel.activeInHierarchy && gameController != null && gameController.IsPlaying;
    }

    #endregion
    #region UI Input Hooks

    public void OnNumberButtonPressed(int digit)
    {
        SetDigit(digit);
    }

    public void OnDeleteButtonPressed()
    {
        DeleteDigit();
    }

    public void OnSubmitButtonPressed()
    {
        Submit();
    }

    public void OnCellButtonPressed(int index)
    {
        currentIndex = Mathf.Clamp(index, 0, currentInput.Length - 1);
        UpdateCursorVisual();
    }

    public void ResetForNewGame()
    {
        numberKeypadUI?.ResetUsedNumbers();

        for (int i = 0; i < currentInput.Length; i++)
            currentInput[i] = EMPTY;

        currentRow = 0;
        currentIndex = 0;

        for (int i = 0; i < rows.Length; i++)
            rows[i].ResetRow();

        UpdateRowVisuals();
        UpdateCursorVisual();
    }

    public void OnAttemptCellClicked(int rowIndex, int cellIndex)
    {
        if (rowIndex < 0 || rowIndex >= rows.Length)
            return;

        if (cellIndex < 0 || cellIndex >= currentInput.Length)
            return;

        if (rowIndex < currentRow)
            rows[rowIndex].CycleCellColor(cellIndex);
        else if (rowIndex == currentRow)
            SetCell(cellIndex);
    }

    #endregion
}