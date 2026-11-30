using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;
using Cookbook.SQLite.Models;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<Recipe> Recipes => Set<Recipe>();
    public DbSet<RecipeSearchDto> RecipeSearchResults => Set<RecipeSearchDto>();
}
