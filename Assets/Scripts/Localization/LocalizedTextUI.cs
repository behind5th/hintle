using TMPro;
using UnityEngine;

[RequireComponent(typeof(TMP_Text))]
public class LocalizedTextUI : MonoBehaviour
{
    [Header("Localization")]
    [SerializeField] private string localizationKey;
    [SerializeField] private string[] parameters;

    private TMP_Text targetText;
    private LocalizationManager localizationManager;

    private void Awake()
    {
        targetText = GetComponent<TMP_Text>();
        localizationManager = FindAnyObjectByType<LocalizationManager>();

        if (localizationManager == null)
            Debug.LogError("LocalizationManager not found.", this);
    }

    private void OnEnable()
    {
        if (localizationManager == null)
            return;

        localizationManager.LanguageChanged += RefreshText;
        RefreshText();
    }

    private void OnDisable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged -= RefreshText;
    }

    public void RefreshText()
    {
        if (localizationManager == null || targetText == null)
            return;

        targetText.text = localizationManager.Localize(localizationKey, parameters);
    }

    public void SetParameters(params string[] newParameters)
    {
        parameters = newParameters;
        RefreshText();
    }
}