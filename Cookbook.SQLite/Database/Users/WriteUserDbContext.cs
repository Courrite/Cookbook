using Cookbook.SQLite.Generators;
using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Cookbook.SQLite.Database;

public class WriteUserDbContext(string connectionString) : DbContext
{
    public DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite(connectionString, x => x.MigrationsHistoryTable("__UsersMigrationsHistory"));
        optionsBuilder.ReplaceService<IMigrationsSqlGenerator, Fts5Generator>();
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        new UserEntityTypeConfiguration().Configure(modelBuilder.Entity<User>());
    }
}
