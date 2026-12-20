using Cookbook.SQLite.Models;
using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<SessionToUser> Sessions { get; set; }
}
