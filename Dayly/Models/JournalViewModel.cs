

namespace Dayly.Models;
public class JournalEntryViewModel
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Content { get; set; } = string.Empty;
    public int WordCount { get; set; } = 0;
    public DateTime EntryDate { get; set; } = DateTime.UtcNow;
    public DateTime CreatedAt { get; set; }= DateTime.UtcNow;
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
}
