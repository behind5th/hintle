using System.Collections.Generic;
using UnityEngine;

public class GameController : MonoBehaviour
{
    private string secretCode;

    private int currentAttempt = 0;
    private List<Hint> hints = new List<Hint>();

    private CodeGenerator codeGenerator;
    private HintAnalyzer hintAnalyzer;

    [Header("References")]
    [SerializeField] private HintContext hintContext;
    [SerializeField] private HintUIController hintUI;
    [SerializeField] private InputController inputController;
    [SerializeField] private FeedbackUI[] feedbackRows;
    [SerializeField] private GameObject endGamePanel;
    [SerializeField] private EndGameUIController endGameUI;

    private const int TOTAL_ATTEMPTS = 8;
    private const int TOTAL_HINTS = 7;
    private GameState gameState = GameState.Playing;
    private int hintsRevelead = 0;
    private double gameStartTime;
    private bool gameRecorded;

    public bool IsPlaying => gameState == GameState.Playing;

#if UNITY_EDITOR || HINTLE_DEBUG
    public string DebugSecretCode => secretCode;

    public IReadOnlyList<Hint> DebugHints => hints;
    public int DebugRevealedHints => hintsRevelead;
#endif

    private void Awake()
    {
        codeGenerator = new CodeGenerator();
        hintAnalyzer = new HintAnalyzer();
    }

    private void Start()
    {
        PreStartGame();
    }

    public void PreStartGame()
    {
        StartGame(null);
    }

    public void StartGame(string customCode)
    {
        gameState = GameState.Playing;
        currentAttempt = 0;
        hintsRevelead = 0;

        gameRecorded = false;
        StatisticsManager.Instance?.StartGameTimer();

        if (endGamePanel != null && endGameUI != null)
        {
            endGamePanel.SetActive(true);
            endGameUI.ResetEndGame();
        }

        foreach (FeedbackUI feedback in feedbackRows)
        {
            if (feedback != null)
                feedback.Hide();
        }

        if (inputController != null)
            inputController.ResetForNewGame();

        secretCode = string.IsNullOrEmpty(customCode) ? codeGenerator.Generate() : customCode;

        GenerateHints();
    }

#if UNITY_EDITOR || HINTLE_DEBUG
    public bool DebugStartGame(string customCode)
    {
        if (string.IsNullOrEmpty(customCode) || customCode.Length != 5)
            return false;

        if (customCode[0] == '0')
            return false;

        HashSet<char> digits = new HashSet<char>();

        foreach (char digit in customCode)
        {
            if (digit < '0' || digit > '9')
                return false;

            if (!digits.Add(digit))
                return false;
        }

        StartGame(customCode);
        return true;
    }
#endif

    public void SubmitAttempt(string playerGuess)
    {
        if (gameState != GameState.Playing)
            return;

        if (string.IsNullOrEmpty(playerGuess) || playerGuess.Length != secretCode.Length)
            return;

        if (currentAttempt >= TOTAL_ATTEMPTS)
            return;

        currentAttempt++;

        HapticFeedback.Vibrate();

        if (playerGuess == secretCode)
        {
            EndGame(GameState.Won);
            return;
        }

        if (currentAttempt >= TOTAL_ATTEMPTS)
        {
            EndGame(GameState.Lost);
            return;
        }

        DotFeedback feedback = FeedbackAnalyzer.Analyze(playerGuess, secretCode);

        if (currentAttempt >= 6 && currentAttempt <= 7)
        {
            int feedbackIndex = currentAttempt - 6;

            if (feedbackIndex < feedbackRows.Length)
            {
                feedbackRows[feedbackIndex].SetFeedback(feedback);
                feedbackRows[feedbackIndex].Show();
            }
        }

        RevealHint();
    }

    private void RevealHint()
    {
        if (hintUI == null)
        {
            Debug.LogError("HintUI not linked!");
            return;
        }

        hintUI.RevealNextHint();
        hintsRevelead++;

        AudioManager.Instance?.PlayHintReveal();
    }

    private void EndGame(GameState result)
    {
        if (gameState != GameState.Playing)
            return;

        gameState = result;

        if (!gameRecorded)
        {
            double duration = StatisticsManager.Instance != null ? StatisticsManager.Instance.StopGameTimer() : 0d;

            StatisticsManager.Instance?.RegisterGame(result, currentAttempt, hintsRevelead, duration);

            gameRecorded = true;
        }

        if (result == GameState.Won)
            AudioManager.Instance?.PlayGameWon();
        else if (result == GameState.Lost)
            AudioManager.Instance?.PlayGameLost();

        int possibleCodes = hintContext.GetPossibleCodesCount(hintsRevelead);

        if (endGamePanel != null && endGameUI != null)
            endGameUI.Setup(result, secretCode, currentAttempt, possibleCodes);
    }

    public void RestartGame()
    {
        PreStartGame();
    }

    public void CloseEndGamePanel()
    {
        if (gameState == GameState.Playing)
            return;

        endGameUI.ResumeGame();
    }

    private void GenerateHints()
    {
        hints.Clear();

        if (hintContext == null || hintUI == null)
        {
            Debug.LogError("HintContext or HintUI not linked!");
            return;
        }

        hintContext.Initialize(codeGenerator, secretCode);

        hints = hintAnalyzer.GenerateHints(secretCode, hintContext, 20);

        hintUI.Setup(hints);
    }
}

public enum GameState
{
    Playing, Won, Lost
}