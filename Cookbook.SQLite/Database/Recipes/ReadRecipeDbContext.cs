using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public record RecipeSearchDto(uint Id);

public class ReadRecipeDbContext(string connectionString) : DbContext
{
    public DbSet<RecipeSearchDto> SearchResults => Set<RecipeSearchDto>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite(connectionString)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RecipeSearchDto>().HasNoKey();
    }
}
