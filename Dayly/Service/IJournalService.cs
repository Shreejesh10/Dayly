using Dayly.Models;
using Dayly.Common;

namespace Dayly.Service;

public interface IJournalService
{
    Task<ServiceResult<bool>> AddEntry(
        string content, 
        string title,
        Guid primaryMoodId, 
        Guid? secondaryMoodId1 = null,
        Guid? secondaryMoodId2 = null,
        List<Guid>? tagIds = null ,
        bool isLocked = false,
        string? password = null
        );
        
    Task<ServiceResult<List<JournalEntryViewModel>>> GetAllEntries();
    Task<ServiceResult<List<JournalEntryViewModel>>> SearchJournals(JournalSearchFilterModel filter);

    Task<ServiceResult<bool>> UpdateEntry(
    Guid entryId,
    string content,
    string title,
    Guid primaryMoodId,
    Guid? secondaryMoodId1 = null,
    Guid? secondaryMoodId2 = null
);

    Task<ServiceResult<bool>> DeleteEntry(Guid entryId);

    Task<ServiceResult<bool>> ValidateJournalPassword(Guid journalId, string password);
    public event Action? OnChange;
}