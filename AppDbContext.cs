using Microsoft.EntityFrameworkCore;

namespace ReproApp;

public class AppDbContext : DbContext
{
    public DbSet<DataRecord> Data { get; set; }

    private readonly string _dbPath;

    public AppDbContext(string dbPath)
    {
        _dbPath = dbPath;
    }

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseSqlite($"Data Source={_dbPath}");
    }
}
