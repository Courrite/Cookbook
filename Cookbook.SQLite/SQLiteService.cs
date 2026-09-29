using Cookbook.SQLite.Database;
using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite;

public class SQLiteService
{
    public static SQLiteService Instance = null!;
    public static bool IsReady;

    // 1. 修正：型を 'DbContext' から 'DatabaseContext' に変更
    private DatabaseContext _dbContext;

    public SQLiteService(string connectionString)
    {
        Instance = this;

        _dbContext = new DatabaseContext(connectionString);

        IsReady = true;
    }

    public void AddRecipe(Recipe recipe)
    {
        _dbContext.Recipes.Add(recipe);
        _dbContext.SaveChanges();
    }

    public List<Recipe> GetRecipesByName(string name)
    {
        return _dbContext.Recipes
                            .Where(r => r.Name == name)
                            .ToList();
    }
}
