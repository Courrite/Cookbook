using Cookbook.SQLite.Models;
using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<Rating> Ratings => Set<Rating>();

    private static void ConfigureRatingsRead(ModelBuilder modelBuilder)
    { }
}

