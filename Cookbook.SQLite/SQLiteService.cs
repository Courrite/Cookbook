using Cookbook.SQLite.Database;
using Cookbook.SQLite.Models;
using Cookbook.SQLite.Queries.Dtos;
using Cookbook.SQLite.Queries.Handlers;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite;

public class SQLiteService
{
    public static SQLiteService Instance = null!;
    public static bool IsReady;

    private readonly CookbookReadContext _readCtx;
    private readonly CookbookWriteContext _writeCtx;
    private readonly RecipeQuery _recipeQuery;

    public SQLiteService(string connectionString)
    {
        Instance = this;

        _readCtx = new(connectionString);
        _writeCtx = new(connectionString);
        _recipeQuery = new(_readCtx);

        _writeCtx.Database.Migrate();
        
        IsReady = true;
    }

    public void AddRecipe(Recipe recipe)
    {
        _writeCtx.Recipes.Add(recipe);
        _writeCtx.SaveChanges();
    }

    public async Task<List<Recipe>> SearchRecipesAsync(string searchTerm)
    {
        List<RecipeSearchDto> foundIds = await _recipeQuery.ExecuteAsync(searchTerm);
        if (foundIds.Count == 0) return [];

        var targetIds = foundIds.Select(dto => dto.Id).ToList();

        var unorderedRecipes = await _writeCtx.Recipes
            .Where(r => targetIds.Contains(r.Id))
            .ToListAsync();

        return unorderedRecipes
            .OrderBy(r => targetIds.IndexOf(r.Id))
            .ToList();
    }
}
