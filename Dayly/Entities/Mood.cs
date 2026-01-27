using System.ComponentModel.DataAnnotations;

namespace Dayly.Entities;

public class Mood
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required]
    public string Name { get; set; } = string.Empty;

    public required string Emoji { get; set; } 

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}