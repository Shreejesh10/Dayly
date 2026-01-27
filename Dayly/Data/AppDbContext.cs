using Dayly.Entities;
using Microsoft.EntityFrameworkCore;

namespace Dayly.Data;

public class AppDbContext : DbContext
{
    public DbSet<User> Users { get; set; } = null!;
    public DbSet<JournalEntry> Journal { get; set; } = null!;
    public DbSet<Mood> Moods { get; set; }
    public DbSet<PreTag> Tags { get; set; }
    public DbSet<JournalEntryTag> JournalEntryTags { get; set; }

    private readonly string _dbPath;

    public AppDbContext()
    {
        var folder = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        _dbPath = Path.Combine(folder, "app.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite($"Data Source={_dbPath}");
    }
   


}
