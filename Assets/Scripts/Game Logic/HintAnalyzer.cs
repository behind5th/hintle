using Behind5th;
using System;
using System.Collections.Generic;
using UnityEngine;

public class HintAnalyzer
{
    private const int CODE_LENGTH = 5;

    public List<Hint> GenerateHints(string secretCode, HintContext context, int maxAttempsPerHint = 20)
    {
        ValidateSecretCode(secretCode);

        if (context == null)
            throw new ArgumentNullException(nameof(context));

        if (maxAttempsPerHint <= 0)
            throw new ArgumentOutOfRangeException(nameof(maxAttempsPerHint));

        int[] digits = Arrays.StringToDigits(secretCode);

        List<Hint> generatedHints = new List<Hint>();

        Func<int[], int, Hint>[] generators = {
        WeakExtractor,
        WeakExtractor,
        WeakExtractor,
        MidExtractor,
        MidExtractor,
        StrongExtractor,
        CrucialExtractor
            };

        for (int order = 0; order < generators.Length; order++)
        {
            Hint fallbackHint = null;
            bool accepted = false;

            for (int attempt = 0; attempt < maxAttempsPerHint; attempt++)
            {
                Hint candidate = generators[order](digits, order);

                if (candidate == null)
                    continue;

                fallbackHint = candidate;

                if (context.TryAddHint(candidate))
                {
                    generatedHints.Add(candidate);
                    accepted = true;
                    break;
                }
            }

            if (!accepted)
            {
                if (fallbackHint == null || !context.AddFallbackHint(fallbackHint))
                    throw new InvalidOperationException($"Unable to generate a valid hint for order {order}.");

                generatedHints.Add(fallbackHint);

                Debug.LogWarning($"Fallback hint used for order {order}.");
            }
        }

        ValidateGeneratedHints(generatedHints, secretCode);

        return generatedHints;
    }

    private void ValidateSecretCode(string secretCode)
    {
        if (string.IsNullOrEmpty(secretCode))
            throw new ArgumentException("The secret code cannot be null or empty.", nameof(secretCode));

        if (secretCode.Length != CODE_LENGTH)
            throw new ArgumentException($"The code must contain exactly {CODE_LENGTH} digits.", nameof(secretCode));

        if (secretCode[0] == '0')
            throw new ArgumentException("The first digit of the code cannot be zero.", nameof(secretCode));

        bool[] usedDigits = new bool[10];

        foreach (char c in secretCode)
        {
            if (c < '0' || c > '9')
                throw new ArgumentException("The code may contain only ASCII characters.", nameof(secretCode));

            int digit = c - '0';

            if (usedDigits[digit])
                throw new ArgumentException("The code cannot contain repeated digits.", nameof(secretCode));

            usedDigits[digit] = true;
        }
    }

    private void ValidateGeneratedHints(List<Hint> hints, string secretCode)
    {
        if (hints == null || hints.Count != 7)
            throw new InvalidOperationException("The generated hint list must be contain exactly 7 hints.");

        for (int i = 0; i < hints.Count; i++)
        {
            Hint hint = hints[i];

            if (hint == null)
                throw new InvalidOperationException($"Hint at index {i} is null.");

            if (hint.Order != i)
                throw new InvalidOperationException($"Invalid hint order at index {i}.");

            if (hint.Condition == null || !hint.Condition(secretCode))
                throw new InvalidOperationException($"Hint at index {i} is not compatible with the secret code.");
        }
    }

    #region Utils

    private Hint CreateHint(string localizationKey, string mathematicalExpression, string[] parameters, int order, HintType type, Func<string, bool> condition)
    {
        return new Hint(new HintPresentation(localizationKey), new HintPresentation(mathematicalExpression), parameters, order, type, condition);
    }

    private Hint CreateOrderHint(string localizationKey, string mathematicalExpression, int order, int[] positions, bool ascending)
    {
        return CreateHint(localizationKey, mathematicalExpression, Array.Empty<string>(), order, HintType.Comparison,
            candidate =>
            {
                for (int i = 0; i < positions.Length - 1; i++)
                {
                    int current = candidate[positions[i]] - '0';
                    int next = candidate[positions[i + 1]] - '0';

                    if (ascending && current >= next)
                        return false;

                    if (!ascending && current <= next)
                        return false;
                }

                return true;
            });
    }

    #endregion
    #region Hint Generators

    private Hint TotalSumHint(int[] digits, int order)
    {
        int sum = 0;

        foreach (int digit in digits)
            sum += digit;

        return CreateHint("hint.total_sum", "∑(C₁, C₂, C₃, C₄, C₅) = {0}", new[] { sum.ToString() }, order, HintType.Sum, candidate => Maths.Sum(candidate) == sum);
    }

    private Hint TotalProductHint(int[] digits, int order)
    {
        if (Arrays.IndexOf(digits, 0) != -1)
            return TotalSumHint(digits, order);

        int prod = Maths.Product(string.Join("", digits));

        return CreateHint("hint.total_product", "∏(C₁, C₂, C₃, C₄, C₅) = {0}", new[] { prod.ToString() }, order, HintType.Product, candidate => Maths.Product(candidate) == prod);
    }

    private Hint EvenCodeHint(int[] digits, int order)
    {
        bool isEven = digits[^1] % 2 == 0;

        return CreateHint(isEven ? "hint.even_code" : "hint.odd_code",
            isEven ? "C ≡ 0 (mod 2)" : "C ≡ 1 (mod 2)",
            Array.Empty<string>(), order, HintType.Parity, candidate => ((candidate[^1] - '0') % 2 == 0) == isEven);
    }

    private Hint EvenDigitsQuantityHint(int[] digits, int order)
    {
        int even = 0;

        foreach (int digit in digits)
            if (digit % 2 == 0)
                even++;

        bool showEven = UnityEngine.Random.Range(0, 2) == 0;

        int target = showEven ? even : digits.Length - even;

        return CreateHint(showEven ? "hint.even_digits_quantity" : "hint.odd_digits_quantity",
            showEven ? "#{{i ∈ {{1, 2, 3, 4, 5}} : Cᵢ ≡ 0 (mod 2)}} = {0}" : "#{{i ∈ {{1, 2, 3, 4, 5}} : Cᵢ ≡ 1 (mod 2)}} = {0}",
            new[] { target.ToString() }, order, HintType.Parity,
            candidate =>
            {
                int count = 0;

                foreach (char c in candidate)
                    if (((c - '0') % 2 == 0) == showEven)
                        count++;

                return count == target;
            });
    }

    private Hint MaxMinDigitsHint(int[] digits, int order)
    {
        int max = digits[0];
        int min = digits[0];

        foreach (int digit in digits)
        {
            max = Math.Max(max, digit);
            min = Math.Min(min, digit);
        }

        return CreateHint("hint.max_min_digits", "max(C) = {0} ∧ min(C) = {1}",
            new[] { max.ToString(), min.ToString() }, order, HintType.Statistics,
            candidate =>
            {
                int candidateMax = 0;
                int candidateMin = 9;

                foreach (char c in candidate)
                {
                    int digit = c - '0';

                    candidateMax = Math.Max(candidateMax, digit);
                    candidateMin = Math.Min(candidateMin, digit);
                }

                return candidateMax == max && candidateMin == min;
            });
    }

    private Hint MultipleHint(int[] digits, int order)
    {
        int number = Arrays.ToInt(digits);

        if (Maths.IsPrime(number))
            return CreateHint("hint.prime_number", "C ∈ ℙ",
            Array.Empty<string>(), order, HintType.Prime, candidate => Maths.IsPrime(int.Parse(candidate)));

        if (!Maths.HasSmallDividers(number))
            return CreateHint("hint.no_small_divisors", "C ∉ ℙ ∧ ∀d ∈ {{2, 3, 4, 5, 6, 7, 8, 9}} : C mod d ≠ 0",
                Array.Empty<string>(), order, HintType.Multiple,
                candidate =>
                {
                    int candidateNumber = int.Parse(candidate);

                    if (Maths.IsPrime(candidateNumber))
                        return false;

                    for (int divisor = 2; divisor <= 9; divisor++)
                        if (candidateNumber % divisor == 0)
                            return false;

                    return true;
                });

        int divisor = 0;

        if (number % 6 == 0)
            divisor = 6;
        else if (number % 3 == 0)
            divisor = 3;
        else if (number % 4 == 0)
            divisor = 4;
        else if (number % 7 == 0)
            divisor = 7;
        else if (number % 5 == 0)
            divisor = 5;

        if (divisor != 0)
        {
            int target = divisor;

            return CreateHint("hint.multiple", "C ≡ 0 (mod {0})",
            new[] { target.ToString() }, order, HintType.Multiple, candidate => int.Parse(candidate) % target == 0);
        }

        return EvenCodeHint(digits, order);
    }

    private Hint PartialSumHint(int[] digits, int order)
    {
        int[] randPos = new int[2];

        randPos[0] = UnityEngine.Random.Range(0, digits.Length);

        do
            randPos[1] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[1] == randPos[0]);

        Array.Sort(randPos);

        int firstIndex = randPos[0];
        int secondIndex = randPos[1];

        int sum = digits[firstIndex] + digits[secondIndex];

        return CreateHint("hint.partial_sum", "C{1:sub} + C{2:sub} = {0}",
            new[] { sum.ToString(), (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Sum,
            candidate => (candidate[firstIndex] - '0') + (candidate[secondIndex] - '0') == sum);
    }

    private Hint PartialTripleSumHint(int[] digits, int order)
    {
        int[] randPos = new int[3];

        randPos[0] = UnityEngine.Random.Range(0, digits.Length);

        do
            randPos[1] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[1] == randPos[0]);

        do
            randPos[2] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[2] == randPos[0] || randPos[2] == randPos[1]);

        Array.Sort(randPos);

        int firstIndex = randPos[0];
        int secondIndex = randPos[1];
        int thirdIndex = randPos[2];

        int sum = digits[firstIndex] + digits[secondIndex] + digits[thirdIndex];

        return CreateHint("hint.partial_triple_sum", "C{1:sub} + C{2:sub} + C{3:sub} = {0}",
            new[] { sum.ToString(), (firstIndex + 1).ToString(), (secondIndex + 1).ToString(), (thirdIndex + 1).ToString() }, order, HintType.Sum,
            candidate => (candidate[firstIndex] - '0') + (candidate[secondIndex] - '0') + (candidate[thirdIndex] - '0') == sum);
    }

    private Hint PartialProductHint(int[] digits, int order)
    {
        int[] randPos = new int[2];

        randPos[0] = UnityEngine.Random.Range(0, digits.Length);

        do
            randPos[1] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[1] == randPos[0]);

        Array.Sort(randPos);

        int firstIndex = randPos[0];
        int secondIndex = randPos[1];

        int prod = digits[firstIndex] * digits[secondIndex];

        return CreateHint("hint.partial_product", "C{1:sub} · C{2:sub} = {0}",
            new[] { prod.ToString(), (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Product,
            candidate => (candidate[firstIndex] - '0') * (candidate[secondIndex] - '0') == prod);
    }

    private Hint PartialTripleProductHint(int[] digits, int order)
    {
        if (Arrays.IndexOf(digits, 0) != -1)
            return PartialProductHint(digits, order);

        int[] randPos = new int[3];

        randPos[0] = UnityEngine.Random.Range(0, digits.Length);

        do
            randPos[1] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[1] == randPos[0]);

        do
            randPos[2] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[2] == randPos[0] || randPos[2] == randPos[1]);

        Array.Sort(randPos);

        int firstIndex = randPos[0];
        int secondIndex = randPos[1];
        int thirdIndex = randPos[2];

        int prod = digits[firstIndex] * digits[secondIndex] * digits[thirdIndex];

        return CreateHint("hint.partial_triple_product", "C{1:sub} · C{2:sub} · C{3:sub} = {0}",
            new[] { prod.ToString(), (firstIndex + 1).ToString(), (secondIndex + 1).ToString(), (thirdIndex + 1).ToString() }, order, HintType.Product,
            candidate => (candidate[firstIndex] - '0') * (candidate[secondIndex] - '0') * (candidate[thirdIndex] - '0') == prod);
    }

    private Hint InternalComparisonHint(int[] digits, int order)
    {
        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] != 2 && digits[i] != 3)
                continue;

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                if (digits[j] != 4 && digits[j] != 9)
                    continue;

                if (digits[i] * digits[i] == digits[j])
                {
                    int firstIndex = i;
                    int secondIndex = j;

                    return CreateHint("hint.internal_square", "C{1:sub} = C{0:sub}²",
                        new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Comparison,
                        candidate =>
                        {
                            int first = candidate[firstIndex] - '0';
                            int second = candidate[secondIndex] - '0';

                            return first * first == second;
                        });
                }
            }
        }

        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] == 0 || (digits[i] > 3 && digits[i] < 9 && digits[i] != 6))
                continue;

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                if (digits[j] == 0 || (digits[j] > 3 && digits[j] < 9 && digits[j] != 6))
                    continue;

                if (digits[i] * 3 == digits[j] || (digits[i] % 3 == 0 && digits[i] / 3 == digits[j]))
                {
                    int firstIndex = i;
                    int secondIndex = j;
                    bool firstIsSmaller = digits[i] < digits[j];

                    return CreateHint(firstIsSmaller ? "hint.internal_triple_part" : "hint.internal_triple",
                        firstIsSmaller ? "C{0:sub} · 3 = C{1:sub}" : "C{0:sub} = C{1:sub} · 3",
                        new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Multiple,
                        candidate =>
                        {
                            int first = candidate[firstIndex] - '0';
                            int second = candidate[secondIndex] - '0';

                            return firstIsSmaller
                            ? first * 3 == second
                            : first == second * 3;
                        });
                }
            }
        }

        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] == 0 || (digits[i] % 2 != 0 && digits[i] > 3))
                continue;

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                if (digits[j] == 0 || (digits[j] % 2 != 0 && digits[j] > 3))
                    continue;

                if (digits[i] * 2 == digits[j] || (digits[i] % 2 == 0 && digits[i] / 2 == digits[j]))
                {
                    int firstIndex = i;
                    int secondIndex = j;
                    bool firstIsSmaller = digits[i] < digits[j];

                    return CreateHint(firstIsSmaller ? "hint.internal_double_part" : "hint.internal_double",
                        firstIsSmaller ? "C{0:sub} · 2 = C{1:sub}" : "C{0:sub} = C{1:sub} · 2",
                        new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Multiple,
                        candidate =>
                        {
                            int first = candidate[firstIndex] - '0';
                            int second = candidate[secondIndex] - '0';

                            return firstIsSmaller
                            ? first * 2 == second
                            : first == second * 2;
                        });
                }
            }
        }

        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] == 0 || (digits[i] > 2 && (digits[i] != 4 && digits[i] != 8)))
                continue;

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                if (digits[j] == 0 || (digits[j] > 2 && (digits[j] != 4 && digits[j] != 8)))
                    continue;

                if (digits[i] * 4 == digits[j] || (digits[i] % 4 == 0 && digits[i] / 4 == digits[j]))
                {
                    int firstIndex = i;
                    int secondIndex = j;
                    bool firstIsSmaller = digits[i] < digits[j];

                    return CreateHint(firstIsSmaller ? "hint.internal_quadruple_part" : "hint.internal_quadruple",
                        firstIsSmaller ? "C{0:sub} · 4 = C{1:sub}" : "C{0:sub} = C{1:sub} · 4",
                        new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Multiple,
                        candidate =>
                        {
                            int first = candidate[firstIndex] - '0';
                            int second = candidate[secondIndex] - '0';

                            return firstIsSmaller
                            ? first * 4 == second
                            : first == second * 4;
                        });
                }
            }
        }

        return InternalComparisonFallbackHint(digits, order);
    }

    private Hint AscDescOrderHint(int[] digits, int order)
    {
        if (digits[0] < digits[1] && digits[1] < digits[2] && digits[2] < digits[3] && digits[3] < digits[4])
            return CreateOrderHint("hint.order_ascending", "C₁ < C₂ < C₃ < C₄ < C₅", order, new[] { 0, 1, 2, 3, 4 }, true);

        if (digits[0] > digits[1] && digits[1] > digits[2] && digits[2] > digits[3] && digits[3] > digits[4])
            return CreateOrderHint("hint.order_descending", "C₁ > C₂ > C₃ > C₄ > C₅", order, new[] { 0, 1, 2, 3, 4 }, false);

        if (digits[0] < digits[1] && digits[1] < digits[2])
            return CreateOrderHint("hint.first_three_ascending", "C₁ < C₂ < C₃", order, new[] { 0, 1, 2 }, true);

        if (digits[0] > digits[1] && digits[1] > digits[2])
            return CreateOrderHint("hint.first_three_descending", "C₁ > C₂ > C₃", order, new[] { 0, 1, 2 }, false);

        if (digits[2] < digits[3] && digits[3] < digits[4])
            return CreateOrderHint("hint.last_three_ascending", "C₃ < C₄ < C₅", order, new[] { 2, 3, 4 }, true);

        if (digits[2] > digits[3] && digits[3] > digits[4])
            return CreateOrderHint("hint.last_three_descending", "C₃ > C₄ > C₅", order, new[] { 2, 3, 4 }, false);

        int coin = UnityEngine.Random.Range(0, 2);

        if (coin == 1)
        {
            if (digits[0] < digits[2] && digits[2] < digits[4])
                return CreateOrderHint("hint.odd_positions_ascending", "C₁ < C₃ < C₅", order, new[] { 0, 2, 4 }, true);

            if (digits[0] > digits[2] && digits[2] > digits[4])
                return CreateOrderHint("hint.odd_positions_descending", "C₁ > C₃ > C₅", order, new[] { 0, 2, 4 }, false);
        }

        if (digits[1] < digits[3])
            return CreateOrderHint("hint.even_positions_ascending", "C₂ < C₄", order, new[] { 1, 3 }, true);

        return CreateOrderHint("hint.even_positions_descending", "C₂ > C₄", order, new[] { 1, 3 }, false);
    }

    private Hint DeclaredParityPosDigitHint(int[] digits, int order)
    {
        int index = UnityEngine.Random.Range(0, digits.Length);

        int targetDigit = digits[index];
        bool oddPosition = index % 2 == 0;

        int positionParity = oddPosition ? 1 : 0;

        return CreateHint(oddPosition ? "hint.declared_digit_odd_position" : "hint.declared_digit_even_position",
            "pos({0}, C) mod 2 = {1}",
            new[] { targetDigit.ToString(), positionParity.ToString() }, order, HintType.Sniper,
            candidate =>
            {
                for (int i = 0; i < candidate.Length; i++)
                {
                    if (candidate[i] - '0' == targetDigit)
                        return (i % 2 == 0) == oddPosition;
                }

                return false;
            });
    }

    private Hint ParityAnalysisPosDigitHint(int[] digits, int order)
    {
        int evenCount = Arrays.EvenQuantity(digits);

        if (evenCount == digits.Length || evenCount == 0)
            return DeclaredParityPosDigitHint(digits, order);

        List<string> evens = new List<string>();
        List<string> odds = new List<string>();

        bool[] evenPositions = new bool[digits.Length];

        string mathematicalExpression = "";

        for (int i = 0; i < digits.Length; i++)
        {
            evenPositions[i] = digits[i] % 2 == 0;

            if (evenPositions[i])
                evens.Add((i + 1).ToString());
            else
                odds.Add((i + 1).ToString());

            if (i > 0)
                mathematicalExpression += " ∧ ";

            mathematicalExpression += evenPositions[i] ? $"C{MathNotationFormatter.ToSubscript(i + 1)} mod 2 = 0" : $"C{MathNotationFormatter.ToSubscript(i + 1)} mod 2 ≠ 0";
        }

        return CreateHint("hint.parity_analysis_positions", mathematicalExpression,
            new[] { string.Join(", ", evens), string.Join(", ", odds) }, order, HintType.Parity,
            candidate =>
            {
                for (int i = 0; i < candidate.Length; i++)
                {
                    bool candidateIsEven = (candidate[i] - '0') % 2 == 0;

                    if (candidateIsEven != evenPositions[i])
                        return false;
                }

                return true;
            });
    }

    private Hint DeclaredDigitHint(int[] digits, int order)
    {
        int index = UnityEngine.Random.Range(0, digits.Length);
        int targetDigit = digits[index];

        return CreateHint("hint.declared_digit", "C{0:sub} = {1}",
            new[] { (index + 1).ToString(), targetDigit.ToString() }, order, HintType.Sniper, candidate => candidate[index] - '0' == targetDigit);
    }

    private Hint PrimeNumberQuantityHint(int[] digits, int order)
    {
        int primeCount = 0;

        foreach (int digit in digits)
            if (Maths.IsPrime(digit))
                primeCount++;

        return CreateHint("hint.prime_number_quantity", "Nₚ(C) = {0}",
            new[] { primeCount.ToString() }, order, HintType.Prime,
            candidate =>
            {
                int candidatePrimeCount = 0;

                foreach (char c in candidate)
                {
                    int digit = c - '0';

                    if (Maths.IsPrime(digit))
                        candidatePrimeCount++;
                }

                return candidatePrimeCount == primeCount;
            });
    }

    private Hint PrimeNumberPositionHint(int[] digits, int order)
    {
        List<int> primePositions = new List<int>();

        for (int i = 0; i < digits.Length; i++)
            if (Maths.IsPrime(digits[i]))
                primePositions.Add(i);

        if (primePositions.Count == 0)
            return DeclaredDigitHint(digits, order);

        int index = primePositions[UnityEngine.Random.Range(0, primePositions.Count)];

        return CreateHint("hint.prime_number_position", "C{0:sub} ∈ ℙ",
            new[] { (index + 1).ToString() }, order, HintType.Prime, candidate => Maths.IsPrime(candidate[index] - '0'));
    }

    private Hint RangeHint(int[] digits, int order)
    {
        int firstDigit = digits[0];

        int min;
        int max;

        if (firstDigit <= 3)
        {
            min = 10000;
            max = 39999;
        }
        else if (firstDigit <= 6)
        {
            min = 40000;
            max = 69999;
        }
        else
        {
            min = 70000;
            max = 99999;
        }

        return CreateHint("hint.range", "{0} ≤ C ≤ {1}",
            new[] { min.ToString(), max.ToString() }, order, HintType.Range,
            candidate =>
            {
                int number = int.Parse(candidate);
                return number >= min && number <= max;
            });
    }

    private Hint LargeRangeHint(int[] digits, int order)
    {
        int checker = UnityEngine.Random.Range(4, 7);
        int threshold = checker * 10000;

        int number = Arrays.ToInt(digits);
        bool isAboveThreshold = number >= threshold;

        return CreateHint(isAboveThreshold ? "hint.large_range_above" : "hint.large_range_below",
            isAboveThreshold ? "C ≥ {0}" : "C < {0}",
            new[] { threshold.ToString() }, order, HintType.Range,
            candidate =>
            {
                int candidateNumber = int.Parse(candidate);

                return isAboveThreshold
                ? candidateNumber >= threshold
                : candidateNumber < threshold;
            });
    }

    private Hint ForbiddenDigitHint(int[] digits, int order)
    {
        int forbidden;

        do
            forbidden = UnityEngine.Random.Range(0, 10);
        while (Arrays.IndexOf(digits, forbidden) != -1);

        return CreateHint("hint.forbidden_digit", "{0} ∉ C",
            new[] { forbidden.ToString() }, order, HintType.Sniper, candidate => !candidate.Contains(forbidden.ToString()));
    }

    private Hint AbsoluteDifferenceHint(int[] digits, int order)
    {
        int[] randPos = new int[2];

        randPos[0] = UnityEngine.Random.Range(0, digits.Length);

        do
            randPos[1] = UnityEngine.Random.Range(0, digits.Length);
        while (randPos[1] == randPos[0]);

        Array.Sort(randPos);

        int firstIndex = randPos[0];
        int secondIndex = randPos[1];

        int diff = Maths.Abs(digits[firstIndex] - digits[secondIndex]);

        return CreateHint("hint.absolute_difference", "|C{1:sub} − C{2:sub}| = {0}",
            new[] { diff.ToString(), (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Subtraction,
            candidate => Maths.Abs((candidate[firstIndex] - '0') - (candidate[secondIndex] - '0')) == diff);
    }

    private Hint EqualPartialSumHint(int[] digits, int order)
    {
        int sum1;
        int sum2 = 0;

        for (int i = 0; i < digits.Length; i++)
        {
            sum1 = digits[i];

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                sum2 += digits[j];
            }

            if (sum1 == sum2)
            {
                int index = i;

                return CreateHint("hint.equal_partial_sum_single", "C{0:sub} = Σ(C) − C{0:sub}",
                    new[] { (index + 1).ToString() }, order, HintType.Sum,
                    candidate =>
                    {
                        int otherSum = 0;

                        for (int k = 0; k < candidate.Length; k++)
                        {
                            if (k == index)
                                continue;

                            otherSum += candidate[k] - '0';
                        }

                        return candidate[index] - '0' == otherSum;
                    });
            }

            sum2 = 0;
        }

        for (int i = 0; i < digits.Length; i++)
        {
            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j)
                    continue;

                sum1 = digits[i] + digits[j];

                for (int k = 0; k < digits.Length; k++)
                {
                    if (i == k || j == k)
                        continue;

                    sum2 += digits[k];
                }

                if (sum1 == sum2)
                {
                    int firstIndex = i;
                    int secondIndex = j;

                    return CreateHint("hint.equal_partial_sum_pair_rest", "C{0:sub} + C{1:sub} = Σ(C) − C{0:sub} − C{1:sub}",
                        new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString() }, order, HintType.Sum,
                        candidate =>
                        {
                            int selectedSum = (candidate[firstIndex] - '0') + (candidate[secondIndex] - '0');

                            int otherSum = 0;

                            for (int k = 0; k < candidate.Length; k++)
                            {
                                if (k == firstIndex || k == secondIndex)
                                    continue;

                                otherSum += candidate[k] - '0';
                            }

                            return selectedSum == otherSum;
                        });
                }

                sum2 = 0;
            }
        }

        for (int i = 0; i < digits.Length - 1; i++)
        {
            for (int j = i + 1; j < digits.Length; j++)
            {
                sum1 = digits[i] + digits[j];

                for (int k = 0; k < digits.Length; k++)
                {
                    if (i == k || j == k)
                        continue;

                    for (int w = 0; w < digits.Length; w++)
                    {
                        if (i == w || j == w || k == w)
                            continue;

                        sum2 = digits[k] + digits[w];

                        if (sum1 == sum2)
                        {
                            int firstIndex = i;
                            int secondIndex = j;
                            int thirdIndex = k;
                            int fourthIndex = w;

                            return CreateHint("hint.equal_partial_sum_pairs", "C{0:sub} + C{1:sub} = C{2:sub} + C{3:sub}",
                                new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString(), (thirdIndex + 1).ToString(), (fourthIndex + 1).ToString() }, order, HintType.Sum,
                                candidate =>
                                {
                                    int firstPair = (candidate[firstIndex] - '0') + (candidate[secondIndex] - '0');
                                    int secondPair = (candidate[thirdIndex] - '0') + (candidate[fourthIndex] - '0');

                                    return firstPair == secondPair;
                                });
                        }
                    }
                }
            }
        }

        for (int i = 0; i < digits.Length - 1; i++)
        {
            for (int j = i + 1; j < digits.Length; j++)
            {
                for (int k = 0; k < digits.Length; k++)
                {
                    if (i == k || j == k)
                        continue;

                    if (digits[i] + digits[j] == digits[k])
                    {
                        int firstIndex = i;
                        int secondIndex = j;
                        int thirdIndex = k;

                        return CreateHint("hint.existing_partial_sum", "∃ i,j,k ∈ {{1, 2, 3, 4, 5}} : |{{i,j,k}}| = 3 ∧ Cᵢ + Cⱼ = Cₖ",
                            Array.Empty<string>(), order, HintType.Sum,
                            candidate =>
                            {
                                for (int i = 0; i < candidate.Length; i++)
                                {
                                    for (int j = 0; j < candidate.Length; j++)
                                    {
                                        if (i == j)
                                            continue;

                                        for (int k = 0; k < candidate.Length; k++)
                                        {
                                            if (i == k || j == k)
                                                continue;

                                            int first = candidate[i] - '0';
                                            int second = candidate[j] - '0';
                                            int third = candidate[k] - '0';

                                            if (first + second == third)
                                                return true;
                                        }
                                    }
                                }

                                return false;
                            });
                    }
                }
            }
        }

        return PartialSumHint(digits, order);
    }

    private Hint EqualPartialAbsDiffHint(int[] digits, int order)
    {
        int diff1;
        int diff2;

        for (int i = 0; i < digits.Length - 1; i++)
        {
            for (int j = i + 1; j < digits.Length; j++)
            {
                diff1 = Maths.Abs(digits[i] - digits[j]);

                for (int k = 0; k < digits.Length; k++)
                {
                    if (i == k || j == k)
                        continue;

                    for (int w = 0; w < digits.Length; w++)
                    {
                        if (i == w || j == w || k == w)
                            continue;

                        diff2 = Maths.Abs(digits[k] - digits[w]);

                        if (diff1 == diff2)
                        {
                            int firstIndex = i;
                            int secondIndex = j;
                            int thirdIndex = k;
                            int fourthIndex = w;

                            return CreateHint("hint.equal_partial_absolute_differences", "|C{0:sub} − C{1:sub}| = |C{2:sub} − C{3:sub}|",
                                new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString(), (thirdIndex + 1).ToString(), (fourthIndex + 1).ToString() }, order, HintType.Subtraction,
                                candidate =>
                                {
                                    int firstDifference = Maths.Abs((candidate[firstIndex] - '0') - (candidate[secondIndex] - '0'));
                                    int secondDifference = Maths.Abs((candidate[thirdIndex] - '0') - (candidate[fourthIndex] - '0'));

                                    return firstDifference == secondDifference;
                                });
                        }
                    }
                }
            }
        }

        for (int i = 0; i < digits.Length - 1; i++)
        {
            for (int j = i + 1; j < digits.Length; j++)
            {
                for (int k = 0; k < digits.Length; k++)
                {
                    if (i == k || j == k)
                        continue;

                    if (Maths.Abs(digits[i] - digits[j]) == digits[k])
                    {
                        int firstIndex = i;
                        int secondIndex = j;
                        int thirdIndex = k;

                        return CreateHint("hint.existing_partial_abs_diff", "∃ i,j,k ∈ {{1, 2, 3, 4, 5}} : |{{i,j,k}}| = 3 ∧ |Cᵢ − Cⱼ| = Cₖ",
                            Array.Empty<string>(), order, HintType.Subtraction,
                            candidate =>
                            {
                                for (int i = 0; i < candidate.Length; i++)
                                {
                                    for (int j = 0; j < candidate.Length; j++)
                                    {
                                        if (i == j)
                                            continue;

                                        for (int k = 0; k < candidate.Length; k++)
                                        {
                                            if (i == k || j == k)
                                                continue;

                                            int first = candidate[i] - '0';
                                            int second = candidate[j] - '0';
                                            int third = candidate[k] - '0';

                                            if (Maths.Abs(first - second) == third)
                                                return true;
                                        }
                                    }
                                }

                                return false;
                            });
                    }
                }
            }
        }

        return AbsoluteDifferenceHint(digits, order);
    }

    #endregion
    #region Fallback

    private Hint InternalComparisonFallbackHint(int[] digits, int order)
    {
        for (int i = 0; i < digits.Length; i++)
        {
            if (digits[i] != 1)
                continue;

            for (int j = 0; j < digits.Length; j++)
            {
                if (i == j || digits[j] <= 1)
                    continue;

                int firstIndex = i;
                int secondIndex = j;
                int multiplier = digits[j];

                return CreateHint("hint.internal_comparison_multiplier", "C{1:sub} = C{0:sub} · {2}",
                    new[] { (firstIndex + 1).ToString(), (secondIndex + 1).ToString(), multiplier.ToString() }, order, HintType.Multiple,
                    candidate =>
                    {
                        int first = candidate[firstIndex] - '0';
                        int second = candidate[secondIndex] - '0';

                        return second == first * multiplier;
                    });
            }
        }

        return CreateHint("hint.no_internal_multiples", "∀i,j ∈ {{1, 2, 3, 4, 5}}, i ≠ j: (Cᵢ ≠ 0 ∧ Cⱼ ≠ 0) ⇒ (Cᵢ mod Cⱼ ≠ 0 ∧ Cⱼ mod Cᵢ ≠ 0)",
            Array.Empty<string>(), order, HintType.Multiple,
            candidate =>
            {
                for (int i = 0; i < candidate.Length; i++)
                {
                    int first = candidate[i] - '0';

                    if (first == 0)
                        continue;

                    for (int j = 0; j < candidate.Length; j++)
                    {
                        if (i == j)
                            continue;

                        int second = candidate[j] - '0';

                        if (second == 0)
                            continue;

                        if (first % second == 0 || second % first == 0)
                            return false;
                    }
                }

                return true;
            });
    }

    #endregion
    #region Extractor

    private Hint WeakExtractor(int[] digits, int order)
    {
        float lucky = UnityEngine.Random.value;

        switch (order)
        {
            case 0:
                if (lucky < 0.5f)
                    return EvenCodeHint(digits, order);
                else
                    return MultipleHint(digits, order);
            case 1:
                if (lucky < 0.6f)
                    return RangeHint(digits, order);
                else
                    return LargeRangeHint(digits, order);
            case 2:
                if (lucky < 0.7f)
                    return TotalSumHint(digits, order);
                else
                    return TotalProductHint(digits, order);
            default:
                return TotalSumHint(digits, order);
        }
    }

    private Hint MidExtractor(int[] digits, int order)
    {
        float lucky = UnityEngine.Random.value;

        switch (order)
        {
            case 3:
                if (lucky < 0.4f)
                    return MaxMinDigitsHint(digits, order);
                else if (lucky >= 0.4f && lucky < 0.7f)
                    return PrimeNumberQuantityHint(digits, order);
                else
                    return EvenDigitsQuantityHint(digits, order);
            case 4:
                if (lucky < 0.5f)
                    return ForbiddenDigitHint(digits, order);
                else if (lucky >= 0.5f && lucky < 0.75f)
                    return PartialSumHint(digits, order);
                else
                    return AbsoluteDifferenceHint(digits, order);
            default:
                return MaxMinDigitsHint(digits, order);
        }
    }

    private Hint StrongExtractor(int[] digits, int order)
    {
        float lucky = UnityEngine.Random.value;

        if (lucky < 0.18f)
            return PartialProductHint(digits, order);
        else if (lucky >= 0.18f && lucky < 0.33f)
            return EqualPartialSumHint(digits, order);
        else if (lucky >= 0.33f && lucky < 0.48f)
            return EqualPartialAbsDiffHint(digits, order);
        else if (lucky >= 0.48f && lucky < 0.61f)
            return InternalComparisonHint(digits, order);
        else if (lucky >= 0.61f && lucky < 0.74f)
            return PartialTripleSumHint(digits, order);
        else if (lucky >= 0.74f && lucky < 0.87f)
            return PartialTripleProductHint(digits, order);
        else
            return AscDescOrderHint(digits, order);
    }

    private Hint CrucialExtractor(int[] digits, int order)
    {
        float lucky = UnityEngine.Random.value;

        if (lucky < 0.3f)
            return DeclaredDigitHint(digits, order);
        else if (lucky >= 0.3f && lucky < 0.6f)
            return ParityAnalysisPosDigitHint(digits, order);
        else if (lucky >= 0.6f && lucky < 0.8f)
            return DeclaredParityPosDigitHint(digits, order);
        else
            return PrimeNumberPositionHint(digits, order);
    }

    #endregion
}