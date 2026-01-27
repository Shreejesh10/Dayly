namespace Dayly.Entities;
using System.ComponentModel.DataAnnotations;

public class PreTag
{
    [Key]
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Name { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}