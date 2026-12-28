using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class ThemeOption
{
    public string themeName;
    public Button button;
    public Image selectionBorder;
}

public class ThemeSelectorController : MonoBehaviour
{
    [Header("Theme Options")]
    [SerializeField] private List<ThemeOption> themeOptions = new List<ThemeOption>();

    private Dictionary<Button, UnityAction> buttonListeners = new Dictionary<Button, UnityAction>();

    private void OnEnable()
    {
        foreach (ThemeOption option in themeOptions)
        {
            if (option.button == null)
                continue;

            UnityAction listener = () => SelectTheme(option.themeName);

            option.button.onClick.AddListener(listener);
            buttonListeners.Add(option.button, listener);
        }

        RefreshSelection();
    }

    private void OnDisable()
    {
        foreach (var entry in buttonListeners)
            entry.Key.onClick.RemoveListener(entry.Value);

        buttonListeners.Clear();
    }

    private void SelectTheme(string themeName)
    {
        if (SettingsManager.Instance == null)
            return;

        SettingsManager.Instance.SetTheme(themeName);
        RefreshSelection();
    }

    public void RefreshSelection()
    {
        string currentTheme = SettingsManager.Instance.Theme;

        foreach (ThemeOption option in themeOptions)
        {
            if (option.selectionBorder == null)
                continue;

            bool selected = option.themeName == currentTheme;
            option.selectionBorder.enabled = selected;
        }
    }
}