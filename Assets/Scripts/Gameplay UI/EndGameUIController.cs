using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class EndGameUIController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private GameObject overlay;
    [SerializeField] private GameObject popup;

    [Header("Localization")]
    [SerializeField] private LocalizationManager localizationManager;

    [Header("Header")]
    [SerializeField] private TextMeshProUGUI resultLabel;
    [SerializeField] private TextMeshProUGUI resultTitle;
    [SerializeField] private TextMeshProUGUI resultSubtitle;

    [Header("Summary")]
    [SerializeField] private TextMeshProUGUI summaryTitle;

    [Header("Secret Code")]
    [SerializeField] private TextMeshProUGUI secretCodeLabel;
    [SerializeField] private TextMeshProUGUI[] secretCodeDigits;

    [Header("Statistics")]
    [SerializeField] private TextMeshProUGUI attemptsValue;
    [SerializeField] private TextMeshProUGUI attemptsLabel;
    [SerializeField] private TextMeshProUGUI possibilitiesValue;
    [SerializeField] private TextMeshProUGUI possibilitiesLabel;
    [SerializeField] private TextMeshProUGUI descriptionText;

    [Header("Actions")]
    [SerializeField] private TextMeshProUGUI restartLabel;
    [SerializeField] private TextMeshProUGUI resumeLabel;

    [Header("Overlay Settings")]
    [SerializeField, Range(0f, 1f)] private float blockerAlpha = 0.12f;

    private GameState currentResult;
    private string currentSecretCode;
    private int currentAttemptsUsed;
    private int currentPossibleCodes;
    private Image overlayImage;
    private Button overlayButton;
    private Color overlayColor;
    private bool hasGameResult;

    private void Awake()
    {
        if (overlay == null || popup == null)
        {
            Debug.LogError("EndGameUIController: Overlay or Popup are not assigned.", this);
            return;
        }

        overlayImage = overlay.GetComponent<Image>();
        overlayButton = overlay.GetComponent<Button>();

        if (overlayImage == null || overlayButton == null)
        {
            Debug.LogError("EndGameUIController: Overlay must contains Image and Button.", overlay);
            return;
        }

        overlayColor = overlayImage.color;

        overlayImage.enabled = false;
        overlayButton.interactable = false;

        popup.SetActive(false);

        overlayButton.onClick.AddListener(OnOverlayClicked);
    }

    private void OnEnable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged += RefreshLocalizedTexts;
    }

    private void OnDisable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged -= RefreshLocalizedTexts;
    }

    public void Setup(GameState result, string secretCode, int attemptsUsed, int possibleCodes)
    {
        currentResult = result;
        currentSecretCode = secretCode;
        currentAttemptsUsed = attemptsUsed;
        currentPossibleCodes = possibleCodes;

        hasGameResult = true;

        RefreshLocalizedTexts();
        RefreshGameData();
        ShowEndGame();
    }

    private void RefreshLocalizedTexts()
    {
        if (localizationManager == null || !hasGameResult)
            return;

        bool won = currentResult == GameState.Won;

        resultLabel.text = localizationManager.Localize("endgame.game_over", null);
        resultTitle.text = localizationManager.Localize(won ? "endgame.won" : "endgame.lost", null);
        resultSubtitle.text = localizationManager.Localize(won ? "endgame.subtitle_won" : "endgame.subtitle_lost", null);

        summaryTitle.text = localizationManager.Localize("endgame.summary_title", null);
        secretCodeLabel.text = localizationManager.Localize("endgame.secret_code", null);
        attemptsLabel.text = localizationManager.Localize("endgame.attempts", null);
        possibilitiesLabel.text = localizationManager.Localize("endgame.combinations", null);

        restartLabel.text = localizationManager.Localize("endgame.restart", null);
        resumeLabel.text = localizationManager.Localize("endgame.resume", null);

        string descriptionKey = GetDescriptionKey();

        string[] parameters = null;

        if (descriptionKey == "endgame.description_win_lucky" || descriptionKey == "endgame.description_lost_lucky")
        {
            float probability = 100f / currentPossibleCodes;
            parameters = new[] { Mathf.RoundToInt(probability).ToString() };
        }

        descriptionText.text = localizationManager.Localize(descriptionKey, parameters);
    }

    private string GetDescriptionKey()
    {
        if (currentResult == GameState.Won)
        {
            if (currentAttemptsUsed <= 3)
                return "endgame.description_win_fast";

            if (currentAttemptsUsed == 8)
                return "endgame.description_win_last";

            if (currentPossibleCodes == 1)
                return "endgame.description_win_certain";

            if (currentPossibleCodes > 1)
                return "endgame.description_win_lucky";

            return "endgame.description_win_style";
        }

        if (currentPossibleCodes > 1)
            return "endgame.description_lost_lucky";

        return "endgame.description_lost_standard";
    }

    private void RefreshGameData()
    {
        for (int i = 0; i < secretCodeDigits.Length; i++)
            secretCodeDigits[i].text = i < currentSecretCode.Length ? currentSecretCode[i].ToString() : "";

        attemptsValue.text = $"{currentAttemptsUsed}/8";
        possibilitiesValue.text = currentPossibleCodes.ToString("N0");
    }

    private void ShowEndGame()
    {
        overlayImage.enabled = true;
        overlayImage.color = overlayColor;

        overlayButton.interactable = false;

        popup.SetActive(true);
    }

    public void ResumeGame()
    {
        popup.SetActive(false);

        Color blockerColor = overlayColor;
        blockerColor.a = blockerAlpha;

        overlayImage.color = blockerColor;

        overlayButton.interactable = true;
    }

    private void OnOverlayClicked()
    {
        if (popup.activeSelf)
            return;

        overlayImage.color = overlayColor;

        overlayButton.interactable = false;

        popup.SetActive(true);
    }

    public void ResetEndGame()
    {
        overlayImage.enabled = false;
        overlayImage.color = overlayColor;

        overlayButton.interactable = false;

        popup.SetActive(false);
    }
}