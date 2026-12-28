using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class PaletteModeOption
{
    public FeedbackPaletteMode mode;
    public Button button;
    public Image selectionBorder;
}

public class PaletteModeSelectorController : MonoBehaviour
{
    [Header("Options")]
    [SerializeField] private List<PaletteModeOption> options = new List<PaletteModeOption>();

    [Header("Manual Mode Elements")]
    [SerializeField] private GameObject editorSeparator;
    [SerializeField] private GameObject editorTitle;
    [SerializeField] private GameObject paletteOptions;

    private Dictionary<Button, UnityAction> buttonListeners = new Dictionary<Button, UnityAction>();

    public event Action<FeedbackPaletteMode> ModeChanged;

    private void OnEnable()
    {
        foreach (PaletteModeOption option in options)
        {
            if (option.button == null)
                continue;

            UnityAction listener = () => SelectMode(option.mode);

            option.button.onClick.AddListener(listener);
            buttonListeners.Add(option.button, listener);
        }

        RefreshUI();
    }

    private void OnDisable()
    {
        foreach (var entry in buttonListeners)
            entry.Key.onClick.RemoveListener(entry.Value);

        buttonListeners.Clear();
    }

    private void SelectMode(FeedbackPaletteMode mode)
    {
        if (SettingsManager.Instance == null)
            return;

        SettingsManager.Instance.SetPaletteMode(mode);
        RefreshUI();

        ModeChanged?.Invoke(mode);
    }

    public void RefreshUI()
    {
        if (SettingsManager.Instance == null)
            return;

        FeedbackPaletteMode currentMode = SettingsManager.Instance.PaletteMode;

        foreach (PaletteModeOption option in options)
        {
            if (option.selectionBorder == null)
                continue;

            option.selectionBorder.enabled = option.mode == currentMode;
        }

        bool isManual = currentMode == FeedbackPaletteMode.Manual;

        editorSeparator.SetActive(isManual);
        editorTitle.SetActive(isManual);
        paletteOptions.SetActive(isManual);
    }
}