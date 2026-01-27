using System.ComponentModel.DataAnnotations;

namespace Dayly.Entities;

public class JournalEntryTag
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    public Guid JournalEntryId { get; set; } = Guid.Empty;
    public Guid TagId { get; set; } = Guid.Empty;
}
