using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookWriteContext
{
    public DbSet<Recipe> Users { get; set; }
}
