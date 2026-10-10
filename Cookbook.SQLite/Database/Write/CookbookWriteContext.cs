using Cookbook.SQLite.DesignTime.Generators;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cookbook.SQLite.Database;

public partial class CookbookWriteContext(string connectionString) : DbContext
{
    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        base.OnConfiguring(optionsBuilder);

        optionsBuilder
        .UseSqlite($"Data Source={connectionString}")
        .ReplaceService<IMigrationsSqlGenerator, Fts5Generator>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.ApplyConfigurationsFromAssembly(typeof(CookbookWriteContext).Assembly);
    }
}
