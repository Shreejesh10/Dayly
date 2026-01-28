namespace Dayly.Models;

public class AnalyticsDataModel
{
    public int TotalEntries { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
    public int MissedDays { get; set; }
    public List<DateTime> MissedDates { get; set; } = new();
    public Dictionary<string, int> MoodDistribution { get; set; } = new();
    public MoodStatModel? MostFrequentMood { get; set; }
    public Dictionary<string, int> TagDistribution { get; set; } = new();
    public List<WordCountTrendModel> WordCountTrends { get; set; } = new();
    public double AverageWordCount { get; set; }
}

public class MoodStatModel
{
    public string MoodName { get; set; } = string.Empty;
    public string Emoji { get; set; } = string.Empty;
    public int Count { get; set; }
    public double Percentage { get; set; }
}

public class WordCountTrendModel
{
    public string Date { get; set; } = string.Empty;
    public double AverageWordCount { get; set; }
}