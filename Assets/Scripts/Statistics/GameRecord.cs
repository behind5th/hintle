using System;

[Serializable]
public class GameRecord
{
    public string result;
    public int attemptsUsed;
    public int hintsRevealed;
    public double durationSeconds;

    public string dateUtc;
    public string localDate;
    public int timezoneOffsetMinutes;

    public GameRecord(string result, int attemptsUsed, int hintsRevealed, double durationSeconds)
    {
        this.result = result;
        this.attemptsUsed = attemptsUsed;
        this.hintsRevealed = hintsRevealed;
        this.durationSeconds = durationSeconds;

        DateTime now = DateTime.Now;

        dateUtc = DateTime.UtcNow.ToString("o");
        localDate = now.ToString("yyyy-MM-dd");
        timezoneOffsetMinutes = (int)TimeZoneInfo.Local.GetUtcOffset(now).TotalMinutes;
    }
}