using System.Buffers.Binary;
using System.Data.Common;
using Cookbook.SQLite.Database;
using Cookbook.SQLite.Models;
using Cookbook.SQLite.Queries.Dtos;
using Cookbook.SQLite.Queries.Handlers;
using Cookbook.Util;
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

    public async Task AddRecipeAsync(Recipe recipe)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        await ctx.Recipes.AddAsync(recipe);
        await ctx.SaveChangesAsync();
    }

    public async Task RemoveRecipeAsync(uint recipeId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);
        
        var recipe = new Recipe()
        {
            Id = recipeId
        };

        ctx.Recipes.Remove(recipe);
        await ctx.SaveChangesAsync();
    }

    public async Task<Recipe?> GetRecipeAsync(uint recipeId)
    {
        using var ctx = new CookbookReadContext(_connectionString);
        
        return await ctx.Recipes.Include(r => r.Steps.OrderBy(step => step.Order)).FirstOrDefaultAsync(r => r.Id == recipeId);
    }

    public async Task<List<RecipeSearchDto>> SearchRecipesAsync(string searchTerm)
        => await _recipeQuery.ExecuteAsync(searchTerm);

    #endregion

    #region Users

    public async Task RegisterUserAsync(string username, string password)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        var salt = Cryptography.GenerateSalt();
        string pass = Cryptography.GetPasswordHash(password, salt);

        var user = new User()
        {
            Name = username,
            Salt = salt,
            Hash = pass
        };

        await ctx.Users.AddAsync(user);
        await ctx.SaveChangesAsync();
    }

    public async Task<SessionToUser?> LoginAsync(string username, string password)
    {
        using var ctx = new CookbookReadContext(_connectionString);

        var userData = await ctx.Users
            .Where(u => u.Name == username)
            .Select(u => new { u.Hash, u.Salt, u.Id })
            .FirstOrDefaultAsync();

        if (userData == null)
            return null;

        if (!Cryptography.ValidatePassword(userData.Hash, password, userData.Salt))
            return null;
            
        var session = await CreateSessionAsync(userData.Id);

        return session;
    }

    public async Task LogoutAsync(string key)
    {
        var existing = await GetSessionAsync(key);
        if (existing is null)
            return;

        using var ctx = new CookbookWriteContext(_connectionString);
        
        ctx.Sessions.Remove(existing);
        await ctx.SaveChangesAsync();
    }

    public async Task<SessionToUser> CreateSessionAsync(uint userId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        SessionToUser session = new()
        {
            Key = Guid.NewGuid().ToString(),
            UserId = userId
        };
        
        await ctx.Sessions.AddAsync(session);
        await ctx.SaveChangesAsync();

        return session;
    }

    public async Task<SessionToUser?> GetSessionAsync(string key)
    {
        if (key.IsWhiteSpace())
            return null;
            
        using var ctx = new CookbookReadContext(_connectionString);

        var existing = await ctx.Sessions.Where(s => s.Key == key).FirstOrDefaultAsync();
        return existing;
    }

    public async Task DeleteUserAsync(uint id)
    {
        using var ctx = new CookbookWriteContext(_connectionString);
        
        var user = new User()
        {
            Id = id,
        };

        ctx.Users.Remove(user);
        await ctx.SaveChangesAsync();
    }

    public async Task AddRecipeToSavedCardsAsync(uint userId, uint recipeId)
    {
        using var ctx = new CookbookWriteContext(_connectionString);

        var jnct = new UserToSavedRecipe
        {
            UserId = userId,
            RecipeId = recipeId
        };

        await ctx.UserSavedRecipes.AddAsync(jnct);
        await ctx.SaveChangesAsync();
    }

    public async Task RemoveRecipeFromSavedCardsAsync(uint userId, uint recipeId)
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
