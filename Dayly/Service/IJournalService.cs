using Dayly.Models;
using Dayly.Common;

namespace Dayly.Service;

public interface IJournalService
{
    Task<ServiceResult<bool>> AddEntry(
        string content, 
        Guid primaryMoodId, 
        Guid? secondaryMoodId1 = null,
        Guid? secondaryMoodId2 = null,
        List<Guid>? tagIds = null ,
        bool isLocked = false,
        string? password = null
        );
        
    Task<ServiceResult<bool>> DeleteEntry(Guid entryId);
    Task<ServiceResult<List<JournalEntryViewModel>>> GetAllEntries();
    Task<ServiceResult<List<JournalEntryViewModel>>> GetEntriesByDateRange(DateTime startDate, DateTime endDate);

    public event Action? OnChange;
}