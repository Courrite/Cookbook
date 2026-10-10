using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<UserSearchDto> UserSearchResults => Set<UserSearchDto>();

    private static void ConfigureUsersRead(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<UserSearchDto>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("Users_FTS"); 
        });
    }
}
