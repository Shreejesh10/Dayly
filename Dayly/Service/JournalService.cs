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
            {
                return ServiceResult<bool>.FailureResult("User not authenticated.");
            }

            if (primaryMoodId == Guid.Empty)
            {
                return ServiceResult<bool>.FailureResult("Please select a primary mood.");
            }

            if (isLocked && string.IsNullOrWhiteSpace(password))
            {
                return ServiceResult<bool>.FailureResult("Password required for locked journal");
            }

            var plainText = System.Text.RegularExpressions.Regex.Replace(content, "<.*?>", string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(plainText))
            {
                return ServiceResult<bool>.FailureResult("Journal entry cannot be empty");
            }

            var wordCount = plainText.Split(new char[] { ' ', '\n', '\r', '\t' }, StringSplitOptions.RemoveEmptyEntries).Length;

            if (wordCount > 10)
            {
                return ServiceResult<bool>.FailureResult("Journal entry exceeds the maximum word limit of 10 words.");
            }

            var today = DateTime.UtcNow.Date;
            var alreadyExists = await _dbContext.Journal.AnyAsync(j =>
            j.UserId == currentUser.Id && j.EntryDate.Date == today
            );

            if (alreadyExists)
            {
                return ServiceResult<bool>.FailureResult("You already wrote a journal for today");
            }

            var journalEntry = new JournalEntry
            {
                Content = content,
                WordCount = wordCount,
                EntryDate = DateTime.UtcNow,
                UserId = currentUser.Id,

                PrimaryMoodId = primaryMoodId,
                SecondaryMoodId1 = secondaryMoodId1,
                SecondaryMoodId2 = secondaryMoodId2,
                IsLocked = isLocked,
                Password = isLocked ? password! : string.Empty
            };


            _dbContext.Journal.Add(journalEntry);
            await _dbContext.SaveChangesAsync();


            if (tagIds != null && tagIds.Any())
            {
                var journalTags = tagIds.Select(tagId => new JournalEntryTag
                {
                    JournalEntryId = journalEntry.Id,
                    TagId = tagId
                });

                await _dbContext.JournalEntryTags.AddRangeAsync(journalTags);
                await _dbContext.SaveChangesAsync();
            }

            //var yesterday = today.AddDays(-1);

            //var streakManagement = await _dbContext.Journal.AnyAsync(j =>
            //j.UserId == currentUser.Id && j.EntryDate.Date == yesterday
            //);

            //if (streakManagement)
            //{
            //    currentUser.CurrentStreak += 1;
            //}
            //else
            //{
            //    currentUser.CurrentStreak = 1;
            //}

            //if (currentUser.CurrentStreak > currentUser.LongestStreak)
            //{
            //    currentUser.LongestStreak = currentUser.CurrentStreak;
            //}

            //_dbContext.Users.Update(currentUser);
            //await _dbContext.SaveChangesAsync();

            OnChange?.Invoke();

            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException?.Message ?? ex.Message;
            return ServiceResult<bool>.FailureResult($"Error adding journal entry: {innerMessage}");
        }
    }

    public Task<ServiceResult<bool>> DeleteEntry(Guid entryId)
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult<List<JournalEntryViewModel>>> GetAllEntries()
    {
        throw new NotImplementedException();
    }

    public Task<ServiceResult<List<JournalEntryViewModel>>> GetEntriesByDateRange(DateTime startDate, DateTime endDate)
    {
        throw new NotImplementedException();
    }


}