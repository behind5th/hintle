using TMPro;
using UnityEngine;

public class DebugPanelController : MonoBehaviour
{
    [Header("Secret Code")]
    [SerializeField] private TMP_Text secretCodeText;

    [Header("Statistics")]
    [SerializeField] private TMP_Text savePathText;
    [SerializeField] private TMP_Text jsonContentText;

    [Header("Current Game Hints")]
    [SerializeField] private TMP_Text currentHintsText;

    [Header("Custom Game")]
    [SerializeField] private TMP_InputField customCodeInput;
    [SerializeField] private TMP_Text customCodeStatusText;

    private GameController gameController;
    private LocalizationManager localizationManager;

    private void Awake()
    {
        gameController = FindAnyObjectByType<GameController>();
        localizationManager = FindAnyObjectByType<LocalizationManager>();
    }

    public void OpenPanel()
    {
        gameObject.SetActive(true);

#if UNITY_EDITOR || HINTLE_DEBUG
        RefreshSecretCode();
        RefreshSavePath();
        RefreshJsonContent();
        RefreshCurrentHints();
#endif
    }

    public void ClosePanel()
    {
        gameObject.SetActive(false);
    }

#if UNITY_EDITOR || HINTLE_DEBUG
    private void RefreshSecretCode()
    {
        if (gameController == null)
            gameController = FindAnyObjectByType<GameController>();

        if (gameController == null)
        {
            secretCodeText.text = "Unavailable";
            return;
        }

        secretCodeText.text = gameController.DebugSecretCode;
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    private void RefreshSavePath()
    {
        if (StatisticsManager.Instance == null)
        {
            savePathText.text = "StatisticsManager unavailable";
            return;
        }

        savePathText.text = StatisticsManager.Instance.DebugSavePath;
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void CopySavePath()
    {
        if (StatisticsManager.Instance == null)
            return;

        GUIUtility.systemCopyBuffer = StatisticsManager.Instance.DebugSavePath;
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    private void RefreshJsonContent()
    {
        if (StatisticsManager.Instance == null)
        {
            jsonContentText.text = "StatisticsManager unavailable";
            return;
        }

        jsonContentText.text = StatisticsManager.Instance.DebugReadSaveFile();
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void RefreshJson()
    {
        RefreshJsonContent();
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void ResetStatistics()
    {
        if (StatisticsManager.Instance == null)
            return;

        StatisticsManager.Instance.ResetStatistics();

        RefreshJsonContent();
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void OpenSaveFolder()
    {
        if (StatisticsManager.Instance == null)
            return;

        string path = StatisticsManager.Instance.DebugSavePath;

        if (!System.IO.File.Exists(path))
            return;

        Application.OpenURL($"file://{System.IO.Path.GetDirectoryName(path)}");
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void RefreshCurrentHints()
    {
        if (gameController == null)
            gameController = FindAnyObjectByType<GameController>();

        if (gameController == null)
        {
            currentHintsText.text = "GameController unavailable.";
            return;
        }

        var hints = gameController.DebugHints;

        if (hints == null || hints.Count == 0)
        {
            currentHintsText.text = "No hints available.";
            return;
        }

        System.Text.StringBuilder builder = new System.Text.StringBuilder();

        for (int i = 0; i < hints.Count; i++)
        {
            Hint hint = hints[i];

            string formattedHint = HintFormatter.Format(hint, HintDisplayMode.Classic, localizationManager != null ? localizationManager.LocalizeHint : null);

            bool revealed = i < gameController.DebugRevealedHints;

            builder.AppendLine($"HINT {i + 1}. {hint.Type}");
            builder.AppendLine(formattedHint);
            builder.AppendLine($"Order: {hint.Order} | {(revealed ? "REVEALED" : "HIDDEN")}");

            if (hint.IsFallback)
                builder.AppendLine("Fallback hint");

            builder.AppendLine();
        }

        currentHintsText.text = builder.ToString();
    }
#endif

#if UNITY_EDITOR || HINTLE_DEBUG
    public void StartCustomGame()
    {
        if (gameController == null)
            gameController = FindAnyObjectByType<GameController>();

        if (gameController == null)
        {
            customCodeStatusText.text = "GameController unavailable.";
            return;
        }

        string customCode = customCodeInput.text;

        if (!gameController.DebugStartGame(customCode))
        {
            customCodeStatusText.text = "Invalid Code!";
            return;
        }

        customCodeStatusText.text = "Custom game started!";
        RefreshSecretCode();
        RefreshCurrentHints();
    }
#endif
}