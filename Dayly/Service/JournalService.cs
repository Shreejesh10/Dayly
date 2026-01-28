using Dayly.Common;
using Dayly.Models;
using Dayly.Entities;
using Dayly.Data;
using Microsoft.EntityFrameworkCore;

namespace Dayly.Service;

public class JournalService : IJournalService
{
    private readonly AppDbContext _dbContext;
    private readonly IAuthService _authService;

    public event Action? OnChange;

    public JournalService(AppDbContext dbContext, IAuthService authService)
    {
        _dbContext = dbContext;
        _authService = authService;
    }

    public async Task<ServiceResult<bool>> AddEntry(
        string content,
        string title,
        Guid primaryMoodId,
        Guid? secondaryMoodId1 = null,
        Guid? secondaryMoodId2 = null,
        List<Guid>? tagIds = null,
        bool isLocked = false,
        string? password = null
    )
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
                return ServiceResult<bool>.FailureResult("User not authenticated.");

            if (primaryMoodId == Guid.Empty)
                return ServiceResult<bool>.FailureResult("Please select a primary mood.");

            if (string.IsNullOrWhiteSpace(title))
                return ServiceResult<bool>.FailureResult("Journal title is required.");

            if (isLocked && string.IsNullOrWhiteSpace(password))
                return ServiceResult<bool>.FailureResult("Password required for locked journal.");

            var plainText = System.Text.RegularExpressions.Regex
                .Replace(content, "<.*?>", string.Empty)
                .Trim();

            if (string.IsNullOrWhiteSpace(plainText))
                return ServiceResult<bool>.FailureResult("Journal entry cannot be empty.");

            var wordCount = plainText.Split(
                new[] { ' ', '\n', '\r', '\t' },
                StringSplitOptions.RemoveEmptyEntries
            ).Length;

            if (wordCount > 500)
                return ServiceResult<bool>.FailureResult("Journal entry exceeds the maximum word limit of 500 words.");

            var today = DateTime.UtcNow.Date;

            bool alreadyExists = await _dbContext.Journal.AnyAsync(j =>
                j.UserId == currentUser.Id &&
                j.EntryDate.Date == today
            );

            if (alreadyExists)
                return ServiceResult<bool>.FailureResult("You already wrote a journal for today.");

            var journalEntry = new JournalEntry
            {
                Content = content,
                Title = title,
                WordCount = wordCount,
                EntryDate = DateTime.UtcNow,
                UserId = currentUser.Id,
                PrimaryMoodId = primaryMoodId,
                SecondaryMoodId1 = secondaryMoodId1,
                SecondaryMoodId2 = secondaryMoodId2,
                IsLocked = isLocked,
                Password = isLocked
                    ? BCrypt.Net.BCrypt.HashPassword(password!)
                    : string.Empty
            };

            _dbContext.Journal.Add(journalEntry);

            // =======================
            // TAGS
            // =======================
            if (tagIds != null && tagIds.Any())
            {
                var journalTags = tagIds.Select(tagId => new JournalEntryTag
                {
                    JournalEntryId = journalEntry.Id,
                    TagId = tagId
                });

                await _dbContext.JournalEntryTags.AddRangeAsync(journalTags);
            }

            // =======================
            // STREAK LOGIC
            // =======================
            var yesterday = today.AddDays(-1);

            bool wroteYesterday = await _dbContext.Journal.AnyAsync(j =>
                j.UserId == currentUser.Id &&
                j.EntryDate.Date == yesterday
            );

            var user = await _dbContext.Users
                .FirstAsync(u => u.Id == currentUser.Id);

            if (wroteYesterday)
                user.CurrentStreak += 1;
            else
                user.CurrentStreak = 1;

            if (user.CurrentStreak > user.LongestStreak)
                user.LongestStreak = user.CurrentStreak;

            _dbContext.Users.Update(user);

            // SAVE EVERYTHING ONCE
            await _dbContext.SaveChangesAsync();

            // Sync AuthService user
            currentUser.CurrentStreak = user.CurrentStreak;
            currentUser.LongestStreak = user.LongestStreak;

            OnChange?.Invoke();
            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            var msg = ex.InnerException?.Message ?? ex.Message;
            return ServiceResult<bool>.FailureResult($"Error adding journal entry: {msg}");
        }
    }

    // =======================
    // GET ALL
    // =======================
    public async Task<ServiceResult<List<JournalEntryViewModel>>> GetAllEntries()
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
                return ServiceResult<List<JournalEntryViewModel>>
                    .FailureResult("User not authenticated.");

            var entries = await _dbContext.Journal
                .Where(j => j.UserId == currentUser.Id)
                .OrderByDescending(j => j.EntryDate)
                .Select(j => new JournalEntryViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    Content = j.Content,
                    WordCount = j.WordCount,
                    CreatedAt = j.CreatedAt,
                    UpdatedAt = j.UpdatedAt,
                    PrimaryMoodId = j.PrimaryMoodId,
                    SecondaryMoodId1 = j.SecondaryMoodId1,
                    SecondaryMoodId2 = j.SecondaryMoodId2,
                    IsLocked = j.IsLocked,
                    seletedTags = _dbContext.JournalEntryTags
                        .Where(t => t.JournalEntryId == j.Id)
                        .Select(t => new PreTag { Id = t.TagId })
                        .ToList()
                })
                .ToListAsync();

            return ServiceResult<List<JournalEntryViewModel>>.SuccessResult(entries);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<JournalEntryViewModel>>
                .FailureResult($"Error fetching entries: {ex.Message}");
        }
    }


    public async Task<ServiceResult<List<JournalEntryViewModel>>> SearchJournals(JournalSearchFilterModel filter)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return ServiceResult<List<JournalEntryViewModel>>.FailureResult("User not authenticated.");
            }

            var query = _dbContext.Journal
                .Where(j => j.UserId == currentUser.Id);

            // Search by title or content
            if (!string.IsNullOrWhiteSpace(filter.SearchTerm))
            {
                var searchTerm = filter.SearchTerm.ToLower();
                query = query.Where(j =>
                    j.Title.ToLower().Contains(searchTerm) ||
                    j.Content.ToLower().Contains(searchTerm)
                );
            }

            // Filter by date range
            if (filter.StartDate.HasValue)
            {
                query = query.Where(j => j.EntryDate.Date >= filter.StartDate.Value.Date);
            }

            if (filter.EndDate.HasValue)
            {
                query = query.Where(j => j.EntryDate.Date <= filter.EndDate.Value.Date);
            }


            if (filter.MoodIds != null && filter.MoodIds.Any())
            {
                query = query.Where(j =>
                    filter.MoodIds.Contains(j.PrimaryMoodId) ||
                    (j.SecondaryMoodId1.HasValue && filter.MoodIds.Contains(j.SecondaryMoodId1.Value)) ||
                    (j.SecondaryMoodId2.HasValue && filter.MoodIds.Contains(j.SecondaryMoodId2.Value))
                );
            }

            // Filter by tags
            if (filter.TagIds != null && filter.TagIds.Any())
            {
                query = query.Where(j =>
                    _dbContext.JournalEntryTags.Any(jet =>
                        jet.JournalEntryId == j.Id &&
                        filter.TagIds.Contains(jet.TagId)
                    )
                );
            }

            if (filter.IsLocked.HasValue)
            {
                query = query.Where(j => j.IsLocked == filter.IsLocked.Value);
            }

            query = filter.SortBy.ToLower() switch
            {
                "title" => filter.SortDescending
                    ? query.OrderByDescending(j => j.Title)
                    : query.OrderBy(j => j.Title),
                "wordcount" => filter.SortDescending
                    ? query.OrderByDescending(j => j.WordCount)
                    : query.OrderBy(j => j.WordCount),
                _ => filter.SortDescending
                    ? query.OrderByDescending(j => j.EntryDate)
                    : query.OrderBy(j => j.EntryDate)
            };

            var entries = await query
                .Select(j => new JournalEntryViewModel
                {
                    Id = j.Id,
                    Title = j.Title,
                    Content = j.Content,
                    WordCount = j.WordCount,
                    CreatedAt = j.CreatedAt,
                    UpdatedAt = j.UpdatedAt,
                    PrimaryMoodId = j.PrimaryMoodId,
                    SecondaryMoodId1 = j.SecondaryMoodId1,
                    SecondaryMoodId2 = j.SecondaryMoodId2,
                    IsLocked = j.IsLocked,
                    seletedTags = _dbContext.JournalEntryTags
                        .Where(jet => jet.JournalEntryId == j.Id)
                        .Select(jet => new PreTag
                        {
                            Id = jet.TagId,
                        })
                        .ToList()
                })
                .ToListAsync();

            return ServiceResult<List<JournalEntryViewModel>>.SuccessResult(entries);
        }
        catch (Exception ex)
        {
            return ServiceResult<List<JournalEntryViewModel>>.FailureResult($"Error searching journals: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> UpdateEntry(
    Guid entryId,
    string content,
    string title,
    Guid primaryMoodId,
    Guid? secondaryMoodId1 = null,
    Guid? secondaryMoodId2 = null)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return ServiceResult<bool>.FailureResult("User not authenticated.");
            }

            var journal = await _dbContext.Journal.FirstOrDefaultAsync(j => j.Id == entryId && j.UserId == currentUser.Id);
            if (journal == null)
            {
                return ServiceResult<bool>.FailureResult("Journal not found.");
            }

            // Only allow editing today's journal
            if (journal.EntryDate.Date != DateTime.UtcNow.Date)
            {
                return ServiceResult<bool>.FailureResult("Only today's journal can be edited.");
            }

            if (string.IsNullOrWhiteSpace(title))
            {
                return ServiceResult<bool>.FailureResult("Journal title is required.");
            }

            var plainText = System.Text.RegularExpressions.Regex.Replace(content, "<.*?>", string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(plainText))
            {
                return ServiceResult<bool>.FailureResult("Journal entry cannot be empty");
            }

            var wordCount = plainText.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

            journal.Title = title;
            journal.Content = content;
            journal.WordCount = wordCount;
            journal.PrimaryMoodId = primaryMoodId;
            journal.SecondaryMoodId1 = secondaryMoodId1;
            journal.SecondaryMoodId2 = secondaryMoodId2;
            journal.UpdatedAt = DateTime.UtcNow;

            _dbContext.Journal.Update(journal);
            await _dbContext.SaveChangesAsync();

            OnChange?.Invoke();

            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error updating journal: {ex.Message}");
        }
    }

    public async Task<ServiceResult<bool>> DeleteEntry(Guid entryId)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return ServiceResult<bool>.FailureResult("User not authenticated.");
            }

            var journal = await _dbContext.Journal.FirstOrDefaultAsync(j => j.Id == entryId && j.UserId == currentUser.Id);
            if (journal == null)
            {
                return ServiceResult<bool>.FailureResult("Journal not found.");
            }

            // Only allow deleting today's journal
            if (journal.EntryDate.Date != DateTime.UtcNow.Date)
            {
                return ServiceResult<bool>.FailureResult("Only today's journal can be deleted.");
            }

            _dbContext.Journal.Remove(journal);
            await _dbContext.SaveChangesAsync();

            OnChange?.Invoke();

            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error deleting journal: {ex.Message}");
        }
    }
    public async Task<ServiceResult<bool>> ValidateJournalPassword(Guid journalId, string password)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return ServiceResult<bool>.FailureResult("User not authenticated.");
            }

            var journal = await _dbContext.Journal.FirstOrDefaultAsync(j => j.Id == journalId && j.UserId == currentUser.Id);
            if (journal == null)
            {
                return ServiceResult<bool>.FailureResult("Journal not found.");
            }

            if (!journal.IsLocked)
            {
                return ServiceResult<bool>.SuccessResult(true);
            }

            // Verify password using BCrypt
            bool isValid = BCrypt.Net.BCrypt.Verify(password, journal.Password);

            return isValid
                ? ServiceResult<bool>.SuccessResult(true)
                : ServiceResult<bool>.FailureResult("Invalid password.");
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error validating password: {ex.Message}");
        }
    }
}
