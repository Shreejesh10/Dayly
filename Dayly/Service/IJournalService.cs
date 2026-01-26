using Dayly.Models;
using Dayly.Common;

namespace Dayly.Service;

public interface IJournalService
{
    Task<ServiceResult<bool>> AddEntry(string content);
    Task<ServiceResult<bool>> DeleteEntry(Guid entryId);
    Task<ServiceResult<List<JournalEntryViewModel>>> GetAllEntries();
    Task<ServiceResult<List<JournalEntryViewModel>>> GetEntriesByDateRange(DateTime startDate, DateTime endDate);

    public event Action? OnChange;
}