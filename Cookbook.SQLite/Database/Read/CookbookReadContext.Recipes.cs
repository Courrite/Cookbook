using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public partial class CookbookReadContext
{
    public DbSet<RecipeSearchDto> RecipeSearchResults => Set<RecipeSearchDto>();

    private static void ConfigureRecipesRead(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<RecipeSearchDto>(entity =>
        {
            entity.HasNoKey();
            entity.ToView("Recipes_FTS"); 
        });
    }
}
