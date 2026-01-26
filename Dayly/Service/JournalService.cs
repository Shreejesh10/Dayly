using Dayly.Common;
using Dayly.Models;
using Dayly.Entities;
using Dayly.Data;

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

    public async Task<ServiceResult<bool>> AddEntry(string content)
    {
        try
        {
            var currentUser = _authService.GetCurrentUser();
            if (currentUser == null)
            {
                return ServiceResult<bool>.FailureResult("User not authenticated.");
            }

            var plainText = System.Text.RegularExpressions.Regex.Replace(content, "<.*?>", string.Empty);
            var wordCount = plainText.Split(new char[] { ' ', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries).Length;

            var JournalEntry = new JournalEntry
            {
                Content = content,
                WordCount = wordCount,
                EntryDate = DateTime.UtcNow,
                UserId = currentUser.Id,
            };

            _dbContext.Journal.Add(JournalEntry);
            await _dbContext.SaveChangesAsync();

            return ServiceResult<bool>.SuccessResult(true);
        }
        catch (Exception ex)
        {
            return ServiceResult<bool>.FailureResult($"Error adding journal entry: {ex.Message}");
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

