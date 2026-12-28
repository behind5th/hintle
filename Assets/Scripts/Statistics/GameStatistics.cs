using System;
using System.Collections.Generic;

[Serializable]
public class GameStatistics
{
    public int version = 1;

    public int gamesPlayed;
    public int gamesWon;
    public int gamesLost;

    public int totalAttemptsUsed;
    public int totalHintsRevealed;

    public int[] winDistribution = new int[8];

    public double totalGameDurationSeconds;
    public double totalPlayTimeSeconds;

    public int currentWinStreak;
    public int bestWinStreak;

    public int currentDailyWinStreak;
    public int bestDailyWinStreak;
    public string lastWinLocalDate;

    public List<GameRecord> gameHistory = new List<GameRecord>();
}