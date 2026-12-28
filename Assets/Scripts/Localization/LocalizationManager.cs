using System;
using System.Globalization;
using UnityEngine;

public class LocalizationManager : MonoBehaviour
{
    [Header("Databases")]
    [SerializeField] private LocalizationDatabase mainDatabase;
    [SerializeField] private LocalizationDatabase hintDatabase;

    [Header("Language Settings")]
    [SerializeField] private string defaultLanguageCode = "en";
    [SerializeField] private string fallbackLanguageCode = "en";

    public string CurrentLanguage { get; private set; }

    public event Action LanguageChanged;

    private void Awake()
    {
        if (mainDatabase == null || hintDatabase == null)
        {
            Debug.LogError("One or more Localization Databases are not assigned!", this);
            return;
        }

        if (SettingsManager.Instance != null)
            CurrentLanguage = SettingsManager.Instance.Language;
        else
        {
            CurrentLanguage = defaultLanguageCode;
            Debug.LogWarning("SettingsManager not found. Using default language.", this);
        }
    }

    public void SetLanguage(string languageCode)
    {
        if (string.IsNullOrWhiteSpace(languageCode))
        {
            Debug.LogWarning("Invalid language code.");
            return;
        }

        if (string.Equals(CurrentLanguage, languageCode, StringComparison.OrdinalIgnoreCase))
            return;

        CurrentLanguage = languageCode;
        LanguageChanged?.Invoke();
    }

    public string Localize(string key, string[] parameters)
    {
        return GetLocalizedText(mainDatabase, key, parameters);
    }

    public string LocalizeHint(string key, string[] parameters)
    {
        return GetLocalizedText(hintDatabase, key, parameters);
    }

    private string GetLocalizedText(LocalizationDatabase database, string key, string[] parameters)
    {
        if (database == null)
        {
            Debug.LogError($"Localization database missing for key: {key}", this);
            return $"[{key}]";
        }

        parameters ??= Array.Empty<string>();

        if (!database.TryGetText(key, CurrentLanguage, out string localizedText))
        {
            if (!database.TryGetText(key, fallbackLanguageCode, out localizedText))
            {
                Debug.LogWarning($"Missing localization entry: {key}");
                return $"[{key}] {string.Join(", ", parameters)}";
            }
        }

        object[] arguments = Array.ConvertAll(parameters, parameter => (object)parameter);

        try
        {
            return string.Format(CultureInfo.InvariantCulture, localizedText, arguments);
        }
        catch (FormatException exception)
        {
            Debug.LogError($"Invalid format in localization key '{key}': {exception.Message}");
            return localizedText;
        }
    }
}