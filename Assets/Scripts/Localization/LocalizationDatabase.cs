using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class LocalizedValue
{
    public string LanguageCode;
    [TextArea(2, 5)]
    public string Text;
}

[Serializable]
public class LocalizationEntry
{
    public string Key;
    public List<LocalizedValue> Translations = new List<LocalizedValue>();
}

[CreateAssetMenu(fileName = "LocalizationDatabase", menuName = "Hintle/Localization Database")]
public class LocalizationDatabase : ScriptableObject
{
    [SerializeField]
    private List<LocalizationEntry> entries = new List<LocalizationEntry>();

    private Dictionary<string, LocalizationEntry> lookup;

    private void OnEnable()
    {
        BuildLookup();
    }

    private void BuildLookup()
    {
        lookup = new Dictionary<string, LocalizationEntry>(StringComparer.Ordinal);

        foreach (LocalizationEntry entry in entries)
        {
            if (entry == null || string.IsNullOrWhiteSpace(entry.Key))
                continue;

            if (lookup.ContainsKey(entry.Key))
            {
                Debug.LogWarning($"Duplicate localization key: {entry.Key}", this);
                continue;
            }

            lookup.Add(entry.Key, entry);
        }
    }

    public bool TryGetText(string key, string languageCode, out string text)
    {
        text = null;

        if (string.IsNullOrWhiteSpace(key))
            return false;

        if (lookup == null)
            BuildLookup();

        if (!lookup.TryGetValue(key, out LocalizationEntry entry))
            return false;

        foreach (LocalizedValue translation in entry.Translations)
        {
            if (translation == null)
                continue;

            if (string.Equals(translation.LanguageCode, languageCode, StringComparison.OrdinalIgnoreCase))
            {
                text = translation.Text;
                return !string.IsNullOrEmpty(text);
            }
        }

        return false;
    }
}