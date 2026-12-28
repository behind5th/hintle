using System;
using System.Collections.Generic;

public class CodeGenerator
{
    public string Generate(int length = 5)
    {
        ValidateLength(length);

        string code = "";

        while (code.Length < length)
        {
            int digit = UnityEngine.Random.Range(0, 10);

            if (code.Contains(digit.ToString()))
                continue;


            if (code.Length == 0 && digit == 0)
                continue;

            code += digit;

        }

        return code;
    }

    public List<string> GetAllValidCodes(int length = 5)
    {
        ValidateLength(length);

        List<string> codes = new List<string>();
        char[] buffer = new char[length];

        GenerateRecursive(codes, buffer, 0, 0);

        return codes;
    }

    private void GenerateRecursive(List<string> codes, char[] buffer, int position, int usedDigits)
    {
        if (position == buffer.Length)
        {
            codes.Add(new string(buffer));
            return;
        }

        int startDigit = position == 0 ? 1 : 0;

        for (int digit = startDigit; digit <= 9; digit++)
        {
            int mask = 1 << digit;

            if ((usedDigits & mask) != 0)
                continue;

            buffer[position] = (char)('0' + digit);

            GenerateRecursive(codes, buffer, position + 1, usedDigits | mask);
        }
    }

    private void ValidateLength(int length)
    {
        if (length < 1 || length > 10)
            throw new ArgumentOutOfRangeException(nameof(length), "The length must be between 1 and 10.");
    }
}