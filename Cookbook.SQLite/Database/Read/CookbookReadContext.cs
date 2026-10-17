using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext(string connectionString) : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder
            .UseSqlite(connectionString)
            .UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CookbookReadContext).Assembly);
        modelBuilder.Entity<RecipeSearchDto>().HasNoKey();
    }
}
