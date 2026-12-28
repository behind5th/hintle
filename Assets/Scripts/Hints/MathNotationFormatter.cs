using System;
using System.Globalization;
using System.Text;

public static class MathNotationFormatter
{
    private static readonly char[] SubscriptDigits =
    {
        '₀', '₁', '₂', '₃', '₄',
        '₅', '₆', '₇', '₈', '₉'
    };

    public static string ToSubscript(int value)
    {
        string number = value.ToString();
        StringBuilder builder = new StringBuilder(number.Length);

        foreach (char character in number)
        {
            if (character >= '0' && character <= '9')
                builder.Append(SubscriptDigits[character - '0']);
            else if (character == '-')
                builder.Append('-');
            else
                throw new ArgumentException($"Unsupported character: {character}", nameof(value));
        }

        return builder.ToString();
    }

    public static string Format(string template, params string[] parameters)
    {
        object[] arguments = Array.ConvertAll(parameters ?? Array.Empty<string>(), parameter => (object)parameter);

        try
        {
            return string.Format(new SubscriptFormatProvider(), template, arguments);
        }
        catch (FormatException exception)
        {
            UnityEngine.Debug.LogError(
                $"Math format error!\n" +
                $"Template: {template}\n" +
                $"Parameters ({arguments.Length}): [{string.Join(", ", parameters ?? Array.Empty<string>())}]\n" +
                $"Error: {exception.Message}"
            );

            throw;
        }
    }

    private class SubscriptFormatProvider : IFormatProvider, ICustomFormatter
    {
        public object GetFormat(Type formatType)
        {
            return formatType == typeof(ICustomFormatter) ? this : null;
        }

        public string Format(string format, object arg, IFormatProvider provider)
        {
            string value = Convert.ToString(arg, CultureInfo.InvariantCulture);

            if (string.Equals(format, "sub", StringComparison.OrdinalIgnoreCase))
            {
                if (!int.TryParse(value, NumberStyles.Integer, CultureInfo.InvariantCulture, out int number))
                    throw new FormatException($"Invalid subscript value: {value}");

                return ToSubscript(number);
            }

            return value;
        }
    }
}