using Behind5th;
using System;
using System.Data;
using TMPro;
using UnityEngine;

public class CalculatorController : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI calculatorDisplay;
    [SerializeField] private TextMeshProUGUI resultDisplay;

    [Header("Localization")]
    [SerializeField] private LocalizationManager localizationManager;

    private string lastResult = "0";
    private const int INPUT_LIMIT = 15;
    private string currentResultKey;

    private void Awake()
    {
        if (localizationManager == null)
            localizationManager = FindAnyObjectByType<LocalizationManager>();
    }

    private void OnEnable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged += RefreshLocalizedResult;
    }

    private void OnDisable()
    {
        if (localizationManager != null)
            localizationManager.LanguageChanged -= RefreshLocalizedResult;
    }

    public void OnSigmaClick()
    {
        if (string.IsNullOrEmpty(calculatorDisplay.text)) return;

        string displayText = calculatorDisplay.text;
        int sum = 0;

        foreach (char c in displayText)
            if (char.IsDigit(c))
                sum += c - '0';

        SetResult($"Σ = {sum}");
    }

    public void OnPiClick()
    {
        if (string.IsNullOrEmpty(calculatorDisplay.text)) return;

        string displayText = calculatorDisplay.text;
        int prod = 1;

        foreach (char c in displayText)
        {
            if (char.IsDigit(c))
            {
                int digit = c - '0';

                if (digit == 0)
                {
                    SetResult("0");
                    return;
                }

                prod *= c - '0';
            }
        }

        SetResult($"∏ = {prod}");
    }

    public void OnModClick()
    {
        if (calculatorDisplay.text.Length >= INPUT_LIMIT)
        {
            SetLocalizedResult("calculator.input_limit");
            return;
        }

        if (!calculatorDisplay.text.Contains(" mod "))
        {
            calculatorDisplay.text += " mod ";
            return;
        }
    }

    public void OnAbsClick()
    {
        if (calculatorDisplay.text.Length >= INPUT_LIMIT)
        {
            SetLocalizedResult("calculator.input_limit");
            return;
        }

        calculatorDisplay.text += "|";
    }

    public void OnPrimeNumberClick()
    {
        if (string.IsNullOrEmpty(calculatorDisplay.text)) return;

        if (int.TryParse(calculatorDisplay.text, out int number))
        {
            bool isPrime = Maths.IsPrime(number);
            SetLocalizedResult(isPrime ? "calculator.true" : "calculator.false");
        }
        else
        {
            SetLocalizedResult("calculator.error");
        }
    }

    public void OnEqualClick()
    {
        string expression = calculatorDisplay.text;

        if (string.IsNullOrEmpty(expression)) return;

        try
        {
            int pipeCount = 0;
            foreach (char c in expression)
                if (c == '|')
                    pipeCount++;

            if ((pipeCount & 1) != 0)
            {
                SetLocalizedResult("calculator.syntax_error");
                return;
            }

            if (expression.Contains(" mod "))
            {
                string[] parts = expression.Split(new string[] { " mod " }, System.StringSplitOptions.None);
                if (parts.Length == 2)
                {
                    double left = Convert.ToDouble(EvaluateAdvancedMath(parts[0]));
                    double right = Convert.ToDouble(EvaluateAdvancedMath(parts[1]));

                    if (right == 0)
                    {
                        SetLocalizedResult("calculator.undefined");
                        return;
                    }

                    if (right < 0)
                    {
                        SetLocalizedResult("calculator.invalid_mod");
                        return;
                    }

                    double modResult = left % right;
                    SetResult(modResult.ToString());
                    return;
                }
            }

            string finalResult = EvaluateAdvancedMath(expression);
            SetResult(finalResult);
        }
        catch
        {
            SetLocalizedResult("calculator.error");
        }
    }

    private string EvaluateAdvancedMath(string expression)
    {
        string sanitized = expression.Replace("²", "");

        DataTable table = new DataTable();

        while (sanitized.Contains("|"))
        {
            int firstPipe = sanitized.IndexOf("|");
            int secondePipe = sanitized.IndexOf("|", firstPipe + 1);

            if (secondePipe == -1) break;

            string innerOperation = sanitized.Substring(firstPipe + 1, secondePipe - firstPipe - 1);
            var innerResult = table.Compute(innerOperation, string.Empty);
            double absoluteValue = Math.Abs(Convert.ToDouble(innerResult));

            sanitized = sanitized.Remove(firstPipe, secondePipe - firstPipe + 1)
                .Insert(firstPipe, absoluteValue.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        var result = table.Compute(sanitized, string.Empty);
        return result.ToString();
    }

    public void OnDigitClick(int digit)
    {
        if (calculatorDisplay.text.Length >= INPUT_LIMIT)
        {
            SetLocalizedResult("calculator.input_limit");
            return;
        }

        calculatorDisplay.text += digit.ToString();
    }

    public void OnSignClick(string sign)
    {
        if (calculatorDisplay.text.Length >= INPUT_LIMIT)
        {
            SetLocalizedResult("calculator.input_limit");
            return;
        }

        calculatorDisplay.text += sign.ToString();
    }

    public void OnClearClick()
    {
        calculatorDisplay.text = "";
        resultDisplay.text = "0";
    }

    public void OnDeleteClick()
    {
        if (calculatorDisplay.text.Length > 0)
        {
            if (calculatorDisplay.text.EndsWith(" mod "))
                calculatorDisplay.text = calculatorDisplay.text.Substring(0, calculatorDisplay.text.Length - 5);
            else
                calculatorDisplay.text = calculatorDisplay.text.Substring(0, calculatorDisplay.text.Length - 1);
        }
    }

    private void SetResult(string result)
    {
        currentResultKey = null;
        resultDisplay.text = result;
        lastResult = result;
    }

    private void SetLocalizedResult(string key)
    {
        currentResultKey = key;

        if (localizationManager == null)
        {
            resultDisplay.text = $"[{key}]";
            return;
        }

        resultDisplay.text = localizationManager.Localize(key, null);
    }

    private void RefreshLocalizedResult()
    {
        if (string.IsNullOrEmpty(currentResultKey))
            return;

        resultDisplay.text = localizationManager.Localize(currentResultKey, null);
    }
}