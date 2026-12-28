using System;
using System.Collections.Generic;
using UnityEngine;

public class HintContext : MonoBehaviour
{
    private List<string> possibleCodes = new List<string>();
    private List<Hint> acceptedHints = new List<Hint>();
    private List<int> possibleCodesHistory = new List<int>();

    private string secretCode;
    private bool isInitialized;

    public int PossibileCodesCount => possibleCodes.Count;

    public IReadOnlyList<string> PossibleCodes => possibleCodes;
    public IReadOnlyList<Hint> AcceptedHints => acceptedHints;

    public void Initialize(CodeGenerator generator, string secret)
    {
        if (generator == null)
            throw new ArgumentNullException(nameof(generator));

        if (string.IsNullOrEmpty(secret))
            throw new ArgumentException("Invalid secret code.", nameof(secret));

        List<string> generatedCodes = generator.GetAllValidCodes(secret.Length);

        if (generatedCodes == null || !generatedCodes.Contains(secret))
            throw new InvalidOperationException("The secret code does not belong to the space of valid codes.");

        secretCode = secret;
        possibleCodes = generatedCodes;
        acceptedHints.Clear();

        possibleCodesHistory.Clear();
        possibleCodesHistory.Add(possibleCodes.Count);

        isInitialized = true;
    }

    public bool TryAddHint(Hint hint)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("HintContext has not been initialized.");
            return false;
        }

        if (hint == null || hint.Condition == null)
        {
            Debug.LogWarning($"An hint lacking a logic condition: {hint?.Classic?.Template}.");
            return false;
        }

        string hintName = hint.Classic?.Template ?? hint.Type.ToString();

        if (!hint.Condition(secretCode))
        {
            Debug.LogError($"The condition of the hint is not compatible with the secret code: {hintName}");
            return false;
        }

        List<string> filteredCodes = new List<string>();

        foreach (string candidate in possibleCodes)
        {
            if (hint.Condition(candidate))
                filteredCodes.Add(candidate);
        }

        if (filteredCodes.Count == possibleCodes.Count)
            return false;

        if (filteredCodes.Count == 0)
        {
            Debug.LogError($"Hint filtering removed every candidate: {hintName}");
            return false;
        }

        possibleCodes = filteredCodes;
        hint.IsFallback = false;
        acceptedHints.Add(hint);
        possibleCodesHistory.Add(possibleCodes.Count);

        return true;
    }

    public void ResetContext()
    {
        possibleCodes.Clear();
        acceptedHints.Clear();
        possibleCodesHistory.Clear();

        secretCode = null;
        isInitialized = false;
    }

    public bool AddFallbackHint(Hint hint)
    {
        if (!isInitialized)
        {
            Debug.LogWarning("HintContext has not been initialized.");
            return false;
        }

        if (hint == null || hint.Condition == null)
            return false;

        if (!hint.Condition(secretCode))
        {
            Debug.LogError($"Fallback hint is not compatible with the secret code: {hint.Classic?.Template}");
            return false;
        }

        hint.IsFallback = true;
        acceptedHints.Add(hint);
        possibleCodesHistory.Add(possibleCodes.Count);

        return true;
    }

    public int GetPossibleCodesCount(int appliedHints)
    {
        if (possibleCodesHistory.Count == 0)
            return 0;

        appliedHints = Mathf.Clamp(appliedHints, 0, possibleCodesHistory.Count - 1);

        return possibleCodesHistory[appliedHints];
    }
}