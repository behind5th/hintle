public class FeedbackAnalyzer
{
    public static DotFeedback Analyze(string guess, string secret)
    {
        int green = 0;
        int yellow = 0;

        bool[] secretUsed = new bool[secret.Length];
        bool[] guessUsed = new bool[guess.Length];

        for (int i = 0; i < secret.Length; i++)
        {
            if (guess[i] == secret[i])
            {
                green++;
                secretUsed[i] = true;
                guessUsed[i] = true;
            }
        }

        for (int i = 0; i < guess.Length; i++)
        {
            if (guessUsed[i])
                continue;

            for (int j = 0; j < secret.Length; j++)
            {
                if (secretUsed[j])
                    continue;

                if (guess[i] == secret[j])
                {
                    yellow++;
                    secretUsed[j] = true;
                    break;
                }
            }
        }

        return new DotFeedback
        {
            GreenDots = green,
            YellowDots = yellow
        };
    }
}

public struct DotFeedback
{
    public int GreenDots;
    public int YellowDots;
}