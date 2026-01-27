using System.ComponentModel.DataAnnotations;

namespace Dayly.Entities;

public class JournalEntry
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Content { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;

    public DateTime EntryDate { get; set; } = DateTime.UtcNow;

    public int WordCount { get; set; } = 0;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    public Guid UserId { get; set; } // for foreignkey

    [Required]
    public Guid PrimaryMoodId { get; set; }

    public Guid? SecondaryMoodId1 { get; set; } 

    public Guid? SecondaryMoodId2 { get; set; }

    public bool IsLocked { get; set; } = false;

    public string Password { get; set; } = string.Empty;
}