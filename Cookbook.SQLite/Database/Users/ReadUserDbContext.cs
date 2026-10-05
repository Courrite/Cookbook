using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public record UserSearchDto(uint Id, string Name);

public class ReadUserDbContext(string connectionString) : DbContext
{
    public DbSet<UserSearchDto> SearchResults => Set<UserSearchDto>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite(connectionString)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserSearchDto>().HasNoKey();
    }
}
