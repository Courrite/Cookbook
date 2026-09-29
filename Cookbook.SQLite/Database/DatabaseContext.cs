using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Cookbook.SQLite.Database;

public class DatabaseContext(string connectionString): DbContext
{
    public DbSet<Recipe> Recipes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(connectionString);
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        new RecipeEntityTypeConfiguration().Configure(modelBuilder.Entity<Recipe>());
    }
}

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<DatabaseContext>
{
    public DatabaseContext CreateDbContext(string[] args)
    {
        string actualConnectionString = "Data Source=/home/liyun/Projects/RecipeBrowser/CookbookDB.db";

        return new DatabaseContext(actualConnectionString);
    }
}
