using Dayly.Common;
using Dayly.Models;
using Dayly.Data;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using PdfColors = QuestPDF.Helpers.Colors;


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

    public async Task<ServiceResult<byte[]>> ExportJournalsToPdf(DateTime startDate, DateTime endDate)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
                return ServiceResult<byte[]>.FailureResult("User not authenticated.");

            if (startDate > endDate)
                return ServiceResult<byte[]>.FailureResult("Start date must be before end date.");

            var journals = await _dbContext.Journal
                .Where(j => j.UserId == currentUser.Id &&
                            j.EntryDate.Date >= startDate.Date &&
                            j.EntryDate.Date <= endDate.Date)
                .OrderBy(j => j.EntryDate)
                .ToListAsync();

            if (!journals.Any())
                return ServiceResult<byte[]>.FailureResult("No journal entries found.");

            var pdfBytes = Document.Create(container =>
            {
                container.Page(page =>
                {
                    page.Size(PageSizes.A4);
                    page.Margin(30);
                    page.DefaultTextStyle(x => x.FontSize(11));

                    // Header
                    page.Header()
                        .AlignCenter()
                        .Text($"Journal Entries ({startDate:MMM dd, yyyy} - {endDate:MMM dd, yyyy})")
                        .SemiBold()
                        .FontSize(18);

                    // Content
                    page.Content().Column(col =>
                    {
                        foreach (var journal in journals)
                        {
                            col.Item()
                                .PaddingBottom(15)
                                .BorderBottom(1)
                                .BorderColor(PdfColors.Grey.Lighten2)
                                .Column(entry =>
                                {
                                    entry.Item().Text(journal.EntryDate.ToString("dddd, MMM dd yyyy"))
                                        .Bold()
                                        .FontSize(13);

                                    entry.Item().Text($"Word Count: {journal.WordCount}")
                                        .FontSize(9)
                                        .FontColor(PdfColors.Grey.Darken1)
                                        .Italic();

                                    if (!string.IsNullOrWhiteSpace(journal.Content))
                                    {
                                        entry.Item()
                                            .PaddingTop(8)
                                            .Text(journal.Content);
                                    }
                                });
                        }
                    });

                    page.Footer()
                        .AlignCenter()
                        .Text(text =>
                        {
                            text.Span("Generated on ");
                            text.Span(DateTime.UtcNow.ToString("MMM dd, yyyy")).SemiBold();
                        });
                });
            }).GeneratePdf();

            return ServiceResult<byte[]>.SuccessResult(pdfBytes);
        }
        catch (Exception ex)
        {
            return ServiceResult<byte[]>.FailureResult($"PDF export failed: {ex.Message}");
        }
    }

    public async Task<ServiceResult<AnalyticsDataModel>> GetAnalytics(
        DateTime? startDate = null,
        DateTime? endDate = null)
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
                AverageWordCount = journals.Any()
                    ? Math.Round(journals.Average(j => j.WordCount), 2)
                    : 0
            };

            // Mood distribution
            var moodIds = journals
                .SelectMany(j => new[] { j.PrimaryMoodId, j.SecondaryMoodId1, j.SecondaryMoodId2 })
                .Where(id => id.HasValue && id.Value != Guid.Empty)
                .Select(id => id!.Value)
                .ToList();

            var moods = await _dbContext.Moods.ToListAsync();

            var moodCounts = moodIds
                .GroupBy(id => id)
                .ToDictionary(g => g.Key, g => g.Count());

            foreach (var mood in moods)
            {
                if (moodCounts.TryGetValue(mood.Id, out var count))
                {
                    analytics.MoodDistribution[$"{mood.Emoji} {mood.Name}"] = count;
                }
            }

            // Most frequent mood
            if (moodCounts.Any())
            {
                var topMood = moodCounts.OrderByDescending(x => x.Value).First();
                var mood = moods.FirstOrDefault(m => m.Id == topMood.Key);

                if (mood != null)
                {
                    var total = moodCounts.Sum(x => x.Value);

                    analytics.MostFrequentMood = new MoodStatModel
                    {
                        MoodName = mood.Name,
                        Emoji = mood.Emoji,
                        Count = topMood.Value,
                        Percentage = Math.Round((topMood.Value / (double)total) * 100, 1)
                    };
                }
            }


            // Missed days calculation
            if (journals.Any())
            {
                var firstEntryDate = journals.Min(j => j.EntryDate.Date);
                var lastEntryDate = journals.Max(j => j.EntryDate.Date);
                var journalDates = journals.Select(j => j.EntryDate.Date).Distinct().ToHashSet();

                var missedDates = new List<DateTime>();
                for (var date = firstEntryDate; date <= lastEntryDate; date = date.AddDays(1))
                {
                    if (!journalDates.Contains(date))
                    {
                        missedDates.Add(date);
                    }
                }

                analytics.MissedDates = missedDates;
                analytics.MissedDays = missedDates.Count;
            }

            // Word count trends
            var trendStart = startDate ?? DateTime.UtcNow.AddDays(-30);
            var trendEnd = endDate ?? DateTime.UtcNow;

            analytics.WordCountTrends = journals
                .Where(j => j.EntryDate.Date >= trendStart.Date &&
                            j.EntryDate.Date <= trendEnd.Date)
                .GroupBy(j => j.EntryDate.Date)
                .Select(g => new WordCountTrendModel
                {
                    Date = g.Key.ToString("MMM dd"),
                    AverageWordCount = Math.Round(g.Average(x => x.WordCount), 1)
                })
                .OrderBy(x => x.Date)
                .ToList();

            return ServiceResult<AnalyticsDataModel>.SuccessResult(analytics);
        }
        catch (Exception ex)
        {
            return ServiceResult<AnalyticsDataModel>.FailureResult(
                $"Error fetching analytics: {ex.Message}");
        }
    }
}
