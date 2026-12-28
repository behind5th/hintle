using System;
using System.IO;
using UnityEngine;

public class StatisticsManager : MonoBehaviour
{
    public static StatisticsManager Instance { get; private set; }

    [Header("Save Settings")]
    [SerializeField] private float saveInterval = 30f;

    private const string FileName = "hintle_statistics.json";

    private string SavePath => Path.Combine(Application.persistentDataPath, FileName);

    public GameStatistics Statistics { get; private set; }

#if UNITY_EDITOR || HINTLE_DEBUG
    public string DebugSavePath => SavePath;

    public string DebugReadSaveFile()
    {
        if (!File.Exists(SavePath))
            return "Statistics file does not exists.";

        try
        {
            return File.ReadAllText(SavePath);
        }
        catch (Exception exception)
        {
            return $"Error reading statistics: {exception.Message}";
        }
    }
#endif

    private float saveTimer;
    private bool isPaused;
    private bool isFocused;

    private double currentGameDurationSeconds;
    private bool isGameActive;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        LoadSettings();

        isFocused = Application.isFocused;
    }

    private void Update()
    {
        if (!isFocused || isPaused)
            return;

        Statistics.totalPlayTimeSeconds += Time.unscaledDeltaTime;

        if (isGameActive)
            currentGameDurationSeconds += Time.unscaledDeltaTime;

        saveTimer += Time.unscaledDeltaTime;

        if (saveTimer >= saveInterval)
        {
            SaveStatistics();
            saveTimer = 0f;
        }
    }

    private void OnApplicationPause(bool paused)
    {
        isPaused = paused;

        if (paused)
            SaveStatistics();
    }

    private void OnApplicationFocus(bool focused)
    {
        isFocused = focused;

        if (!focused)
            SaveStatistics();
    }

    private void OnApplicationQuit()
    {
        SaveStatistics();
    }

    private void LoadSettings()
    {
        if (!File.Exists(SavePath))
        {
            Statistics = new GameStatistics();
            SaveStatistics();
            return;
        }

        try
        {
            string json = File.ReadAllText(SavePath);

            Statistics = JsonUtility.FromJson<GameStatistics>(json);

            if (Statistics == null)
                throw new Exception("Invalid statistics file.");

            if (Statistics.gameHistory == null)
                Statistics.gameHistory = new System.Collections.Generic.List<GameRecord>();

            if (Statistics.winDistribution == null || Statistics.winDistribution.Length != 8)
                Statistics.winDistribution = new int[8];
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to load statistics: {exception.Message}", this);

            Statistics = new GameStatistics();
        }
    }

    private void SaveStatistics()
    {
        if (Statistics == null)
            return;

        try
        {
            string json = JsonUtility.ToJson(Statistics, true);
            File.WriteAllText(SavePath, json);
        }
        catch (Exception exception)
        {
            Debug.LogError($"Failed to save statistics: {exception.Message}", this);
        }
    }

    private void UpdateDailyWinStreak(string localDate)
    {
        if (!DateTime.TryParseExact(localDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime today))
        {
            Debug.LogWarning($"Invalid local date: {localDate}", this);
            return;
        }

        if (!DateTime.TryParseExact(Statistics.lastWinLocalDate, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime lastWinDate))
            Statistics.currentDailyWinStreak = 1;
        else
        {
            int difference = (today - lastWinDate).Days;

            if (difference == 1)
                Statistics.currentDailyWinStreak++;
            else if (difference > 1)
                Statistics.currentDailyWinStreak = 1;

            if (difference < 0)
                return;
        }

        if (Statistics.currentDailyWinStreak > Statistics.bestDailyWinStreak)
            Statistics.bestDailyWinStreak = Statistics.currentDailyWinStreak;

        Statistics.lastWinLocalDate = localDate;
    }

    public void ResetStatistics()
    {
        Statistics = new GameStatistics();
        saveTimer = 0f;

        SaveStatistics();
    }

    public void RegisterGame(GameState result, int attemptsUsed, int hintsRevealed, double durationSeconds)
    {
        if (Statistics == null)
            return;

        if (Statistics.winDistribution == null || Statistics.winDistribution.Length != 8)
            Statistics.winDistribution = new int[8];

        bool won = result == GameState.Won;

        GameRecord record = new GameRecord(won ? "won" : "lost", attemptsUsed, hintsRevealed, durationSeconds);

        Statistics.gameHistory.Add(record);

        Statistics.gamesPlayed++;
        Statistics.totalAttemptsUsed += attemptsUsed;
        Statistics.totalHintsRevealed += hintsRevealed;
        Statistics.totalGameDurationSeconds += durationSeconds;

        if (won)
        {
            Statistics.gamesWon++;

            if (attemptsUsed >= 1 && attemptsUsed <= 8)
                Statistics.winDistribution[attemptsUsed - 1]++;

            Statistics.currentWinStreak++;

            if (Statistics.currentWinStreak > Statistics.bestWinStreak)
                Statistics.bestWinStreak = Statistics.currentWinStreak;

            UpdateDailyWinStreak(record.localDate);
        }
        else
        {
            Statistics.gamesLost++;
            Statistics.currentWinStreak = 0;
        }

        SaveStatistics();
    }

    public void StartGameTimer()
    {
        currentGameDurationSeconds = 0d;
        isGameActive = true;
    }

    public double StopGameTimer()
    {
        isGameActive = false;
        return currentGameDurationSeconds;
    }
}