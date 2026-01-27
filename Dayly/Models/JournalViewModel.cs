

using Dayly.Entities;

namespace Dayly.Models;
public class JournalEntryViewModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public int WordCount { get; set; } = 0;
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
    public Guid PrimaryMoodId { get; set; }
    public Guid? SecondaryMoodId1 { get; set; }
    public Guid? SecondaryMoodId2 { get; set; }
    public bool IsLocked { get; set; } = false;
    public List<PreTag> seletedTags { get; set; } = [];
}
