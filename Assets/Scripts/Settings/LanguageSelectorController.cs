using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class LanguageOption
{
    public string languageCode;
    public Button button;
    public Image selectionBorder;
}

public class LanguageSelectorController : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private List<LanguageOption> languageOptions;

    private Dictionary<Button, UnityAction> buttonListeners = new Dictionary<Button, UnityAction>();

    private void OnEnable()
    {
        foreach (LanguageOption option in languageOptions)
        {
            if (option.button == null)
                continue;

            string languageCode = option.languageCode;

            UnityAction listener = () => SelectLanguage(languageCode);

            buttonListeners.Add(option.button, listener);
            option.button.onClick.AddListener(listener);
        }

        RefreshSelection();
    }

    private void OnDisable()
    {
        foreach (var entry in buttonListeners)
            entry.Key.onClick.RemoveListener(entry.Value);

        buttonListeners.Clear();
    }

    private void SelectLanguage(string languageCode)
    {
        SettingsManager.Instance.SetLanguage(languageCode);
        RefreshSelection();
    }

    public void RefreshSelection()
    {
        if (SettingsManager.Instance == null)
            return;

        string currentLanguage = SettingsManager.Instance.Language;

        foreach (LanguageOption option in languageOptions)
        {
            if (option.selectionBorder == null)
                continue;

            bool selected = option.languageCode == currentLanguage;

            option.selectionBorder.enabled = selected;
        }
    }
}