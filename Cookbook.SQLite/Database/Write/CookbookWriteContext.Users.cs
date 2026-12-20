using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookWriteContext
{
    public DbSet<User> Users { get; set; }
    public DbSet<UserToSavedRecipe> UserSavedRecipes { get; set; }
    public DbSet<SessionToUser> Sessions { get; set; }
}
