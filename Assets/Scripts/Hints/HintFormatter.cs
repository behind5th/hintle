using System;

public static class HintFormatter
{
    public static string Format(Hint hint, HintDisplayMode mode, Func<string, string[], string> localize = null)
    {
        if (hint == null)
            throw new ArgumentNullException(nameof(hint));

        switch (mode)
        {
            case HintDisplayMode.Classic:
                if (localize == null)
                    throw new ArgumentNullException(nameof(localize), "A localization system must be provided.");

                return localize(hint.Classic.Template, hint.Parameters);
            case HintDisplayMode.Mathematical:
                return MathNotationFormatter.Format(hint.Mathematical.Template, hint.Parameters);
            default:
                throw new ArgumentOutOfRangeException(nameof(mode));
        }
    }
}

public enum HintDisplayMode
{
    Classic, Mathematical
}