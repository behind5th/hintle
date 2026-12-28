using UnityEngine;

public class NumberKeypadUIController : MonoBehaviour
{
    [Header("Number Keys")]
    [SerializeField] private NumberKeyUI[] numberKeys;

    private NumberKeyUI[] keysByDigit = new NumberKeyUI[10];

    private void Awake()
    {
        if (numberKeys == null || numberKeys.Length != 10)
        {
            Debug.LogError("NumberKeypadUIController: Exactly 10 number key must be assigned.", this);

            enabled = false;
            return;
        }

        foreach (NumberKeyUI key in numberKeys)
        {
            if (key == null)
                continue;

            int digit = key.Digit;

            if (keysByDigit[digit] != null)
            {
                Debug.LogError($"Duplicate number key for digit {digit}.", this);
                continue;
            }

            keysByDigit[digit] = key;
        }

        for (int i = 0; i < keysByDigit.Length; i++)
        {
            if (keysByDigit[i] == null)
                Debug.LogError($"Number key {i} is missing.", this);
        }
    }

    public void MarkNumberAsUsed(int digit)
    {
        if (digit < 0 || digit > 9)
            return;

        keysByDigit[digit]?.SetUsed();
    }

    public void ResetUsedNumbers()
    {
        foreach (NumberKeyUI key in keysByDigit)
        {
            if (key != null)
                key.ResetUsed();
        }
    }
}