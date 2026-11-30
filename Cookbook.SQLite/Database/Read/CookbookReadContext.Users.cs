using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<UserSearchDto> UserSearchResults => Set<UserSearchDto>();
}
