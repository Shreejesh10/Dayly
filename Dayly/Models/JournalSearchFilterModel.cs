namespace Dayly.Models;

public class JournalSearchFilterModel
{
    public string? SearchTerm { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public List<Guid>? MoodIds { get; set; }
    public List<Guid>? TagIds { get; set; }
    public bool? IsLocked { get; set; }
    public string SortBy { get; set; } = "date"; // date, title, wordcount
    public bool SortDescending { get; set; } = true;
}