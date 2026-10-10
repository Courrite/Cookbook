using Cookbook.SQLite.Generators;
using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cookbook.SQLite.Database;

public class WriteRecipeDbContext(string connectionString) : DbContext
{
    public DbSet<Recipe> Recipes { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(connectionString, x => x.MigrationsHistoryTable("__RecipesMigrationsHistory"));
        optionsBuilder.ReplaceService<IMigrationsSqlGenerator, Fts5Generator>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        new RecipeEntityTypeConfiguration().Configure(modelBuilder.Entity<Recipe>());
    }
}
