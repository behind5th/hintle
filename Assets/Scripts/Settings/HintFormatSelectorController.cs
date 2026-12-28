using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

[Serializable]
public class HintFormatOption
{
    public string formatName;
    public Button button;
    public Image selectionBorder;
}

public class HintFormatSelectorController : MonoBehaviour
{
    [Header("Format Options")]
    [SerializeField] private List<HintFormatOption> formatOptions = new List<HintFormatOption>();

    [Header("References")]
    [SerializeField] private HintUIController hintUIController;

    private Dictionary<Button, UnityAction> buttonListeners = new Dictionary<Button, UnityAction>();

    private void OnEnable()
    {
        foreach (HintFormatOption option in formatOptions)
        {
            if (option.button == null)
                continue;

            UnityAction listener = () => SelectFormat(option.formatName);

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

    private void SelectFormat(string formatName)
    {
        if (SettingsManager.Instance == null)
            return;

        SettingsManager.Instance.SetHintFormat(formatName);

        HintDisplayMode mode = formatName == "math" ? HintDisplayMode.Mathematical : HintDisplayMode.Classic;

        if (hintUIController != null)
            hintUIController.SetDisplayMode(mode);

        RefreshSelection();
    }

    private void RefreshSelection()
    {
        if (SettingsManager.Instance == null)
            return;

        string currentFormat = SettingsManager.Instance.HintFormat;

        foreach (HintFormatOption option in formatOptions)
        {
            if (option.selectionBorder == null)
                continue;

            bool selected = option.formatName == currentFormat;
            option.selectionBorder.enabled = selected;
        }
    }

    public void RefreshUI()
    {
        if (SettingsManager.Instance == null)
            return;

        string currentFormat = SettingsManager.Instance.HintFormat;

        HintDisplayMode mode = currentFormat == "math" ? HintDisplayMode.Mathematical : HintDisplayMode.Classic;

        if (hintUIController != null)
            hintUIController.SetDisplayMode(mode);

        RefreshSelection();
    }
}