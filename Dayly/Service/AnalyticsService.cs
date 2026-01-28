using Dayly.Common;
using Dayly.Models;
using Dayly.Data;
using Microsoft.EntityFrameworkCore;
using System.Globalization;

namespace Dayly.Service;

public class AnalyticsService : IAnalyticsService
{
    private readonly AppDbContext _dbContext;
    private readonly IAuthService _authService;

    public AnalyticsService(AppDbContext dbContext, IAuthService authService)
    {
        _dbContext = dbContext;
        _authService = authService;
    }

    public Task<ServiceResult<byte[]>> ExportJournalsToPdf(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }

    public async Task<ServiceResult<AnalyticsDataModel>> GetAnalytics(DateTime? startDate = null, DateTime? endDate = null)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
                return ServiceResult<AnalyticsDataModel>.FailureResult("User not authenticated.");

            var query = _dbContext.Journal.Where(j => j.UserId == currentUser.Id);

            if (startDate.HasValue)
                query = query.Where(j => j.EntryDate.Date >= startDate.Value.Date);

            if (endDate.HasValue)
                query = query.Where(j => j.EntryDate.Date <= endDate.Value.Date);

            var journals = await query.OrderBy(j => j.EntryDate).ToListAsync();

            var analytics = new AnalyticsDataModel
            {
                TotalEntries = journals.Count,
                CurrentStreak = currentUser.CurrentStreak,
                LongestStreak = currentUser.LongestStreak,
                AverageWordCount = journals.Any() ? Math.Round(journals.Average(j => j.WordCount), 2) : 0
            };

            // Mood distribution
            var moodIds = journals.SelectMany(j => new[] { j.PrimaryMoodId, j.SecondaryMoodId1, j.SecondaryMoodId2 })
                .Where(id => id.HasValue && id.Value != Guid.Empty)
                .Select(id => id!.Value)
                .ToList();

            var moods = await _dbContext.Moods.ToListAsync();
            var moodCounts = moodIds.GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var mood in moods)
            {
                if (moodCounts.ContainsKey(mood.Id))
                    analytics.MoodDistribution[$"{mood.Emoji} {mood.Name}"] = moodCounts[mood.Id];
            }

            // Most frequent mood
            if (moodCounts.Any())
            {
                var mostFrequentMoodId = moodCounts.OrderByDescending(x => x.Value).First().Key;
                var mostFrequentMood = moods.FirstOrDefault(m => m.Id == mostFrequentMoodId);
                if (mostFrequentMood != null)
                {
                    var totalMoods = moodCounts.Sum(x => x.Value);
                    analytics.MostFrequentMood = new MoodStatModel
                    {
                        MoodName = mostFrequentMood.Name,
                        Emoji = mostFrequentMood.Emoji,
                        Count = moodCounts[mostFrequentMoodId],
                        Percentage = Math.Round((moodCounts[mostFrequentMoodId] / (double)totalMoods) * 100, 1)
                    };
                }
            }

            // Word count trends (daily average for last 30 days or date range)
            var trendStartDate = startDate ?? DateTime.UtcNow.AddDays(-30);
            var trendEndDate = endDate ?? DateTime.UtcNow;

            var dailyWordCounts = journals
                .Where(j => j.EntryDate.Date >= trendStartDate.Date && j.EntryDate.Date <= trendEndDate.Date)
                .GroupBy(j => j.EntryDate.Date)
                .Select(g => new WordCountTrendModel
                {
                    Date = g.Key.ToString("MMM dd"),
                    AverageWordCount = Math.Round(g.Average(j => j.WordCount), 1)
                })
                .OrderBy(t => t.Date)
                .ToList();

            analytics.WordCountTrends = dailyWordCounts;

            return ServiceResult<AnalyticsDataModel>.SuccessResult(analytics);
        }
        catch (Exception ex)
        {
            return ServiceResult<AnalyticsDataModel>.FailureResult($"Error fetching analytics: {ex.Message}");
        }
    }
}
