using System.Buffers.Binary;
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
    private readonly RecipeQuery _recipeQuery;
    private readonly string _connectionString;

    public SQLiteService(string connectionString)
    {
        Instance = this;
        _connectionString = connectionString;
        _recipeQuery = new(_connectionString);
        IsReady = true;
    }

    #region Recipes

    public async Task AddRecipe(Recipe recipe)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        await ctx.Recipes.AddAsync(recipe);
        await ctx.SaveChangesAsync();
    }

    public async Task RemoveRecipe(uint recipeId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);
        
        var recipe = new Recipe()
        {
            Id = recipeId
        };

        ctx.Recipes.Remove(recipe);
        await ctx.SaveChangesAsync();
    }

    public async Task<List<RecipeSearchDto>> SearchRecipesAsync(string searchTerm)
        => await _recipeQuery.ExecuteAsync(searchTerm);

    #endregion

    #region Users

    public async Task AddRecipeToSavedCards(uint userId, uint recipeId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        var jnct = new UserToSavedRecipe
        {
            UserId = userId,
            RecipeId = recipeId
        };

        await ctx.AddAsync(jnct);
        await ctx.SaveChangesAsync();
    }

    public async Task RemoveRecipeFromSavedCards(uint userId, uint recipeId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        var jnct = new UserToSavedRecipe()
        {
            UserId = userId,
            RecipeId = recipeId
        };

        ctx.UserSavedRecipes.Remove(jnct);
        await ctx.SaveChangesAsync();
    }

    #endregion
}
