using Cookbook.SQLite.Database;
using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite;

public class SQLiteService
{
    public static SQLiteService Instance = null!;
    public static bool IsReady;

    private readonly ReadRecipeDbContext _recipeReadContext;
    private readonly WriteRecipeDbContext _recipeWriteContext;
    private readonly RecipeQuery _recipeQuery;

    public SQLiteService(string connectionString)
    {
        Instance = this;

        _recipeReadContext = new(connectionString);
        _recipeWriteContext = new(connectionString);
        _recipeQuery = new(_recipeReadContext);

        _recipeWriteContext.Database.Migrate();
        
        IsReady = true;
    }

    public void AddRecipe(Recipe recipe)
    {
        _recipeWriteContext.Recipes.Add(recipe);
        _recipeWriteContext.SaveChanges();
    }

    public async Task<List<Recipe>> SearchRecipesAsync(string searchTerm)
    {
        List<RecipeSearchDto> foundIds = await _recipeQuery.SearchAsync(searchTerm);
        if (foundIds.Count == 0) return [];

        var targetIds = foundIds.Select(dto => dto.Id).ToList();

        var unorderedRecipes = await _recipeWriteContext.Recipes
            .Where(r => targetIds.Contains(r.Id))
            .ToListAsync();

        return unorderedRecipes
            .OrderBy(r => targetIds.IndexOf(r.Id))
            .ToList();
    }
}
